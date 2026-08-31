using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Timers;
using xxjhServer.DbClss;
using xxjhServer.HelperTools;
using xxjhServer.Network;

namespace xxjhServer;

public class Connect
{
	// wrapper tương thích cho gửi command text legacy.
	public void 发送(string message) => SendText(message);
	// wrapper tương thích cho cập nhật cấu hình hand-off legacy.
	public void 更新配置(string userId, string date) => ApplyServerSwitchConfiguration(userId, date);
	private System.Timers.Timer connectionRetryTimer;

	private Socket connectionSocket;

	private byte[] receiveBuffer;

	// Nghiệp vụ: khởi tạo kết nối GS tới LoginServer.
	public Connect()
	{
		receiveBuffer = new byte[102400];
		connectionRetryTimer = new System.Timers.Timer(5000.0);
		connectionRetryTimer.Elapsed += HandleAutomaticConnectionTimerElapsed;
		connectionRetryTimer.AutoReset = true;
		connectionRetryTimer.Enabled = true;
	}

	// Nghiệp vụ: tự động khôi phục kết nối GS tới LoginServer khi socket mất.
	private void HandleAutomaticConnectionTimerElapsed(object source, ElapsedEventArgs e)
	{
		if (!connectionSocket.Connected)
		{
			Setup();
		}
	}

	// Khởi tạo socket kết nối GS với LoginServer.
	// Nghiệp vụ: thiết lập socket và bắt đầu kết nối liên server.
	public void Setup()
	{
		try
		{
			IPEndPoint loginServerEndpoint = new IPEndPoint(IPAddress.Parse(World.IPMayChuXacThucTaiKhoan), World.PortMayChuXacThucTaiKhoan);
			connectionSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			connectionSocket.BeginConnect(loginServerEndpoint, ConnectCallback, connectionSocket);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(2, "连接帐号验证服务器出错 " + World.PortMayChuXacThucTaiKhoan + " IP " + World.IPMayChuXacThucTaiKhoan.ToString() + " " + ex.Message);
		}
	}

	// Giải phóng socket và tài nguyên kết nối liên server.
	// Nghiệp vụ: giải phóng socket và tài nguyên kết nối liên server.
	public void Dispose()
	{
		if (connectionRetryTimer != null)
		{
			connectionRetryTimer.Enabled = false;
			connectionRetryTimer.Close();
			connectionRetryTimer.Dispose();
		}
		try
		{
			connectionSocket.Shutdown(SocketShutdown.Both);
		}
		catch
		{
		}
		if (connectionSocket != null)
		{
			connectionSocket.Close();
		}
		connectionSocket = null;
	}

	// Gửi yêu cầu đối chiếu lại các phiên đăng nhập với LoginServer.
	// Nghiệp vụ: kiểm tra lại các phiên đăng nhập đang kết nối tới LoginServer.
	public void RecheckUserLogins()
	{
		try
		{
			StringBuilder loginStatePayload = new StringBuilder();
			foreach (NetState sessionState in World.list.Values)
			{
				if (sessionState.IsServerSwitching)
				{
					continue;
				}
				string characterName = "NULL";
				int sessionMode = 0;
				if (sessionState.IsOfflineTraining)
				{
					sessionMode = 1;
				}
				else if (sessionState.IsBot)
				{
					sessionMode = 2;
				}
				else if (sessionState.IsCloudTraining)
				{
					sessionMode = 3;
				}
				int originalServerIndex = 0;
				string originalServerIp = string.Empty;
				string originalServerPort = string.Empty;
				int originalServerId = 0;
				string silverSquareIp = string.Empty;
				string silverSquarePort = string.Empty;
				int vipState = 0;
				int playerJob = 0;
				Players sessionPlayer = World.FindPlayerByWorldId(sessionState.WorldId);
				if (sessionPlayer != null)
				{
					characterName = sessionPlayer.UserName;
					originalServerIndex = sessionPlayer.SoThuTu_MayChuGoc;
					originalServerIp = sessionPlayer.IP_MayChuGoc;
					originalServerPort = sessionPlayer.Port_MayChuGoc.ToString();
					originalServerId = sessionPlayer.ID_MayChuGoc;
					silverSquareIp = sessionPlayer.IP_MayChuQuangTruongBac;
					silverSquarePort = sessionPlayer.Port_MayChuQuangTruongBac.ToString();
					if (sessionPlayer.FLD_VIP == 1)
					{
						vipState = 1;
					}
					playerJob = sessionPlayer.Player_Job;
				}
				loginStatePayload.Append(sessionState.Player.Userid);
				loginStatePayload.Append("-");
				loginStatePayload.Append(sessionState.ToString());
				loginStatePayload.Append("-");
				loginStatePayload.Append(sessionState.BoundAccount);
				loginStatePayload.Append("-");
				loginStatePayload.Append(sessionMode);
				loginStatePayload.Append("-");
				loginStatePayload.Append(characterName);
				loginStatePayload.Append("-");
				loginStatePayload.Append(originalServerIndex);
				loginStatePayload.Append("-");
				loginStatePayload.Append(originalServerIp);
				loginStatePayload.Append("-");
				loginStatePayload.Append(originalServerPort);
				loginStatePayload.Append("-");
				loginStatePayload.Append(originalServerId);
				loginStatePayload.Append("-");
				loginStatePayload.Append(silverSquareIp);
				loginStatePayload.Append("-");
				loginStatePayload.Append(silverSquarePort);
				loginStatePayload.Append("-");
				loginStatePayload.Append(sessionState.WorldId);
				loginStatePayload.Append("-");
				loginStatePayload.Append(vipState);
				loginStatePayload.Append("-");
				loginStatePayload.Append(playerJob);
				loginStatePayload.Append(",");
			}
			if (loginStatePayload.Length > 0)
			{
				loginStatePayload.Remove(loginStatePayload.Length - 1, 1);
			}
			World.conn.SendText("复查用户登陆|" + loginStatePayload);
			if (World.AutGC != 0)
			{
				GC.Collect();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "复查用户登陆 错误" + ex.Message);
		}
	}

