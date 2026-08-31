using System;
using System.Collections.Generic;
using System.Text;
using loginServer.DbClss;
using loginServer.HelperTools;

namespace loginServer
{
	public class Player
	{
		public string uidd;

		public int loginprocess;

		public int 在线人数;

		public NetState Client;

		// Nghiệp vụ: định danh tài khoản đang xử lý trên LoginServer.
		public string UserIdentifier { get => uidd; set => uidd = value; }
		// Nghiệp vụ: trạng thái tiến trình đăng nhập của client.
		public int LoginProcessState { get => loginprocess; set => loginprocess = value; }
		// Nghiệp vụ: số người chơi online được dùng cho hiển thị LoginServer.
		public int OnlinePlayerCount { get => 在线人数; set => 在线人数 = value; }

		public Player(NetState client)
		{
			UserIdentifier = "";
			Client = client;
		}

		// Nghiệp vụ: phân loại và điều phối packet nhận từ client đăng nhập.
		public void ManagePacket(byte[] packetData, int packetLength)
		{
			byte[] packetBytes = packetData; int packetByteLength = packetLength;
			try
			{
				byte[] opcodeBuffer = new byte[4];
				Buffer.BlockCopy(packetBytes, 0, opcodeBuffer, 0, 2);
				switch (BitConverter.ToInt32(opcodeBuffer, 0))
				{
				case 32768:
					HandleLoginCredentials(packetBytes, packetByteLength);
					return;
				case 32778:
					HandleVersionVerification(packetBytes, packetByteLength);
					return;
				case 32780:
					HandleServerSelection(packetBytes, packetByteLength);
					return;
				case 32790:
					HandleServerListRequest(packetBytes, packetByteLength);
					return;
				}
				if (Client != null)
				{
					Client.Dispose();
					Client = null;
				}
			}
			catch (Exception)
			{
				byte[] array2 = SetMsg("系统错误,请重新登陆");
				Client.Send(array2, array2.Length);
				if (Client != null)
				{
					Client.Dispose();
					Client = null;
				}
			}
		}

		// Nghiệp vụ: đóng gói thông báo phản hồi theo định dạng client LoginServer.
		public byte[] SetMsg(string msg)
		{
			byte[] messageHeader = Converter.hexStringToByte("0180040017000300");
			byte[] messageBytes = Encoding.Default.GetBytes(msg);
			byte[] messagePacket = new byte[messageHeader.Length + messageBytes.Length + 1];
			Buffer.BlockCopy(messageHeader, 0, messagePacket, 0, messageHeader.Length);
			Buffer.BlockCopy(messageBytes, 0, messagePacket, 8, messageBytes.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(messageBytes.Length + 1), 0, messagePacket, 2, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(messageBytes.Length), 0, messagePacket, 6, 2);
			return messagePacket;
		}

