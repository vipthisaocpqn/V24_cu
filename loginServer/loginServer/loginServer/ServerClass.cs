using System.Collections.Generic;

namespace loginServer
{
	public class ServerClass
	{
		public List<ServerXlClass> ServerList = new List<ServerXlClass>();

	private int serverCountValue;

	private string serverNameValue;

		public int ServerCount
		{
			get
			{
			return serverCountValue;
			}
			set
			{
			serverCountValue = value;
			}
		}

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
	}
}
