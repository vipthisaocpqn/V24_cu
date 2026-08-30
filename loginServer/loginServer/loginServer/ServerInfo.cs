using System;
using System.Runtime.InteropServices;

namespace loginServer
{
	[StructLayout(LayoutKind.Sequential)]
	public class ServerInfo
	{
		public IntPtr ConnId { get; set; }

		public string IpAddress { get; set; }

		public ushort Port { get; set; }

		public TcpServer Server { get; set; }

		public SockClient Client { get; set; }

		// Nghiệp vụ: định danh native của kết nối game server.
		public IntPtr NativeConnectionId { get => ConnId; set => ConnId = value; }
		// Nghiệp vụ: địa chỉ IP của game server đang kết nối.
		public string GameServerIpAddress { get => IpAddress; set => IpAddress = value; }
		// Nghiệp vụ: cổng kết nối của game server.
		public ushort GameServerPort { get => Port; set => Port = value; }
		// Nghiệp vụ: listener LoginServer quản lý socket game server.
		public TcpServer ListenerServer { get => Server; set => Server = value; }
		// Nghiệp vụ: SockClient điều phối phiên liên server.
		public SockClient ConnectionClient { get => Client; set => Client = value; }
	}
}
