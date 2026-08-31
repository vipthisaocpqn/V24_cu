using System;
using System.Net.Sockets;
using System.Text;

namespace loginServer
{
	public class WGHandler : WGSockClient
	{
		private string gatewayServerIdValue;

		public string ServerId
		{
			get
			{
				return gatewayServerIdValue;
			}
			set
			{
				gatewayServerIdValue = value;
			}
		}

		// Ghi nhận gateway server ngắt kết nối khỏi LoginServer.
		public void Logout()
		{
			Form1.WriteLine(3, "网关服务器已断开 ID：" + ServerId);
		}

		public WGHandler(Socket socket, RemoveWGClientDelegate removeClient)
			: base(socket, removeClient)
		{
		}

		// Phân tích frame AA66 từ gateway server theo protocol hiện hữu.
		public override byte[] ProcessDataReceived(byte[] packetData, int packetLength)
		{
			byte[] receivedData = packetData; int receivedLength = packetLength;
			try
			{
				int frameOffset = 0;
				if (170 == receivedData[0] && 102 == receivedData[1])
				{
					byte[] array = new byte[4];
					Buffer.BlockCopy(receivedData, 2, array, 0, 4);
					int payloadLength = BitConverter.ToInt32(array, 0);
					if (receivedLength < payloadLength + 6)
					{
						return null;
					}
					while (true)
					{
						byte[] payload = new byte[payloadLength];
						Buffer.BlockCopy(receivedData, frameOffset + 6, payload, 0, payloadLength);
						frameOffset += payloadLength + 6;
						DataReceived(payload, payloadLength);
						if (frameOffset >= receivedLength || receivedData[frameOffset] != 170 || receivedData[frameOffset + 1] != 102)
						{
							break;
						}
						Buffer.BlockCopy(receivedData, frameOffset + 2, array, 0, 4);
						payloadLength = BitConverter.ToInt16(array, 0);
					}
				}
				else if (World.TicketRedTextEnabled == 1)
				{
					Form1.WriteLine(1, "错包：" + receivedData[0] + " " + receivedData[1]);
				}
				return null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "出错：" + ex.Message);
				return null;
			}
		}

		// Điều phối command gateway nhận được tới handler LoginServer.
		public byte[] DataReceived(byte[] packetData, int packetLength)
		{
			byte[] receivedData = packetData; int receivedLength = packetLength;
			int parseStage = 0;
			try
			{
				string commandText = Encoding.Default.GetString(receivedData);
				parseStage = 11;
				Form1.WriteLine(3, "网关服务器收到：" + commandText);
				parseStage = 1;
				string[] commandParts = commandText.Split('|');
				parseStage = 2;
				string commandName = commandParts[0];
				if (commandName != null && commandName == "服务器连接登陆")
				{
					HandleServerConnectionLogin(commandParts[1]);
				}
				return null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, parseStage + "|出错：" + ex.Message);
				return null;
			}
		}

		// Đăng ký gateway server và phát thông báo đổi cổng tới các line.
		public void HandleServerConnectionLogin(string serverId)
		{
			ServerId = serverId;
			World.NotifyPortChanged(serverId);
			Form1.WriteLine(3, "网关服务器连接成功 ID：" + serverId);
		}
	}
}