		// Nghiệp vụ: tiếp nhận và xử lý thông tin xác thực tài khoản.
		// Nghiệp vụ: xác thực thông tin đăng nhập và tạo phiên người chơi.
		public void HandleLoginCredentials(byte[] packetData, int packetLength)
		{
			byte[] loginPacketBytes = packetData; int loginPacketLength = packetLength;
			bool loginAccepted = false;
			byte[] loginResponseHeader = Converter.hexStringToByte("018004000A000300");
			Converter.hexStringToByte("018004000B000300");
			Converter.hexStringToByte("0180040009000300");
			try
			{
				string clientIpText = RxjhClass.GetUserIpadds(Client.ToString()).Replace("  ", "").Trim();
				if (World.BannedRegion != "")
				{
					bool regionAllowedByException = false;
					string[] bannedRegions = World.BannedRegion.Split(',');
					for (int i = 0; i < bannedRegions.Length; i++)
					{
						if (clientIpText.IndexOf(bannedRegions[i]) == -1)
						{
							continue;
						}
						if (World.UnbannedRegion != "")
						{
							string unbannedRegion = World.UnbannedRegion;
							char[] separator = new char[1] { ',' };
							string[] unbannedRegions = unbannedRegion.Split(separator);
							string[] regionExceptions = unbannedRegions;
							string[] regionsToCheck = regionExceptions;
							foreach (string value in regionsToCheck)
							{
								if (clientIpText.IndexOf(value) != -1)
								{
								regionAllowedByException = true;
								}
							}
						}
						if (!regionAllowedByException)
						{
							byte[] bannedRegionMessage = SetMsg("该地区已经被禁止登陆,请联系客服处理");
							Form1.WriteLine(1, clientIpText + "用户登陆[" + Client.ToString() + "]被封" + bannedRegions[i]);
							Client.Send(bannedRegionMessage, bannedRegionMessage.Length);
							return;
						}
					}
				}
				if (World.BannedIpRange != "")
				{
					string[] bannedIpRanges = World.BannedIpRange.Split(',');
					for (int k = 0; k < bannedIpRanges.Length; k++)
					{
						if (Client.ToString().Remove(6) == bannedIpRanges[k].Remove(6))
						{
							byte[] bannedIpRangeMessage = SetMsg("你的IP段已被管理员停封");
							Form1.WriteLine(1, clientIpText + "用户登陆[" + Client.ToString() + "]IP段被封" + bannedIpRanges[k].Remove(6) + "开头");
							Client.Send(bannedIpRangeMessage, bannedIpRangeMessage.Length);
							return;
						}
					}
				}
				if (RxjhClass.GetUserIP(Client.ToString()) == -1)
				{
					byte[] bannedIpMessage = SetMsg("你的IP已被管理员停封");
					Form1.WriteLine(2, "用户登陆[" + Client.ToString() + "]被封");
					Client.Send(bannedIpMessage, bannedIpMessage.Length);
					return;
				}
				string text2;
				try
				{
					byte[] accountBytes = new byte[loginPacketBytes[4]];
					Buffer.BlockCopy(loginPacketBytes, 6, accountBytes, 0, accountBytes.Length);
					text2 = Encoding.Default.GetString(accountBytes).Trim();
				}
				catch (Exception ex)
				{
					byte[] array11 = SetMsg("系统错误,请联系客服人员1");
					Form1.WriteLine(1, "getid_得到ID  系统错误" + ex.Message);
					Client.Send(array11, array11.Length);
					return;
				}
				string text3;
				try
				{
					byte[] passwordBytes = new byte[loginPacketBytes[6 + loginPacketBytes[4]]];
					Buffer.BlockCopy(loginPacketBytes, 8 + loginPacketBytes[4], passwordBytes, 0, passwordBytes.Length);
					text3 = Encoding.Default.GetString(passwordBytes).Trim();
				}
				catch (Exception ex2)
				{
					byte[] array13 = SetMsg("系统错误,请联系客服人员2");
					Form1.WriteLine(1, "getid_得到pwd  系统错误" + ex2.Message);
					Client.Send(array13, array13.Length);
					return;
				}
				if (RxjhClass.DAXIE(text2) == -1)
				{
					byte[] array14 = SetMsg("检查到你用复制注入软件\r\n请重新登录游戏");
					Client.Send(array14, array14.Length);
					return;
				}
				if (RxjhClass.ReplaceComma(text2) == -1)
				{
					byte[] array15 = SetMsg("检查到你输入了非法字符,请重新填写");
					Client.Send(array15, array15.Length);
					return;
				}
				if (World.KillList.TryGetValue(text2, out var value2) && value2.ConnectionAttemptCount >= 3)
				{
					Form1.WriteLine(2, "用户登陆[" + text2 + "]-密码错误多次");
					byte[] array16 = SetMsg("帐号密码错误多次，请5分钟以后再试。");
					Client.Send(array16, array16.Length);
					return;
				}
				if (World.KillList.TryGetValue(Client.ToString(), out value2) && value2.ConnectionAttemptCount >= 3)
				{
					Form1.WriteLine(2, "用户登陆IP[" + Client.ToString() + "]-多次输入不存在的帐号");
					byte[] array17 = SetMsg("帐号不存在多次，请5分钟以后再试。");
					Client.Send(array17, array17.Length);
					return;
				}
				int num = -2;
				try
				{
					num = RxjhClass.GetUserId(text2, text3, Client.ToString());
				}
				catch (Exception ex3)
				{
					Form1.WriteLine(1, Converter.ToString(loginPacketBytes));
					Form1.WriteLine(1, ex3.Message);
				}
				switch (num)
				{
				case -3:
				{
				byte[] array23 = SetMsg("帐号已锁定登陆IP地址\r\n请到网站[帐号管理]处解锁\r\n" + World.RegistrationWebsite);
					Form1.WriteLine(2, "用户登陆[" + text2 + "]账号已受保护");
					Client.Send(array23, array23.Length);
					return;
				}
				case -2:
				{
					byte[] array18 = SetMsg("系统错误,请联系客服人员3");
					Client.Send(array18, array18.Length);
					return;
				}
				case -1:
				{
					if (World.KillList.TryGetValue(Client.ToString(), out var value3))
					{
						if (value3.ConnectionAttemptCount < 3)
						{
							value3.ConnectionAttemptCount++;
							byte[] array19 = SetMsg("账号不存在。");
							Form1.WriteLine(2, "用户登陆IP[" + Client.ToString() + "]账号不存在-2");
							Client.Send(array19, array19.Length);
						}
						else
						{
							value3.ExpirationTime = DateTime.Now.AddMinutes(5.0);
							Form1.WriteLine(2, "用户登陆IP[" + Client.ToString() + "]账号不存在-3");
							byte[] array20 = SetMsg("你输入的帐号不存在多次，请5分钟以后再试。");
							Client.Send(array20, array20.Length);
						}
					}
					else
					{
						World.KillList.Add(Client.ToString(), new KillClass
						{
							UserId = Client.ToString(),
							conn = 1
						});
						byte[] array21 = SetMsg("账号不存在。");
						Form1.WriteLine(2, "用户登陆IP[" + Client.ToString() + "]账号不存在-1");
						Client.Send(array21, array21.Length);
					}
					return;
				}
				case 0:
				{
					if (World.KillList.TryGetValue(text2, out var value4))
					{
						if (value4.ConnectionAttemptCount < 3)
						{
							value4.ConnectionAttemptCount++;
							Form1.WriteLine(2, "用户登陆[" + text2 + "]-[" + text3 + "]密码错误");
							Client.Send(loginResponseHeader, loginResponseHeader.Length);
						}
						else
						{
							value4.ExpirationTime = DateTime.Now.AddMinutes(5.0);
							Form1.WriteLine(2, "用户登陆[" + text2 + "]-[" + text3 + "]密码错误");
							byte[] array22 = SetMsg("你输入的帐号密码错误多次，请5分钟以后再试。");
							Client.Send(array22, array22.Length);
						}
					}
					else
					{
						World.KillList.Add(text2, new KillClass
						{
							UserId = text2,
							conn = 1
						});
						Form1.WriteLine(2, "用户登陆[" + text2 + "]-[" + text3 + "]密码错误");
						Client.Send(loginResponseHeader, loginResponseHeader.Length);
					}
					return;
				}
				}
				if (num > 0)
				{
					byte[] array24 = SetMsg("帐号已被停封\r\n距离解封还有" + num / 24 + "天" + (double)(num % 24) + "小时!");
					Form1.WriteLine(2, "用户登陆[" + text2 + "]账号已被停封");
					Client.Send(array24, array24.Length);
					return;
				}
				if (num != -99)
				{
					return;
				}
				if (World.KillList.ContainsKey(text2))
				{
					World.KillList.Remove(text2);
				}
				if (World.KillList.ContainsKey(Client.ToString()))
				{
					World.KillList.Remove(Client.ToString());
				}
				byte[] array25 = new byte[11 + text2.Length + text2.Length + 3];
				byte[] array26 = Converter.hexStringToByte("01800C0000003300");
				try
				{
					Buffer.BlockCopy(array26, 0, array25, 0, array26.Length);
				}
				catch (Exception ex4)
				{
					byte[] array27 = SetMsg("系统错误,请联系客服人员4");
					Form1.WriteLine(1, "getid_bySend  1错误" + array25.Length + "  " + array26.Length + ex4.Message);
					Client.Send(array27, array27.Length);
					return;
				}
				byte[] array28 = new byte[0];
				byte[] bytes;
				try
				{
					Buffer.BlockCopy(BitConverter.GetBytes(text2.Length), 0, array25, 8, 1);
					Buffer.BlockCopy(BitConverter.GetBytes(text2.Length), 0, array25, 8 + text2.Length + 3, 1);
					Buffer.BlockCopy(BitConverter.GetBytes(7 + text2.Length + text2.Length + 2), 0, array25, 2, 1);
					bytes = Encoding.Default.GetBytes(text2);
				}
				catch (Exception ex5)
				{
					byte[] array29 = SetMsg("系统错误,请联系客服人员5");
					Form1.WriteLine(1, "getid_bySend  2错误" + array25.Length + "  " + array28.Length + ex5.Message);
					Client.Send(array29, array29.Length);
					return;
				}
				try
				{
					Buffer.BlockCopy(bytes, 0, array25, 10, bytes.Length);
					Buffer.BlockCopy(bytes, 0, array25, 10 + text2.Length + 3, bytes.Length);
				}
				catch (Exception ex6)
				{
					byte[] array30 = SetMsg("系统错误,请联系客服人员6");
					Form1.WriteLine(1, "getid_bySend  错误" + array25.Length + "  " + bytes.Length + ex6.Message);
					Client.Send(array30, array30.Length);
					return;
				}
				try
				{
				string[] array31 = World.RegionId.Split(';');
					if (array31.Length > 1)
					{
						for (int l = 0; l < array31.Length; l++)
						{
							if (RxjhClass.GetRegionId(text2) == array31[l])
							{
								loginAccepted = true;
								break;
							}
						}
					}
				}
				catch
				{
					byte[] array32 = SetMsg("系统错误,未设置正确的登陆分区,请联系管理员7");
					Client.Send(array32, array32.Length);
					return;
				}
				if (!loginAccepted)
				{
					byte[] array33 = SetMsg("帐号未激活或进错分区,请联系管理员8");
					Client.Send(array33, array33.Length);
					return;
				}
				if (!World.RegisterLoggedInPlayer(text2))
				{
					byte[] array34 = SetMsg("系统错误,请联系客服人员,请重新登陆9");
					Client.Send(array34, array34.Length);
					return;
				}
				Client.Send(array25, array25.Length);
				UserIdentifier = text2;
				World.KickPlayerByUserId(text2);
				RxjhClass.UpdateLoginIp(text2, Client.ToString());
				if (World.Players.TryGetValue(text2, out var value5))
				{
					value5.PlayerIp = Client.ToString();
				}
				LoginProcessState = 1;
				Form1.WriteLine(2, "用户登陆[" + text2 + "]-[" + text3 + "]登陆成功  " + clientIpText + "  " + Client.ToString());
			}
			catch (Exception ex7)
			{
				byte[] array35 = SetMsg("系统错误,请联系客服人员10");
				Form1.WriteLine(1, "getid系统错误" + ex7.Message);
				Client.Send(array35, array35.Length);
			}
		}

