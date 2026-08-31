namespace loginServer
{
	public class ServerXlClass
	{
	private string serverNameValue;

	private int serverIdValue;

	private int serverZoneIdValue;

	private string serverIpValue;

	private string serverPortValue;

		public string SERVER_NAME
		{
			get
			{
			return serverNameValue;
			}
			set
			{
			serverNameValue = value;
			}
		}

		public int ServerId
		{
			get
			{
			return serverIdValue;
			}
			set
			{
			serverIdValue = value;
			}
		}

		public int ServerZId
		{
			get
			{
			return serverZoneIdValue;
			}
			set
			{
			serverZoneIdValue = value;
			}
		}

		public string SERVER_IP
		{
			get
			{
			return serverIpValue;
			}
			set
			{
			serverIpValue = value;
			}
		}

		public string SERVER_PORT
		{
			get
			{
			return serverPortValue;
			}
			set
			{
			serverPortValue = value;
			}
		}
	}
}
