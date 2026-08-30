using System;
using System.Net.Sockets;

namespace loginServer
{
	public class ATSockClient : IDisposable
	{
		public Socket clientSocket;

		private ATRemoveClientDelegate removeFromTheServerList;

		private byte[] receiveBuffer;

		private bool isDisposed;

		public ATSockClient(Socket from, ATRemoveClientDelegate rftsl)
		{
			receiveBuffer = new byte[1024 * World.ReceiveBufferMultiplier];
			isDisposed = false;
			removeFromTheServerList = rftsl;
			clientSocket = from;
		}

	// Giải phóng socket và trạng thái client AT khi kết nối kết thúc.
	// Nghiệp vụ: giải phóng socket và trạng thái kết nối AT của LoginServer.
	public void Dispose()
		{
			if (!isDisposed)
			{
				isDisposed = true;
				try
				{
					clientSocket.Shutdown(SocketShutdown.Both);
				}
				catch
				{
				}
				if (clientSocket != null)
				{
					clientSocket.Close();
				}
				clientSocket = null;
				if (removeFromTheServerList != null)
				{
					removeFromTheServerList(this);
				}
			}
		}

	// Nhận dữ liệu bất đồng bộ từ client AT.
	public virtual void OnReceiveData(IAsyncResult ar)
		{
			try
			{
				if (isDisposed)
				{
					return;
				}
				int num = clientSocket.EndReceive(ar);
				if (num <= 0)
				{
					Dispose();
					return;
				}
				byte[] array = ((World.aaaaaa != 1) ? DataReceived2(receiveBuffer, num) : ProcessDataReceived(receiveBuffer, num));
				if (array != null)
				{
					clientSocket.BeginSend(array, 0, array.Length, SocketFlags.None, OnSendCompleted, this);
				}
				else
				{
					clientSocket.BeginReceive(receiveBuffer, 0, receiveBuffer.Length, SocketFlags.None, OnReceiveData, this);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("{0}", ex.Message);
				Dispose();
			}
		}

	// Hoàn tất callback gửi dữ liệu tới client AT.
	// Nghiệp vụ: xử lý hoàn tất gửi packet AT và tiếp tục vòng nhận dữ liệu.
	public void OnSendCompleted(IAsyncResult ar)
		{
			try
			{
				if (!isDisposed)
				{
					clientSocket.EndSend(ar);
					clientSocket.BeginReceive((ar.AsyncState as ATSockClient).receiveBuffer, 0, (ar.AsyncState as ATSockClient).receiveBuffer.Length, SocketFlags.None, OnReceiveData, ar.AsyncState);
				}
			}
			catch
			{
			}
		}

	// wrapper tương thích cho callback gửi dữ liệu AT legacy.
	public void OnSended(IAsyncResult ar) => OnSendCompleted(ar);

	// Phân tích frame AT trước khi chuyển tới xử lý nghiệp vụ.
	public virtual byte[] ProcessDataReceived(byte[] packetData, int packetLength)
	{
		byte[] data = packetData; int length = packetLength;
			return null;
		}

	// Xử lý frame dữ liệu AT theo nhánh nhận thứ hai.
	public virtual byte[] DataReceived2(byte[] packetData, int packetLength)
	{
		byte[] data = packetData; int length = packetLength;
			return null;
		}

	// Gửi payload nhị phân tới client AT.
	// Nghiệp vụ: đóng khung và gửi payload nhị phân xác nhận qua kênh AT.
	public virtual void SendBinaryPayload(byte[] packetData, int packetLength)
		{
			try
			{
				byte[] array = new byte[packetLength + 6];
				array[0] = 170;
				array[1] = 102;
				Buffer.BlockCopy(BitConverter.GetBytes(packetLength), 0, array, 2, 4);
				Buffer.BlockCopy(packetData, 0, array, 6, packetLength);
				if (clientSocket != null)
				{
					clientSocket.BeginSend(array, 0, packetLength + 6, SocketFlags.None, OnAuxiliarySendCompleted, this);
				}
			}
			catch (SocketException ex)
			{
				Form1.WriteLine(1, "AT帐号服务器 发送攻击确认包出错：" + ex.Message);
			}
		}

	// wrapper tương thích cho API legacy gửi payload nhị phân AT.
	public virtual void Sendbyte(byte[] packetData, int packetLength) => SendBinaryPayload(packetData, packetLength);

	// Hoàn tất callback gửi payload AT phụ.
	// Nghiệp vụ: xác nhận hoàn tất gửi frame AT phụ trên socket.
	public void OnAuxiliarySendCompleted(IAsyncResult ar)
		{
			try
			{
				if (!isDisposed)
				{
					clientSocket.EndSend(ar);
				}
			}
			catch (Exception)
			{
			}
		}

	// wrapper tương thích cho callback gửi payload AT phụ legacy.
	public void OnSended2(IAsyncResult ar) => OnAuxiliarySendCompleted(ar);

	// Khởi động vòng đời socket client AT.
	// Nghiệp vụ: khởi động vòng nhận dữ liệu của kết nối AT.
	public void Start()
		{
			clientSocket.BeginReceive(receiveBuffer, 0, receiveBuffer.Length, SocketFlags.None, OnReceiveData, this);
		}
	}
}