		// Nghiệp vụ: kiểm tra phiên bản client trước khi cho phép đăng nhập.
		// Nghiệp vụ: kiểm tra phiên bản client trước khi cho phép đăng nhập.
		public void HandleVersionVerification(byte[] packetData, int packetLength)
		{
			byte[] versionPacketData = packetData; int versionPacketLength = packetLength;
			byte[] versionResponsePacket = Converter.hexStringToByte("0B8128004C4F47494E5F5345525645525F3030000159424F6E6C696E652D2D31323535363334313137005546");
			Client.Send(versionResponsePacket, versionResponsePacket.Length);
		}

		// Nghiệp vụ: xử lý lựa chọn server hoặc line của người chơi.
		// Nghiệp vụ: tiếp nhận lựa chọn server game của người chơi.
		public void HandleServerSelection(byte[] packetData, int packetLength)
		{
			byte[] selectionPacketData = packetData; int selectionPacketLength = packetLength;
			try
			{
				if (RxjhClass.DAXIE(UserIdentifier) == -1)
				{
					if (World.KillList.TryGetValue(UserIdentifier, out var movementRecord))
					{
						if (movementRecord.MovementAttemptCount < 3)
						{
							movementRecord.MovementAttemptCount++;
							byte[] securityWarningPacket = SetMsg("检查到你使用非法复制软件\r\n连续3次使用非法注入封永久\r\n请重新登录游戏(2)");
							Client.Send(securityWarningPacket, securityWarningPacket.Length);
						}
						else
						{
						DBA.ExeSqlCommand("UPDATE  TBL_ACCOUNT  SET  FLD_ZT=99999  WHERE  FLD_ID='" + UserIdentifier + "'", "rxjhaccount");
							byte[] repeatedLoginMessage = SetMsg("检查到你使用非法复制软件\r\n连续3次使用非法注入封永久\r\n请重新登录游戏(3)");
							Client.Send(repeatedLoginMessage, repeatedLoginMessage.Length);
						}
					}
					else
					{
						World.KillList.Add(UserIdentifier, new KillClass
						{
							UserId = UserIdentifier,
							move = 1
						});
						byte[] initialBlockMessage = SetMsg("检查到你使用非法复制软件\r\n连续3次使用非法注入封永久\r\n请重新登录游戏(1)");
						Client.Send(initialBlockMessage, initialBlockMessage.Length);
					}
					return;
				}
				playerS selectedPlayer = World.QueryPlayer(UserIdentifier);
				if (selectedPlayer != null)
				{
					if (selectedPlayer.LoginOut)
					{
						byte[] kickedPlayerMessage = SetMsg("已踢出离线或卡号人物\r\n请重新登录游戏");
						Client.Send(kickedPlayerMessage, kickedPlayerMessage.Length);
						return;
					}
					int selectedRegionIndex = selectionPacketData[4];
					int selectedLineIndex = selectionPacketData[8];
					ServerClass serverClass = World.ServerList[selectedRegionIndex - 1];
					byte[] serverIpBytes = Encoding.Default.GetBytes(serverClass.ServerList[selectedLineIndex - 1].SERVER_IP);
					byte[] serverPortBytes = BitConverter.GetBytes(int.Parse(serverClass.ServerList[selectedLineIndex - 1].SERVER_PORT));
					byte[] serverNameBytes = Encoding.Default.GetBytes(serverClass.ServerList[selectedLineIndex - 1].SERVER_NAME);
					byte[] serverIpLengthBytes = BitConverter.GetBytes(serverIpBytes.Length);
					byte[] serverNameLengthBytes = BitConverter.GetBytes(serverNameBytes.Length);
					byte[] serverSelectionPacket = new byte[6 + serverIpBytes.Length + serverPortBytes.Length + serverNameBytes.Length + 2 + serverNameBytes.Length];
					serverSelectionPacket[0] = 100;
					serverSelectionPacket[1] = 128;
					serverSelectionPacket[4] = serverIpLengthBytes[0];
					Buffer.BlockCopy(BitConverter.GetBytes(serverSelectionPacket.Length - 4), 0, serverSelectionPacket, 2, 2);
					Buffer.BlockCopy(serverIpBytes, 0, serverSelectionPacket, 6, serverIpBytes.Length);
					Buffer.BlockCopy(serverPortBytes, 0, serverSelectionPacket, 6 + serverIpBytes.Length, serverPortBytes.Length);
					Buffer.BlockCopy(serverNameBytes, 0, serverSelectionPacket, serverSelectionPacket.Length - serverNameBytes.Length - serverNameBytes.Length - 2, serverNameBytes.Length);
					Buffer.BlockCopy(serverNameBytes, 0, serverSelectionPacket, serverSelectionPacket.Length - serverNameBytes.Length, serverNameBytes.Length);
					serverSelectionPacket[serverSelectionPacket.Length - serverNameBytes.Length - 2] = serverNameLengthBytes[0];
					serverSelectionPacket[serverSelectionPacket.Length - serverNameBytes.Length - 2 - serverNameBytes.Length - 2] = serverNameLengthBytes[0];
					byte[] serverSelectionResponse = new byte[serverSelectionPacket.Length + 4];
					Buffer.BlockCopy(serverSelectionPacket, 0, serverSelectionResponse, 0, serverSelectionPacket.Length);
					Buffer.BlockCopy(BitConverter.GetBytes(serverClass.ServerList[selectedLineIndex - 1].ServerZId), 0, serverSelectionResponse, serverSelectionResponse.Length - 2, 2);
					Client.Send(serverSelectionResponse, serverSelectionResponse.Length);
					selectedPlayer.OriginalServerIndex = serverClass.ServerList[selectedLineIndex - 1].ServerId;
					selectedPlayer.OriginalServerIp = serverClass.ServerList[selectedLineIndex - 1].SERVER_IP;
					selectedPlayer.OriginalServerPort = serverClass.ServerList[selectedLineIndex - 1].SERVER_PORT;
					selectedPlayer.OriginalServerId = serverClass.ServerList[selectedLineIndex - 1].ServerZId;
					selectedPlayer.SilverSquareServerIp = serverClass.ServerList[20].SERVER_IP;
					selectedPlayer.SilverSquareServerPort = serverClass.ServerList[20].SERVER_PORT;
					LoginProcessState = 3;
				}
				else
				{
					byte[] loginOutMessage = SetMsg("已踢出离线或卡号人物\r\n请重新登录游戏");
					Client.Send(loginOutMessage, loginOutMessage.Length);
				}
			}
			catch (Exception ex)
			{
				byte[] selectionErrorMessage = SetMsg("系统错误,请联系客服人员");
				Form1.WriteLine(1, "选定服务器列表  错误" + ex.Message);
				Client.Send(selectionErrorMessage, selectionErrorMessage.Length);
			}
		}

