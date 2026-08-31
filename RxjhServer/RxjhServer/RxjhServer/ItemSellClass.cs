namespace xxjhServer;

public class ItemSellClass
{
	private int itemIdValue;

	private int itemLevelValue;

	private int sideValue;

	private int itemTypeValue;

	private int magicValue0;

	private int magicValue1;

	private int magicValue2;

	private int magicValue3;

	private int magicValue4;

	private int magicValue5;

	private int awakeningValue;

	private int evolutionValue;

	private string itemNameValue;

	private int intermediateSoulBindingValue;

	private string sqlTextValue;

	private int durationDaysValue;

	private int bindingValue;

	public int 中级附魂
	{
		get
		{
			return intermediateSoulBindingValue;
		}
		set
		{
			intermediateSoulBindingValue = value;
		}
	}

	public string name
	{
		get
		{
			return itemNameValue;
		}
		set
		{
			itemNameValue = value;
		}
	}

	public string sql
	{
		get
		{
			return sqlTextValue;
		}
		set
		{
			sqlTextValue = value;
		}
	}

	public int NJ
	{
		get
		{
			return itemLevelValue;
		}
		set
		{
			itemLevelValue = value;
		}
	}

	public int DAYS
	{
		get
		{
			return durationDaysValue;
		}
		set
		{
			durationDaysValue = value;
		}
	}

	public int BD
	{
		get
		{
			return bindingValue;
		}
		set
		{
			bindingValue = value;
		}
	}

	public int Magic0
	{
		get
		{
			return magicValue0;
		}
		set
		{
			magicValue0 = value;
		}
	}

	public int ID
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

	public int Magic4
	{
		get
		{
			return magicValue4;
		}
		set
		{
			magicValue4 = value;
		}
	}

	public int Type
	{
		get
		{
			return itemTypeValue;
		}
		set
		{
			itemTypeValue = value;
		}
	}

	public int Magic1
	{
		get
		{
			return magicValue1;
		}
		set
		{
			magicValue1 = value;
		}
	}

	public int Magic2
	{
		get
		{
			return magicValue2;
		}
		set
		{
			magicValue2 = value;
		}
	}

	public int Magic5
	{
		get
		{
			return magicValue5;
		}
		set
		{
			magicValue5 = value;
		}
	}

	public int Magic3
	{
		get
		{
			return magicValue3;
		}
		set
		{
			magicValue3 = value;
		}
	}

	public int 觉醒
	{
		get
		{
			return awakeningValue;
		}
		set
		{
			awakeningValue = value;
		}
	}

	public int 进化
	{
		get
		{
			return evolutionValue;
		}
		set
		{
			evolutionValue = value;
		}
	}

	public int xeside
	{
		get
		{
			return sideValue;
		}
		set
		{
			sideValue = value;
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
