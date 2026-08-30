namespace xxjhServer;

public class 安全区Class
{
	private int _mapNumber;

	private float _FLD_X;

	private float _coordinateX;

	private float _FLD_Y;

	private float _coordinateY;

	public int 地图编号
	{
		get
		{
			return _mapNumber;
		}
		set
		{
			_mapNumber = value;
		}
	}

	public float FLD_X
	{
		get
		{
			return _FLD_X;
		}
		set
		{
			_FLD_X = value;
		}
	}

	public float FLD_Y
	{
		get
		{
			return _FLD_Y;
		}
		set
		{
			_FLD_Y = value;
		}
	}

	public float 坐标_X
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

	public float 坐标_Y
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
