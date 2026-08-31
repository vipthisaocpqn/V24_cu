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

		private bool isDisposed;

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

		public Listener(ushort listenerPort)
		{
			try
			{
				isDisposed = false;
				SetServerState();
				Start(listenerPort);
			}
			catch (Exception ex)
			{
				SetAppState(AppState.Error);
				AddMsg(ex.Message);
			}
		}

		private void Start(ushort listenerPort)
		{
			try
			{
				SetAppState(AppState.Starting);
				Server.IpAddress = "0.0.0.0";
				Server.Port = listenerPort;
				Server.SendPolicy = SendPolicy.Direct;
				if (Server.StartTcpServer(World.ServerIDStart))
				{
					World.MainSocketEnabled = true;
					AddMsg(string.Format("开始监听端口 {0}:{1}", "0.0.0.0", listenerPort));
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
			if (!isDisposed)
			{
				World.MainSocketEnabled = false;
				Form1.WriteLine(1, "关闭登陆服务监听端口");
				isDisposed = true;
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
				if (!isDisposed)
				{
					if (Server.StopTcpServer())
					{
						SetAppState(AppState.Stoped);
						isDisposed = true;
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

		private void Disconnect(IntPtr connectionId)
		{
			try
			{
				if (!Server.Disconnect(connectionId))
				{
					throw new Exception($"断开连接({connectionId}) 错误");
				}
				AddMsg($"$({connectionId}) 断开连接");
			}
			catch (Exception ex)
			{
				AddMsg(ex.Message);
			}
		}

		private HandleResult OnPrepareListen(IntPtr listenSocketHandle)
		{
			return HandleResult.Ok;
		}

		private ClientInfo InitClientData(IntPtr connectionId, string remoteIp, ushort remotePort)
		{
			try
			{
				return new ClientInfo
				{
					ConnId = connectionId,
					IpAddress = remoteIp,
					Port = remotePort,
					Server = Server,
					WorldId = AllocateWorldId()
				};
			}
			catch
			{
			}
			return null;
		}

		// Nghiệp vụ: cấp một World ID chưa được đăng ký cho client mới.
		private int AllocateWorldId()
		{
			bool hasFallbackWorldId = false;
			NetState registeredState;
			for (int candidateWorldId = 300; candidateWorldId < 65500; candidateWorldId++)
			{
				if (!World.ConnectLst.TryGetValue(candidateWorldId, out registeredState) && candidateWorldId < 3000)
				{
					return candidateWorldId;
				}
			}
			if (!hasFallbackWorldId)
			{
				for (int fallbackWorldId = 300; fallbackWorldId < 65500; fallbackWorldId++)
				{
					if (!World.ConnectLst.TryGetValue(fallbackWorldId, out registeredState))
					{
						return fallbackWorldId;
					}
				}
			}
			return 0;
		}

		private static long IpToInt(string remoteIp)
		{
			char[] addressSeparator = new char[1] { '.' };
			string[] addressParts = remoteIp.Split(addressSeparator);
			return (long.Parse(addressParts[0]) << 24) | (long.Parse(addressParts[1]) << 16) | (long.Parse(addressParts[2]) << 8) | long.Parse(addressParts[3]);
		}

		private HandleResult OnAccept(IntPtr connId, IntPtr clientHandle)
		{
			int acceptStep = 0;
			try
			{
				string remoteIp = string.Empty;
				ushort remotePort = 0;
				if (!Server.GetRemoteAddress(connId, ref remoteIp, ref remotePort))
				{
					AddMsg($" > [{connId},OnAccept] -> GetRemoteAddress(connId, ref ip, ref port) Error");
					return HandleResult.Error;
				}
				acceptStep = 11;
				if (World.IpBanEnabled == 1)
				{
					IPAddress remoteAddress = new IPAddress((uint)IPAddress.HostToNetworkOrder((int)IpToInt(remoteIp)));
					if (World.BipList.Contains(remoteAddress))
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
					DateTime firstConnectionTime = DateTime.Now;
					int sameIpCount = 0;
					foreach (NetState existingState in World.ConnectLst.Values)
					{
						if (existingState.ToString() == remoteAddress.ToString())
						{
							firstConnectionTime = existingState.Ljtime;
							sameIpCount++;
						}
					}
					if (sameIpCount > World.GameLoginMaxConnections)
					{
						if ((int)DateTime.Now.Subtract(firstConnectionTime).TotalMilliseconds < World.GameLoginMaxConnectionTime)
						{
							Form1.WriteLine(1, "到达IP最大连接数" + remoteAddress.ToString());
							if (World.FilterListEnabled && !World.BipList.Contains(remoteAddress))
							{
								World.BipList.Add(remoteAddress);
							}
							Disconnect(connId);
							try
							{
								Queue disconnectQueue = Queue.Synchronized(new Queue());
								foreach (NetState matchingState in World.ConnectLst.Values)
								{
									if (matchingState.ToString() == remoteAddress.ToString())
									{
										disconnectQueue.Enqueue(matchingState);
									}
								}
								while (disconnectQueue.Count > 0)
								{
									((NetState)disconnectQueue.Dequeue()).Dispose();
								}
							}
							catch
							{
							}
						}
					}
					else
					{
						acceptStep = 1;
						ClientInfo clientInfo = InitClientData(connId, remoteIp, remotePort);
						acceptStep = 2;
						if (!extra.Set(connId, clientInfo))
						{
							AddMsg($" > [{connId},OnAccept] -> SetConnectionExtra(connId, ci) Error");
							return HandleResult.Error;
						}
						acceptStep = 3;
						new NetState(clientInfo).StartNetworkProcessing();
					}
				}
				else
				{
					acceptStep = 12;
					ClientInfo clientInfo2 = InitClientData(connId, remoteIp, remotePort);
					if (!extra.Set(connId, clientInfo2))
					{
						AddMsg($" > [{connId},OnAccept] -> SetConnectionExtra(connId, ci) Error");
						return HandleResult.Error;
					}
					acceptStep = 13;
						new NetState(clientInfo2).StartNetworkProcessing();
				}
			}
			catch (Exception)
			{
				AddMsg($" > [{connId}{acceptStep},OnAccept] -> OnAccept Error");
				return HandleResult.Error;
			}
			return HandleResult.Ok;
		}

		private HandleResult OnSend(IntPtr connId, byte[] sentBytes)
		{
			return HandleResult.Ok;
		}

		private HandleResult OnPointerDataReceive(IntPtr connId, IntPtr nativeBufferPointer, int packetLength)
		{
			int payloadLength = packetLength;
			try
			{
				ClientInfo clientInfo = extra.Get(connId);
				if (clientInfo == null || payloadLength <= 0)
				{
					return HandleResult.Error;
				}
				byte[] packetBuffer = new byte[payloadLength];
				Marshal.Copy(nativeBufferPointer, packetBuffer, 0, payloadLength);
				clientInfo.NetworkState.ProcessReceivedPacket(packetBuffer, payloadLength);
				return HandleResult.Ok;
			}
			catch (Exception)
			{
				return HandleResult.Ignore;
			}
		}

		private HandleResult OnClose(IntPtr connId, SocketOperation socketOperation, int errorCode)
		{
			int closeStep = 0;
			try
			{
				ClientInfo clientInfo = extra.Get(connId);
				if (clientInfo != null)
				{
					closeStep = 1;
					string userId = string.Empty;
					foreach (playerS registeredPlayer in World.Players.Values)
					{
						if (registeredPlayer.UserId == clientInfo.NetworkState.ConnectedPlayer.UserIdentifier && clientInfo.NetworkState.ConnectedPlayer.LoginProcessState == 2)
						{
							userId = registeredPlayer.UserId;
						}
					}
					if (userId.Length > 0)
					{
						World.LogoutPlayer(userId);
					}
					clientInfo.NetworkState.Dispose();
					closeStep = 2;
				}
				closeStep = 3;
				if (!extra.Remove(connId))
				{
					closeStep = 4;
					AddMsg($"[断开错误:SetConnectionExtra({connId}, null) fail ExceStep:{closeStep}] -> OP:{socketOperation},CODE:{errorCode}");
				}
			}
			catch (Exception ex)
			{
				AddMsg("断开错误 连接ID:" + connId + " OP:" + socketOperation.ToString() + " CODE:" + errorCode + " ExceStep:" + closeStep + " ExceptionMsg:" + ex.Message);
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
