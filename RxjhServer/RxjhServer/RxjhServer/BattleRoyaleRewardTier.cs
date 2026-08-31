namespace xxjhServer;

// Maps battle royale reward rows while preserving the original SQL table and column names.
// Nghiệp vụ: mô hình phần thưởng theo hạng battle royale.
public class BattleRoyaleRewardTier
{
	private int rankingValue;

	private int placementValue;

	private int diamondValue;

	private int martialHonorValue;

	private int ingotValue;

	private string moneyValue;

	private int equipmentSetIdValue;

	private string singleItemValue;

	// Nghiệp vụ: lưu thứ hạng dùng để xác định phần thưởng battle royale.
	public int Ranking
	{
		get
		{
			return rankingValue;
		}
		set
		{
			rankingValue = value;
		}
	}

	// wrapper tương thích cho tên xếp hạng legacy bị sai chính tả.
	public int xanking { get => Ranking; set => Ranking = value; }

	public int Placement
	{
		get
		{
			return placementValue;
		}
		set
		{
			placementValue = value;
		}
	}

	public int Diamond
	{
		get
		{
			return diamondValue;
		}
		set
		{
			diamondValue = value;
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
}

// wrapper tương thích cho tên kiểu legacy bị lỗi mã hóa.
public class BattlexoyalexewardTier : BattleRoyaleRewardTier { }
