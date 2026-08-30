using System;
using System.Runtime.InteropServices;

namespace loginServer
{
	[StructLayout(LayoutKind.Sequential)]
	public class ClientInfo
	{
		public IntPtr ConnId { get; set; }

		public string IpAddress { get; set; }

		public ushort Port { get; set; }

		public TcpServer Server { get; set; }

		public int WorldId { get; set; }

		public NetState Client { get; set; }

		// Nghiệp vụ: định danh native của socket client.
		public IntPtr NativeConnectionId { get => ConnId; set => ConnId = value; }
		// Nghiệp vụ: địa chỉ IP dùng để kiểm soát và ghi log kết nối.
		public string ClientIpAddress { get => IpAddress; set => IpAddress = value; }
		// Nghiệp vụ: cổng nguồn của kết nối client.
		public ushort ClientPort { get => Port; set => Port = value; }
		// Nghiệp vụ: server listener tiếp nhận kết nối client.
		public TcpServer ListenerServer { get => Server; set => Server = value; }
		// Nghiệp vụ: mã world dùng để gắn client vào phiên game.
		public int WorldIdentifier { get => WorldId; set => WorldId = value; }
		// Nghiệp vụ: NetState đang quản lý vòng đời client.
		public NetState NetworkState { get => Client; set => Client = value; }
	}
}
