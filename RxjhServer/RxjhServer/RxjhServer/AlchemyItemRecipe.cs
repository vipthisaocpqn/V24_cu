using System.Collections.Generic;

namespace xxjhServer;

// Maps alchemy recipe rows while preserving the original SQL table and column names.
// Nghiệp vụ: mô hình công thức luyện kim và nguyên liệu yêu cầu.
public class AlchemyItemRecipe
{
	public int ItemId;

	public string ItemName;

	public int ItemQuantity;

	// Nghiệp vụ: lưu danh sách nguyên liệu cần cho công thức luyện kim.
	public List<AlchemyRequiredItem> RequiredItems;
}

// wrapper tương thích cho tên kiểu legacy bị lỗi mã hóa.
public class AlchemyItemxecipe : AlchemyItemRecipe { }
