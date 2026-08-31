using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using loginServer.DbClss;

namespace loginServer
{
	public class SockClient : IDisposable
	{
		private SevConnClass connectionSessionValue;

		private ServerInfo serverInfoValue;

		// Nghiệp vụ: đánh dấu socket LoginServer-GS đã được giải phóng.
		private bool disposed;

		// Nghiệp vụ: lưu mã game server của kết nối liên server.
		private string serverIdValue;

		private int maximumOnlinePlayers;

		// Nghiệp vụ: theo dõi kết nối đã bắt đầu xử lý dữ liệu hay chưa.
		private bool networkRunning;

		// Nghiệp vụ: truy cập thông tin native/server gắn với socket.
		public ServerInfo _ServerInfo
		{
			get
			{
				return serverInfoValue;
			}
			set
			{
				serverInfoValue = value;
			}
		}

		// Nghiệp vụ: mã định danh game server trong bảng kết nối LoginServer.
		public string ServerId
		{
			get
			{
				return serverIdValue;
			}
			set
			{
				serverIdValue = value;
			}
		}

		// wrapper tương thích cho giới hạn người chơi online legacy.
		public int 最大在线
		{
			get
			{
				return MaxOnlinePlayers;
			}
			set
			{
				MaxOnlinePlayers = value;
			}
		}

		// wrapper tương thích cho số người chơi online theo server legacy.
		public int 当前在线 => CurrentOnlinePlayers;

		// Nghiệp vụ: cho biết kết nối LoginServer-GS còn đang hoạt động.
		public bool Running => networkRunning;

		// Nghiệp vụ: thông tin cấu hình server game đang kết nối.
		public ServerInfo ConnectedServerInfo { get => serverInfoValue; set => serverInfoValue = value; }
		// Nghiệp vụ: giới hạn số người chơi tối đa của server game.
		public int MaxOnlinePlayers { get => maximumOnlinePlayers; set => maximumOnlinePlayers = value; }
		// Nghiệp vụ: số người chơi hiện đang online trên server game.
		public int CurrentOnlinePlayers => World.CountOnlinePlayers(ServerId);
		// Nghiệp vụ: trạng thái vòng đời kết nối LoginServer-GS.
		public bool IsConnectionRunning => Running;
		// Nghiệp vụ: phiên liên server gắn với server game này.
		public SevConnClass ConnectionSession { get => connectionSessionValue; set => connectionSessionValue = value; }
		// Nghiệp vụ: trạng thái kết nối đã được giải phóng hay chưa.
		public bool IsDisposed => disposed;

		// Nghiệp vụ: khởi tạo phiên socket và đăng ký server game vào LoginServer.
		public SockClient(ServerInfo SI)
		{
			disposed = false;
			networkRunning = false;
			SI.ConnectionClient = this;
			serverInfoValue = SI;
			using (new Lock(World.ServerLst, "ServerlistLock"))
			{
				if (!InList(serverInfoValue.NativeConnectionId))
				{
					World.ServerLst.Add(serverInfoValue.NativeConnectionId, this);
				}
				else
				{
					Dispose();
				}
			}
		}

		// Nghiệp vụ: kiểm tra connection native đã tồn tại trong danh sách server.
		private bool InList(IntPtr nativeConnectionIdValue)
		{
			SockClient registeredClient;
			return World.ServerLst.TryGetValue(nativeConnectionIdValue, out registeredClient);
		}

		// Nghiệp vụ: đóng phiên kết nối game server và đồng bộ toàn bộ người chơi liên quan.
		// Nghiệp vụ: đóng phiên GS và loại server khỏi bảng định tuyến khi socket ngắt.
		public void DisconnectSession(IntPtr connectionId)
		{
			try
			{
				World.DisconnectServer(ServerId);
				World.ServerLst.Remove(connectionId);
				Form1.WriteLine(3, "服务器已断开      ID：" + ServerId);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "服务器断开Logout()出错" + ex.Message);
			}
		}

		// Nghiệp vụ: đóng socket và dọn tài nguyên của kết nối LoginServer.
		// Nghiệp vụ: giải phóng socket, listener và trạng thái phiên liên server.
		public void Dispose()
		{
			if (!disposed)
			{
				disposed = true;
				try
				{
					serverInfoValue.ListenerServer.Disconnect(serverInfoValue.NativeConnectionId);
					serverInfoValue.ConnectionClient = null;
					serverInfoValue = null;
				}
				catch
				{
				}
			}
		}

