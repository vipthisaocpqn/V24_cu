namespace xxjhServer;

// Maps rows from `TBL_装备洗髓` while preserving the database schema names.
public class EquipmentAttributeRerollRule
{
	private int attribute1MaxValue;

	private int attribute4MinValue;

	private int typeValue;

	private int equipmentIdValue;

	private int attribute3MaxValue;

	private int attribute1MinValue;

	private int attribute2MaxValue;

	private int attribute2MinValue;

	private int attribute4MaxValue;

	private int attribute3MinValue;

	private int modeValue;

	public int EquipmentId
	{
		get
		{
			return equipmentIdValue;
		}
		set
		{
			equipmentIdValue = value;
		}
	}

	public int Type
	{
		get
		{
			return typeValue;
		}
		set
		{
			typeValue = value;
		}
	}

	public int Mode
	{
		get
		{
			return modeValue;
		}
		set
		{
			modeValue = value;
		}
	}

	public int Attribute1Min
	{
		get
		{
			return attribute1MinValue;
		}
		set
		{
			attribute1MinValue = value;
		}
	}

	public int Attribute1Max
	{
		get
		{
			return attribute1MaxValue;
		}
		set
		{
			attribute1MaxValue = value;
		}
	}

	public int Attribute2Min
	{
		get
		{
			return attribute2MinValue;
		}
		set
		{
			attribute2MinValue = value;
		}
	}

	public int Attribute2Max
	{
		get
		{
			return attribute2MaxValue;
		}
		set
		{
			attribute2MaxValue = value;
		}
	}

	public int Attribute3Min
	{
		get
		{
			return attribute3MinValue;
		}
		set
		{
			attribute3MinValue = value;
		}
	}

	public int Attribute3Max
	{
		get
		{
			return attribute3MaxValue;
		}
		set
		{
			attribute3MaxValue = value;
		}
	}

	public int Attribute4Min
	{
		get
		{
			return attribute4MinValue;
		}
		set
		{
			attribute4MinValue = value;
		}
	}

	public int Attribute4Max
	{
		get
		{
			return attribute4MaxValue;
		}
		set
		{
			attribute4MaxValue = value;
		}
	}
}
