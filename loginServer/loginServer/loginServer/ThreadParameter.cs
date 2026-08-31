namespace loginServer
{
	public class ThreadParameter
	{
		private byte[] packetDataValue;

		private playerS playerSessionValue;

		public byte[] Databyte
		{
			get
			{
				return packetDataValue;
			}
			set
			{
				packetDataValue = value;
			}
		}

		public playerS players
		{
			get
			{
				return playerSessionValue;
			}
			set
			{
				playerSessionValue = value;
			}
		}

		public ThreadParameter(byte[] packetData)
		{
			Databyte = packetData;
		}

		public ThreadParameter(byte[] packetData, playerS playerSession)
		{
			Databyte = packetData;
			players = playerSession;
		}
	}
}