		// Nghiệp vụ: xác định địa chỉ kết nối có thuộc game server hợp lệ hay không.
		private bool IsFromGameServer(string serverIpAddress)
		{
			try
			{
				string[] addressParts = serverIpAddress.Split(':');
				if (RxjhClass.IsEquals(addressParts[0], "127.0.0.1") || addressParts[0].Contains("192.168."))
				{
					return true;
				}
				foreach (ServerClass server in World.ServerList)
				{
					foreach (ServerXlClass lineServer in server.ServerList)
					{
						if (RxjhClass.IsEquals(lineServer.SERVER_IP, addressParts[0]))
						{
							return true;
						}
					}
				}
			}
			catch
			{
			}
			return false;
		}

		// Nghiệp vụ: phân tích các frame CC99 nhận từ game server.
		// Nghiệp vụ: tách frame nhận từ GS theo length hiện hữu trước khi dispatch.
		public byte[] ProcessReceivedFrames(byte[] packetData, int packetLength)
		{
			byte[] frameData = packetData; int receivedLength = packetLength;
			try
			{
				int frameOffset = 0;
				if (204 == frameData[0] && 153 == frameData[1])
				{
					byte[] lengthBytes = new byte[4];
					Buffer.BlockCopy(frameData, 2, lengthBytes, 0, 4);
					int frameLength = BitConverter.ToInt32(lengthBytes, 0);
					if (receivedLength < frameLength + 6)
					{
						return null;
					}
					while (true)
					{
						byte[] framePayload = new byte[frameLength];
						Buffer.BlockCopy(frameData, frameOffset + 6, framePayload, 0, frameLength);
						frameOffset += frameLength + 6;
						DispatchReceivedCommand(framePayload, frameLength);
						if (frameOffset >= receivedLength || frameData[frameOffset] != 204 || frameData[frameOffset + 1] != 153)
						{
							break;
						}
						Buffer.BlockCopy(frameData, frameOffset + 2, lengthBytes, 0, 4);
						frameLength = BitConverter.ToInt16(lengthBytes, 0);
					}
				}
				else if (World.TicketRedTextEnabled == 1)
				{
					string decodedText = Encoding.Default.GetString(frameData);
					Form1.WriteLine(1, "帐号验证服务器错包：" + frameData[0] + "      " + frameData[1] + "|" + decodedText);
				}
				return null;
			}
			catch (Exception ex)
			{
				if (World.TicketRedTextEnabled == 1)
				{
					Form1.WriteLine(1, "帐号验证服务器出错      ProcessDataReceived：" + ex.Message);
				}
				return null;
			}
		}

