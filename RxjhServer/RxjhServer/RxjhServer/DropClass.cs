using System;
using System.Collections.Generic;
using xxjhServer.DbClss;

namespace xxjhServer;

public class DropClass
{
	private int dropLevelMinValue;

	private int dropLevelMaxValue;

	private int dropItemIdValue;

	private int dropProbabilityValue;

	public int FLD_PIDNew;

	public int FLD_MAGICNew0;

	public int FLD_MAGICNew1;

	public int FLD_MAGICNew2;

	public int FLD_MAGICNew3;

	public int FLD_MAGICNew4;

	private int magicValue0;

	private int magicValue1;

	private int sunxValue;

	private int sundValue;

	private int guaranteedDropValue;

	private int magicValue2;

	private int magicValue3;

	private int magicValue4;

	private string dropNameValue;

	private int basicSoulBindingValue;

	private int intermediateSoulBindingValue;

	private int evolutionValue;

	private int itemBindingValue;

	public int _是否开启公告;

	public int _会员掉落;

	private int quantityControlValue;

	private int currentQuantityValue;

	private int maximumQuantityValue;

	private int dropRecordIdValue;

	public int NPCPID;

	public int MAPID;

	public int ID
	{
		get
		{
			return dropRecordIdValue;
		}
		set
		{
			dropRecordIdValue = value;
		}
	}

	// wrapper tương thích cho giới hạn số lượng vật phẩm rơi legacy.
	public int 数量控制
	{
		get
		{
			return QuantityControl;
		}
		set
		{
			QuantityControl = value;
		}
	}

	// wrapper tương thích cho số lượng hiện tại legacy.
	public int 当前数量
	{
		get
		{
			return CurrentQuantity;
		}
		set
		{
			CurrentQuantity = value;
		}
	}

	// wrapper tương thích cho giới hạn số lượng tối đa legacy.
	public int 最大数量
	{
		get
		{
			return MaximumQuantity;
		}
		set
		{
			MaximumQuantity = value;
		}
	}

	// wrapper tương thích cho tỷ lệ rơi thành viên legacy.
	public int 会员掉落
	{
		get
		{
			return MemberDropEnabled;
		}
		set
		{
			MemberDropEnabled = value;
		}
	}

	// wrapper tương thích cho cờ thông báo drop legacy.
	public int 是否开启公告
	{
		get
		{
			return DropNoticeEnabled;
		}
		set
		{
			DropNoticeEnabled = value;
		}
	}

	public int FLD_LEVEL1
	{
		get
		{
			return dropLevelMinValue;
		}
		set
		{
			dropLevelMinValue = value;
		}
	}

	public int FLD_LEVEL2
	{
		get
		{
			return dropLevelMaxValue;
		}
		set
		{
			dropLevelMaxValue = value;
		}
	}

	public int FLD_PID
	{
		get
		{
			return dropItemIdValue;
		}
		set
		{
			dropItemIdValue = value;
		}
	}

	public int FLD_PP
	{
		get
		{
			return dropProbabilityValue;
		}
		set
		{
			dropProbabilityValue = value;
		}
	}

	public int FLD_MAGIC0
	{
		get
		{
			return magicValue0;
		}
		set
		{
			magicValue0 = value;
		}
	}

	public int FLD_MAGIC1
	{
		get
		{
			return magicValue1;
		}
		set
		{
			magicValue1 = value;
		}
	}

	public int FLD_MAGIC2
	{
		get
		{
			return magicValue2;
		}
		set
		{
			magicValue2 = value;
		}
	}

	public int FLD_MAGIC3
	{
		get
		{
			return magicValue3;
		}
		set
		{
			magicValue3 = value;
		}
	}

	public int FLD_MAGIC4
	{
		get
		{
			return magicValue4;
		}
		set
		{
			magicValue4 = value;
		}
	}

	public string FLD_NAME
	{
		get
		{
			return dropNameValue;
		}
		set
		{
			dropNameValue = value;
		}
	}

