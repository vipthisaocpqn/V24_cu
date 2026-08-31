using System;
using System.Timers;
using HPSocket;
using xxjhServer.HelperTools;

namespace xxjhServer.Network;

public class NetState : IDisposable
{
	public PacketEncrypt m_ep;

	public byte[] g_cur_key = new byte[8] { 54, 50, 51, 203, 80, 71, 40, 233 };

	private DateTime _loginStartTime = DateTime.Now;
	// wrapper tương thích cho thời điểm bắt đầu đăng nhập legacy.
	public DateTime 登陆sj { get => _loginStartTime; set => _loginStartTime = value; }
	// Nghiệp vụ: thời điểm client bắt đầu quy trình đăng nhập để kiểm soát timeout.
	public DateTime LoginStartTime { get => _loginStartTime; set => _loginStartTime = value; }

	public DateTime Ljtime = DateTime.Now;
	// Nghiệp vụ: thời điểm hoạt động gần nhất dùng cho kiểm soát timeout kết nối GS.
	public DateTime LastActivityTime { get => Ljtime; set => Ljtime = value; }

	private bool _isOnline;
	// wrapper tương thích cho cờ online legacy.
	public bool 在线 { get => _isOnline; set => _isOnline = value; }
	// Nghiệp vụ: xác định kết nối client đang được ghi nhận online.
	public bool IsOnline { get => _isOnline; set => _isOnline = value; }

	private bool _isAuthenticated;
	// wrapper tương thích cho cờ xác thực đăng nhập legacy.
	public bool 登陆 { get => _isAuthenticated; set => _isAuthenticated = value; }
	// Nghiệp vụ: xác định client đã hoàn tất xác thực đăng nhập.
	public bool IsAuthenticated { get => _isAuthenticated; set => _isAuthenticated = value; }

	private bool _isServerSwitching;
	// wrapper tương thích cho cờ chuyển server legacy.
	public bool 换线中 { get => _isServerSwitching; set => _isServerSwitching = value; }

	// Nghiệp vụ: xác định kết nối client đang ở trạng thái hand-off chuyển server.
	public bool IsServerSwitching
	{
		get => _isServerSwitching;
		set => _isServerSwitching = value;
	}

	private ClientInfo CInfo;

	private bool _isVersionVerified;
	// wrapper tương thích cho cờ xác thực phiên bản legacy.
	public bool 版本验证 { get => _isVersionVerified; set => _isVersionVerified = value; }
	// Nghiệp vụ: xác định client đã vượt qua bước kiểm tra phiên bản.
	public bool IsVersionVerified { get => _isVersionVerified; set => _isVersionVerified = value; }

	private Players playerInstance;

	// Nghiệp vụ: lưu trạng thái offline training của phiên kết nối.
	private bool _offlineTraining;

	public ByteQueue m_Buffer;

	private bool isRunning;

	private System.Timers.Timer automaticDisconnectTimer;

	// Nghiệp vụ: xác định phiên do server tạo để điều khiển như bot.
	private bool _bot;

	// Nghiệp vụ: lưu trạng thái cloud training của phiên kết nối.
	private bool _cloudTraining;

	// Nghiệp vụ: liên kết tài khoản gốc với phiên nhân vật trên GS.
	private string boundAccountValue = string.Empty;

	public Players Player
	{
		get
		{
			return playerInstance;
		}
		set
		{
			playerInstance = value;
		}
	}

	public string 绑定帐号
	{
		get
		{
			return boundAccountValue;
		}
		set
		{
			boundAccountValue = value;
		}
	}
	// Nghiệp vụ: liên kết tài khoản LoginServer với kết nối GS hiện tại.
	public string BoundAccount { get => 绑定帐号; set => 绑定帐号 = value; }

	public bool 挂机
	{
		get
		{
			return _offlineTraining;
		}
		set
		{
			_offlineTraining = value;
		}
	}
	// Nghiệp vụ: xác định phiên đang chạy chế độ offline training.
	public bool IsOfflineTraining { get => 挂机; set => 挂机 = value; }

	public bool 假人
	{
		get
		{
			return _bot;
		}
		set
		{
			_bot = value;
		}
	}
	// Nghiệp vụ: xác định kết nối là nhân vật bot do server điều khiển.
	public bool IsBot { get => 假人; set => 假人 = value; }

