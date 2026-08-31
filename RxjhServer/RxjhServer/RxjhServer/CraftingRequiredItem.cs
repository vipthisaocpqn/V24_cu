namespace xxjhServer;

// Nghiệp vụ: mô tả một vật phẩm nguyên liệu bắt buộc trong công thức chế tạo.
public class CraftingRequiredItem
{
	public int ItemId;

	public int Quantity;
}

// wrapper tương thích cho tên kiểu legacy bị sai chính tả.
public class CraftingxequiredItem : CraftingRequiredItem
{
}