	public int FLD_初级附魂
	{
		get
		{
			return basicSoulBindingValue;
		}
		set
		{
			basicSoulBindingValue = value;
		}
	}

	public int FLD_中级附魂
	{
		get
		{
			return intermediateSoulBindingValue;
		}
		set
		{
			intermediateSoulBindingValue = value;
		}
	}

	public int FLD_进化
	{
		get
		{
			return evolutionValue;
		}
		set
		{
			evolutionValue = value;
		}
	}

	public int FLD_绑定
	{
		get
		{
			return itemBindingValue;
		}
		set
		{
			itemBindingValue = value;
		}
	}

	public int FLD_SUNX
	{
		get
		{
			return sunxValue;
		}
		set
		{
			sunxValue = value;
		}
	}

	public int FLD_SUND
	{
		get
		{
			return sundValue;
		}
		set
		{
			sundValue = value;
		}
	}

	// wrapper tương thích cho cờ bắt buộc rơi legacy.
	public int 是否必掉
	{
		get
		{
			return GuaranteedDrop;
		}
		set
		{
			GuaranteedDrop = value;
		}
	}

	public static DropClass GetkpDrop(int level)
	{
		List<DropClass> list = new List<DropClass>();
		new List<DropClass>();
		int num = xNG.Next(1, 8000);
		foreach (DropClass item in World.BossDrop)
		{
			if (item.FLD_PP != 0 && item.FLD_PP != 0 && item.FLD_LEVEL1 <= level && item.FLD_LEVEL2 >= level && item.FLD_PP + World.TyLeRoiDo / 6 >= num)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		int index = xNG.Next(0, list.Count);
		return list[index];
	}

	// Kiểm tra điều kiện quái tinh anh bắt buộc rơi vật phẩm.
	public static bool MustDropEliteItem(int mapId, int monsterId)
	{
		bool result = false;
		try
		{
			if (World.Drop_GS.Count == 0)
			{
				return result;
			}
			foreach (DropClass drop_G in World.Drop_GS)
			{
				if (drop_G.GuaranteedDrop == 1 && mapId == drop_G.MAPID && monsterId == drop_G.NPCPID)
				{
					result = true;
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(0, "boss必掉错误" + ex);
		}
		return result;
	}

	// Lấy cấu hình vật phẩm do quái tinh anh đang sở hữu.
	public static DropClass GetEliteMonsterDrop(int mapId, int monsterId)
	{
		try
		{
			foreach (DropClass drop_G in World.Drop_GS)
			{
				if (drop_G.GuaranteedDrop == 1 && mapId == drop_G.MAPID && monsterId == drop_G.NPCPID)
				{
					return new DropClass
					{
						FLD_NAME = drop_G.FLD_NAME,
						FLD_PID = drop_G.FLD_PID
					};
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	// wrapper tương thích cho API kiểm tra drop bắt buộc của boss legacy.
	public static bool boss必掉(int mapId, int monsterId)
	{
		bool result = false;
		try
		{
			if (World.BossDrop.Count == 0)
			{
				return result;
			}
			foreach (DropClass item in World.BossDrop)
			{
				if (item.GuaranteedDrop == 1 && mapId == item.MAPID && monsterId == item.NPCPID)
				{
					result = true;
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(0, "boss必掉错误" + ex);
		}
		return result;
	}

	// Lấy cấu hình vật phẩm do BOSS đang sở hữu.
	public static DropClass GetBossDrop(int mapId, int monsterId)
	{
		int 地图2 = mapId; int 怪物2 = monsterId;
		try
		{
			foreach (DropClass item in World.BossDrop)
			{
				if (item.GuaranteedDrop == 1 && 地图2 == item.MAPID && 怪物2 == item.NPCPID)
				{
					return new DropClass
					{
						FLD_NAME = item.FLD_NAME,
						FLD_PID = item.FLD_PID
					};
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static List<DropClass> GetBossDrop(Players player, int level, int mapIdInput, int monsterIdInput)
	{
		try
		{
			List<DropClass> list = new List<DropClass>();
			List<DropClass> list2 = new List<DropClass>();
			int num = 0;
			foreach (DropClass item in World.BossDrop)
			{
				if ((item.MAPID != 0 && mapIdInput != item.MAPID) || (item.NPCPID != 0 && monsterIdInput != item.NPCPID) || item.FLD_PP == 0 || item.FLD_LEVEL1 > level || item.FLD_LEVEL2 < level)
				{
					continue;
				}
				if (item.MemberDropEnabled == 1)
				{
					if (player.HasGoldTalisman())
					{
						list.Add(item);
						num += item.FLD_PP;
					}
				}
				else if (item.MemberDropEnabled == 2)
				{
					if (player.FLD_VIP == 1)
					{
						list.Add(item);
						num += item.FLD_PP;
					}
				}
				else
				{
					list.Add(item);
					num += item.FLD_PP;
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			int num2 = xNG.Next(World.BOSS掉落物品数量下限, World.BOSS掉落物品数量上限);
			int num3 = 0;
			int num4 = xNG.Next(1, num);
			for (int i = 0; i < num2; i++)
			{
				foreach (DropClass item2 in list)
				{
					num3 += item2.FLD_PP;
					if (num3 >= num4)
					{
						list2.Add(item2);
						break;
					}
				}
			}
			return (list2.Count == 0) ? null : list2;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "BOSS掉落出错level[" + level + "]" + ex.Message);
			return null;
		}
	}

	public static List<DropClass> GetGSDrop(Players player, int level, int mapIdInput, int monsterIdInput, int num)
	{
		try
		{
			List<DropClass> list = new List<DropClass>();
			List<DropClass> list2 = new List<DropClass>();
			Random random = new Random(DateTime.Now.Millisecond);
			foreach (DropClass drop_G in World.Drop_GS)
			{
				if ((drop_G.MAPID != 0 && mapIdInput != drop_G.MAPID) || (drop_G.NPCPID != 0 && monsterIdInput != drop_G.NPCPID) || drop_G.FLD_PP == 0 || drop_G.FLD_LEVEL1 > level || drop_G.FLD_LEVEL2 < level)
				{
					continue;
				}
				if (drop_G.MemberDropEnabled == 1)
				{
					if (player.HasGoldTalisman())
					{
						list.Add(drop_G);
						num += drop_G.FLD_PP;
					}
				}
				else if (drop_G.MemberDropEnabled == 2)
				{
					if (player.FLD_VIP == 1)
					{
						list.Add(drop_G);
						num += drop_G.FLD_PP;
					}
				}
				else
				{
					list.Add(drop_G);
					num += drop_G.FLD_PP;
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			int num2 = random.Next(1, 2);
			int num3 = 0;
			foreach (DropClass item in list)
			{
				DropClass dropClass = item;
				if (num3 >= num2)
				{
					break;
				}
				list2.Add(list[xNG.Next(0, list.Count - 1)]);
				num3++;
			}
			return (list2.Count == 0) ? null : list2;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "高手怪掉落出错level[" + level + "]" + ex.Message);
			return null;
		}
	}

	public static DropClass GetDrop(Players player, int level, int mapIdInput, int monsterIdInput)
	{
		try
		{
			List<DropClass> list = new List<DropClass>();
			int num = 0;
			foreach (DropClass item in World.Drop)
			{
				if ((item.MAPID != 0 && mapIdInput != item.MAPID) || (item.NPCPID != 0 && monsterIdInput != item.NPCPID) || item.FLD_PP == 0 || item.FLD_LEVEL1 > level || item.FLD_LEVEL2 < level)
				{
					continue;
				}
				if (item.MemberDropEnabled == 1)
				{
					if (player.HasGoldTalisman())
					{
						list.Add(item);
						num += item.FLD_PP;
					}
				}
				else if (item.MemberDropEnabled == 2)
				{
					if (player.FLD_VIP == 1)
					{
						list.Add(item);
						num += item.FLD_PP;
					}
				}
				else
				{
					list.Add(item);
					num += item.FLD_PP;
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			int num2 = xNG.Next(1, num);
			int num3 = 0;
			foreach (DropClass item2 in list)
			{
				num3 += item2.FLD_PP;
				if (num3 < num2)
				{
					continue;
				}
				if (item2.QuantityControl == 1)
				{
					if (item2.CurrentQuantity >= item2.MaximumQuantity)
					{
						return null;
					}
					item2.CurrentQuantity++;
					xxjhClass.SaveNormalDropRate(item2);
					return item2;
				}
				return item2;
			}
			return null;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "普通怪掉落出错level[" + level + "]" + ex.Message);
			return null;
		}
	}

	// Nghiệp vụ: giới hạn số lượng vật phẩm rơi theo cấu hình drop.
	public int QuantityControl { get => quantityControlValue; set => quantityControlValue = value; }
	// Nghiệp vụ: số lượng vật phẩm hiện đã rơi trong chu kỳ.
	public int CurrentQuantity { get => currentQuantityValue; set => currentQuantityValue = value; }
	// Nghiệp vụ: số lượng vật phẩm tối đa được phép rơi.
	public int MaximumQuantity { get => maximumQuantityValue; set => maximumQuantityValue = value; }
	// Nghiệp vụ: cờ drop dành cho người chơi thành viên.
	public int MemberDropEnabled { get => _会员掉落; set => _会员掉落 = value; }
	// Nghiệp vụ: cờ bật thông báo khi vật phẩm được drop.
	public int DropNoticeEnabled { get => _是否开启公告; set => _是否开启公告 = value; }
	// Nghiệp vụ: cờ vật phẩm bắt buộc phải rơi từ quái.
	public int GuaranteedDrop { get => guaranteedDropValue; set => guaranteedDropValue = value; }
	// Nghiệp vụ: giá trị liên kết hồn sơ cấp của vật phẩm drop.
	public int BasicSoulBinding { get => basicSoulBindingValue; set => basicSoulBindingValue = value; }
	// Nghiệp vụ: giá trị liên kết hồn trung cấp của vật phẩm drop.
	public int IntermediateSoulBinding { get => intermediateSoulBindingValue; set => intermediateSoulBindingValue = value; }
	// Nghiệp vụ: cờ tiến hóa của vật phẩm drop.
	public int EvolutionEnabled { get => evolutionValue; set => evolutionValue = value; }
	// Nghiệp vụ: cờ liên kết vật phẩm drop với nhân vật.
	public int ItemBindingEnabled { get => itemBindingValue; set => itemBindingValue = value; }
	// Nghiệp vụ: mã thuộc tính phụ SUNX của vật phẩm drop.
	public int SunxValue { get => sunxValue; set => sunxValue = value; }
	// Nghiệp vụ: mã thuộc tính phụ SUND của vật phẩm drop.
	public int SundValue { get => sundValue; set => sundValue = value; }

	// wrapper tương thích cho kiểm tra drop bắt buộc.
	// wrapper tương thích cho API kiểm tra drop bắt buộc quái tinh anh legacy.
	public static bool 高手必掉(int mapId, int targetMonsterId) => MustDropEliteItem(mapId, targetMonsterId);
	// wrapper tương thích cho lấy drop quái tinh anh.
	public static DropClass 获得高手怪持有物品(int mapId, int targetMonsterId) => GetEliteMonsterDrop(mapId, targetMonsterId);
	// wrapper tương thích cho lấy drop BOSS.
	public static DropClass 获得BOSS持有物品(int mapId, int monsterId) => GetBossDrop(mapId, monsterId);
}