		// Nghiệp vụ: tạo và gửi danh sách server khả dụng cho client.
		// Nghiệp vụ: trả danh sách server game khả dụng cho client.
		public void HandleServerListRequest(byte[] packetData, int packetLength)
		{
			byte[] serverListRequestBytes = packetData; int serverListRequestLength = packetLength;
			List<byte[]> regionPackets = new List<byte[]>();
			int serverCount = World.ServerCount;
			int regionPayloadLength = 0;
			for (int regionIndex = 0; regionIndex < serverCount; regionIndex++)
			{
				byte[] regionPacket = BuildRegionPacket(regionIndex);
				regionPackets.Add(regionPacket);
				regionPayloadLength += regionPacket.Length;
			}
			byte[] combinedRegionPayload = new byte[regionPayloadLength];
			int payloadOffset = 0;
			for (int regionIndex = 0; regionIndex < serverCount; regionIndex++)
			{
				byte[] regionPacket = regionPackets[regionIndex];
				Buffer.BlockCopy(regionPacket, 0, combinedRegionPayload, payloadOffset, regionPacket.Length);
				payloadOffset += regionPacket.Length;
			}
			byte[] payloadLengthBytes = BitConverter.GetBytes(combinedRegionPayload.Length);
			byte[] serverListPacket = new byte[6 + combinedRegionPayload.Length];
			Buffer.BlockCopy(payloadLengthBytes, 0, serverListPacket, 2, 2);
			serverListPacket[0] = 23;
			serverListPacket[1] = 128;
			serverListPacket[4] = (byte)serverCount;
			serverListPacket[5] = 0;
			Buffer.BlockCopy(combinedRegionPayload, 0, serverListPacket, 6, combinedRegionPayload.Length);
			Client.Send(serverListPacket, serverListPacket.Length);
			LoginProcessState = 2;
		}

