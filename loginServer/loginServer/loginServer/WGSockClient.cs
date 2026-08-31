using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace loginServer
{
	public class WGSockClient : IDisposable
	{
		public Socket clientSocket;

		private RemoveWGClientDelegate removeGatewayClientCallback;

		private byte[] incomingBuffer;

		private bool disposed;

		public IPAddress IP
		{
			get
			{
				try
				{
					return disposed ? null : ((IPEndPoint)clientSocket.RemoteEndPoint).Address;
				}
				catch
				{
					Dispose();
				}
				return null;
			}
		}

		public WGSockClient(Socket acceptedSocket, RemoveWGClientDelegate removeClientCallback)
		{
			incomingBuffer = new byte[102400];
			disposed = false;
			removeGatewayClientCallback = removeClientCallback;
			clientSocket = acceptedSocket;
		}

	// Đóng kết nối gateway và giải phóng socket client.
	// Đóng và giải phóng kết nối gateway tới game server.
	// Nghiệp vụ: giải phóng socket và trạng thái phiên GameServer.
	public void Dispose()
		{
			if (!disposed)
			{
				disposed = true;
				if (clientSocket != null)
				{
					clientSocket.Close();
				}
				clientSocket = null;
				if (removeGatewayClientCallback != null)
				{
					removeGatewayClientCallback(this);
				}
			}
		}

	// Hoàn tất nhận dữ liệu bất đồng bộ từ gateway.
	// Nhận frame dữ liệu bất đồng bộ từ game server.
	// Nghiệp vụ: tiếp nhận dữ liệu bất đồng bộ từ GameServer.
		public virtual void OnReceiveData(IAsyncResult asyncResult)
		{
			try
			{
				if (disposed)
				{
					return;
				}
				int receivedLength = clientSocket.EndReceive(asyncResult);
				if (receivedLength <= 0)
				{
					Dispose();
					return;
				}
				byte[] responsePacket = ProcessDataReceived(incomingBuffer, receivedLength);
				if (responsePacket != null)
				{
					clientSocket.BeginSend(responsePacket, 0, responsePacket.Length, SocketFlags.None, OnSended, this);
				}
				else
				{
					clientSocket.BeginReceive(incomingBuffer, 0, incomingBuffer.Length, SocketFlags.None, OnReceiveData, this);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("{0}", ex.Message);
				Dispose();
			}
		}

	// Hoàn tất thao tác gửi dữ liệu tới gateway.
	// Hoàn tất callback gửi dữ liệu gateway.
	// Nghiệp vụ: hoàn tất gửi packet trên kết nối GameServer.
		public void OnSended(IAsyncResult asyncResult)
		{
			try
			{
				if (!disposed)
				{
					clientSocket.EndSend(asyncResult);
					clientSocket.BeginReceive((asyncResult.AsyncState as WGSockClient).incomingBuffer, 0, (asyncResult.AsyncState as WGSockClient).incomingBuffer.Length, SocketFlags.None, OnReceiveData, asyncResult.AsyncState);
				}
			}
			catch
			{
			}
		}

	// Hoàn tất thao tác gửi dữ liệu phụ tới gateway.
	// Hoàn tất callback gửi dữ liệu phiên thứ hai của gateway.
	// Nghiệp vụ: hoàn tất gửi dữ liệu dạng callback thứ hai.
		public void OnSended2(IAsyncResult asyncResult)
		{
			try
			{
				if (!disposed)
				{
					clientSocket.EndSend(asyncResult);
				}
			}
			catch (Exception)
			{
			}
		}

	// Phân tích dữ liệu nhận được trước khi điều phối command gateway.
	// Chuẩn hóa dữ liệu nhận trước khi chuyển vào packet handler.
	// Nghiệp vụ: giải mã và chuẩn hóa dữ liệu nhận từ GameServer.
	public virtual byte[] ProcessDataReceived(byte[] packetData, int packetLength)
	{
		byte[] receivedData = packetData; int receivedLength = packetLength;
			return null;
		}

	// Điều phối frame gateway theo luồng xử lý dữ liệu thứ hai.
	// Xử lý frame nhận thứ hai của gateway theo cơ chế tương thích.
	// Nghiệp vụ: xử lý biến thể thứ hai của dữ liệu nhận liên server.
	public virtual byte[] DataReceived2(byte[] packetData, int packetLength)
	{
		byte[] receivedData = packetData; int receivedLength = packetLength;
			return null;
		}

	// Gửi command text tới gateway qua kết nối hiện tại.
	// Gửi command text đã framing tới game server.
	// Nghiệp vụ: gửi lệnh text điều khiển tới GameServer.
		public virtual void SendText(string messageText)
		{
			byte[] messageBytes = Encoding.Default.GetBytes(messageText);
			SendFramedBytes(messageBytes, messageBytes.Length);
		}

		// Gửi frame nhị phân tới gateway LoginServer theo header độ dài hiện hữu.
		// Nghiệp vụ: đóng khung và gửi packet bytes tới GameServer.
		public virtual void SendFramedBytes(byte[] payloadBytes, int payloadLength)
		{
			try
			{
				byte[] framedPacket = new byte[payloadLength + 6];
				framedPacket[0] = 170;
				framedPacket[1] = 102;
				Buffer.BlockCopy(BitConverter.GetBytes(payloadLength), 0, framedPacket, 2, 4);
				Buffer.BlockCopy(payloadBytes, 0, framedPacket, 6, payloadLength);
				clientSocket.BeginSend(framedPacket, 0, payloadLength + 6, SocketFlags.None, OnSended2, this);
			}
			catch (SocketException ex)
			{
				Form1.WriteLine(1, "帐号服务器 发送出错：" + ex.Message);
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "帐号服务器 发送出错：" + ex2.Message);
			}
		}

		// wrapper tương thích cho caller legacy gửi frame gateway.
		public virtual void 发送(byte[] packetData, int packetLength) => SendFramedBytes(packetData, packetLength);

	// Gửi payload byte tới gateway theo độ dài chỉ định.
	// Gửi payload nhị phân qua kết nối gateway tới game server.
	// Nghiệp vụ: gửi buffer bytes theo kênh socket liên server.
	public virtual void Send(byte[] payloadBytes, int payloadLength)
		{
			try
			{
				if (!disposed)
				{
					byte[] payloadCopy = new byte[payloadLength];
					Buffer.BlockCopy(payloadBytes, 0, payloadCopy, 0, payloadLength);
					clientSocket.BeginSend(payloadCopy, 0, payloadLength, SocketFlags.None, OnSended2, this);
				}
			}
			catch (Exception)
			{
			}
		}

	// Gửi payload ký tự tới gateway theo encoding hiện hữu.
	// Nghiệp vụ: chuyển mảng ký tự thành dữ liệu và gửi qua socket.
	public virtual void Send(char[] payloadChars, int payloadLength)
		{
			try
			{
				if (!disposed)
				{
					byte[] payloadCopy = new byte[payloadLength];
					Buffer.BlockCopy(payloadChars, 0, payloadCopy, 0, payloadLength);
					clientSocket.BeginSend(payloadCopy, 0, payloadLength, SocketFlags.None, OnSended2, this);
				}
			}
			catch (Exception)
			{
			}
		}

	// Gửi một đoạn payload byte tới gateway từ offset chỉ định.
	// Nghiệp vụ: gửi một đoạn buffer với offset và độ dài chỉ định.
	public virtual void Send(byte[] payloadBytes, int payloadOffset, int payloadLength)
		{
			try
			{
				if (!disposed)
				{
					byte[] payloadCopy = new byte[payloadLength];
					Buffer.BlockCopy(payloadBytes, payloadOffset, payloadCopy, 0, payloadLength);
					if (!disposed)
					{
						clientSocket.BeginSend(payloadCopy, 0, payloadLength, SocketFlags.None, OnSended2, this);
					}
				}
			}
			catch (Exception)
			{
			}
		}

	// Bật trạng thái hoạt động của gateway client.
	// Nghiệp vụ: khởi động nhận dữ liệu trên kết nối GameServer.
	public void Start()
		{
			clientSocket.BeginReceive(incomingBuffer, 0, incomingBuffer.Length, SocketFlags.None, OnReceiveData, this);
		}
	}
}
