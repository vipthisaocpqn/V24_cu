namespace xxjhServer;

// Nghiệp vụ: mô tả một vật phẩm nguyên liệu bắt buộc trong công thức luyện kim.
public class AlchemyRequiredItem
{
	public int ItemId;

	public int Quantity;
}

// wrapper tương thích cho tên kiểu legacy bị sai chính tả.
public class AlchemyxequiredItem : AlchemyRequiredItem
{
}
