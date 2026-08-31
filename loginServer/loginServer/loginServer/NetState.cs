using System;
using System.Net;
using System.Text;

namespace loginServer
{
	public class NetState
	{
		public DateTime lastActivityTime = DateTime.Now;

		public byte[] sessionKey = new byte[32]
		{
			201, 55, 147, 8, 162, 107, 81, 151, 165, 41,
			136, 17, 184, 111, 78, 144, 233, 247, 211, 225,
			191, 92, 209, 199, 217, 63, 156, 129, 226, 111,
			89, 152
		};

		private IPAddress remoteAddressValue;

		public int WorldId;

		public int packconn;

		public Player Player;

		private ClientInfo connectionInfoValue;

		private bool networkRunning;

		private string connectionDescriptionValue;

		// Nghiệp vụ: mã world dùng để định tuyến kết nối client.
		public int WorldIdentifier { get => WorldId; set => WorldId = value; }
		// Nghiệp vụ: số frame đã xử lý trên kết nối hiện tại.
		public int PacketCounter { get => packconn; set => packconn = value; }
		// Nghiệp vụ: player LoginServer đang gắn với kết nối này.
		public Player ConnectedPlayer { get => Player; set => Player = value; }
		// Nghiệp vụ: thời điểm cuối dùng cho kiểm tra timeout phiên.
		public DateTime LastActivityTime { get => lastActivityTime; set => lastActivityTime = value; }
		// wrapper tương thích cho caller legacy truy cập thời điểm hoạt động trực tiếp.
		public DateTime Ljtime { get => lastActivityTime; set => lastActivityTime = value; }
		// Nghiệp vụ: khóa mã hóa hiện tại của phiên client.
		public byte[] CurrentSessionKey { get => sessionKey; set => sessionKey = value; }
		// Nghiệp vụ: địa chỉ mạng của client đang kết nối.
		public IPAddress RemoteAddress { get => remoteAddressValue; }
		// Nghiệp vụ: mô tả chuỗi địa chỉ dùng trong log kết nối.
		public string ConnectionDescription => connectionDescriptionValue;
		// Nghiệp vụ: trạng thái socket đang chạy hay đã dừng.
		public bool IsRunning => networkRunning;
		// Nghiệp vụ: thông tin client native gắn với socket.
		public ClientInfo ConnectionInfo => connectionInfoValue;
		// Nghiệp vụ: khóa định danh kết nối native của client.
		public IntPtr? ConnectionId => connectionInfoValue?.ConnId;

		public bool Running => networkRunning;

		public override string ToString()
		{
			return connectionDescriptionValue;
		}

	// Nghiệp vụ: gắn mã world vào trạng thái kết nối client hiện tại.
	// Đăng ký world vào bảng định tuyến kết nối client.
	public void AddWorldId(int targetWorldId)
		{
			try
			{
				if (!World.ConnectLst.TryGetValue(targetWorldId, out var _))
				{
					World.ConnectLst.Add(targetWorldId, this);
				}
			}
			catch
			{
			}
		}

	// Nghiệp vụ: xóa mã world khi kết nối client không còn hợp lệ.
	// Gỡ world khỏi bảng định tuyến khi kết nối bị hủy.
	public void RemoveWorldId()
		{
			try
			{
				World.ConnectLst.Remove(WorldId);
			}
			catch
			{
			}
		}

	// Nghiệp vụ: chuyển địa chỉ IPv4 sang số để quản lý kết nối.
	private static long IpToInt(string remoteIpAddress)
		{
			char[] addressSeparator = new char[1] { '.' };
			string[] addressParts = remoteIpAddress.Split(addressSeparator);
			return (long.Parse(addressParts[0]) << 24) | (long.Parse(addressParts[1]) << 16) | (long.Parse(addressParts[2]) << 8) | long.Parse(addressParts[3]);
		}

