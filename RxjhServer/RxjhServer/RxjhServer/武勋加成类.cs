namespace xxjhServer;

public class 武勋加成类
{
	private double _martialHonorQigongDefense;

	private double _martialHonorPoints;

	private int _attackIncrease;

	private int _defenseIncrease;

	private int _healthIncrease;

	private int _manaIncrease;

	private int _qigongIncrease;

	private int _stageIncrease;

	public double 武勋气功防御
	{
		get
		{
			return _martialHonorQigongDefense;
		}
		set
		{
			_martialHonorQigongDefense = value;
		}
	}

	public double 武勋点
	{
		get
		{
			return _martialHonorPoints;
		}
		set
		{
			_martialHonorPoints = value;
		}
	}

	public int 增加攻击
	{
		get
		{
			return _attackIncrease;
		}
		set
		{
			_attackIncrease = value;
		}
	}

	public int 增加防御
	{
		get
		{
			return _defenseIncrease;
		}
		set
		{
			_defenseIncrease = value;
		}
	}

	public int 增加HP
	{
		get
		{
			return _healthIncrease;
		}
		set
		{
			_healthIncrease = value;
		}
	}

	public int 增加MP
	{
		get
		{
			return _manaIncrease;
		}
		set
		{
			_manaIncrease = value;
		}
	}

	public int 增加气功
	{
		get
		{
			return _qigongIncrease;
		}
		set
		{
			_qigongIncrease = value;
		}
	}

	public int 增加阶段
	{
		get
		{
			return _stageIncrease;
		}
		set
		{
			_stageIncrease = value;
		}
	}
}
