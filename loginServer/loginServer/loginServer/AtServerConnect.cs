using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Timers;
using loginServer.HelperTools;

namespace loginServer
{
	public class AtServerConnect
	{
		private int loginServerPort;

		private Socket serverConnectionSocket;

		private System.Timers.Timer automaticReconnectTimer;

		public byte[] g_cur_key = new byte[8] { 54, 50, 51, 203, 80, 71, 40, 233 };

	// Nghiệp vụ: khởi tạo kết nối LoginServer tới dịch vụ AT của GameServer.
	public AtServerConnect(int port)
		{
			loginServerPort = port;
			automaticReconnectTimer = new System.Timers.Timer(5000.0);
			automaticReconnectTimer.Elapsed += HandleAutomaticServerConnection;
			automaticReconnectTimer.AutoReset = true;
			automaticReconnectTimer.Enabled = true;
		}

	// Giải mã dữ liệu kết nối máy chủ xác thực theo cơ chế hiện hữu.
	// Nghiệp vụ: giải mã dữ liệu kết nối giữa LoginServer và game server.
	// Nghiệp vụ: giải mã buffer packet nhận từ kênh AT trước khi xử lý.
	// Nghiệp vụ: giải mã buffer packet nhận từ kênh AT trước khi xử lý.
	private void DecryptServerPacket(ref byte[] encryptedPacket)
		{
			byte previousCipherByte = 0;
			for (int payloadIndex = 0; payloadIndex < encryptedPacket.Length - 7; payloadIndex++)
			{
				encryptedPacket[5 + payloadIndex] = (byte)(encryptedPacket[5 + payloadIndex] ^ g_cur_key[payloadIndex % 8] ^ previousCipherByte);
				previousCipherByte = encryptedPacket[5 + payloadIndex];
			}
		}

	// Hoàn tất kết nối bất đồng bộ tới máy chủ xác thực.
	// Nghiệp vụ: hoàn tất callback sau khi LoginServer kết nối tới game server.
	// Nghiệp vụ: hoàn tất bắt tay bất đồng bộ và xác nhận kết nối AT.
	private void ConnectCallback(IAsyncResult connectAsyncResult)
		{
			try
			{
				((Socket)connectAsyncResult.AsyncState).EndConnect(connectAsyncResult);
				try
				{
					Form1.WriteLine(2, "攻击伺服器连接成功 IP " + World.GameServerIp.ToString() + " 端口 " + loginServerPort);
					Thread.Sleep(10);
					byte[] handshakePacket = Converter.hexStringToByte("AA551A002C0114200C00CF070000A102000024010000000000000000000055AA");
					if (World.EncryptionEnabled == 1)
					{
						DecryptServerPacket(ref handshakePacket);
					}
					Send(handshakePacket, handshakePacket.Length);
					Thread.Sleep(10);
			byte[] portMessageBytes = Encoding.Default.GetBytes("ATport" + new Random(World.GetRandomSeed()).Next(13000, 65535));
					byte[] buff2 = Converter.hexStringToByte("AA557200000001006400000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000005D1201003139322E3136382E302E32353400000035304535343945414142464400000000000000000000000055AA");
					Buffer.BlockCopy(portMessageBytes, 0, buff2, 10, portMessageBytes.Length);
					if (World.EncryptionEnabled == 1)
					{
						DecryptServerPacket(ref buff2);
					}
					Send(buff2, buff2.Length);
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "攻击伺服器ConnectCallback出错：" + ex.Message);
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "攻击伺服器连接出错：" + ex2.Message);
			}
		}

	// Hoàn tất gửi dữ liệu trên kết nối máy chủ xác thực.
	// Nghiệp vụ: xử lý hoàn tất gửi dữ liệu điều khiển liên server.
	public void OnSendCompleted(IAsyncResult connectAsyncResult)
		{
			try
			{
				serverConnectionSocket.EndSend(connectAsyncResult);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "攻击伺服器发送出错2：" + ex.Message);
			}
		}

	// wrapper tương thích cho callback gửi dữ liệu liên server legacy.
	public void OnSended2(IAsyncResult connectAsyncResult) => OnSendCompleted(connectAsyncResult);

	// Gửi payload byte tới máy chủ xác thực qua socket hiện tại.
	// Nghiệp vụ: gửi packet đã mã hóa từ LoginServer tới GameServer.
		public virtual void Send(byte[] payloadBytes, int payloadLength)
		{
			try
			{
				serverConnectionSocket.BeginSend(payloadBytes, 0, payloadLength, SocketFlags.None, OnSendCompleted, this);
			}
			catch (SocketException ex)
			{
				Form1.WriteLine(1, "攻击伺服器发送出错SocketException：" + ex.Message);
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "攻击伺服器发送出错Exception：" + ex2.Message);
			}
		}

		// Thiết lập kết nối AT tới cổng server được cấu hình.
		// Nghiệp vụ: thiết lập kết nối và cổng liên lạc với game server.
		// Nghiệp vụ: thiết lập hoặc khởi động lại kết nối AT tới GameServer.
		// Nghiệp vụ: thiết lập hoặc khởi động lại kết nối AT tới GameServer.
		public void Setup(int targetServerPort)
		{
			try
			{
				IPEndPoint gameServerEndpoint = new IPEndPoint(IPAddress.Parse(World.GameServerIp), targetServerPort);
				serverConnectionSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				serverConnectionSocket.UseOnlyOverlappedIO = true;
				serverConnectionSocket.LingerState.Enabled = false;
				serverConnectionSocket.ExclusiveAddressUse = false;
				serverConnectionSocket.BeginConnect(gameServerEndpoint, ConnectCallback, serverConnectionSocket);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "连接攻击伺服器出错    IP  " + World.GameServerIp.ToString() + "  " + ex.Message);
			}
		}

		// wrapper tương thích cho API legacy khởi động kết nối AT.
		public void Sestup(int targetServerPort) => Setup(targetServerPort);

		// Tự động duy trì kết nối giữa LoginServer và dịch vụ máy chủ đích.
		// Nghiệp vụ: tự động duy trì và khôi phục kết nối tới game server.
		// Nghiệp vụ: tự động thử kết nối lại khi kênh AT bị gián đoạn.
	private void HandleAutomaticServerConnection(object reconnectTimerSource, ElapsedEventArgs reconnectEventArgs)
		{
			if (serverConnectionSocket != null && !serverConnectionSocket.Connected)
			{
				Setup(loginServerPort);
			}
		}
	}
}
