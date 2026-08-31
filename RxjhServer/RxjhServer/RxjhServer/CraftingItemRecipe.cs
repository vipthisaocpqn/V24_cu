using System.Collections.Concurrent;
using System.Collections.Generic;

namespace xxjhServer;

// Maps crafting recipe rows while preserving the original SQL table and column names.
public class CraftingItemRecipe
{
	// Nghiệp vụ: lưu danh sách nguyên liệu cần cho công thức chế tạo.
	public List<CraftingRequiredItem> RequiredItems = new List<CraftingRequiredItem>();

	public int ItemId;

	public string ItemName;

	public int ItemQuantity;

	public int CraftType;

	public int CraftLevel;

	// Nghiệp vụ: lưu sinh lực cần thiết để chế tạo công thức.
	public int RequiredVitalEnergy;

	// Nghiệp vụ: lưu tỷ lệ thành công của công thức chế tạo.
	public int SuccessRate;

	// wrapper tương thích cho tên sinh lực legacy bị sai chính tả.
	public int xequiredVitalEnergy { get => RequiredVitalEnergy; set => RequiredVitalEnergy = value; }
	// wrapper tương thích cho tên tỷ lệ thành công legacy bị sai chính tả.
	public int Successxate { get => SuccessRate; set => SuccessRate = value; }

	// Nghiệp vụ: lọc các công thức chế tạo khả dụng theo loại và cấp chế tạo.
	public static ConcurrentDictionary<int, CraftingItemRecipe> GetAvailableRecipes(int craftType, int craftLevel)
	{
		ConcurrentDictionary<int, CraftingItemRecipe> concurrentDictionary = new ConcurrentDictionary<int, CraftingItemRecipe>();
		foreach (CraftingItemRecipe value in World.制作物品列表.Values)
		{
			if ((value.CraftType == craftType || value.CraftType == 4) && craftLevel >= value.CraftLevel)
			{
				concurrentDictionary.TryAdd(value.ItemId, value);
			}
		}
		return concurrentDictionary;
	}
}
