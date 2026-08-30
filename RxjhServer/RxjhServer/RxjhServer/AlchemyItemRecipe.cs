using System.Collections.Generic;

namespace xxjhServer;

// Maps alchemy recipe rows while preserving the original SQL table and column names.
public class AlchemyItemxecipe
{
	public int ItemId;

	public string ItemName;

	public int ItemQuantity;

	public List<AlchemyxequiredItem> RequiredItems;
}
