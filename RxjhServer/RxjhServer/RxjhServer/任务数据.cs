namespace xxjhServer;

public class 任务数据
{
	private int _questId;

	private int _questStage;

	private int _monsterId;

	private int _questItemId;

	private int _itemDropRate;

	private int _requiredQuantity;

	public int 任务ID
	{
		get
		{
			return _questId;
		}
		set
		{
			_questId = value;
		}
	}

	public int 任务阶段
	{
		get
		{
			return _questStage;
		}
		set
		{
			_questStage = value;
		}
	}

	public int 怪物ID
	{
		get
		{
			return _monsterId;
		}
		set
		{
			_monsterId = value;
		}
	}

	public int 任务物品
	{
		get
		{
			return _questItemId;
		}
		set
		{
			_questItemId = value;
		}
	}

	public int 物品爆率
	{
		get
		{
			return _itemDropRate;
		}
		set
		{
			_itemDropRate = value;
		}
	}

	public int 需要数量
	{
		get
		{
			return _requiredQuantity;
		}
		set
		{
			_requiredQuantity = value;
		}
	}
}
