using System;
using System.Collections;
using System.Net;
using System.Runtime.InteropServices;

namespace loginServer
{
	public class Listener
	{
		private delegate void ShowMsg(string msg);

		private AppState appState = AppState.Stoped;

		private TcpServer Server = new TcpServer();

		private Extra<ClientInfo> extra = new Extra<ClientInfo>();

		private bool m_Disposed;

		private ShowMsg AddMsgDelegate;

		private void SetServerState()
		{
			AddMsgDelegate = AddMsg;
			Server.OnPrepareListen += OnPrepareListen;
			Server.OnAccept += OnAccept;
			Server.OnSend += OnSend;
			Server.OnPointerDataReceive += OnPointerDataReceive;
			Server.OnClose += OnClose;
			Server.OnShutdown += OnShutdown;
			SetAppState(AppState.Stoped);
		}

		public Listener(ushort port)
		{
			try
			{
				m_Disposed = false;
				SetServerState();
				Start(port);
			}
			catch (Exception ex)
			{
				SetAppState(AppState.Error);
				AddMsg(ex.Message);
			}
		}

		private void Start(ushort port)
		{
			try
			{
				SetAppState(AppState.Starting);
				Server.IpAddress = "0.0.0.0";
				Server.Port = port;
				Server.SendPolicy = SendPolicy.Direct;
				if (Server.StartTcpServer(World.ServerIDStart))
				{
					World.MainSocketEnabled = true;
					AddMsg(string.Format("开始监听端口 {0}:{1}", "0.0.0.0", port));
					SetAppState(AppState.Started);
					return;
				}
				SetAppState(AppState.Stoped);
				throw new Exception($"监听端口失败 -> {Server.ErrorMessage}({Server.ErrorCode})");
			}
			catch (Exception ex)
			{
				AddMsg(ex.Message);
			}
		}

	// Giải phóng listener chung và các tài nguyên socket liên quan.
	// Nghiệp vụ: giải phóng listener và các tài nguyên liên lạc LoginServer.
	public void Dispose()
		{
			if (!m_Disposed)
			{
				World.MainSocketEnabled = false;
				Form1.WriteLine(1, "关闭登陆服务监听端口");
				m_Disposed = true;
				try
				{
					Server.Destroy();
				}
				catch (Exception ex)
				{
					AddMsg("终止通信服务出错 " + ex.Message);
				}
			}
		}

	// Dừng listener và ngắt tiếp nhận kết nối mới.
	// Nghiệp vụ: dừng tiếp nhận kết nối mới từ các dịch vụ liên quan.
	public void Stop()
		{
			try
			{
				SetAppState(AppState.Stoping);
				World.MainSocketEnabled = false;
				if (!m_Disposed)
				{
					if (Server.StopTcpServer())
					{
						SetAppState(AppState.Stoped);
						m_Disposed = true;
					}
					else
					{
						AddMsg("停止通信服务出错");
					}
				}
			}
			catch (Exception ex)
			{
				AddMsg("停止通信服务出错2 " + ex.Message);
			}
		}

		private HandleResult OnShutdown()
		{
			AddMsg("停止通信组件服务");
			return HandleResult.Ok;
		}

		private void Disconnect(IntPtr connId)
		{
			try
			{
				if (!Server.Disconnect(connId))
				{
					throw new Exception($"断开连接({connId}) 错误");
				}
				AddMsg($"$({connId}) 断开连接");
			}
			catch (Exception ex)
			{
				AddMsg(ex.Message);
			}
		}

		private HandleResult OnPrepareListen(IntPtr soListen)
		{
			return HandleResult.Ok;
		}

		private ClientInfo InitClientData(IntPtr connId, string ip, ushort port)
		{
			try
			{
				return new ClientInfo
				{
					ConnId = connId,
					IpAddress = ip,
					Port = port,
					Server = Server,
					WorldId = WorldIdd()
				};
			}
			catch
			{
			}
			return null;
		}

		private int WorldIdd()
		{
			bool flag = false;
			NetState value;
			for (int i = 300; i < 65500; i++)
			{
				if (!World.ConnectLst.TryGetValue(i, out value) && i < 3000)
				{
					return i;
				}
			}
			if (!flag)
			{
				for (int j = 300; j < 65500; j++)
				{
					if (!World.ConnectLst.TryGetValue(j, out value))
					{
						return j;
					}
				}
			}
			return 0;
		}

		private static long IpToInt(string ip)
		{
			char[] separator = new char[1] { '.' };
			string[] array = ip.Split(separator);
			return (long.Parse(array[0]) << 24) | (long.Parse(array[1]) << 16) | (long.Parse(array[2]) << 8) | long.Parse(array[3]);
		}

