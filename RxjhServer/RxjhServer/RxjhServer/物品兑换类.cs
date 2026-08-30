namespace xxjhServer;

public class 物品兑换类
{
	private int _increase;

	private int _color;

	private int _martialHonor;

	private int _goldIngot;

	private int _points;

	private string _money;

	private int _equipmentSet;

	private string _singleItem;

	private string _requiredItem;

	private string _command;

	private string _systemAnnouncement;

	public int 增加
	{
		get
		{
			return _increase;
		}
		set
		{
			_increase = value;
		}
	}

	public int 颜色
	{
		get
		{
			return _color;
		}
		set
		{
			_color = value;
		}
	}

	public int 武勋
	{
		get
		{
			return _martialHonor;
		}
		set
		{
			_martialHonor = value;
		}
	}

	public int 元宝
	{
		get
		{
			return _goldIngot;
		}
		set
		{
			_goldIngot = value;
		}
	}

	public int 积分
	{
		get
		{
			return _points;
		}
		set
		{
			_points = value;
		}
	}

	public string 金钱
	{
		get
		{
			return _money;
		}
		set
		{
			_money = value;
		}
	}

	public int 套装
	{
		get
		{
			return _equipmentSet;
		}
		set
		{
			_equipmentSet = value;
		}
	}

	public string 单件物品
	{
		get
		{
			return _singleItem;
		}
		set
		{
			_singleItem = value;
		}
	}

	public string 需要物品
	{
		get
		{
			return _requiredItem;
		}
		set
		{
			_requiredItem = value;
		}
	}

	public string 命令
	{
		get
		{
			return _command;
		}
		set
		{
			_command = value;
		}
	}

	public string 系统公告
	{
		get
		{
			return _systemAnnouncement;
		}
		set
		{
			_systemAnnouncement = value;
		}
	}
}
