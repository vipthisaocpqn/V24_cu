using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;

namespace loginServer
{
	public class BbdServer
	{
		public static ArrayList clients = new ArrayList();

		private IPAddress address;

		private AddressFamily addressFamily;

		private string ip;

		private Socket listenSocket;

		private int port;

		public BbdServer(string i, int pt)
		{
			ip = i;
			port = pt;
			IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Any, port);
			addressFamily = iPEndPoint.Address.AddressFamily;
			address = iPEndPoint.Address;
		}

	// Giải phóng listener BBD và toàn bộ tài nguyên socket.
	// Nghiệp vụ: dừng dịch vụ xác thực và giải phóng tài nguyên server.
	public void Dispose()
		{
			while (clients.Count > 0)
			{
				((SockClient)clients[0]).Dispose();
			}
			try
			{
				listenSocket.Shutdown(SocketShutdown.Both);
			}
			catch
			{
			}
			if (listenSocket != null)
			{
				listenSocket.Close();
			}
		}

	// Tiếp nhận client mới từ listener BBD.
	public virtual void OnAccept(IAsyncResult ar)
		{
			try
			{
				Socket socket = listenSocket.EndAccept(ar);
				if (socket != null)
				{
					ATPlayerHandler aTPlayerHandler = new ATPlayerHandler(socket, RemoveClient);
					lock (clients.SyncRoot)
					{
						clients.Add(aTPlayerHandler);
					}
					aTPlayerHandler.Start();
				}
			}
			catch
			{
			}
			try
			{
				listenSocket.BeginAccept(OnAccept, listenSocket);
			}
			catch
			{
				Dispose();
			}
		}

	// Xóa client AT khỏi danh sách kết nối đang quản lý.
	// Nghiệp vụ: loại bỏ client khỏi danh sách kết nối đang quản lý.
	public void RemoveClient(ATSockClient client)
		{
			lock (clients.SyncRoot)
			{
				clients.Remove(client);
			}
		}

	// Khởi động listener BBD và bắt đầu nhận client.
	// Nghiệp vụ: khởi động listener dịch vụ xác thực tài khoản.
	public bool Start()
		{
			try
			{
				listenSocket = new Socket(addressFamily, SocketType.Stream, ProtocolType.Tcp);
				listenSocket.UseOnlyOverlappedIO = true;
				listenSocket.LingerState.Enabled = false;
				listenSocket.ExclusiveAddressUse = false;
				listenSocket.Bind(new IPEndPoint(IPAddress.Any, port));
				Form1.WriteLine(3, "开始监听端口:" + port + " 地址:" + address.ToString());
				listenSocket.Listen(1000);
				listenSocket.BeginAccept(OnAccept, listenSocket);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Failled to list on port {0}\n{1}", port, ex.Message);
				listenSocket = null;
				return false;
			}
			return true;
		}
	}
}