	// Nghiệp vụ: khởi tạo trạng thái mạng và đăng ký client vào world tương ứng.
		public NetState(ClientInfo clientInfo)
		{
			clientInfo.NetworkState = this;
			connectionInfoValue = clientInfo;
			lastActivityTime = DateTime.Now;
			networkRunning = false;
			try
			{
				remoteAddressValue = new IPAddress((uint)IPAddress.HostToNetworkOrder((int)IpToInt(clientInfo.ClientIpAddress)));
				connectionDescriptionValue = clientInfo.ClientIpAddress;
			}
			catch
			{
				remoteAddressValue = IPAddress.None;
				connectionDescriptionValue = "(error)";
			}
			WorldId = clientInfo.WorldIdentifier;
			Player = new Player(this);
			using (new Lock(World.ConnectLst, "listLock"))
			{
				if (!InList(clientInfo.WorldIdentifier))
				{
					World.ConnectLst.Add(clientInfo.WorldIdentifier, this);
				}
				else
				{
					Dispose();
				}
			}
		}

	// Nghiệp vụ: kiểm tra world đã có trạng thái mạng đăng ký hay chưa.
		private bool InList(int targetWorldId)
		{
			NetState registeredState;
			return World.ConnectLst.TryGetValue(targetWorldId, out registeredState);
		}

	// Nghiệp vụ: khởi động xử lý trạng thái mạng của client.
	public void StartNetworkProcessing()
		{
			networkRunning = true;
		}

		// wrapper tương thích cho caller legacy khởi động NetState.
		public void Start() => StartNetworkProcessing();

		// Nghiệp vụ: gửi command text tới game server qua trạng thái mạng hiện tại.
		public void SendText(string messageText)
		{
			try
			{
				byte[] messageBytes = Encoding.Default.GetBytes(messageText);
				Send(messageBytes, messageBytes.Length);
			}
			catch (Exception)
			{
			}
		}

		// wrapper tương thích cho caller legacy thêm world.
		// wrapper tương thích cho API thêm world ID legacy.
		public void addWorldIdd(int targetWorldId) => AddWorldId(targetWorldId);

		// wrapper tương thích cho caller legacy xóa world.
		// wrapper tương thích cho API xóa world ID legacy.
		public void delWorldIdd() => RemoveWorldId();

		// wrapper tương thích cho caller legacy gửi text.
		// wrapper tương thích cho API gửi text legacy.
		public void 发送(string message) => SendText(message);

	// Nghiệp vụ: gửi payload nhị phân qua trạng thái kết nối client.
	public unsafe void Send(byte[] payloadBytes, int payloadLength)
		{
			try
			{
				fixed (byte* payloadPointer = payloadBytes)
				{
					connectionInfoValue.ListenerServer.Send(connectionInfoValue.NativeConnectionId, (IntPtr)payloadPointer, payloadBytes.Length);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Send()_Exception出错" + WorldId + "|" + ToString() + "  " + ex.Message);
				Dispose();
			}
		}

	// Nghiệp vụ: phân tích packet nhận được và chuyển vào bộ xử lý đăng nhập.
	public void ProcessReceivedPacket(byte[] packetBytes, int packetLength)
	{
		byte[] receivedPacket = packetBytes; int payloadLength = packetLength;
			try
			{
				packconn++;
				if (packconn > 1000000)
				{
					packconn = 0;
				}
				byte[] opcodeBytes = new byte[4];
				Buffer.BlockCopy(receivedPacket, 0, opcodeBytes, 0, 2);
				switch (BitConverter.ToInt32(opcodeBytes, 0))
				{
				case 32768:
				case 32778:
				case 32780:
				case 32790:
					Player.ManagePacket(receivedPacket, payloadLength);
					break;
				default:
					Player.ManagePacket(receivedPacket, payloadLength);
					break;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "ProcessDataReceived()出错" + WorldId + "|" + ToString() + "  " + ex.Message);
				Dispose();
			}
		}

		// wrapper tương thích cho caller legacy xử lý packet đăng nhập.
		// wrapper tương thích cho API xử lý dữ liệu nhận legacy.
		public void ProcessDataReceived(byte[] packetData, int packetLength) => ProcessReceivedPacket(packetData, packetLength);

	// Nghiệp vụ: đóng trạng thái mạng và đưa kết nối vào hàng đợi giải phóng.
	public void Dispose()
		{
			try
			{
				if (!World.m_Disposed.Contains(this))
				{
					connectionInfoValue.ListenerServer.Disconnect(connectionInfoValue.NativeConnectionId);
					World.m_Disposed.Enqueue(this);
					remoteAddressValue = null;
					networkRunning = false;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "  Dispose(bool  flush)出错" + WorldId + "|" + ToString() + "  " + ex.Message);
			}
		}
	}
}