	public bool 云挂机
	{
		get
		{
			return _cloudTraining;
		}
		set
		{
			_cloudTraining = value;
		}
	}
	// Nghiệp vụ: xác định phiên đang chạy chế độ cloud/offline mở rộng.
	public bool IsCloudTraining { get => 云挂机; set => 云挂机 = value; }

	private ByteQueue receiveQueue => m_Buffer;

	public bool xunning
	{
		get
		{
			return isRunning;
		}
		set
		{
			isRunning = value;
		}
	}

	public IntPtr ConnId
	{
		get
		{
			return CInfo.ConnId;
		}
		set
		{
			CInfo.ConnId = value;
		}
	}

	public int WorldId
	{
		get
		{
			return CInfo.WorldId;
		}
		set
		{
			CInfo.WorldId = value;
		}
	}

	// Nghiệp vụ: giải mã dữ liệu packet nhận từ LoginServer hoặc client.
	private void DecryptPacketPayload(ref byte[] packetBuffer)
	{
		byte previousCipherByte = 0;
		for (int payloadIndex = 0; payloadIndex < packetBuffer.Length - 7; payloadIndex++)
		{
			byte cipherByte = packetBuffer[5 + payloadIndex];
			packetBuffer[5 + payloadIndex] = (byte)(packetBuffer[5 + payloadIndex] ^ g_cur_key[payloadIndex % 8] ^ previousCipherByte);
			previousCipherByte = cipherByte;
		}
	}

	// Nghiệp vụ: cung cấp thông tin định danh kết nối để log và chẩn đoán.
	public override string ToString()
	{
		return CInfo.IpAddress;
	}

