namespace xxjhServer.DbClss;

public class 假人出售物品
{
	public int Id { get; set; }

	public int ItemPid { get; set; }

	// Nghiệp vụ: lưu giá tiền mặt tối đa khi robot tạo vật phẩm bán.
	public long MaxGoldPrice { get; set; }
	// wrapper tương thích cho giá tiền mặt tối đa legacy.
	public long 金币最高 { get => MaxGoldPrice; set => MaxGoldPrice = value; }

	// Nghiệp vụ: lưu giá tiền mặt tối thiểu khi robot tạo vật phẩm bán.
	public long MinGoldPrice { get; set; }
	// wrapper tương thích cho giá tiền mặt tối thiểu legacy.
	public long 金币最低 { get => MinGoldPrice; set => MinGoldPrice = value; }

	// Nghiệp vụ: lưu giá nguyên bảo tối đa khi robot tạo vật phẩm bán.
	public int MaxGoldIngotPrice { get; set; }
	// wrapper tương thích cho giá nguyên bảo tối đa legacy.
	public int 元宝最高 { get => MaxGoldIngotPrice; set => MaxGoldIngotPrice = value; }

	// Nghiệp vụ: lưu giá nguyên bảo tối thiểu khi robot tạo vật phẩm bán.
	public int MinGoldIngotPrice { get; set; }
	// wrapper tương thích cho giá nguyên bảo tối thiểu legacy.
	public int 元宝最低 { get => MinGoldIngotPrice; set => MinGoldIngotPrice = value; }

	public int FLD_MAGIC0 { get; set; }

	public int FLD_MAGIC1 { get; set; }

	public int FLD_MAGIC2 { get; set; }

	public int FLD_MAGIC3 { get; set; }

	public int FLD_MAGIC4 { get; set; }

	// Nghiệp vụ: lưu số lượng vật phẩm tối thiểu robot được tạo.
	public int MinQuantity { get; set; }
	// wrapper tương thích cho số lượng tối thiểu legacy.
	public int 数量最小值 { get => MinQuantity; set => MinQuantity = value; }

	// Nghiệp vụ: lưu số lượng vật phẩm tối đa robot được tạo.
	public int MaxQuantity { get; set; }
	// wrapper tương thích cho số lượng tối đa legacy.
	public int 数量最大值 { get => MaxQuantity; set => MaxQuantity = value; }

	public string ItemTitle { get; set; }
}
