namespace xxjhServer;

// Maps rows from `累计充值称号` while preserving the database schema names.
// Nghiệp vụ: mô hình gói thưởng theo ngưỡng nạp tích lũy.
public class CumulativeRechargeRewardTier
{
	private int _maximumxecharge;

	private int _health;

	private int _attack;

	private int _defense;

	private int _tier;

	private int _minimumxecharge;

	private int _rewardPackageId;

	private int _messageColor;

	private int _combatPower;

	private string _customPrefix;

	private string _loginMessage;

	// Nghiệp vụ: lưu ngưỡng nạp tối thiểu của gói thưởng.
	public int MinimumRecharge
	{
		get
		{
			return _minimumxecharge;
		}
		set
		{
			_minimumxecharge = value;
		}
	}

	// wrapper tương thích cho tên ngưỡng nạp tối thiểu legacy.
	public int Minimumxecharge { get => MinimumRecharge; set => MinimumRecharge = value; }

	// Nghiệp vụ: lưu ngưỡng nạp tối đa của gói thưởng.
	public int MaximumRecharge
	{
		get
		{
			return _maximumxecharge;
		}
		set
		{
			_maximumxecharge = value;
		}
	}

	// wrapper tương thích cho tên ngưỡng nạp tối đa legacy.
	public int Maximumxecharge { get => MaximumRecharge; set => MaximumRecharge = value; }

	public int xewardPackageId
	{
		get
		{
			return _rewardPackageId;
		}
		set
		{
			_rewardPackageId = value;
		}
	}

	public int Tier
	{
		get
		{
			return _tier;
		}
		set
		{
			_tier = value;
		}
	}

	public int Defense
	{
		get
		{
			return _defense;
		}
		set
		{
			_defense = value;
		}
	}

	public int Attack
	{
		get
		{
			return _attack;
		}
		set
		{
			_attack = value;
		}
	}

	public int Health
	{
		get
		{
			return _health;
		}
		set
		{
			_health = value;
		}
	}

	public int CombatPower
	{
		get
		{
			return _combatPower;
		}
		set
		{
			_combatPower = value;
		}
	}

	public int MessageColor
	{
		get
		{
			return _messageColor;
		}
		set
		{
			_messageColor = value;
		}
	}

	public string CustomPrefix
	{
		get
		{
			return _customPrefix;
		}
		set
		{
			_customPrefix = value;
		}
	}

	public string LoginMessage
	{
		get
		{
			return _loginMessage;
		}
		set
		{
			_loginMessage = value;
		}
	}

	public static string GetTitleName(int minimumxecharge)
	{
		foreach (CumulativeRechargeRewardTier value in World.累计充值称号.Values)
		{
			if (value.MinimumRecharge == minimumxecharge)
			{
				return value.CustomPrefix;
			}
		}
		return string.Empty;
	}
}

// wrapper tương thích cho tên kiểu legacy bị lỗi mã hóa.
public class CumulativexechargexewardTier : CumulativeRechargeRewardTier { }