		// Nghiệp vụ: điều phối command text nhận từ game server tới handler tương ứng.
		// Nghiệp vụ: phân phối command đã đọc tới handler LoginServer tương ứng.
		public byte[] DispatchReceivedCommand(byte[] packetData, int packetLength)
		{
			byte[] commandPacket = packetData; int receivedLength = packetLength;
			int commandCode = 0;
			try
			{
				string encryptedText = Encoding.Default.GetString(commandPacket);
				string commandText = new Class21().Decrypt(encryptedText);
				string[] commandFields = commandText.Split('|');
				switch (commandFields[0])
				{
				case "KILLID":
					World.KillList.Add(commandFields[1], new KillClass
					{
						UserId = commandFields[1],
						conn = 5,
						time = DateTime.Now.AddMinutes(5.0)
					});
					break;
				case "PVP":
				{
					for (int fieldIndex = 1; fieldIndex < commandFields.Length; fieldIndex++)
					{
						try
						{
							string[] pvpFields = commandFields[fieldIndex].Split(';');
							int existingScore = 0;
							if (World.PVPList.TryGetValue(pvpFields[0], out existingScore))
							{
								World.PVPList.Remove(pvpFields[0]);
							}
							World.PVPList.Add(pvpFields[0], int.Parse(pvpFields[1]));
						}
						catch
						{
						}
					}
					if (World.PVPList.Count <= 0)
					{
						break;
					}
					int pvpEntryCount = 0;
					string pvpEntries = string.Empty;
					foreach (KeyValuePair<string, int> rankingEntry in World.PVPList.OrderByDescending((KeyValuePair<string, int> pair) => pair.Value))
					{
						if (pvpEntryCount < 20)
						{
							pvpEntries = pvpEntries + "|" + rankingEntry.Key;
							pvpEntryCount++;
							continue;
						}
						break;
					}
					foreach (SockClient serverClient in World.ServerLst.Values)
					{
						serverClient.SendText("PVP" + pvpEntries);
					}
					break;
				}
				case "仙魔大战掉线":
					commandCode = 1;
					foreach (SockClient disconnectClient in World.ServerLst.Values)
					{
						disconnectClient.SendText("仙魔大战掉线|" + commandFields[1] + "|" + commandFields[2]);
					}
					break;
				case "移除仙魔大战掉线":
					commandCode = 2;
					foreach (SockClient removalClient in World.ServerLst.Values)
					{
						removalClient.SendText("移除仙魔大战掉线|" + commandFields[1] + "|" + commandFields[2]);
					}
					break;
				case "仙魔大战进程":
					commandCode = 3;
					foreach (SockClient eventClient in World.ServerLst.Values)
					{
						eventClient.SendText("仙魔大战进程|" + commandFields[1]);
					}
					break;
				case "仙魔大战人数":
					commandCode = 4;
					foreach (SockClient countClient in World.ServerLst.Values)
					{
						countClient.SendText("仙魔大战人数|" + commandFields[1] + "|" + commandFields[2]);
					}
					break;
				case "发送公告":
					commandCode = 5;
					foreach (SockClient announcementClient in World.ServerLst.Values)
					{
						announcementClient.SendText("发送公告|" + commandFields[1] + "|" + commandFields[2]);
					}
					break;
				case "狮吼功":
					commandCode = 6;
					foreach (SockClient shoutClient in World.ServerLst.Values)
					{
						shoutClient.SendText("狮吼功|" + commandFields[1] + "|" + commandFields[2] + "|" + commandFields[3]);
					}
					break;
				case "刷怪掉宝":
					commandCode = 7;
					foreach (SockClient dropClient in World.ServerLst.Values)
					{
						dropClient.SendText("刷怪掉宝|" + commandFields[1] + "|" + commandFields[2] + "|" + commandFields[3]);
					}
					break;
				case "全线提示":
					commandCode = 8;
					foreach (SockClient lineNoticeClient in World.ServerLst.Values)
					{
						lineNoticeClient.SendText("全线提示|" + commandFields[1] + "|" + commandFields[2] + "|" + commandFields[3]);
					}
					break;
				case "情侣提示":
					commandCode = 9;
					foreach (SockClient coupleClient in World.ServerLst.Values)
					{
						coupleClient.SendText("情侣提示|" + commandFields[1] + "|" + commandFields[2]);
					}
					break;
				case "PK提示":
					commandCode = 10;
					foreach (SockClient pkClient in World.ServerLst.Values)
					{
						pkClient.SendText("PK提示|" + commandFields[1] + "|" + commandFields[2]);
					}
					break;
				case "开启宝盒":
					commandCode = 11;
					foreach (SockClient boxClient in World.ServerLst.Values)
					{
						boxClient.SendText("开启宝盒|" + commandFields[1] + "|" + commandFields[2] + "|" + commandFields[3]);
					}
					break;
				case "百宝抽奖":
					commandCode = 12;
					foreach (SockClient lotteryClient in World.ServerLst.Values)
					{
						lotteryClient.SendText("百宝抽奖|" + commandFields[1] + "|" + commandFields[2] + "|" + commandFields[3]);
					}
					break;
				case "更新原服务器":
				{
					commandCode = 13;
					playerS originalServerPlayer = World.QueryPlayer(commandFields[1]);
					if (originalServerPlayer != null)
					{
						originalServerPlayer.OriginalServerIndex = int.Parse(commandFields[2]);
						originalServerPlayer.OriginalServerIp = commandFields[3];
						originalServerPlayer.OriginalServerPort = commandFields[4];
						originalServerPlayer.OriginalServerId = int.Parse(commandFields[5]);
					}
					break;
				}
				case "获取服务器列表":
				{
					commandCode = 14;
					_ = commandFields[2];
					string requestedServerIp = commandFields[3];
					_ = commandFields[4];
					_ = commandFields[5];
					bool serverFound = false;
					ServerClass serverClass = new ServerClass();
					foreach (ServerClass server in World.ServerList)
					{
						foreach (ServerXlClass lineServer in server.ServerList)
						{
							if (RxjhClass.IsEquals(lineServer.SERVER_IP, requestedServerIp))
							{
								serverClass = server;
								serverFound = true;
								break;
							}
						}
						if (serverFound)
						{
							break;
						}
					}
					if (serverClass == null)
					{
						break;
					}
					playerS serverListPlayer = World.QueryPlayer(commandFields[1]);
					if (serverListPlayer != null)
					{
						string serverListMessage = "获取服务器列表|" + serverListPlayer.UserId + "|";
						for (int serverIndex = 0; serverIndex < serverClass.ServerList.Count; serverIndex++)
						{
							serverListMessage = serverListMessage + serverClass.ServerList[serverIndex].ServerId + "," + serverClass.ServerList[serverIndex].SERVER_IP + "," + serverClass.ServerList[serverIndex].SERVER_PORT + "," + serverClass.ServerList[serverIndex].ServerZId + "|";
						}
						SendText(serverListMessage.TrimEnd('|'));
					}
					break;
				}
				case "复查用户登陆":
				{
					commandCode = 15;
					Dictionary<string, playerS> recheckedPlayers = new Dictionary<string, playerS>();
					string[] recheckEntries = commandFields[1].Split(',');
					if (recheckEntries.Length <= 1)
					{
						break;
					}
					for (int entryIndex = 0; entryIndex < recheckEntries.Length; entryIndex++)
					{
						try
						{
							string[] entryFields = recheckEntries[entryIndex].Split('-');
							playerS recheckedPlayer = new playerS();
							recheckedPlayer.UserId = entryFields[0];
							if (entryFields.Length >= 2)
							{
							recheckedPlayer.PlayerIp = recheckedPlayer.PlayerIp;
							}
							recheckedPlayer.ServerId = ServerId;
							recheckedPlayer.ConnectionState = 0;
							recheckedPlayer.BoundAccount = entryFields[2];
							recheckedPlayer.OfflineTraining = entryFields[3];
							recheckedPlayer.UserName = entryFields[4];
							recheckedPlayer.OriginalServerIndex = int.Parse(entryFields[5]);
							recheckedPlayer.OriginalServerIp = entryFields[6];
							recheckedPlayer.OriginalServerPort = entryFields[7];
							recheckedPlayer.OriginalServerId = int.Parse(entryFields[8]);
							recheckedPlayer.SilverSquareServerIp = entryFields[9];
							recheckedPlayer.SilverSquareServerPort = entryFields[10];
							recheckedPlayer.WorldId = entryFields[11];
							recheckedPlayer.PlayerIp = entryFields[1];
							if (World.Players.TryGetValue(recheckedPlayer.UserId, out var existingPlayer))
							{
								existingPlayer.PlayerIp = entryFields[1];
								existingPlayer.BoundAccount = entryFields[2];
				existingPlayer.OfflineTraining = entryFields[3];
				existingPlayer.UserName = entryFields[4];
				existingPlayer.OriginalServerIndex = int.Parse(entryFields[5]);
				existingPlayer.OriginalServerIp = entryFields[6];
				existingPlayer.OriginalServerPort = entryFields[7];
				existingPlayer.OriginalServerId = int.Parse(entryFields[8]);
				existingPlayer.SilverSquareServerIp = entryFields[9];
				existingPlayer.SilverSquareServerPort = entryFields[10];
				existingPlayer.WorldId = entryFields[11];
				existingPlayer.GoldTalisman = entryFields[12];
				existingPlayer.Profession = entryFields[13];
							}
							playerS accountPlayer = World.QueryAccountPlayer(entryFields[0]);
							if (accountPlayer != null)
							{
								accountPlayer.PlayerIp = entryFields[1];
								accountPlayer.BoundAccount = entryFields[2];
								accountPlayer.OfflineTraining = entryFields[3];
								accountPlayer.UserName = entryFields[4];
								accountPlayer.OriginalServerIndex = int.Parse(entryFields[5]);
								accountPlayer.OriginalServerIp = entryFields[6];
								accountPlayer.OriginalServerPort = entryFields[7];
								accountPlayer.OriginalServerId = int.Parse(entryFields[8]);
								accountPlayer.SilverSquareServerIp = entryFields[9];
								accountPlayer.SilverSquareServerPort = entryFields[10];
								accountPlayer.WorldId = entryFields[11];
								accountPlayer.GoldTalisman = entryFields[12];
								accountPlayer.Profession = entryFields[13];
							}
							recheckedPlayers.Add(entryFields[0], recheckedPlayer);
						}
						catch
						{
						}
					}
					World.RecheckUserLogins(ServerId, recheckedPlayers);
					Form1.WriteLine(3, "帐号验证收到：复查用户登陆");
					break;
				}
				case "踢出玩家用户":
					try
					{
						commandCode = 16;
					if (World.TryKickPlayer(commandFields[1]))
						{
							SendText("踢出玩家成功   ID：   " + commandFields[1]);
						}
						else
						{
							SendText("踢出玩家失败   ID：   " + commandFields[1] + "   不在线");
						}
						Form1.WriteLine(3, "帐号验证收到：" + commandText);
					}
					catch
					{
						Form1.WriteLine(3, "踢出玩家用户   出错：" + commandText);
					}
					break;
				case "踢出玩家ID":
					try
					{
						commandCode = 17;
						if (World.TryKickPlayer(commandFields[2]))
						{
							SendText("踢出玩家成功   ID：   " + commandFields[1]);
						}
						else
						{
							SendText("踢出玩家失败   ID：   " + commandFields[1]);
						}
						Form1.WriteLine(3, "帐号验证收到：" + commandText);
					}
					catch
					{
						Form1.WriteLine(3, "踢出玩家ID   出错：" + commandText);
					}
					break;
				case "用户换线通知":
				{
					commandCode = 18;
					if (commandFields[2] != "1")
					{
						World.TryKickPlayer(commandFields[1]);
						break;
					}
					playerS switchingPlayer = World.QueryPlayer(commandFields[1]);
					if (switchingPlayer != null)
					{
						switchingPlayer.PacketServerSwitchFlag = int.Parse(commandFields[2]);
					}
					if (World.NotifyPlayerServerSwitch(commandFields[1]) == 0)
					{
						SendText("用户踢出|" + commandFields[1]);
						World.TryKickPlayer(commandFields[1]);
					}
					break;
				}
				case "用户换线登陆":
				{
					commandCode = 20;
					playerS targetPlayer = World.QueryPlayer(commandFields[1]);
					if (targetPlayer != null)
					{
						if (targetPlayer.OfflineTraining == "1")
						{
							SendText("OpClient|" + commandFields[4] + "|1");
							return null;
						}
						if (targetPlayer.ConnectionState == 0)
						{
							if (targetPlayer.BoundAccount != "NULL")
							{
								SendText("用户换线登陆|" + commandFields[1] + "|" + commandFields[2] + "|" + commandFields[3] + "|" + commandFields[4] + "|" + commandFields[5] + "|" + commandFields[6] + "|" + targetPlayer.BoundAccount + "|" + targetPlayer.OriginalServerIp + "|" + targetPlayer.OriginalServerPort + "|" + targetPlayer.SilverSquareServerIp + "|" + targetPlayer.SilverSquareServerPort + "|" + targetPlayer.OriginalServerIndex + "|" + targetPlayer.OriginalServerId + "|" + targetPlayer.PacketServerSwitchFlag);
							}
							else
							{
								SendText("用户换线登陆|" + commandFields[1] + "|" + commandFields[2] + "|" + commandFields[3] + "|" + commandFields[4] + "|" + commandFields[5] + "|" + commandFields[6] + "|" + targetPlayer.BoundAccount + "|" + commandFields[5] + "|13000|" + commandFields[5] + "|13000|" + targetPlayer.OriginalServerIndex + "|" + targetPlayer.OriginalServerId + "|" + targetPlayer.PacketServerSwitchFlag);
							}
							return null;
						}
					}
					else
					{
					playerS accountLookup = World.QueryAccountPlayer(commandFields[1]);
						if (accountLookup == null)
						{
							SendText("用户换线登陆|" + commandFields[1] + "|" + commandFields[2] + "|" + commandFields[3] + "|" + commandFields[4] + "|" + commandFields[5] + "|" + commandFields[6] + "|NULL|" + commandFields[5] + "|13000|127.0.0.1|13000|0|" + commandFields[6] + "|" + targetPlayer.PacketServerSwitchFlag);
							playerS newPlayer = new playerS();
							newPlayer.UserId = commandFields[1];
							newPlayer.ServerId = commandFields[6];
							newPlayer.WorldId = commandFields[4];
							newPlayer.BoundAccount = "NULL";
							newPlayer.OfflineTraining = "0";
							newPlayer.UserName = "NULL";
							newPlayer.PlayerIp = commandFields[5];
							bool lockTaken = false;
							Dictionary<string, playerS> playerRegistryLock = new Dictionary<string, playerS>();
							try
							{
								Monitor.Enter(playerRegistryLock = World.Players, ref lockTaken);
								if (World.QueryPlayer(commandFields[1]) == null)
								{
									World.Players.Add(commandFields[1], newPlayer);
								}
							}
							finally
							{
								if (lockTaken)
								{
									Monitor.Exit(playerRegistryLock);
								}
							}
							bool lockTaken2 = false;
							try
							{
								Monitor.Enter(playerRegistryLock = World.PlayersTemp, ref lockTaken2);
								if (World.QueryAccountPlayer(commandFields[1]) == null)
								{
								World.PlayersTemp.Add(commandFields[1], newPlayer);
								}
							}
							finally
							{
								if (lockTaken2)
								{
									Monitor.Exit(playerRegistryLock);
								}
							}
							return null;
						}
						if (accountLookup.OfflineTraining == "0")
						{
							SendText("用户换线登陆|" + commandFields[1] + "|" + commandFields[2] + "|" + commandFields[3] + "|" + commandFields[4] + "|" + commandFields[5] + "|" + commandFields[6] + "|" + accountLookup.BoundAccount + "|" + accountLookup.OriginalServerIp + "|" + accountLookup.OriginalServerPort + "|" + accountLookup.SilverSquareServerIp + "|" + accountLookup.SilverSquareServerPort + "|" + accountLookup.OriginalServerIndex + "|" + accountLookup.OriginalServerId + "|" + targetPlayer.PacketServerSwitchFlag);
							lock (World.Players)
							{
							accountLookup.PlayerIp = commandFields[5];
							World.Players.Add(commandFields[1], accountLookup);
							}
							return null;
						}
					}
					SendText("用户踢出|" + commandFields[4]);
					World.TryKickPlayer(commandFields[1]);
					break;
				}
				case "换线登陆":
				{
					commandCode = 21;
					playerS switchedAccount = World.QueryAccountPlayer(commandFields[1]);
					if (switchedAccount != null)
					{
						switchedAccount.UserId = commandFields[1];
						switchedAccount.BoundAccount = commandFields[5];
						switchedAccount.OfflineTraining = commandFields[6];
						switchedAccount.PlayerIp = commandFields[2];
						switchedAccount.ServerId = commandFields[3];
						switchedAccount.WorldId = commandFields[4];
					}
					playerS switchedPlayer = World.QueryPlayer(commandFields[1]);
					if (switchedPlayer != null)
					{
						switchedPlayer.UserId = commandFields[1];
						switchedPlayer.ServerId = commandFields[3];
						switchedPlayer.WorldId = commandFields[4];
						switchedPlayer.BoundAccount = commandFields[5];
						switchedPlayer.OfflineTraining = commandFields[6];
						switchedPlayer.CompleteServerSwitch();
						if (commandFields[7].Length > 12)
						{
							SendText("更新配置|" + switchedPlayer.UserId + "|" + commandFields[7]);
						}
					}
					else
					{
						SendText("用户踢出|" + commandFields[4]);
						World.TryKickPlayer(commandFields[1]);
					}
					break;
				}
				case "用户登陆":
					commandCode = 22;
					if (commandFields.Length == 8)
					{
						connectionSessionValue = new SevConnClass();
						connectionSessionValue.Server = this;
						connectionSessionValue.UserId = commandFields[1];
						connectionSessionValue.ServerIdentifier = commandFields[3];
						connectionSessionValue.WorldIdentifier = commandFields[4];
						connectionSessionValue.BoundAccount = commandFields[5];
						connectionSessionValue.OfflineTraining = commandFields[6];
						if (World.Players.TryGetValue(commandFields[1], out var activeSession))
						{
							activeSession.BoundAccount = commandFields[5];
							activeSession.OfflineTraining = commandFields[6];
							activeSession.UserName = commandFields[7];
							connectionSessionValue.UserIp = activeSession.UserIp;
						}
						else
						{
							connectionSessionValue.UserIp = commandFields[2];
						}
						playerS loginAccount = World.QueryAccountPlayer(commandFields[1]);
						if (loginAccount != null)
						{
							loginAccount.BoundAccount = commandFields[5];
							loginAccount.OfflineTraining = commandFields[6];
							loginAccount.UserName = commandFields[7];
							loginAccount.PlayerIp = commandFields[2];
							loginAccount.ServerId = commandFields[3];
							loginAccount.WorldId = commandFields[4];
						}
						World.Connect.Enqueue(connectionSessionValue);
					}
					Form1.WriteLine(3, "帐号验证收到：" + commandText);
					break;
				case "用户登出":
					commandCode = 23;
					HandleUserLogout(commandFields[1], commandText);
					break;
				case "更新服务器配置":
					commandCode = 24;
					MaxOnlinePlayers = int.Parse(commandFields[2]);
					Form1.WriteLine(3, "帐号验证收到：" + commandText);
					break;
				case "服务器连接登陆":
					commandCode = 25;
					HandleServerConnectionLogin(commandFields[1], commandFields[2], commandText);
					break;
				case "狮子吼":
					commandCode = 30;
					if (World.LionRoarQueue.Count < World.LionRoarMaxCount)
					{
						World.LionRoarQueue.Enqueue(new 狮子吼Class
						{
							FLD_INDEX = int.Parse(commandFields[1]),
							UserName = commandFields[2],
							TxtId = World.LionRoarId,
							Txt = commandFields[3],
							UserClientIP = commandFields[4],
									LineId = int.Parse(commandFields[5]),
							Map = int.Parse(commandFields[6]),
									Style = int.Parse(commandFields[7])
						});
						if (World.LionRoarId >= 127)
						{
							World.LionRoarId = 0;
						}
						else
						{
							World.LionRoarId++;
						}
					}
					else
					{
						SendText("狮子吼|NO|" + commandFields[1]);
					}
					break;
				case "传音消息":
					commandCode = 31;
					World.SendVoiceMessage(commandFields[1], commandFields[2], commandFields[3], commandFields[4], int.Parse(commandFields[5]), commandFields[6]);
					break;
				case "帮派消息":
					commandCode = 32;
					World.SendFactionMessage(commandFields[1], commandFields[3]);
					break;
				case "同盟聊天":
					commandCode = 33;
					World.SendAllianceMessage(commandFields[1], commandFields[2], commandFields[3], commandFields[4]);
					break;
				case "全线公告":
					commandCode = 34;
					foreach (SockClient globalNoticeClient in World.ServerLst.Values)
					{
						globalNoticeClient.SendText("全线公告|" + commandFields[1] + "|" + commandFields[2] + "|" + commandFields[3]);
					}
					break;
				case "离线挂机":
				{
					commandCode = 35;
					if (World.Players.TryGetValue(commandFields[1], out var onlinePlayer))
					{
						onlinePlayer.OfflineTraining = "1";
					}
					var accountTrainingState = World.QueryAccountPlayer(commandFields[1]);
					if (accountTrainingState != null)
					{
						accountTrainingState.OfflineTraining = "1";
					}
					break;
				}
				case "查人物":
				{
					commandCode = 36;
					commandCode = 37;
					string[] characterNames = commandFields[2].Split(';');
					string matchedNames = string.Empty;
					commandCode = 38;
					string[] characterNameAliases = characterNames;
					string[] characterNameEntries = characterNameAliases;
					string[] characterNameFields = characterNameEntries;
					foreach (string characterName in characterNameFields)
					{
						commandCode = 39;
						if (characterName.Length <= 0)
						{
							continue;
						}
						commandCode = 40;
						foreach (playerS registeredPlayer in (IEnumerable<playerS>)World.Players.Values)
						{
							commandCode = 41;
							if (string.Compare(characterName, registeredPlayer.UserName) == 0)
							{
								commandCode = 42;
								matchedNames = matchedNames + registeredPlayer.UserName + ";";
							}
						}
					}
					commandCode = 43;
					if (matchedNames.Length > 0)
					{
						commandCode = 44;
						SendText("查人物|" + commandFields[1] + "|" + matchedNames);
					}
					break;
				}
				case "更新服务器端口":
				{
					commandCode = 45;
					string targetZoneId = commandFields[1];
					string targetServerPort = commandFields[2];
					foreach (ServerClass serverGroup in World.ServerList)
					{
						foreach (ServerXlClass serverLine in serverGroup.ServerList)
						{
							if (serverLine.ServerZId == int.Parse(targetZoneId))
							{
								serverLine.SERVER_PORT = targetServerPort;
							}
						}
					}
					Form1.WriteLine(3, "更新服务器端口ID：" + commandFields[1] + commandFields[2]);
					break;
				}
				case "StartTV":
				{
					commandCode = 46;
					playerS tvPlayer = World.QueryPlayer(commandFields[1]);
					if (tvPlayer != null)
					{
						World.SendClientOperation(tvPlayer.ServerId, tvPlayer.WorldId, "6");
						SendText("OK");
					}
					else
					{
						SendText("账号" + commandFields[1] + "不在线");
					}
					Dispose();
					break;
				}
				}
				return null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "帐号验证服务器DataReceived：" + ex.Message + "|" + commandCode);
				return null;
			}
		}

		// wrapper tương thích cho caller legacy đóng phiên game server.
		// wrapper tương thích cho API đăng xuất legacy.
		public void Logout(IntPtr connectionId) => DisconnectSession(connectionId);

		// Nghiệp vụ: đồng bộ trạng thái logout của người chơi từ game server.
		// Nghiệp vụ: xử lý yêu cầu logout người chơi do GS gửi tới LoginServer.
		public void HandleUserLogout(string userId, string originalMessage)
		{
			World.LogoutPlayer(userId);
			Form1.WriteLine(3, "帐号验证收到：" + originalMessage);
		}

		// Nghiệp vụ: đăng ký game server vừa kết nối và cập nhật giới hạn online.
		// Nghiệp vụ: hoàn tất đăng ký kết nối GS và cập nhật giới hạn online.
		public void HandleServerConnectionLogin(string serverIdValue, string maxOnlineCount, string originalMessage)
		{
			Form1.WriteLine(3, "帐号验证收到：" + originalMessage);
			ServerId = serverIdValue;
			MaxOnlinePlayers = int.Parse(maxOnlineCount);
			World.DisconnectServer(ServerId);
			Form1.WriteLine(3, "服务器连接成功   ID：" + serverIdValue);
		}

		// Gửi chuỗi command LS-GS qua khung CC99 giữ nguyên protocol hiện tại.
		// Nghiệp vụ: gửi command text tới game server qua transport đã đóng khung.
		// Gửi command text LS-GS qua khung CC99, giữ nguyên framing và payload hiện hữu.
		// Nghiệp vụ: đóng gói và gửi command text tới GS qua frame hiện hữu.
		public void SendText(string message)
		{
			byte[] commandBytes = Encoding.Default.GetBytes(message);
			SendFramedPacket(commandBytes, commandBytes.Length);
		}

		// Chinese wrapper tương thích cho caller legacy gửi command text LS-GS.
		// wrapper tương thích cho API gửi text legacy.
		public void Sendd(string message) => SendText(message);

		// Đóng gói và gửi payload LS-GS với header độ dài hiện hữu.
		// Nghiệp vụ: ghi header length và gửi packet đã frame qua native socket.
		public unsafe void SendFramedPacket(byte[] payloadBytes, int payloadLength)
		{
			try
			{
				byte[] framedPayload = new byte[payloadLength + 6];
				framedPayload[0] = 204;
				framedPayload[1] = 153;
				Buffer.BlockCopy(BitConverter.GetBytes(payloadLength), 0, framedPayload, 2, 4);
				Buffer.BlockCopy(payloadBytes, 0, framedPayload, 6, payloadLength);
				fixed (byte* packetPointer = framedPayload)
				{
					serverInfoValue.ListenerServer.Send(serverInfoValue.NativeConnectionId, (IntPtr)packetPointer, framedPayload.Length);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "帐号验证服务器      发送出错：" + ex.Message);
			}
		}

		// wrapper tương thích cho caller legacy gửi payload đã mã hóa.
		public unsafe void 发送(byte[] payloadBytes, int payloadLength)
		{
			SendFramedPacket(payloadBytes, payloadLength);
		}

		// Nghiệp vụ: bật trạng thái xử lý hoạt động của kết nối LoginServer-GS.
		// Nghiệp vụ: bắt đầu vòng xử lý nhận dữ liệu của kết nối GS.
		public void StartConnectionProcessing()
		{
			networkRunning = true;
		}

		// wrapper tương thích cho caller legacy khởi động SockClient.
		public void Start() => StartConnectionProcessing();

		// wrapper tương thích cho caller legacy phân tích frame CC99.
		// Nghiệp vụ: bridge English cho pipeline xử lý dữ liệu nhận tương thích.
		public byte[] ProcessDataReceived(byte[] packetData, int packetLength) => ProcessReceivedFrames(packetData, packetLength);

		// wrapper tương thích cho caller legacy dispatch command liên server.
		// Nghiệp vụ: bridge English cho dispatch command nhận từ GS.
		public byte[] DataReceived(byte[] packetData, int packetLength) => DispatchReceivedCommand(packetData, packetLength);
	}
}
