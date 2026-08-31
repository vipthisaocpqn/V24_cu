using System;
using System.Runtime.InteropServices;

namespace loginServer
{
	public class BbcServer
	{
		private delegate void ShowMsg(string messageText);

		private AppState broadcastAppState = AppState.Stoped;

		private TcpServer broadcastTcpServer = new TcpServer();

		private Extra<ServerInfo> serverMetadata = new Extra<ServerInfo>();

		private ShowMsg appendMessageCallback;

		// Nghiệp vụ: khởi tạo máy chủ xác thực tài khoản và cổng lắng nghe.
		public BbcServer(string i, int pt)
		{
			try
			{
				SetAppState(AppState.Starting);
				SetServerState();
				broadcastTcpServer.IpAddress = "0.0.0.0";
				broadcastTcpServer.Port = (ushort)pt;
				broadcastTcpServer.SocketBufferSize = 409600u;
				broadcastTcpServer.SendPolicy = SendPolicy.Direct;
				if (broadcastTcpServer.StartTcpServer(0))
				{
					AddMsg(string.Format("开始监听端口 {0}:{1}", "0.0.0.0", pt));
					SetAppState(AppState.Started);
					return;
				}
				SetAppState(AppState.Stoped);
				throw new Exception($"监听端口失败 -> {broadcastTcpServer.ErrorMessage}({broadcastTcpServer.ErrorCode})");
			}
			catch (Exception ex)
			{
				AddMsg(ex.Message);
			}
		}

		// Nghiệp vụ: cập nhật trạng thái hoạt động của máy chủ xác thực.
		private void SetServerState()
		{
			appendMessageCallback = AddMsg;
			broadcastTcpServer.OnPrepareListen += OnPrepareListen;
			broadcastTcpServer.OnAccept += OnAccept;
			broadcastTcpServer.OnSend += OnSend;
			broadcastTcpServer.OnPointerDataReceive += OnPointerDataReceive;
			broadcastTcpServer.OnClose += OnClose;
			broadcastTcpServer.OnShutdown += OnShutdown;
			SetAppState(AppState.Stoped);
		}

	// Giải phóng listener BBC và các tài nguyên kết nối.
	// Nghiệp vụ: dừng dịch vụ kết nối tài khoản và giải phóng tài nguyên.
	// Nghiệp vụ: giải phóng listener và tài nguyên kết nối xác thực.
	public void Dispose()
		{
			try
			{
				if (World.ServerLst != null)
				{
					foreach (SockClient value in World.ServerLst.Values)
					{
						value.SendText("帐号服务器断开连接|" + value.ServerId);
						broadcastTcpServer.Disconnect(value._ServerInfo.NativeConnectionId);
						value.Dispose();
					}
				}
				if (broadcastTcpServer != null)
				{
					broadcastTcpServer.Destroy();
					broadcastTcpServer = null;
				}
			}
			catch (Exception ex)
			{
				AddMsg("停止账号验证服务出错 " + ex.Message);
			}
		}

		// Nghiệp vụ: xử lý yêu cầu dừng máy chủ xác thực.
		private HandleResult OnShutdown()
		{
			AddMsg("账号验证服务已停止");
			return HandleResult.Ok;
		}

		// Nghiệp vụ: hoàn tất chuẩn bị socket lắng nghe kết nối.
		private HandleResult OnPrepareListen(IntPtr soListen)
		{
			return HandleResult.Ok;
		}

		// Nghiệp vụ: tiếp nhận client mới trên kênh xác thực.
		private HandleResult OnAccept(IntPtr connId, IntPtr pClient)
		{
			try
			{
				string ip = string.Empty;
				ushort port = 0;
				if (broadcastTcpServer.GetRemoteAddress(connId, ref ip, ref port))
				{
					ServerInfo serverInfo = InitClientData(connId, ip, port);
					if (serverInfo == null)
					{
						return HandleResult.Error;
					}
					if (serverMetadata.Set(connId, serverInfo))
					{
						new SockClient(serverInfo).StartConnectionProcessing();
						return HandleResult.Ok;
					}
					AddMsg($"账号验证服务器 [{connId},OnAccept] -> SetConnectionExtra(connId, ci) Error");
					return HandleResult.Error;
				}
				AddMsg($"账号验证服务器 [{connId},OnAccept] -> GetRemoteAddress(connId, ref ip, ref port) Error");
				return HandleResult.Error;
			}
			catch (Exception)
			{
				AddMsg($"账号验证服务器 [{connId},OnAccept] -> OnAccept Error");
				return HandleResult.Error;
			}
		}

		// Nghiệp vụ: ghi nhận kết quả gửi dữ liệu xác thực.
		private HandleResult OnSend(IntPtr connId, byte[] bytes)
		{
			return HandleResult.Ok;
		}

		// Nghiệp vụ: tiếp nhận và chuyển packet xác thực vào bộ xử lý.
		private HandleResult OnPointerDataReceive(IntPtr connId, IntPtr pData, int packetLength)
		{
			int length = packetLength;
			try
			{
				ServerInfo serverInfo = serverMetadata.Get(connId);
				if (serverInfo == null || length <= 0)
				{
					return HandleResult.Error;
				}
				byte[] array = new byte[length];
				Marshal.Copy(pData, array, 0, length);
						serverInfo.Client.ProcessReceivedFrames(array, length);
				return HandleResult.Ok;
			}
			catch (Exception)
			{
				return HandleResult.Ignore;
			}
		}

		// Nghiệp vụ: xử lý client xác thực đóng kết nối hoặc gặp lỗi socket.
		private HandleResult OnClose(IntPtr connId, SocketOperation enOperation, int errorCode)
		{
			try
			{
				if (serverMetadata.Remove(connId))
				{
					if (World.ServerLst.TryGetValue(connId, out var value))
					{
						value.DisconnectSession(connId);
					}
				}
				else
				{
					AddMsg(string.Format(" 服务器断开错误 [{0},OnClose] -> SetConnectionExtra({0}, null) fail", connId));
				}
			}
			catch
			{
			}
			return HandleResult.Ok;
		}

		// Nghiệp vụ: tạo trạng thái phiên cho client xác thực mới.
		private ServerInfo InitClientData(IntPtr connId, string ip, ushort port)
		{
			try
			{
				return new ServerInfo
				{
					NativeConnectionId = connId,
					GameServerIpAddress = ip,
					GameServerPort = port,
					ListenerServer = broadcastTcpServer
				};
			}
			catch
			{
			}
			return null;
		}

		// Nghiệp vụ: đồng bộ trạng thái ứng dụng của máy chủ xác thực.
		private void SetAppState(AppState newAppState)
		{
			broadcastAppState = newAppState;
		}

		// Nghiệp vụ: ghi thông báo vận hành của máy chủ xác thực.
		private void AddMsg(string messageText)
		{
			Form1.WriteLine(3, messageText);
		}
	}
}
