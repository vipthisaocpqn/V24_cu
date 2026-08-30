namespace xxjhServer;

public class MonSterClss
{
	private string _Name;

	private int _FLD_PID;

	private int _Level;

	private int _xxjh_HP;

	private double _FLD_AT;

	private double _FLD_DF;

	private int _xxjh_Exp;

	private int _FLD_AUTO;

	private int _FLD_BOSS;

	private int _FLD_NPC;

	private int _minimumLevel;

	private int _maximumLevel;

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	public int FLD_PID
	{
		get
		{
			return _FLD_PID;
		}
		set
		{
			_FLD_PID = value;
		}
	}

	public int Level
	{
		get
		{
			return _Level;
		}
		set
		{
			_Level = value;
		}
	}

	public int xxjh_HP
	{
		get
		{
			return _xxjh_HP;
		}
		set
		{
			_xxjh_HP = value;
		}
	}

	public double FLD_AT
	{
		get
		{
			return _FLD_AT;
		}
		set
		{
			_FLD_AT = value;
		}
	}

	public double FLD_DF
	{
		get
		{
			return _FLD_DF;
		}
		set
		{
			_FLD_DF = value;
		}
	}

	public int xxjh_Exp
	{
		get
		{
			return _xxjh_Exp;
		}
		set
		{
			_xxjh_Exp = value;
		}
	}

	public int FLD_AUTO
	{
		get
		{
			return _FLD_AUTO;
		}
		set
		{
			_FLD_AUTO = value;
		}
	}

	public int FLD_BOSS
	{
		get
		{
			return _FLD_BOSS;
		}
		set
		{
			_FLD_BOSS = value;
		}
	}

	public int FLD_NPC
	{
		get
		{
			return _FLD_NPC;
		}
		set
		{
			_FLD_NPC = value;
		}
	}

	public int FLD_最小等级
	{
		get
		{
			return _minimumLevel;
		}
		set
		{
			_minimumLevel = value;
		}
	}

	public int FLD_最大等级
	{
		get
		{
			return _maximumLevel;
		}
		set
		{
			_maximumLevel = value;
		}
	}

	public static string GetMonSterName(int pid)
	{
		foreach (MonSterClss value in World.MonSter.Values)
		{
			if (value.FLD_PID == pid)
			{
				return value.Name;
			}
		}
		return "";
	}

	public static MonSterClss GetMonSterClass(int PID)
	{
		foreach (MonSterClss value in World.MonSter.Values)
		{
			if (value.FLD_PID == PID)
			{
				return value;
			}
		}
		return null;
	}
}