		// wrapper tương thích cho packet xác thực tài khoản legacy.
		// wrapper tương thích cho API nhận thông tin đăng nhập legacy.
		// wrapper tương thích: tiếp nhận packet xác thực tài khoản.
		public void 得到ID(byte[] packetData, int packetLength) => HandleLoginCredentials(packetData, packetLength);
		// wrapper tương thích cho packet kiểm tra phiên bản legacy.
		// wrapper tương thích cho API xác thực phiên bản legacy.
		// wrapper tương thích: kiểm tra phiên bản client khi đăng nhập.
		public void 版本验证(byte[] packetData, int packetLength) => HandleVersionVerification(packetData, packetLength);
		// wrapper tương thích cho packet chọn server legacy.
		// wrapper tương thích cho API chọn server legacy.
		// wrapper tương thích: tiếp nhận lựa chọn server từ client.
		public void 选定服务器列表(byte[] packetData, int packetLength) => HandleServerSelection(packetData, packetLength);
		// wrapper tương thích cho packet yêu cầu danh sách server legacy.
		// wrapper tương thích cho API yêu cầu danh sách server legacy.
		public void 得到服务器列表(byte[] packetData, int packetLength) => HandleServerListRequest(packetData, packetLength);

		// Nghiệp vụ: tạo packet thông tin một line server, giữ nguyên layout giao thức.
		public byte[] BuildLinePacket(int regionLineStatus, int lineId, int serverZoneId, string lineName)
		{
			double num = -1.0;
			double num2 = 1000.0;
			double num4;
			try
			{
				SockClient sockClient = World.QueryServer(serverZoneId.ToString());
				if (sockClient != null)
				{
					num = sockClient.CurrentOnlinePlayers;
					num2 = sockClient.MaxOnlinePlayers;
				}
				if (num != -1.0)
				{
					if (num > 0.0)
					{
						if (num < num2)
						{
							double num3 = num2 / 100.0;
							num4 = num / num3;
						}
						else
						{
							num4 = -1.0;
						}
					}
					else
					{
						num4 = 0.0;
					}
				}
				else
				{
					num4 = 101.0;
				}
			}
			catch
			{
				num4 = 101.0;
			}
			byte[] lineNameBytes = Encoding.Default.GetBytes(lineName);
			byte[] lineIdBytes = BitConverter.GetBytes(lineId + 1);
			byte[] statusBytes;
			if (World.RealLineSwitchEnabled != 0)
			{
				statusBytes = BitConverter.GetBytes((int)num4);
			}
			else
			{
				bool statusFallbackUsed = false;
				if (1 == 0)
				{
				}
				byte[] fallbackStatusBytes = regionLineStatus switch
				{
					1 => BitConverter.GetBytes(-1), 
					2 => BitConverter.GetBytes(92), 
					3 => BitConverter.GetBytes(55), 
					4 => BitConverter.GetBytes(22), 
					_ => BitConverter.GetBytes(101), 
				};
				if (1 == 0)
				{
				}
				byte[] selectedStatusBytes = fallbackStatusBytes;
				bool selectedStatusFallbackUsed = false;
				statusBytes = selectedStatusBytes;
			}
			byte[] lineNameLengthBytes = BitConverter.GetBytes(lineNameBytes.Length);
			byte[] linePacket;
			if (World.ver == 0)
			{
				linePacket = new byte[6 + lineNameBytes.Length];
				linePacket[0] = lineIdBytes[0];
				linePacket[2] = lineNameLengthBytes[0];
				linePacket[linePacket.Length - 2] = statusBytes[0];
			}
			else
			{
				linePacket = new byte[8 + lineNameBytes.Length];
				linePacket[0] = lineIdBytes[0];
				linePacket[2] = lineNameLengthBytes[0];
				linePacket[linePacket.Length - 4] = statusBytes[0];
				linePacket[linePacket.Length - 2] = 3;
			}
			Buffer.BlockCopy(lineNameBytes, 0, linePacket, 4, lineNameBytes.Length);
			return linePacket;
		}

