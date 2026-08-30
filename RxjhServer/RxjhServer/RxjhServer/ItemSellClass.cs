namespace xxjhServer;

public class ItemSellClass
{
	private int _ID;

	private int _NJ;

	private int _xeside;

	private int _Type;

	private int _Magic0;

	private int _Magic1;

	private int _Magic2;

	private int _Magic3;

	private int _Magic4;

	private int _Magic5;

	private int _awakening;

	private int _evolution;

	private string _name;

	private int _intermediateSoulBinding;

	private string _sql;

	private int _DAYS;

	private int _BD;

	public int 中级附魂
	{
		get
		{
			return _intermediateSoulBinding;
		}
		set
		{
			_intermediateSoulBinding = value;
		}
	}

	public string name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public string sql
	{
		get
		{
			return _sql;
		}
		set
		{
			_sql = value;
		}
	}

	public int NJ
	{
		get
		{
			return _NJ;
		}
		set
		{
			_NJ = value;
		}
	}

	public int DAYS
	{
		get
		{
			return _DAYS;
		}
		set
		{
			_DAYS = value;
		}
	}

	public int BD
	{
		get
		{
			return _BD;
		}
		set
		{
			_BD = value;
		}
	}

	public int Magic0
	{
		get
		{
			return _Magic0;
		}
		set
		{
			_Magic0 = value;
		}
	}

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	public int Magic4
	{
		get
		{
			return _Magic4;
		}
		set
		{
			_Magic4 = value;
		}
	}

	public int Type
	{
		get
		{
			return _Type;
		}
		set
		{
			_Type = value;
		}
	}

	public int Magic1
	{
		get
		{
			return _Magic1;
		}
		set
		{
			_Magic1 = value;
		}
	}

	public int Magic2
	{
		get
		{
			return _Magic2;
		}
		set
		{
			_Magic2 = value;
		}
	}

	public int Magic5
	{
		get
		{
			return _Magic5;
		}
		set
		{
			_Magic5 = value;
		}
	}

	public int Magic3
	{
		get
		{
			return _Magic3;
		}
		set
		{
			_Magic3 = value;
		}
	}

	public int 觉醒
	{
		get
		{
			return _awakening;
		}
		set
		{
			_awakening = value;
		}
	}

	public int 进化
	{
		get
		{
			return _evolution;
		}
		set
		{
			_evolution = value;
		}
	}

	public int xeside
	{
		get
		{
			return _xeside;
		}
		set
		{
			_xeside = value;
		}
	}

	// Tra cứu cấu hình bán item theo loại và vị trí sử dụng.
	public static ItemSellClass GetSellableItemData(int type, int reside)
	{
		foreach (ItemSellClass item in World.套装数据)
		{
			if (item.Type == type && item.xeside == reside)
			{
				return item;
			}
		}
		return null;
	}
}
