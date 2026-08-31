namespace xxjhServer;

// Maps rows from `累计充值称号` while preserving the database schema names.
// Nghiệp vụ: mô hình gói thưởng theo ngưỡng nạp tích lũy.
public class CumulativeRechargeRewardTier
{
	private int maximumRechargeValue;

	private int healthValue;

	private int attackValue;

	private int defenseValue;

	private int tierValue;

	private int minimumRechargeValue;

	private int rewardPackageIdValue;

	private int messageColorValue;

	private int combatPowerValue;

	private string customPrefixValue;

	private string loginMessageValue;

	// Nghiệp vụ: lưu ngưỡng nạp tối thiểu của gói thưởng.
	public int MinimumRecharge
	{
		get
		{
			return minimumRechargeValue;
		}
		set
		{
			minimumRechargeValue = value;
		}
	}

	// wrapper tương thích cho tên ngưỡng nạp tối thiểu legacy.
	public int Minimumxecharge { get => MinimumRecharge; set => MinimumRecharge = value; }

	// Nghiệp vụ: lưu ngưỡng nạp tối đa của gói thưởng.
	public int MaximumRecharge
	{
		get
		{
			return maximumRechargeValue;
		}
		set
		{
			maximumRechargeValue = value;
		}
	}

	// wrapper tương thích cho tên ngưỡng nạp tối đa legacy.
	public int Maximumxecharge { get => MaximumRecharge; set => MaximumRecharge = value; }

	// Nghiệp vụ: lưu mã gói thưởng của mốc nạp tích lũy.
	public int RewardPackageId
	{
		get
		{
			return rewardPackageIdValue;
		}
		set
		{
			rewardPackageIdValue = value;
		}
	}

	// Wrapper tương thích cho tên mã gói thưởng legacy bị biến dạng.
	public int xewardPackageId { get => RewardPackageId; set => RewardPackageId = value; }

	public int Tier
	{
		get
		{
			return tierValue;
		}
		set
		{
			tierValue = value;
		}
	}

	public int Defense
	{
		get
		{
			return defenseValue;
		}
		set
		{
			defenseValue = value;
		}
	}

	public int Attack
	{
		get
		{
			return attackValue;
		}
		set
		{
			attackValue = value;
		}
	}

	public int Health
	{
		get
		{
			return healthValue;
		}
		set
		{
			healthValue = value;
		}
	}

	public int CombatPower
	{
		get
		{
			return combatPowerValue;
		}
		set
		{
			combatPowerValue = value;
		}
	}

	public int MessageColor
	{
		get
		{
			return messageColorValue;
		}
		set
		{
			messageColorValue = value;
		}
	}

	public string CustomPrefix
	{
		get
		{
			return customPrefixValue;
		}
		set
		{
			customPrefixValue = value;
		}
	}

	public string LoginMessage
	{
		get
		{
			return loginMessageValue;
		}
		set
		{
			loginMessageValue = value;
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
