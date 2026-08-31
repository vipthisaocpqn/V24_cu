using System;
using System.Net;
using System.Text;

namespace loginServer
{
	public class NetState
	{
		public DateTime Ljtime = DateTime.Now;

		public byte[] g_cur_key = new byte[32]
		{
			201, 55, 147, 8, 162, 107, 81, 151, 165, 41,
			136, 17, 184, 111, 78, 144, 233, 247, 211, 225,
			191, 92, 209, 199, 217, 63, 156, 129, 226, 111,
			89, 152
		};

		private IPAddress m_Address;

		public int WorldId;

		public int packconn;

		public Player Player;

		private ClientInfo CI;

		private bool m_Running;

		private string m_ToString;

		// Nghiệp vụ: mã world dùng để định tuyến kết nối client.
		public int WorldIdentifier { get => WorldId; set => WorldId = value; }
		// Nghiệp vụ: số frame đã xử lý trên kết nối hiện tại.
		public int PacketCounter { get => packconn; set => packconn = value; }
		// Nghiệp vụ: player LoginServer đang gắn với kết nối này.
		public Player ConnectedPlayer { get => Player; set => Player = value; }
		// Nghiệp vụ: thời điểm cuối dùng cho kiểm tra timeout phiên.
		public DateTime LastActivityTime { get => Ljtime; set => Ljtime = value; }
		// Nghiệp vụ: khóa mã hóa hiện tại của phiên client.
		public byte[] CurrentSessionKey { get => g_cur_key; set => g_cur_key = value; }
		// Nghiệp vụ: địa chỉ mạng của client đang kết nối.
		public IPAddress RemoteAddress { get => m_Address; }
		// Nghiệp vụ: mô tả chuỗi địa chỉ dùng trong log kết nối.
		public string ConnectionDescription => m_ToString;
		// Nghiệp vụ: trạng thái socket đang chạy hay đã dừng.
		public bool IsRunning => m_Running;
		// Nghiệp vụ: thông tin client native gắn với socket.
		public ClientInfo ConnectionInfo => CI;
		// Nghiệp vụ: khóa định danh kết nối native của client.
		public IntPtr? ConnectionId => CI?.ConnId;

		public bool Running => m_Running;

		public override string ToString()
		{
			return m_ToString;
		}

	// Nghiệp vụ: gắn mã world vào trạng thái kết nối client hiện tại.
	// Đăng ký world vào bảng định tuyến kết nối client.
	public void AddWorldId(int worldId)
		{
			try
			{
				if (!World.ConnectLst.TryGetValue(worldId, out var _))
				{
					World.ConnectLst.Add(worldId, this);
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
	private static long IpToInt(string ip)
		{
			char[] separator = new char[1] { '.' };
			string[] addressParts = ip.Split(separator);
			return (long.Parse(addressParts[0]) << 24) | (long.Parse(addressParts[1]) << 16) | (long.Parse(addressParts[2]) << 8) | long.Parse(addressParts[3]);
		}

	// Nghiệp vụ: khởi tạo trạng thái mạng và đăng ký client vào world tương ứng.
		public NetState(ClientInfo clientInfo)
		{
			clientInfo.NetworkState = this;
			CI = clientInfo;
			Ljtime = DateTime.Now;
			m_Running = false;
			try
			{
				m_Address = new IPAddress((uint)IPAddress.HostToNetworkOrder((int)IpToInt(clientInfo.ClientIpAddress)));
				m_ToString = clientInfo.ClientIpAddress;
			}
			catch
			{
				m_Address = IPAddress.None;
				m_ToString = "(error)";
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
		private bool InList(int worldId)
		{
			NetState registeredState;
			return World.ConnectLst.TryGetValue(worldId, out registeredState);
		}

	// Nghiệp vụ: khởi động xử lý trạng thái mạng của client.
	public void StartNetworkProcessing()
		{
			m_Running = true;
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
		public void addWorldIdd(int worldId) => AddWorldId(worldId);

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
					CI.ListenerServer.Send(CI.NativeConnectionId, (IntPtr)payloadPointer, payloadBytes.Length);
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
		byte[] packetData = packetBytes; int payloadLength = packetLength;
			try
			{
				packconn++;
				if (packconn > 1000000)
				{
					packconn = 0;
				}
				byte[] array = new byte[4];
				Buffer.BlockCopy(packetData, 0, array, 0, 2);
				switch (BitConverter.ToInt32(array, 0))
				{
				case 32768:
				case 32778:
				case 32780:
				case 32790:
					Player.ManagePacket(packetData, payloadLength);
					break;
				default:
					Player.ManagePacket(packetData, payloadLength);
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
					CI.ListenerServer.Disconnect(CI.NativeConnectionId);
					World.m_Disposed.Enqueue(this);
					m_Address = null;
					m_Running = false;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "  Dispose(bool  flush)出错" + WorldId + "|" + ToString() + "  " + ex.Message);
			}
		}
	}
}
