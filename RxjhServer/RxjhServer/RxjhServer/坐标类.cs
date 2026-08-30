namespace xxjhServer;

public class 坐标类
{
	private int _mapId;

	private int _coordinateX;

	private int _coordinateY;

	public int 地图ID
	{
		get
		{
			return _mapId;
		}
		set
		{
			_mapId = value;
		}
	}

	public int 坐标X
	{
		get
		{
			return _coordinateX;
		}
		set
		{
			_coordinateX = value;
		}
	}

	public int 坐标Y
	{
		get
		{
			return _coordinateY;
		}
		set
		{
			_coordinateY = value;
		}
	}
}
