using System;

namespace xxjhServer;

public class 兑换码Class
{
	private int _ID;

	private string _FLD_CDK;

	private string _playerName;

	private int _titleId;

	private int _isUsed;

	private int _itemNumber;

	private int _goldIngot;

	private string _ipAddress;

	private DateTime _createdTime;

	private string _description;

	private string _serverRegion;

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

	public string FLD_CDK
	{
		get
		{
			return _FLD_CDK;
		}
		set
		{
			_FLD_CDK = value;
		}
	}

	public string 玩家名字
	{
		get
		{
			return _playerName;
		}
		set
		{
			_playerName = value;
		}
	}

	public int 称号
	{
		get
		{
			return _titleId;
		}
		set
		{
			_titleId = value;
		}
	}

	public int 物品编号
	{
		get
		{
			return _itemNumber;
		}
		set
		{
		_itemNumber = value;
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

	public string IP地址
	{
		get
		{
			return _ipAddress;
		}
		set
		{
			_ipAddress = value;
		}
	}

	public int 是否使用
	{
		get
		{
			return _isUsed;
		}
		set
		{
			_isUsed = value;
		}
	}

	public DateTime 时间
	{
		get
		{
			return _createdTime;
		}
		set
		{
			_createdTime = value;
		}
	}

	public string 说明
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
		}
	}

	public string 分区
	{
		get
		{
			return _serverRegion;
		}
		set
		{
			_serverRegion = value;
		}
	}

	public static int CDK反值(string CDK)
	{
		foreach (兑换码Class value in World.兑换码.Values)
		{
			if (value.FLD_CDK == CDK && value.玩家名字 == "")
			{
				return 1;
			}
		}
		return 0;
	}
}
