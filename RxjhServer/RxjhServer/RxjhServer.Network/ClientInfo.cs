using System;
using System.Runtime.InteropServices;
using HPSocket.Tcp;

namespace xxjhServer.Network;

[StructLayout(LayoutKind.Sequential)]
public class ClientInfo
{
	public IntPtr ConnId { get; set; }

	public string IpAddress { get; set; }

	public ushort Port { get; set; }

	public TcpServer Server { get; set; }

	public int WorldId { get; set; }

	public NetState Client { get; set; }
}