		// Nghiệp vụ: tạo packet thông tin khu vực server cho danh sách đăng nhập.
		public byte[] BuildRegionPacket(int regionId)
		{
			ServerClass regionServer = World.ServerList[regionId];
			int lineCount = regionServer.ServerCount;
			if (lineCount > 20)
			{
				lineCount = 20;
			}
			byte[] regionNameBytes = Encoding.Default.GetBytes(regionServer.SERVER_NAME);
			int linePayloadLength = 0;
			List<byte[]> linePackets = new List<byte[]>();
			for (int lineIndex = 0; lineIndex < lineCount; lineIndex++)
			{
				byte[] builtLinePacket = BuildLinePacket(World.RegionLineStatus[lineIndex], regionServer.ServerList[lineIndex].ServerId, regionServer.ServerList[lineIndex].ServerZId, regionServer.ServerList[lineIndex].SERVER_NAME);
				linePayloadLength += builtLinePacket.Length;
				linePackets.Add(builtLinePacket);
			}
			byte[] regionHeader = new byte[14 + regionNameBytes.Length];
			byte[] regionPacket = new byte[linePayloadLength + regionHeader.Length];
			int payloadOffset = 0;
			for (int lineIndex = 0; lineIndex < lineCount; lineIndex++)
			{
				byte[] builtLinePacket = linePackets[lineIndex];
				Buffer.BlockCopy(builtLinePacket, 0, regionPacket, regionHeader.Length + payloadOffset, builtLinePacket.Length);
				payloadOffset += builtLinePacket.Length;
			}
			byte[] regionIdBytes = BitConverter.GetBytes(regionId + 1);
			byte[] lineCountBytes = BitConverter.GetBytes(lineCount);
			byte[] regionNameLengthBytes = BitConverter.GetBytes(regionNameBytes.Length);
			regionHeader[0] = regionIdBytes[0];
			regionHeader[regionHeader.Length - 8] = 1;
			regionHeader[2] = regionNameLengthBytes[0];
			regionHeader[regionHeader.Length - 4] = lineCountBytes[0];
			regionHeader[regionHeader.Length - 6] = 1;
			Buffer.BlockCopy(regionNameBytes, 0, regionHeader, 4, regionNameBytes.Length);
			Buffer.BlockCopy(regionHeader, 0, regionPacket, 0, regionHeader.Length);
			return regionPacket;
		}

		// wrapper tương thích cho API dựng packet line legacy.
		// wrapper tương thích cho API tạo packet phân line legacy.
		public byte[] 得到分线包(int regionLineStatus, int lineId, int regionId, string lineName) => BuildLinePacket(regionLineStatus, lineId, regionId, lineName);
		// wrapper tương thích cho API dựng packet khu vực legacy.
		// wrapper tương thích cho API tạo packet phân khu legacy.
		public byte[] 得到分区包(int regionId) => BuildRegionPacket(regionId);
	}
}
