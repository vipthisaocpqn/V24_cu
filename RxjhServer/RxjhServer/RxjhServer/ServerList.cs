namespace xxjhServer;

public class ServerList
{
	private string _serverIp;

	private int _serverPort;

	private int _serverId;

	// Nghiệp vụ: cung cấp địa chỉ IP của server cho luồng chuyển tuyến.
	public string ServerIp { get => _serverIp; set => _serverIp = value; }
	// Nghiệp vụ: cung cấp cổng kết nối của server cho luồng chuyển tuyến.
	public int ServerPort { get => _serverPort; set => _serverPort = value; }
	// Nghiệp vụ: cung cấp định danh server trong danh sách tuyến.
	public int ServerId { get => _serverId; set => _serverId = value; }

	public string 服务器IP
	{
		get
		{
			return ServerIp;
		}
		set
		{
			ServerIp = value;
		}
	}

	public int 服务器端口
	{
		get
		{
			return ServerPort;
		}
		set
		{
			ServerPort = value;
		}
	}

	public int 服务器ID
	{
		get
		{
			return ServerId;
		}
		set
		{
			ServerId = value;
		}
	}
}
