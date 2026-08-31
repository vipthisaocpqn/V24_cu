using System.Collections.Generic;

namespace xxjhServer;

// Maps alchemy recipe rows while preserving the original SQL table and column names.
public class AlchemyItemxecipe
{
	public int ItemId;

	public string ItemName;

	public int ItemQuantity;

	// Nghiệp vụ: lưu danh sách nguyên liệu cần cho công thức luyện kim.
	public List<AlchemyRequiredItem> RequiredItems;
}
