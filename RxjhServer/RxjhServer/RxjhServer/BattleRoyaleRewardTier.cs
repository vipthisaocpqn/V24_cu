namespace xxjhServer;

// Maps battle royale reward rows while preserving the original SQL table and column names.
// Nghiệp vụ: mô hình phần thưởng theo hạng battle royale.
public class BattleRoyaleRewardTier
{
	private int _ranking;

	private int _placement;

	private int _diamond;

	private int _martialHonor;

	private int _ingot;

	private string _money;

	private int _equipmentSetId;

	private string _singleItem;

	// Nghiệp vụ: lưu thứ hạng dùng để xác định phần thưởng battle royale.
	public int Ranking
	{
		get
		{
			return _ranking;
		}
		set
		{
			_ranking = value;
		}
	}

	// wrapper tương thích cho tên xếp hạng legacy bị sai chính tả.
	public int xanking { get => Ranking; set => Ranking = value; }

	public int Placement
	{
		get
		{
			return _placement;
		}
		set
		{
			_placement = value;
		}
	}

	public int Diamond
	{
		get
		{
			return _diamond;
		}
		set
		{
			_diamond = value;
		}
	}

	public int MartialHonor
	{
		get
		{
			return _martialHonor;
		}
		set
		{
			_martialHonor = value;
		}
	}

	public int Ingot
	{
		get
		{
			return _ingot;
		}
		set
		{
			_ingot = value;
		}
	}

	public string Money
	{
		get
		{
			return _money;
		}
		set
		{
			_money = value;
		}
	}

	public int EquipmentSetId
	{
		get
		{
			return _equipmentSetId;
		}
		set
		{
			_equipmentSetId = value;
		}
	}

	public string SingleItem
	{
		get
		{
			return _singleItem;
		}
		set
		{
			_singleItem = value;
		}
	}
}

// wrapper tương thích cho tên kiểu legacy bị lỗi mã hóa.
public class BattlexoyalexewardTier : BattleRoyaleRewardTier { }
