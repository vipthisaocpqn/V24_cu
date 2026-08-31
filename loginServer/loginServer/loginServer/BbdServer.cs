using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;

namespace loginServer
{
	public class BbdServer
	{
		public static ArrayList clients = new ArrayList();

		private IPAddress listenerAddress;

		private AddressFamily listenerAddressFamily;

		private string listenerIp;

		private Socket listenerSocket;

		private int listenerPort;

		public BbdServer(string i, int pt)
		{
			listenerIp = i;
			listenerPort = pt;
			IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Any, listenerPort);
			listenerAddressFamily = iPEndPoint.Address.AddressFamily;
			listenerAddress = iPEndPoint.Address;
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
				listenerSocket.Shutdown(SocketShutdown.Both);
			}
			catch
			{
			}
			if (listenerSocket != null)
			{
				listenerSocket.Close();
			}
		}

	// Tiếp nhận client mới từ listener BBD.
	public virtual void OnAccept(IAsyncResult ar)
		{
			try
			{
				Socket socket = listenerSocket.EndAccept(ar);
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
				listenerSocket.BeginAccept(OnAccept, listenerSocket);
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
				listenerSocket = new Socket(listenerAddressFamily, SocketType.Stream, ProtocolType.Tcp);
				listenerSocket.UseOnlyOverlappedIO = true;
				listenerSocket.LingerState.Enabled = false;
				listenerSocket.ExclusiveAddressUse = false;
				listenerSocket.Bind(new IPEndPoint(IPAddress.Any, listenerPort));
				Form1.WriteLine(3, "开始监听端口:" + listenerPort + " 地址:" + listenerAddress.ToString());
				listenerSocket.Listen(1000);
				listenerSocket.BeginAccept(OnAccept, listenerSocket);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Failled to list on listenerPort {0}\n{1}", listenerPort, ex.Message);
				listenerSocket = null;
				return false;
			}
			return true;
		}
	}
}
