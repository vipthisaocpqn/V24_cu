namespace xxjhServer;

// Maps level reward rows while preserving the original SQL table and column names.
public class LevelRewardTier
{
	private int levelValue;

	private int tierValue;

	private int martialHonorValue;

	private int ingotValue;

	private string moneyValue;

	private int equipmentSetIdValue;

	private string singleItemValue;

	public int Level
	{
		get
		{
			return levelValue;
		}
		set
		{
			levelValue = value;
		}
	}

	public int MartialHonor
	{
		get
		{
			return martialHonorValue;
		}
		set
		{
			martialHonorValue = value;
		}
	}

	public int Ingot
	{
		get
		{
			return ingotValue;
		}
		set
		{
			ingotValue = value;
		}
	}

	public string Money
	{
		get
		{
			return moneyValue;
		}
		set
		{
			moneyValue = value;
		}
	}

	public int EquipmentSetId
	{
		get
		{
			return equipmentSetIdValue;
		}
		set
		{
			equipmentSetIdValue = value;
		}
	}

	public string SingleItem
	{
		get
		{
			return singleItemValue;
		}
		set
		{
			singleItemValue = value;
		}
	}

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
}
