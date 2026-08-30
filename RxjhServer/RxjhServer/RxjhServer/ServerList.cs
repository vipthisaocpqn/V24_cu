namespace xxjhServer;

public class ServerList
{
	private string _serverIp;

	private int _serverPort;

	private int _serverId;

	public string 服务器IP
	{
		get
		{
			return _serverIp;
		}
		set
		{
			_serverIp = value;
		}
	}

	public int 服务器端口
	{
		get
		{
			return _serverPort;
		}
		set
		{
			_serverPort = value;
		}
	}

	public int 服务器ID
	{
		get
		{
			return _serverId;
		}
		set
		{
			_serverId = value;
		}
	}
}