		private HandleResult OnAccept(IntPtr connId, IntPtr pClient)
		{
			int num = 0;
			try
			{
				string ip = string.Empty;
				ushort port = 0;
				if (!Server.GetRemoteAddress(connId, ref ip, ref port))
				{
					AddMsg($" > [{connId},OnAccept] -> GetRemoteAddress(connId, ref ip, ref port) Error");
					return HandleResult.Error;
				}
				num = 11;
				if (World.IpBanEnabled == 1)
				{
					IPAddress iPAddress = new IPAddress((uint)IPAddress.HostToNetworkOrder((int)IpToInt(ip)));
					if (World.BipList.Contains(iPAddress))
					{
					if (World.DisconnectEnabled)
						{
							Disconnect(connId);
						}
						if (World.CloseConnectionEnabled)
						{
							Stop();
						}
					}
					DateTime value = DateTime.Now;
					int num2 = 0;
					foreach (NetState value2 in World.ConnectLst.Values)
					{
						if (value2.ToString() == iPAddress.ToString())
						{
							value = value2.Ljtime;
							num2++;
						}
					}
					if (num2 > World.GameLoginMaxConnections)
					{
						if ((int)DateTime.Now.Subtract(value).TotalMilliseconds < World.GameLoginMaxConnectionTime)
						{
							Form1.WriteLine(1, "到达IP最大连接数" + iPAddress.ToString());
							if (World.FilterListEnabled && !World.BipList.Contains(iPAddress))
							{
								World.BipList.Add(iPAddress);
							}
							Disconnect(connId);
							try
							{
								Queue queue = Queue.Synchronized(new Queue());
								foreach (NetState value3 in World.ConnectLst.Values)
								{
									if (value3.ToString() == iPAddress.ToString())
									{
										queue.Enqueue(value3);
									}
								}
								while (queue.Count > 0)
								{
									((NetState)queue.Dequeue()).Dispose();
								}
							}
							catch
							{
							}
						}
					}
					else
					{
						num = 1;
						ClientInfo clientInfo = InitClientData(connId, ip, port);
						num = 2;
						if (!extra.Set(connId, clientInfo))
						{
							AddMsg($" > [{connId},OnAccept] -> SetConnectionExtra(connId, ci) Error");
							return HandleResult.Error;
						}
						num = 3;
						new NetState(clientInfo).StartNetworkProcessing();
					}
				}
				else
				{
					num = 12;
					ClientInfo clientInfo2 = InitClientData(connId, ip, port);
					if (!extra.Set(connId, clientInfo2))
					{
						AddMsg($" > [{connId},OnAccept] -> SetConnectionExtra(connId, ci) Error");
						return HandleResult.Error;
					}
					num = 13;
						new NetState(clientInfo2).StartNetworkProcessing();
				}
			}
			catch (Exception)
			{
				AddMsg($" > [{connId}{num},OnAccept] -> OnAccept Error");
				return HandleResult.Error;
			}
			return HandleResult.Ok;
		}

		private HandleResult OnSend(IntPtr connId, byte[] bytes)
		{
			return HandleResult.Ok;
		}

		private HandleResult OnPointerDataReceive(IntPtr connId, IntPtr pData, int packetLength)
		{
			int length = packetLength;
			try
			{
				ClientInfo clientInfo = extra.Get(connId);
				if (clientInfo == null || length <= 0)
				{
					return HandleResult.Error;
				}
				byte[] array = new byte[length];
				Marshal.Copy(pData, array, 0, length);
				clientInfo.NetworkState.ProcessReceivedPacket(array, length);
				return HandleResult.Ok;
			}
			catch (Exception)
			{
				return HandleResult.Ignore;
			}
		}

		private HandleResult OnClose(IntPtr connId, SocketOperation enOperation, int errorCode)
		{
			int num = 0;
			try
			{
				ClientInfo clientInfo = extra.Get(connId);
				if (clientInfo != null)
				{
					num = 1;
					string text = string.Empty;
					foreach (playerS value in World.Players.Values)
					{
						if (value.UserId == clientInfo.NetworkState.ConnectedPlayer.UserIdentifier && clientInfo.NetworkState.ConnectedPlayer.LoginProcessState == 2)
						{
							text = value.UserId;
						}
					}
					if (text.Length > 0)
					{
						World.LogoutPlayer(text);
					}
					clientInfo.NetworkState.Dispose();
					num = 2;
				}
				num = 3;
				if (!extra.Remove(connId))
				{
					num = 4;
					AddMsg($"[断开错误:SetConnectionExtra({connId}, null) fail ExceStep:{num}] -> OP:{enOperation},CODE:{errorCode}");
				}
			}
			catch (Exception ex)
			{
				AddMsg("断开错误 连接ID:" + connId + " OP:" + enOperation.ToString() + " CODE:" + errorCode + " ExceStep:" + num + " ExceptionMsg:" + ex.Message);
			}
			return HandleResult.Ok;
		}

		private void SetAppState(AppState state)
		{
			appState = state;
			World.SocketState = appState.ToString();
		}

		private void AddMsg(string msg)
		{
			Form1.WriteLine(3, msg);
		}
	}
}
