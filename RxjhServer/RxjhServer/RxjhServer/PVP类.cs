namespace xxjhServer;

public class PVP类
{
	private int _itemId;

	private int _itemType;

	private int _itemLevel;

	public int 物品ID
	{
		get
		{
			return _itemId;
		}
		set
		{
			_itemId = value;
		}
	}

	public int 物品类型
	{
		get
		{
			return _itemType;
		}
		set
		{
			_itemType = value;
		}
	}

	public int 物品等级
	{
		get
		{
			return _itemLevel;
		}
		set
		{
			_itemLevel = value;
		}
	}
}