	// Nghiệp vụ: gỡ world của kết nối khỏi bảng định tuyến khi socket kết thúc.
	public void RemoveWorldRegistration()
	{
		try
		{
			World.list.TryRemove(CInfo.WorldId, out var _);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "delWorldIdd()出错" + CInfo.WorldId + "|" + ToString() + " " + ex.Message);
		}
	}

	// wrapper tương thích cho API legacy gỡ world khỏi bảng định tuyến.
	public void delWorldIdd() => RemoveWorldRegistration();

	// Nghiệp vụ: khởi tạo trạng thái mạng cho một kết nối client.
	public NetState(ClientInfo clientInfo)
	{
		try
		{
			CInfo = clientInfo;
			LastActivityTime = DateTime.Now;
			IsOfflineTraining = false;
			IsBot = false;
			IsCloudTraining = false;
			m_Buffer = new ByteQueue();
			isRunning = false;
			if (!InList(CInfo.WorldId))
			{
				World.list.TryAdd(CInfo.WorldId, this);
			}
			else
			{
				Form1.WriteLine(3, CInfo.WorldId + " 断开卡号连接 " + CInfo.IpAddress + ":" + CInfo.Port);
				CInfo.Server.Disconnect(CInfo.ConnId);
			}
			m_ep = new PacketEncrypt();
			Player = new Players(this);
			automaticDisconnectTimer = new System.Timers.Timer(World.版本验证时间);
			automaticDisconnectTimer.Elapsed += HandleAutomaticDisconnect;
			automaticDisconnectTimer.AutoReset = true;
			automaticDisconnectTimer.Enabled = true;
			Form1.WriteLine(3, "连接 连接ID[" + CInfo.ConnId.ToInt32() + "]-全服ID[" + CInfo.WorldId + "]-IP地址[" + CInfo.IpAddress + ":" + CInfo.Port + "]");
		}
		catch (Exception ex)
		{
			CInfo.Server.Disconnect(CInfo.ConnId);
			Form1.WriteLine(3, CInfo.WorldId + " 初始化客户端连接出错 " + CInfo.IpAddress + ":" + CInfo.Port + "|" + ex.Message);
		}
	}

	// Nghiệp vụ: kiểm tra mã kết nối đã nằm trong danh sách quản lý hay chưa.
	// Nghiệp vụ: kiểm tra world đã có trạng thái mạng đăng ký hay chưa.
	private bool InList(int worldId)
	{
		NetState registeredState;
		return World.list.TryGetValue(worldId, out registeredState);
	}

	// Nghiệp vụ: tự động đóng kết nối client khi quá thời gian xác thực phiên bản.
	private void HandleAutomaticDisconnect(object callbackSource, ElapsedEventArgs elapsedEventArgs)
	{
		if (!IsVersionVerified)
		{
			Form1.WriteLine(1, CInfo.WorldId + " 自动断开事件 " + ToString());
			Dispose(flush: true);
		}
		if (automaticDisconnectTimer != null)
		{
			automaticDisconnectTimer.Enabled = false;
			automaticDisconnectTimer.Close();
			automaticDisconnectTimer.Dispose();
			automaticDisconnectTimer = null;
		}
	}

	// Nghiệp vụ: bắt đầu vòng nhận và xử lý packet của kết nối.
	public void Start()
	{
		if (Player != null)
		{
			isRunning = true;
			RefreshClientConnectionMetadata();
		}
	}

	// Nghiệp vụ: đồng bộ metadata kết nối native sau khi GS bắt đầu nhận client.
	private void RefreshClientConnectionMetadata()
	{
		ClientInfo clientInfo = new ClientInfo();
		clientInfo.ConnId = CInfo.ConnId;
		clientInfo.IpAddress = CInfo.IpAddress;
		clientInfo.Port = CInfo.Port;
		clientInfo.Server = CInfo.Server;
		clientInfo.WorldId = CInfo.WorldId;
		clientInfo.Client = this;
		CInfo.Server.SetExtra(CInfo.ConnId, clientInfo);
	}

	// Nghiệp vụ: đóng gói và gửi packet tới client với mã thao tác và mã nhân vật.
	public void SendPacket(发包类 packetTemplate, int operationId, int worldId)
	{
		try
		{
			byte[] payloadBytes = packetTemplate.ToArray2(operationId, worldId);
			byte[] framedPacket = new byte[payloadBytes.Length + 15];
			framedPacket[0] = 170;
			framedPacket[1] = 85;
			Buffer.BlockCopy(BitConverter.GetBytes(payloadBytes.Length + 9), 0, framedPacket, 2, 2);
			Buffer.BlockCopy(payloadBytes, 0, framedPacket, 4, payloadBytes.Length);
			framedPacket[framedPacket.Length - 2] = 85;
			framedPacket[framedPacket.Length - 1] = 170;
			Send(framedPacket, framedPacket.Length);
		}
		catch (Exception)
		{
		}
	}

	// wrapper tương thích: giữ API SendPak cũ cho caller chưa chuyển đổi.
	public void SendPak(发包类 packet, int operationId, int worldId) => SendPacket(packet, operationId, worldId);

	// Nghiệp vụ: gửi một packet nhiều phần qua lớp mã hóa của kết nối client.
	public void SendMultiPacket(byte[] packetBytes, int payloadLength) => SendMultiPacketCore(packetBytes, payloadLength);

	// Nghiệp vụ: chuẩn bị phần dữ liệu packet nhiều phần trước khi đóng khung gửi client.
	private void SendMultiPacketCore(byte[] packetBytes, int payloadLength)
	{
		payloadLength = BitConverter.ToInt16(packetBytes, 8);
		byte[] payloadPacket = new byte[payloadLength + 6];
		Buffer.BlockCopy(packetBytes, 4, payloadPacket, 0, payloadPacket.Length);
		SendMultiPacketEncrypted(payloadPacket, payloadPacket.Length, 1);
	}

	// wrapper tương thích: giữ API Chinese gửi packet nhiều phần.
	public void Send多包(byte[] packetData, int packetLength) => SendMultiPacketCore(packetData, packetLength);

	// Nghiệp vụ: đóng khung và mã hóa dữ liệu packet nhiều phần trước khi gửi.
	private void SendMultiPacketEncrypted(byte[] packetBytes, int payloadLength, int encryptionMode)
	{
		try
		{
			byte[] framedPacket = new byte[packetBytes.Length + 15];
			framedPacket[0] = 170;
			framedPacket[1] = 85;
			Buffer.BlockCopy(BitConverter.GetBytes(packetBytes.Length + 9), 0, framedPacket, 2, 2);
			Buffer.BlockCopy(packetBytes, 0, framedPacket, 4, packetBytes.Length);
			framedPacket[framedPacket.Length - 2] = 85;
			framedPacket[framedPacket.Length - 1] = 170;
			Send(framedPacket, framedPacket.Length);
		}
		catch (Exception ex)
		{
			logo.FileTxtLog("包数据" + Converter.ToString(packetBytes));
			Form1.WriteLine(1, "Send()_Send多包加密发送错误" + WorldId + "|" + ex.Message + $"\r\nlength={payloadLength}, xl={encryptionMode}, toSendBuff={Converter.ToString(packetBytes)}\r\n{ex.StackTrace}");
			Form1.WriteLine(1, "Send()_Send多包加密发送错误" + WorldId + "|" + ex.Message);
		}
	}

	// Nghiệp vụ: đóng khung packet đơn theo định dạng kết nối client.
	public void SendSinglePacketFramed(byte[] packetBytes, int payloadLength)
	{
		byte[] framedPacket = new byte[payloadLength + 15];
		framedPacket[0] = 170;
		framedPacket[1] = 85;
		Buffer.BlockCopy(BitConverter.GetBytes(payloadLength + 9), 0, framedPacket, 2, 2);
		Buffer.BlockCopy(packetBytes, 0, framedPacket, 5, payloadLength);
		framedPacket[framedPacket.Length - 2] = 85;
		framedPacket[framedPacket.Length - 1] = 170;
		Send(framedPacket, framedPacket.Length);
	}

	// wrapper tương thích: giữ API Chinese đóng khung packet đơn cho caller chưa chuyển đổi.
	public void Send单包封装发送(byte[] packetData, int packetLength) => SendSinglePacketFramed(packetData, packetLength);

	// Nghiệp vụ: gửi packet đơn sau khi trích xuất phần dữ liệu cần đóng gói.
	public void SendSinglePacket(byte[] packetBytes, int payloadLength) => SendSinglePacketCore(packetBytes, payloadLength);

	// Nghiệp vụ: chuẩn bị phần dữ liệu packet đơn trước khi đóng khung gửi client.
	private void SendSinglePacketCore(byte[] packetData, int packetLength)
	{
		byte[] payloadPacket = new byte[BitConverter.ToInt16(packetData, 9) + 7];
		Buffer.BlockCopy(packetData, 5, payloadPacket, 0, payloadPacket.Length);
		SendSinglePacketFramed(payloadPacket, payloadPacket.Length);
	}

	// wrapper tương thích: giữ API Chinese gửi packet đơn.
	public void Send单包(byte[] packetData, int packetLength) => SendSinglePacketCore(packetData, packetLength);

	// Nghiệp vụ: gửi nguyên packet theo định dạng client phiên bản V22.
	public void SendFullPacket_V22(byte[] fullPacketBytes)
	{
		CInfo.Server.Send(CInfo.ConnId, fullPacketBytes, fullPacketBytes.Length);
	}

	// Nghiệp vụ: gửi buffer packet thường qua kết nối mạng.
	public void Send(byte[] inputPacket, int inputLength)
	{
		if (!isRunning)
		{
			return;
		}
		try
		{
			ushort payloadLength = BitConverter.ToUInt16(inputPacket, 8);
			ushort framedPayloadLength = (ushort)(payloadLength + 6);
			byte[] framedPacket = new byte[framedPayloadLength + 6];
			for (int copyIndex = 0; 4 + copyIndex < inputPacket.Length && copyIndex < framedPayloadLength; copyIndex++)
			{
				framedPacket[4 + copyIndex] = inputPacket[4 + copyIndex];
			}
			Buffer.BlockCopy(BitConverter.GetBytes((ushort)21930), 0, framedPacket, 0, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(framedPayloadLength), 0, framedPacket, 2, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(payloadLength), 0, framedPacket, 8, 2);
			Buffer.BlockCopy(BitConverter.GetBytes((ushort)43605), 0, framedPacket, framedPacket.Length - 2, 2);
			SendFullPacketFramedCore(CInfo.ConnId, framedPacket, framedPacket.Length);
		}
		catch (Exception)
		{
			try
			{
				ushort fallbackPayloadLength = (ushort)(inputPacket.Length - 12);
				ushort fallbackFramedLength = (ushort)(fallbackPayloadLength + 6);
				byte[] fallbackPacket = new byte[fallbackFramedLength + 6];
				for (int fallbackIndex = 0; 4 + fallbackIndex < inputPacket.Length && fallbackIndex < fallbackFramedLength; fallbackIndex++)
				{
					fallbackPacket[4 + fallbackIndex] = inputPacket[4 + fallbackIndex];
				}
				Buffer.BlockCopy(BitConverter.GetBytes((ushort)21930), 0, fallbackPacket, 0, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(fallbackFramedLength), 0, fallbackPacket, 2, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(fallbackPayloadLength), 0, fallbackPacket, 8, 2);
				Buffer.BlockCopy(BitConverter.GetBytes((ushort)43605), 0, fallbackPacket, fallbackPacket.Length - 2, 2);
				SendFullPacketFramedCore(CInfo.ConnId, fallbackPacket, fallbackPacket.Length);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "GS存在错包1，已取消发送。" + ex.Message + "。");
				Form1.WriteLine(1, Converter.ToString(inputPacket) ?? "");
			}
		}
	}

	// Nghiệp vụ: bổ sung header độ dài và gửi packet đầy đủ qua socket native của client.
	private void SendFullPacketFramedCore(IntPtr connectionId, byte[] fullPacket, int packetLength)
	{
		try
		{
			byte[] expandedPacket = new byte[fullPacket.Length + 2];
			Buffer.BlockCopy(fullPacket, 0, expandedPacket, 0, 6);
			Buffer.BlockCopy(fullPacket, 6, expandedPacket, 8, fullPacket.Length - 6);
			Buffer.BlockCopy(BitConverter.GetBytes(expandedPacket.Length - 6), 0, expandedPacket, 2, 2);
			fullPacket = expandedPacket;
			packetLength += 2;
			CInfo.Server.Send(connectionId, fullPacket, packetLength);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "GS存在错包2，已取消发送。" + ex.Message + "。");
		}
	}

	// Nghiệp vụ: điều phối dữ liệu nhận vào bộ xử lý kết nối GS.
	public void HandleReceive(NetState networkState)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "HandleReceive");
		}
		try
		{
			if (receiveQueue == null || receiveQueue.Length <= 0)
			{
				return;
			}
			ByteQueue byteQueue = new ByteQueue();
			using (new Lock(receiveQueue, "HandleReceive"))
			{
				byteQueue.Enqueue(receiveQueue.m_Buffer, 0, receiveQueue.Length);
				receiveQueue.Clear();
			}
			int bufferedLength = byteQueue.Length;
			while (bufferedLength > 0 && xunning)
			{
				if (World.jlMsg == 1)
				{
					Form1.WriteLine(0, "HandleReceive");
				}
				if (bufferedLength <= 4)
				{
					break;
				}
				int packetLength = BitConverter.ToInt16(byteQueue.GetPacketID(), 0);
				if (packetLength <= 0)
				{
					byteQueue.Clear();
					break;
				}
				int framedLength = packetLength + 6;
				if (bufferedLength >= framedLength)
				{
					byte[] packetBuffer = new byte[framedLength];
					byteQueue.Dequeue(packetBuffer, 0, framedLength);
					bufferedLength = byteQueue.Length;
					if (170 == packetBuffer[0] && 85 == packetBuffer[1])
					{
						if (packetBuffer[framedLength - 2] != 85 || packetBuffer[framedLength - 1] != 170)
						{
							byteQueue.Clear();
							break;
						}
						if (World.登录器模式 == 1)
						{
							m_ep.Dec(packetBuffer);
						}
						else if (World.登录器模式 == 2)
						{
							DecryptPacketPayload(ref packetBuffer);
						}
						if (World.Log == 1)
						{
							string packetText = Converter.ToString(packetBuffer);
							int operationId = BitConverter.ToInt16(packetBuffer, 7);
							byte[] operationBytes = new byte[4];
							Buffer.BlockCopy(packetBuffer, 5, operationBytes, 0, 2);
							int packetId = BitConverter.ToInt32(operationBytes, 0);
							Form1.WriteLine(7, packetId + "|" + operationId + "|" + packetText);
						}
						Player.ManagePacket(packetBuffer, packetBuffer.Length);
						continue;
					}
					byteQueue.Clear();
					break;
				}
				if (170 != byteQueue.m_Buffer[0] && 85 != byteQueue.m_Buffer[1])
				{
					byteQueue.Clear();
				}
				break;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "HandleReceive()出错" + WorldId + "|" + ToString() + " " + ex);
			CInfo.Server.Disconnect(CInfo.ConnId);
		}
	}

	// Nghiệp vụ: thông báo LoginServer rằng phiên client đã đăng xuất khỏi GS.
	public void NotifyLoginServerLogout()
	{
		try
		{
			if (Player != null)
			{
				World.conn.SendText("用户登出|" + Player.Userid + "|" + World.IDMayChu);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "IDout()出错" + CInfo.WorldId + "|" + ToString() + " " + ex.Message);
		}
	}

	// wrapper tương thích cho API legacy thông báo đăng xuất.
	public void IDout() => NotifyLoginServerLogout();

	public void Dispose()
	{
		Dispose(flush: true);
	}

	// Nghiệp vụ: ngắt socket và chuyển phiên sang chế độ luyện công offline của GS.
	public void EnableOfflineTrainingMode()
	{
		if (CInfo.Server.Disconnect(CInfo.ConnId))
		{
			挂机 = true;
			Form1.WriteLine(3, CInfo.WorldId + " 离线挂机 " + ToString());
		}
		else
		{
			Form1.WriteLine(3, CInfo.WorldId + " 离线挂机错误 " + ToString());
		}
	}

	// Nghiệp vụ: ngắt socket và chuyển phiên sang chế độ bot offline của GS.
	public void EnableBotOfflineMode()
	{
		if (CInfo.Server.Disconnect(CInfo.ConnId))
		{
			假人 = true;
			Form1.WriteLine(3, CInfo.WorldId + " 离线假人 " + ToString());
		}
		else
		{
			Form1.WriteLine(3, CInfo.WorldId + " 离线假人错误 " + ToString());
		}
	}

	// wrapper tương thích cho API legacy chuyển sang luyện công offline.
	public void Offline() => EnableOfflineTrainingMode();

	// wrapper tương thích cho API Chinese bật chế độ bot offline legacy.
	public void 离线挂机() => EnableBotOfflineMode();

	// Nghiệp vụ: ngắt socket và chuyển phiên sang chế độ cloud offline của GS.
	public void EnableCloudOfflineMode()
	{
		if (CInfo.Server.Disconnect(CInfo.ConnId))
		{
			云挂机 = true;
			Form1.WriteLine(3, CInfo.WorldId + " 云挂机 " + ToString());
		}
		else
		{
			Form1.WriteLine(3, CInfo.WorldId + " 云挂机错误 " + ToString());
		}
	}

	// wrapper tương thích cho API legacy chuyển phiên sang cloud offline.
	public void TreoMatTrenDamMayKhiOffline() => EnableCloudOfflineMode();

	// Nghiệp vụ: giải phóng toàn bộ state của phiên offline và dọn đăng ký GS.
	public void DisposeOfflineSession()
	{
		try
		{
			int connectionNumber = CInfo.ConnId.ToInt32();
			int worldId = CInfo.WorldId;
			int disposeStep = 1;
			string connectionText = ToString();
			disposeStep = 2;
			IsOfflineTraining = false;
			IsBot = false;
			IsCloudTraining = false;
			isRunning = false;
			if (m_Buffer != null)
			{
				m_Buffer.Dispose();
				m_Buffer = null;
			}
			disposeStep = 3;
			if (automaticDisconnectTimer != null)
			{
				disposeStep = 4;
				automaticDisconnectTimer.Enabled = false;
				disposeStep = 5;
				automaticDisconnectTimer.Close();
				disposeStep = 6;
				automaticDisconnectTimer.Dispose();
				disposeStep = 7;
				automaticDisconnectTimer = null;
				disposeStep = 8;
			}
			NotifyLoginServerLogout();
			disposeStep = 9;
			if (Player != null)
			{
				disposeStep = 10;
				Player.Logout(World.IDMayChu + "线退出2");
				disposeStep = 11;
				Player.Dispose();
				disposeStep = 12;
			}
			disposeStep = 13;
			if (World.allConnectedChars.TryGetValue(CInfo.WorldId, out var connectedCharacter))
			{
				disposeStep = 14;
				World.allConnectedChars.TryRemove(CInfo.WorldId, out connectedCharacter);
				disposeStep = 15;
			}
			Player = null;
			disposeStep = 16;
			disposeStep = 17;
			if (World.list.TryGetValue(CInfo.WorldId, out var registeredState))
			{
				disposeStep = 18;
				World.list[CInfo.WorldId] = null;
			}
			disposeStep = 19;
			RemoveWorldRegistration();
			disposeStep = 20;
			registeredState = null;
			Form1.WriteLine(3, "退出挂机连接ID[" + connectionNumber + "]人物全服ID[" + worldId + "] IP地址[" + connectionText + "] ExceStep:" + disposeStep);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, " ProcessDisposedOffline()出错" + CInfo.WorldId + "|" + ToString() + " " + ex.Message);
		}
	}

	private void Dispose(bool flush)
	{
		try
		{
			CInfo.Server.Disconnect(CInfo.ConnId);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, " Dispose(bool flush)出错|" + CInfo.WorldId + "|" + ToString() + " " + ex.Message);
		}
	}

	// Nghiệp vụ: xử lý callback socket đóng và dọn state phiên người chơi trên GS.
	public void HandleSocketLogout(SocketOperation socketOperation, int errorCode)
	{
		try
		{
			int disconnectStep = 1;
			if (!World.list.TryGetValue(CInfo.WorldId, out var registeredState))
			{
				return;
			}
			disconnectStep = 2;
			if (IsOfflineTraining || IsBot || IsCloudTraining)
			{
				return;
			}
			disconnectStep = 3;
			int connectionNumber = CInfo.ConnId.ToInt32();
			int worldId = CInfo.WorldId;
			string connectionText = ToString() + ":" + CInfo.Port;
			IsOfflineTraining = false;
			IsBot = false;
			IsCloudTraining = false;
			isRunning = false;
			disconnectStep = 4;
			if (m_Buffer != null)
			{
				m_Buffer.Dispose();
				m_Buffer = null;
			}
			disconnectStep = 5;
			if (automaticDisconnectTimer != null)
			{
				automaticDisconnectTimer.Enabled = false;
				automaticDisconnectTimer.Close();
				automaticDisconnectTimer.Dispose();
				automaticDisconnectTimer = null;
			}
			disconnectStep = 6;
			if (IsOnline)
			{
				NotifyLoginServerLogout();
				disconnectStep = 7;
			}
			disconnectStep = 8;
			if (Player != null)
			{
				disconnectStep = 9;
				if (!Player.DangThoat)
				{
					disconnectStep = 10;
					Player.Logout(World.IDMayChu + "线退出3");
					disconnectStep = 11;
				}
				disconnectStep = 12;
				Player.Dispose();
				disconnectStep = 13;
			}
			disconnectStep = 14;
			if (World.allConnectedChars.TryGetValue(CInfo.WorldId, out var connectedCharacter))
			{
				disconnectStep = 15;
				World.allConnectedChars.TryRemove(CInfo.WorldId, out connectedCharacter);
				disconnectStep = 16;
			}
			disconnectStep = 17;
			Player = null;
			World.list[CInfo.WorldId] = null;
			RemoveWorldRegistration();
			disconnectStep = 18;
			registeredState = null;
			disconnectStep = 19;
			Form1.WriteLine(3, "退出 连接ID[" + connectionNumber + "]人物全服ID[" + worldId + "] IP地址[" + connectionText + "] ExceStep:" + disconnectStep);
		}
		catch
		{
		}
	}

	// wrapper tương thích cho API legacy giải phóng phiên offline.
	public void DisposedOffline() => DisposeOfflineSession();

	// wrapper tương thích cho callback socket logout legacy.
	public void logout(SocketOperation socketOperation, int errorCode) => HandleSocketLogout(socketOperation, errorCode);
}
