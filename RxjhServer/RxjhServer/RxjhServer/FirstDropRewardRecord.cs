namespace xxjhServer;

// Maps rows from the `装备首爆` table while keeping SQL column names unchanged.
public class FirstDropRewardRecord
{
	private int itemIdValue;

	private int itemAttributeValue;

	private int reward1Value;

	private int reward2Value;

	private int reward3Value;

	private int reward4Value;

	private int reward5Value;

	public int ItemId
	{
		get
		{
			return itemIdValue;
		}
		set
		{
			itemIdValue = value;
		}
	}

	public int ItemAttribute
	{
		get
		{
			return itemAttributeValue;
		}
		set
		{
			itemAttributeValue = value;
		}
	}

	public int Reward1
	{
		get
		{
			return reward1Value;
		}
		set
		{
			reward1Value = value;
		}
	}

	public int Reward2
	{
		get
		{
			return reward2Value;
		}
		set
		{
			reward2Value = value;
		}
	}

	public int Reward3
	{
		get
		{
			return reward3Value;
		}
		set
		{
			reward3Value = value;
		}
	}

	public int Reward4
	{
		get
		{
			return reward4Value;
		}
		set
		{
			reward4Value = value;
		}
	}

	public int Reward5
	{
		get
		{
			return reward5Value;
		}
		set
		{
			reward5Value = value;
		}
	}
}
