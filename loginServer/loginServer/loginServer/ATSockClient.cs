using System;
using System.Net.Sockets;

namespace loginServer
{
	public class ATSockClient : IDisposable
	{
		public Socket clientSocket;

		private ATRemoveClientDelegate removeFromTheServerList;

		private byte[] dataReceive;

		private bool disposed;

		public ATSockClient(Socket from, ATRemoveClientDelegate rftsl)
		{
			dataReceive = new byte[1024 * World.ReceiveBufferMultiplier];
			disposed = false;
			removeFromTheServerList = rftsl;
			clientSocket = from;
		}

	// Giải phóng socket và trạng thái client AT khi kết nối kết thúc.
	// Nghiệp vụ: giải phóng socket và trạng thái kết nối AT của LoginServer.
	public void Dispose()
		{
			if (!disposed)
			{
				disposed = true;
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
				if (disposed)
				{
					return;
				}
				int num = clientSocket.EndReceive(ar);
				if (num <= 0)
				{
					Dispose();
					return;
				}
				byte[] array = ((World.aaaaaa != 1) ? DataReceived2(dataReceive, num) : ProcessDataReceived(dataReceive, num));
				if (array != null)
				{
					clientSocket.BeginSend(array, 0, array.Length, SocketFlags.None, OnSended, this);
				}
				else
				{
					clientSocket.BeginReceive(dataReceive, 0, dataReceive.Length, SocketFlags.None, OnReceiveData, this);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("{0}", ex.Message);
				Dispose();
			}
		}

	// Hoàn tất callback gửi dữ liệu tới client AT.
	// Nghiệp vụ: xử lý hoàn tất gửi packet AT tới game server.
	public void OnSended(IAsyncResult ar)
		{
			try
			{
				if (!disposed)
				{
					clientSocket.EndSend(ar);
					clientSocket.BeginReceive((ar.AsyncState as ATSockClient).dataReceive, 0, (ar.AsyncState as ATSockClient).dataReceive.Length, SocketFlags.None, OnReceiveData, ar.AsyncState);
				}
			}
			catch
			{
			}
		}

	// Phân tích frame AT trước khi chuyển tới xử lý nghiệp vụ.
	public virtual byte[] ProcessDataReceived(byte[] data, int length)
		{
			return null;
		}

	// Xử lý frame dữ liệu AT theo nhánh nhận thứ hai.
	public virtual byte[] DataReceived2(byte[] data, int length)
		{
			return null;
		}

	// Gửi payload nhị phân tới client AT.
	public virtual void Sendbyte(byte[] toSendBuff, int len)
		{
			try
			{
				byte[] array = new byte[len + 6];
				array[0] = 170;
				array[1] = 102;
				Buffer.BlockCopy(BitConverter.GetBytes(len), 0, array, 2, 4);
				Buffer.BlockCopy(toSendBuff, 0, array, 6, len);
				if (clientSocket != null)
				{
					clientSocket.BeginSend(array, 0, len + 6, SocketFlags.None, OnSended2, this);
				}
			}
			catch (SocketException ex)
			{
				Form1.WriteLine(1, "AT帐号服务器 发送攻击确认包出错：" + ex.Message);
			}
		}

	// Hoàn tất callback gửi payload AT thứ hai.
	// Nghiệp vụ: xử lý hoàn tất gửi packet AT biến thể thứ hai.
	public void OnSended2(IAsyncResult ar)
		{
			try
			{
				if (!disposed)
				{
					clientSocket.EndSend(ar);
				}
			}
			catch (Exception)
			{
			}
		}

	// Khởi động vòng đời socket client AT.
	// Nghiệp vụ: khởi động vòng nhận dữ liệu của kết nối AT.
	public void Start()
		{
			clientSocket.BeginReceive(dataReceive, 0, dataReceive.Length, SocketFlags.None, OnReceiveData, this);
		}
	}
}