	// wrapper tương thích cho command legacy kiểm tra lại phiên đăng nhập.
	public void 复查用户登陆()
	{
		RecheckUserLogins();
	}

	private void ConnectCallback(IAsyncResult asyncResult)
	{
		try
		{
			Socket connectedSocket = (Socket)asyncResult.AsyncState;
			connectedSocket.EndConnect(asyncResult);
			try
			{
				SendText("服务器连接登陆|" + World.IDMayChu + "|" + World.SoNguoiOnlineToiDa + "|" + CRC32.GetExecCRC32());
				Form1.WriteLine(2, "Kết nối thành công với cổng máy chủ tài khoản : [" + World.PortMayChuXacThucTaiKhoan + "] IP：" + World.IPMayChuXacThucTaiKhoan);
				connectionSocket.BeginReceive(receiveBuffer, 0, receiveBuffer.Length, SocketFlags.None, ReceiveCallback, this);
				Thread.Sleep(500);
				SendText("更新服务器端口|" + World.IDMayChu + "|" + World.游戏服务器端口2);
				RecheckUserLogins();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "验证服务器ConnectCallback出错：" + ex.Message);
			}
		}
		catch (Exception ex2)
		{
			Form1.WriteLine(1, "帐号服务器连接出错：" + ex2.Message);
		}
	}

	// wrapper tương thích cho tên khởi tạo socket legacy bị viết sai.
	public void Sestup() => Setup();

	// Nhận và phân tích dữ liệu bất đồng bộ từ LoginServer.
	// Nghiệp vụ: tiếp nhận dữ liệu bất đồng bộ từ LoginServer.
	public virtual void ReceiveCallback(IAsyncResult asyncResult)
	{
		try
		{
			int receivedLength = connectionSocket.EndReceive(asyncResult);
			if (receivedLength > 0 && connectionSocket.Connected)
			{
				ProcessReceivedFrame(receiveBuffer, receivedLength);
				connectionSocket.BeginReceive(receiveBuffer, 0, receiveBuffer.Length, SocketFlags.None, ReceiveCallback, this);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "帐号服务器 接收出错：" + ex.Message);
		}
	}

	// Gửi command dạng text tới LoginServer qua socket liên server.
	// Nghiệp vụ: gửi command text điều khiển từ GS tới LoginServer.
	public void SendText(string message)
	{
		try
		{
			if (connectionSocket != null && connectionSocket.Connected)
			{
				byte[] messageBytes = Encoding.Default.GetBytes(message);
				Send(messageBytes, messageBytes.Length);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "验证服务器发送出错：" + message + ex.Message);
		}
	}

	// wrapper tương thích cho callback nhận dữ liệu legacy.
	public virtual void OnReceiveData(IAsyncResult asyncResult) => ReceiveCallback(asyncResult);

	// Gửi payload nhị phân qua kết nối liên server.
	public virtual void Send(byte[] toSendBuff, int len)
	{
		try
		{
			byte[] framedPacket = new byte[len + 6];
			framedPacket[0] = 204;
			framedPacket[1] = 153;
			Buffer.BlockCopy(BitConverter.GetBytes(len), 0, framedPacket, 2, 4);
			Buffer.BlockCopy(toSendBuff, 0, framedPacket, 6, len);
			connectionSocket.BeginSend(framedPacket, 0, len + 6, SocketFlags.None, SendCompletedCallback, this);
		}
		catch (SocketException ex)
		{
			Form1.WriteLine(1, "帐号服务器      发送出错：" + ex.Message);
		}
		catch (Exception ex2)
		{
			Form1.WriteLine(1, "帐号服务器      发送出错：" + ex2.Message);
		}
	}

	// Hoàn tất callback gửi dữ liệu và xử lý lỗi socket nếu có.
	// Nghiệp vụ: hoàn tất callback gửi dữ liệu liên server.
	public void SendCompletedCallback(IAsyncResult asyncResult)
	{
		try
		{
			connectionSocket.EndSend(asyncResult);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "帐号服务器      发送出错：" + ex.Message);
		}
	}

	// Phân phối frame dữ liệu đã nhận tới handler tương ứng.
	// Phân tích frame CC99 và chuyển payload tới bộ điều phối lệnh liên server.
	// Nghiệp vụ: phân tích frame nhận được từ kênh kết nối liên server.
	public void ProcessReceivedFrame(byte[] packetData, int packetLength)
	{
		try
		{
			int frameOffset = 0;
			if (204 == packetData[0] && 153 == packetData[1])
			{
				byte[] lengthBytes = new byte[4];
				Buffer.BlockCopy(packetData, 2, lengthBytes, 0, 4);
				int frameLength = BitConverter.ToInt32(lengthBytes, 0);
				if (packetLength < frameLength + 6)
				{
					return;
				}
				while (true)
				{
					byte[] framePayload = new byte[frameLength];
					Buffer.BlockCopy(packetData, frameOffset + 6, framePayload, 0, frameLength);
					frameOffset += frameLength + 6;
					DispatchReceivedData(framePayload, frameLength);
					if (frameOffset < packetLength && packetData[frameOffset] == 204 && packetData[frameOffset + 1] == 153)
					{
						Buffer.BlockCopy(packetData, frameOffset + 2, lengthBytes, 0, 4);
						frameLength = BitConverter.ToInt16(lengthBytes, 0);
						continue;
					}
					break;
				}
			}
			else
			{
				Form1.WriteLine(1, "LoginServer错包：" + packetData[0] + "      " + packetData[1]);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "出错：" + ex.Message);
			Console.WriteLine(ex.Message);
			Console.WriteLine(ex.Source);
			Console.WriteLine(ex.StackTrace);
		}
	}

	// Tiếp nhận frame và kích hoạt xử lý dữ liệu kết nối.
	// Phân phối payload đã tách tới handler nghiệp vụ tương ứng của GS.
	public void DispatchReceivedData(byte[] packetData, int packetLength)
	{
		string commandText = Encoding.Default.GetString(packetData);
		try
		{
			string[] commandFields = commandText.Split('|');
			switch (commandFields[0])
			{
			case "查人物":
			{
				Players worldPlayer = World.FindPlayerByWorldId(int.Parse(commandFields[1]));
				if (commandFields[1] == "th")
				{
					if (int.TryParse(commandFields[4], out var duplicateServerId))
					{
						HandleDuplicateLogin(commandFields[2], commandFields[3], duplicateServerId);
					}
				}
				else if (worldPlayer != null && commandFields[2].Length > 0)
				{
				}
				break;
			}
			case "帐号服务器断开连接":
				if (connectionSocket != null)
				{
					connectionSocket.Close();
				}
				break;
			case "PVP":
			{
				for (int fieldIndex = 1; fieldIndex < commandFields.Length; fieldIndex++)
				{
					Players namedPlayer = World.FindPlayerByName(commandFields[fieldIndex]);
					if (namedPlayer != null)
					{
						namedPlayer.FLD_VIP = 1;
						namedPlayer.UpdatePlayerData(namedPlayer);
					}
				}
				break;
			}
			case "仙魔大战掉线":
				if (World.仙魔大战掉线玩家 != null && !World.仙魔大战掉线玩家.ContainsKey(commandFields[1]))
				{
					World.仙魔大战掉线玩家.TryAdd(commandFields[1], commandFields[2]);
				}
				break;
			case "移除仙魔大战掉线":
				if (World.仙魔大战掉线玩家 != null && World.仙魔大战掉线玩家.ContainsKey(commandFields[1]))
				{
					World.仙魔大战掉线玩家.TryRemove(commandFields[1], out var _);
				}
				break;
			case "仙魔大战进程":
				World.仙魔大战进程 = int.Parse(commandFields[1]);
				break;
			case "仙魔大战人数":
				World.仙魔大战正人数 = int.Parse(commandFields[1]);
				World.仙魔大战邪人数 = int.Parse(commandFields[2]);
				break;
			case "获取服务器列表":
			{
				Players players3 = World.FindPlayerByUserId(commandFields[1]);
				if (players3 != null)
				{
					for (int serverFieldIndex = 2; serverFieldIndex < commandFields.Length - 1; serverFieldIndex++)
					{
						players3.UpdateServerList(commandFields[serverFieldIndex]);
					}
				}
				break;
			}
			case "用户登陆":
				HandleUserLogin(commandFields[2], commandFields[1], commandFields[3], commandFields[4], commandFields[5], commandFields[6], commandFields[7], commandFields[8], commandFields[9]);
				break;
			case "更新配置":
				ApplyServerSwitchConfiguration(commandFields[1], commandFields[2]);
				break;
			case "用户换线登陆":
						Form1.WriteLine(1, "收到LS：" + commandText);
				HandleUserServerSwitchLogin(int.Parse(commandFields[4]), commandFields[1], commandFields[2], commandFields[3], commandFields[7], commandFields[8], commandFields[9], commandFields[10], commandFields[11], commandFields[12], commandFields[13], commandFields[6], commandFields[14]);
				break;
			case "用户踢出":
				if (commandFields[1].Length != 0)
				{
					HandleUserKick(int.Parse(commandFields[1]));
				}
				break;
			case "用户踢出ID":
				if (commandFields[1].Length != 0)
				{
					HandleUserKickByUserId(commandFields[1]);
				}
				break;
			case "发送公告":
				SendGlobalAnnouncement(int.Parse(commandFields[1]), commandFields[2]);
				break;
			case "狮吼功":
				BroadcastServerShout(commandFields[1], commandFields[2], commandFields[3]);
				break;
			case "刷怪掉宝":
				if (int.Parse(World.CongTacThongBaoRoiDoMoHopGietNguoi[0]) == 1)
				{
					BroadcastDropNotice(commandFields[1], commandFields[2], commandFields[3]);
				}
				break;
			case "情侣提示":
				if (int.Parse(World.CongTacThongBaoRoiDoMoHopGietNguoi[4]) == 1)
				{
					BroadcastCoupleNotice(commandFields[1], commandFields[2]);
				}
				break;
			case "PK提示":
				if (int.Parse(World.CongTacThongBaoRoiDoMoHopGietNguoi[2]) == 1)
				{
					BroadcastPkNotice(commandFields[1], commandFields[2]);
				}
				break;
			case "开启宝盒":
				if (int.Parse(World.CongTacThongBaoRoiDoMoHopGietNguoi[1]) == 1)
				{
					BroadcastBoxNotice(commandFields[1], commandFields[2], commandFields[3]);
				}
				break;
			case "百宝抽奖":
				if (int.Parse(World.CongTacThongBaoRoiDoMoHopGietNguoi[5]) == 1)
				{
					BroadcastLotteryNotice(commandFields[1], commandFields[2], commandFields[3]);
				}
				break;
			case "狮子吼":
			{
				NetState targetSession;
				if (commandFields[1] == "OK")
				{
					World.BroadcastGlobalServerShoutPacket(int.Parse(commandFields[2]), commandFields[3], int.Parse(commandFields[4]), commandFields[5], int.Parse(commandFields[6]), int.Parse(commandFields[7]), int.Parse(commandFields[8]));
				}
				else if (World.list.TryGetValue(int.Parse(commandFields[2]), out targetSession))
				{
					targetSession.Player.SendSystemMessage("狮子吼列队以满请等待.....");
				}
				break;
			}
			case "同盟聊天":
				if (commandFields[1] == "OK")
				{
					World.SendAllianceChat(commandFields[2], commandFields[3], commandFields[4], int.Parse(commandFields[5]));
				}
				break;
			case "传音消息":
				World.SendVoiceMessage(int.Parse(commandFields[1]), commandFields[2], commandFields[3], commandFields[4], int.Parse(commandFields[5]), commandFields[6]);
				break;
			case "帮派消息":
			{
				byte[] factionPayload = StringToHexBytes(commandFields[2]);
				World.SendFactionPacket(commandFields[1], factionPayload, factionPayload.Length);
				break;
			}
			case "全线公告":
				SendGlobalAnnouncement(int.Parse(commandFields[1]), commandFields[2]);
				{
					foreach (Players connectedPlayer in World.allConnectedChars.Values)
					{
						if (World.CoMoThiTruongTienBacDungChungKhong == 1 && int.Parse(commandFields[1]) != 1)
						{
							if (commandFields[3] == "势力战" && connectedPlayer.Player_Job_leve >= 2)
							{
								connectedPlayer.InviteSilverCoinMarket();
							}
							if (commandFields[3] == "攻城战" && connectedPlayer.CongBoTanCongThanh != 0)
							{
								connectedPlayer.InviteSilverCoinMarket();
							}
							if (commandFields[3] == "仙魔大战" && connectedPlayer.Player_Job_leve >= 2)
							{
								connectedPlayer.InviteSilverCoinMarket();
							}
							if (commandFields[3] == "帮派战" && connectedPlayer.TenBangHoi != string.Empty)
							{
								connectedPlayer.InviteSilverCoinMarket();
							}
							if (commandFields[3] == "武林血战" && connectedPlayer.Player_Job_leve >= 3)
							{
								connectedPlayer.SoNguoiBiGietTrongVoLam = 0;
								connectedPlayer.InviteSilverCoinMarket();
							}
						}
						World.活动开启中 = int.Parse(commandFields[1]);
					}
					break;
				}
			case "全线提示":
				if (int.Parse(World.CongTacThongBaoRoiDoMoHopGietNguoi[3]) == 1)
				{
					BroadcastLineNotice(commandFields[1], commandFields[2], commandFields[3]);
				}
				break;
			case "限制用户":
			{
				Players restrictedPlayer = World.FindPlayerByWorldId(int.Parse(commandFields[1]));
				if (restrictedPlayer != null)
				{
					if (commandFields[2] == "0")
					{
						restrictedPlayer.LS_Giam_PhanTram_TyLeChiMang = (double)int.Parse(commandFields[3]) * 0.01;
						restrictedPlayer.SendSystemMessage("你的暴率被降低了" + restrictedPlayer.LS_Giam_PhanTram_TyLeChiMang * 100.0 + "%.....");
					}
					if (commandFields[2] == "1")
					{
						restrictedPlayer.LS_Giam_PhanTram_KinhNghiem = (double)int.Parse(commandFields[3]) * 0.01;
						restrictedPlayer.SendSystemMessage("你的经验被降低了" + restrictedPlayer.LS_Giam_PhanTram_KinhNghiem * 100.0 + "%.....");
					}
					if (commandFields[2] == "2")
					{
						restrictedPlayer.LS_Giam_PhanTram_KyNang = (double)int.Parse(commandFields[3]) * 0.01;
						restrictedPlayer.SendSystemMessage("你的历练被降低了" + restrictedPlayer.LS_Giam_PhanTram_KyNang * 100.0 + "%.....");
					}
					if (commandFields[2] == "3")
					{
						restrictedPlayer.LS_Giam_PhanTram_Gold = (double)int.Parse(commandFields[3]) * 0.01;
						restrictedPlayer.SendSystemMessage("你的金钱被降低了" + restrictedPlayer.LS_Giam_PhanTram_Gold * 100.0 + "%.....");
					}
				}
				break;
			}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "验证服务器接收出错：" + commandText + ex.Message);
		}
	}

	// Nghiệp vụ: chuyển chuỗi biểu diễn hex thành dữ liệu byte cho giao thức kết nối.
	private static byte[] StringToHexBytes(string hexString)
	{
		hexString = hexString.Replace("      ", string.Empty);
		if (hexString.Length % 2 != 0)
		{
			hexString += "      ";
		}
		byte[] hexBytes = new byte[hexString.Length / 2];
		for (int hexByteIndex = 0; hexByteIndex < hexBytes.Length; hexByteIndex++)
		{
			hexBytes[hexByteIndex] = Convert.ToByte(hexString.Substring(hexByteIndex * 2, 2), 16);
		}
		return hexBytes;
	}

	// Áp dụng packet cập nhật cấu hình hand-off cho nhân vật đang online.
	// Nghiệp vụ: áp dụng cấu hình phiên khi nhân vật chuyển server.
	public void ApplyServerSwitchConfiguration(string userId, string date)
	{
		Players targetPlayer = World.FindPlayerByUserId(userId);
		if (targetPlayer != null)
		{
			if (targetPlayer.QuickbarItems.Contains(1008000044))
			{
				targetPlayer.NhanVatThemToiDa_HP += 300;
			}
			if (targetPlayer.QuickbarItems.Contains(1008000045))
			{
				targetPlayer.NhanVatThemToiDa_MP += 200;
			}
			if (!targetPlayer.CoCapNhatCauHinhHayKhong)
			{
				byte[] configurationPacket = Converter.hexStringToByte(date);
				Buffer.BlockCopy(BitConverter.GetBytes(targetPlayer.ID_ToanServerCuaNhanVat), 0, configurationPacket, 4, 2);
				targetPlayer.UpdateServerSwitchConfiguration(configurationPacket, configurationPacket.Length);
			}
			targetPlayer.CaiDatMayKhach = date;
			targetPlayer.UpdateHealthManaSp();
		}
	}

	// Xử lý trường hợp tài khoản đăng nhập trùng trên server game khác.
	// Nghiệp vụ: xử lý tài khoản đăng nhập trùng trên các server.
	public void HandleDuplicateLogin(string userId, string userName, int serverId)
	{
		if (World.IDMayChu != serverId)
		{
			Players duplicateSession = World.FindPlayerByUserId(userId);
			if (duplicateSession != null)
			{
				logo.账号登陆记录("账号--" + userId + ",name-" + userName + " 重复登陆T出");
				duplicateSession?.Logout("重复登陆");
				duplicateSession?.SendClientOperation(1);
				duplicateSession?.Client.Dispose();
				duplicateSession?.Dispose();
			}
		}
	}

	// wrapper tương thích cho callback gửi dữ liệu legacy.
	public void OnSended2(IAsyncResult asyncResult) => SendCompletedCallback(asyncResult);

	// Hoàn tất đăng nhập người chơi từ LoginServer vào GS.
	// Nghiệp vụ: hoàn tất đăng nhập người chơi và đồng bộ thông tin server.
	public void HandleUserLogin(string gameServerId, string userId, string onlineState, string originalServerIp, string originalPort, string silverCoinIp, string silverCoinPort, string serverIndex, string serverInternalId)
	{
		string targetServerId = gameServerId;
		try
		{
			if (World.list.TryGetValue(int.Parse(targetServerId), out var targetWorld))
			{
				targetWorld.Player.CompleteConnectionLogin(userId, onlineState, originalServerIp, originalPort, silverCoinIp, silverCoinPort, serverIndex, serverInternalId);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "验证服务器用户登陆出错：" + ex.Message);
		}
	}

	// wrapper tương thích cho command đăng nhập người dùng từ LoginServer.
	public void 用户登陆(int serverId, string userId, string onlineState, string originalServerIp, string originalPort, string silverCoinIp, string silverCoinPort, string serverIndex, string serverInternalId)
	{
		HandleUserLogin(serverId.ToString(), userId, onlineState, originalServerIp, originalPort, silverCoinIp, silverCoinPort, serverIndex, serverInternalId);
	}

	// Tiếp nhận hand-off đăng nhập khi người chơi chuyển line server.
	// Nghiệp vụ: xử lý đăng nhập lại sau hand-off nhân vật sang server mới.
	public void HandleUserServerSwitchLogin(int worldId, string userId, string gameServerId, string characterIndex, string boundAccount, string originalServerIp, string originalServerPort, string silverSquareIp, string silverSquarePort, string originalServerIndex, string originalServerId, string newServerId, string packetLoginFlag)
	{
		string targetServerId = gameServerId;
		try
		{
			if (World.list.TryGetValue(worldId, out var targetWorld))
			{
				targetWorld.Player.HandleServerSwitchAccountLogin(userId, int.Parse(targetServerId), int.Parse(characterIndex), worldId, boundAccount, originalServerIp, originalServerPort, silverSquareIp, silverSquarePort, originalServerIndex, originalServerId, newServerId, packetLoginFlag);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "验证用户换线登陆：" + ex.Message);
		}
	}

	// wrapper tương thích cho command legacy hand-off chuyển line.
	// wrapper tương thích cho command hand-off chuyển line từ LoginServer.
	public void 用户换线登陆(int worldId, string userId, string serverId, string characterIndex, string boundAccount, string originalServerIp, string originalServerPort, string silverSquareIp, string silverSquarePort, string originalServerIndex, string originalServerId, string newServerId, string packetLoginFlag)
	{
		HandleUserServerSwitchLogin(worldId, userId, serverId, characterIndex, boundAccount, originalServerIp, originalServerPort, silverSquareIp, silverSquarePort, originalServerIndex, originalServerId, newServerId, packetLoginFlag);
	}

	// Phát thông báo server shout tới các client đang kết nối.
	// Nghiệp vụ: phát thông báo truyền âm tới người chơi trong line.
	public void BroadcastServerShout(string characterName, string noticeText, string serverLineId)
	{
		string characterNameValue = characterName; string noticeMessage = noticeText; string serverLineValue = serverLineId;
		try
		{
			foreach (Players connectedPlayer in World.allConnectedChars.Values)
			{
				connectedPlayer?.SendSystemMessage(noticeMessage, 21, characterNameValue + "「" + serverLineValue + "线」");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送狮吼功出错：" + ex.Message);
		}
	}

	// Phát thông báo rơi đồ tới các client theo cấu hình server.
	// Nghiệp vụ: phát thông báo vật phẩm rơi tới line server.
	public void BroadcastDropNotice(string characterName, string noticeText, string serverLineId)
	{
		string characterNameValue = characterName; string noticeMessage = noticeText; string serverLineValue = serverLineId;
		try
		{
			string noticeTemplate = World.NoiDungThongBaoRoiDoMoHopGietNguoi[0];
			int noticeStyle = int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[0]);
			World.BroadcastDropGlobalNotice(serverLineValue + "线" + noticeTemplate, noticeStyle, noticeMessage);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送刷怪掉宝出错：" + ex.Message);
		}
	}

	// Phát thông báo toàn line tới các client thuộc server này.
	// Nghiệp vụ: phát thông báo chung tới người chơi trong line.
	public void BroadcastLineNotice(string characterName, string noticeText, string serverLineId)
	{
		string characterNameValue = characterName; string noticeMessage = noticeText; string serverLineValue = serverLineId;
		try
		{
			string noticeTemplate = World.NoiDungThongBaoRoiDoMoHopGietNguoi[3];
			int noticeStyle = int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[3]);
			World.BroadcastGlobalNotice(serverLineValue + "线" + noticeTemplate, noticeStyle, noticeMessage);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送刷怪掉宝出错：" + ex.Message);
		}
	}

	// Phát thông báo sự kiện đôi lứa tới người chơi.
	// Nghiệp vụ: phát thông báo sự kiện đôi lứa tới client.
	public void BroadcastCoupleNotice(string characterName, string noticeText)
	{
		string characterNameValue = characterName; string noticeMessage = noticeText;
		try
		{
			string noticeTemplate = World.NoiDungThongBaoRoiDoMoHopGietNguoi[4];
			int noticeStyle = int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[4]);
			World.BroadcastGlobalNotice(noticeTemplate ?? "", noticeStyle, noticeMessage);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送情侣提示出错：" + ex.Message);
		}
	}

	// Phát thông báo PK tới các client trong phạm vi server.
	// Nghiệp vụ: phát thông báo PK tới người chơi liên quan.
	public void BroadcastPkNotice(string characterName, string noticeText)
	{
		string characterNameValue = characterName; string noticeMessage = noticeText;
		try
		{
			string noticeTemplate = World.NoiDungThongBaoRoiDoMoHopGietNguoi[2];
			int noticeStyle = int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[2]);
			World.BroadcastPkGlobalNotice(noticeTemplate ?? "", noticeStyle, noticeMessage);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送PK提示出错：" + ex.Message);
		}
	}

	// Phát thông báo mở bảo rương tới client theo line.
	// Nghiệp vụ: phát thông báo mở bảo hộp tới line server.
	public void BroadcastBoxNotice(string characterName, string noticeText, string serverLineId)
	{
		string characterNameValue = characterName; string noticeMessage = noticeText; string serverLineValue = serverLineId;
		try
		{
			string noticeTemplate = World.NoiDungThongBaoRoiDoMoHopGietNguoi[1];
			int noticeStyle = int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[1]);
			World.BroadcastBoxGlobalNotice(serverLineValue + "线" + noticeTemplate, noticeStyle, noticeMessage);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送开启宝盒出错：" + ex.Message);
		}
	}

	// Phát thông báo kết quả bách bảo抽奖 tới client theo line.
	// Nghiệp vụ: phát thông báo kết quả quay thưởng tới line server.
	public void BroadcastLotteryNotice(string characterName, string noticeText, string serverLineId)
	{
		string characterNameValue = characterName; string noticeMessage = noticeText; string serverLineValue = serverLineId;
		try
		{
			string noticeTemplate = World.NoiDungThongBaoRoiDoMoHopGietNguoi[5];
			int noticeStyle = int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[5]);
			World.BroadcastBoxGlobalNotice(noticeTemplate ?? "", noticeStyle, noticeMessage);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送百宝抽奖提示出错：" + ex.Message);
		}
	}

	// Chinese wrapper tương thích cho thông báo rơi đồ theo line.
	public void 刷怪掉宝(string characterName, string noticeText, string serverLineId) => BroadcastDropNotice(characterName, noticeText, serverLineId);
	// Chinese wrapper tương thích cho thông báo toàn line.
	public void 全线提示(string characterName, string noticeText, string serverLineId) => BroadcastLineNotice(characterName, noticeText, serverLineId);
	// Chinese wrapper tương thích cho thông báo sự kiện đôi lứa.
	public void 情侣提示(string characterName, string noticeText) => BroadcastCoupleNotice(characterName, noticeText);
	// Chinese wrapper tương thích cho thông báo PK.
	public void PK提示(string characterName, string noticeText) => BroadcastPkNotice(characterName, noticeText);
	// Chinese wrapper tương thích cho thông báo mở bảo rương.
	public void 开启宝盒(string characterName, string noticeText, string serverLineId) => BroadcastBoxNotice(characterName, noticeText, serverLineId);
	// Chinese wrapper tương thích cho thông báo bách bảo抽奖.
	public void 百宝抽奖(string characterName, string noticeText, string serverLineId) => BroadcastLotteryNotice(characterName, noticeText, serverLineId);

	// Gửi thông báo hệ thống toàn server theo mã nội dung.
	// Nghiệp vụ: gửi thông báo hệ thống toàn server theo cấp độ.
	public void SendGlobalAnnouncement(int announcementId, string noticeText)
	{
		string announcementMessage = noticeText;
		try
		{
			foreach (Players connectedPlayer in World.allConnectedChars.Values)
			{
				if (!connectedPlayer.Client.IsOfflineTraining && connectedPlayer != null)
				{
					switch (announcementId)
					{
					case 0: connectedPlayer.SendSystemAnnouncement(announcementMessage); break;
					case 1: connectedPlayer.SendBannerAnnouncement(announcementMessage); break;
					case 2: connectedPlayer.SendSystemMessage(announcementMessage, 10, "系统提示"); break;
					case 3: connectedPlayer.SendSystemMessage(announcementMessage, 6, "公告"); break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送公告出错：" + ex.Message);
		}
	}

	// wrapper tương thích cho command legacy gửi thông báo toàn server.
	public void 全线发送公告(int announcementId, string noticeText) => SendGlobalAnnouncement(announcementId, noticeText);

	#if false // legacy implementation body moved to SendGlobalAnnouncement above
	{
		try
		{
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (!value.Client.IsOfflineTraining && value != null)
				{
					switch (announcementId)
					{
					case 0:
						value.SendSystemAnnouncement(message);
						break;
					case 1:
						value.SendBannerAnnouncement(message);
						break;
					case 2:
						value.SendSystemMessage(message, 10, "系统提示");
						break;
					case 3:
						value.SendSystemMessage(message, 6, "公告");
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
		Form1.WriteLine(1, "发送公告出错：" + ex.Message);
		}
	}
	#endif

	// wrapper tương thích cho command legacy kick theo world id.
	public void 用户踢出(int worldId)
	{
		HandleUserKick(worldId);
	}

	// wrapper tương thích cho command legacy phát broadcast server shout.
	public void 狮吼功(string characterName, string noticeText, string serverLineId) => BroadcastServerShout(characterName, noticeText, serverLineId);

	// Ngắt phiên người chơi theo world id do LoginServer yêu cầu.
	// Nghiệp vụ: ngắt người chơi theo mã thế giới được yêu cầu.
	public void HandleUserKick(int worldId)
	{
		try
		{
			Players targetPlayer = World.FindPlayerByWorldId(worldId);
			if (targetPlayer != null)
			{
				if (targetPlayer.Client.IsBot || targetPlayer.Client.IsOfflineTraining || targetPlayer.Client.IsCloudTraining)
				{
					targetPlayer.Client.DisposeOfflineSession();
					if (targetPlayer.Client.IsBot) World.假人数量 = Math.Max(0, World.假人数量 - 1);
					if (targetPlayer.Client.IsOfflineTraining) World.离线数量 = Math.Max(0, World.离线数量 - 1);
					if (targetPlayer.Client.IsCloudTraining) World.SoLuongTreoMayTrenDamMay = Math.Max(0, World.SoLuongTreoMayTrenDamMay - 1);
					xxjhClass.SetAccountOnlineStatus(targetPlayer.Userid, 0);
				}
				else targetPlayer.Client.Dispose();
			}
			if (World.list.TryGetValue(worldId, out var registeredPlayer))
			{
				registeredPlayer.RemoveWorldRegistration();
				registeredPlayer.Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "验证服务器用户踢出出错：" + worldId + " " + ex.Message);
		}
	}

	// Ngắt phiên người chơi theo user id và đồng bộ trạng thái với LoginServer.
	private void HandleUserKickByUserIdCore(string userId)
	{
		try
		{
			Players targetPlayer = World.FindPlayerByUserId(userId);
			string unusedAccountField = string.Empty;
			string unusedCharacterField = string.Empty;
			string unusedSessionField = string.Empty;
			if (targetPlayer == null)
			{
				return;
			}
			string targetUserId = targetPlayer.Userid;
			string targetUserName = targetPlayer.UserName;
			targetPlayer.Client.ToString();
			if (targetPlayer.Client.IsBot)
			{
				targetPlayer.Client.DisposeOfflineSession();
				World.假人数量--;
				if (World.假人数量 < 0)
				{
					World.假人数量 = 0;
				}
				xxjhClass.SetAccountOnlineStatus(targetPlayer.Userid, 0);
			}
			if (targetPlayer.Client.IsCloudTraining)
			{
				targetPlayer.Client.DisposeOfflineSession();
				World.SoLuongTreoMayTrenDamMay--;
				if (World.SoLuongTreoMayTrenDamMay < 0)
				{
					World.SoLuongTreoMayTrenDamMay = 0;
				}
			}
			if (targetPlayer.Client.IsOfflineTraining)
			{
				targetPlayer.Client.DisposeOfflineSession();
				World.离线数量--;
				if (World.离线数量 < 0)
				{
					World.离线数量 = 0;
				}
				xxjhClass.SetAccountOnlineStatus(targetPlayer.Userid, 0);
			}
			else
			{
				targetPlayer.SendClientOperation(1);
				targetPlayer.kickidlog("玩家重复登陆 - 用户踢出ID()");
				targetPlayer.Logout(World.IDMayChu + "线退出1");
				targetPlayer.Client.Dispose();
			}
			World.conn.SendText("踢出玩家ID|" + World.IDMayChu + "|" + userId);
			Form1.WriteLine(3, "玩家重复登陆-用户踢出ID [" + targetPlayer.Userid + "]-[" + targetPlayer.UserName + "]" + targetPlayer.Client.ToString());
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "验证服务器用户踢出出错：" + userId + " " + ex.Message);
		}
	}

	// wrapper tương thích cho command legacy kick theo user id.
	public void 用户踢出ID(string userId)
	{
		HandleUserKickByUserIdCore(userId);
	}

	// Ngắt phiên người chơi theo user id do LoginServer yêu cầu.
	// Nghiệp vụ: ngắt người chơi theo mã tài khoản hoặc nhân vật.
	public void HandleUserKickByUserId(string userId)
	{
		HandleUserKickByUserIdCore(userId);
	}

	// wrapper tương thích cho caller xử lý frame legacy.
	// Nghiệp vụ: tiếp nhận frame dữ liệu từ kết nối và chuyển sang bộ xử lý frame.
	public void ProcessDataReceived(byte[] packetData, int packetLength) => ProcessReceivedFrame(packetData, packetLength);

	// wrapper tương thích cho caller dispatch payload legacy.
	// Nghiệp vụ: chuyển payload đã nhận tới handler tương ứng của kết nối.
	public void DataReceived(byte[] packetData, int packetLength) => DispatchReceivedData(packetData, packetLength);
}
