using System;
using System.Collections.Concurrent;
using xxjhServer.HelperTools;
using xxjhServer.Network;

namespace xxjhServer;

public class LoaiVatPham : IDisposable
{
	public bool 锁定;

	private bool _itemBound;

	private int _itemSlot;

	private byte[] _itemBytes;

	private Itimesx _attribute1;

	private Itimesx _attribute2;

	private Itimesx _attribute3;

	private Itimesx _attribute4;

	public ConcurrentDictionary<int, 热血石加成> 物品属性_热血石加成;

	private int _itemDefense;

	private int _itemSkillEvasion;

	private int _itemSkillAccuracy;

	private int _itemPlayerCombatPower;

	private int _itemHiddenHealth;

	private int _itemHiddenAttack;

	private int _itemHiddenDefense;

	private int _itemHiddenCombatPower;

	private int _itemHiddenExperience;

	private int _itemWeightIncrease;

	private int _itemMonsterDefense;

	private int _itemQiIncrease;

	private int _itemMonsterAttack;

	private int _enhancementLockedQigong;

	private int _itemSoulBindingAwakeningBonus;

	private int _precedingItemAttack;

	private int _itemTrailingAttack;

	private int _itemAttributeQiIncrease;

	private int _itemAttributeEnhancementType;

	private int _itemAttributeEnhancement;

	private int _itemAttributeStageType;

	private int _itemAttributeStageCount;

	private int _itemAttributeAttackIncrease;

	private int _itemAttributeDefenseIncrease;

	private int _itemAttributeHealthIncrease;

	private int _itemAttributeQiRecoveryIncrease;

	private int _itemAttributeInnerPowerIncrease;

	private int _itemAttributeAccuracyIncrease;

	private int _itemAttributeEvasionIncrease;

	private int _itemAttributeSkillAttack;

	private double _itemAttributeMonsterDamage;

	private double _hiddenAttributeAttackPercentIncrease;

	private double _hiddenAttributeDefensePercentIncrease;

	private double _itemPlayerCombatPowerPercent;

	private double _itemAttributeAttackPercentReduction;

	private double _itemAttributeDefensePercentReduction;

	private double _itemAttributeAccuracyPercentIncrease;

	private double _itemAttributeEvasionPercentIncrease;

	private double _itemAttributeInitialRageProbabilityPercent;

	private int _itemAttributeRageIncrease;

	private int _itemAttributeAllQigongLevelIncrease;

	private int _hiddenAttributeAllQigongLevelIncrease;

	private int _itemAttributeUpgradeSuccessRate;

	private int _itemAttributeAdditionalDamage;

	private int _itemAttributeDamageReduction;

	private double _itemAttributePoisonChancePercent;

	private double _itemAttributeAdditionalEnhancement;

	private int _itemAttributeSkillDefenseIncrease;

	private int _itemAttributeMoneyGainIncrease;

	private int _itemAttributeDeathExperienceLossReduction;

	private int _itemAttributeExperienceGainIncrease;

	private int _FLD_xESIDE2;

	private int _FLD_DEAL_LOCK;

	public int _FLD_LEVEL;

    // Nghiệp vụ: lấy giới tính áp dụng cho điều kiện vật phẩm.
    public int GetGender()
    {
        ItmeClass gender;
        if (World.Itme.TryGetValue(BitConverter.ToInt32(物品_byte, 0), out gender))
        {
            if (gender.FLD_SEX != 0)
            {
                return gender.FLD_SEX;
            }
            else
            {
                return 0;
            }
        }
        return 0;
    }

    public bool 物品绑定
	{
		get
		{
			try
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(物品_byte, 76, array, 0, 1);
				return BitConverter.ToInt16(array, 0) != 0;
			}
			catch (Exception)
			{
				return false;
			}
		}
		set
		{
			_itemBound = value;
		}
	}

	// Trả về global ID của vật phẩm từ vùng byte dữ liệu item.
	public long GlobalItemId => BitConverter.ToInt64(ItemBytes, 0);

	// Trả về ID vật phẩm từ vùng byte dữ liệu item.
	public long ItemId => BitConverter.ToInt32(ItemBytes, 8);

	// wrapper tương thích cho API legacy đọc global ID vật phẩm.
	public long Get物品全局ID => GlobalItemId;

	// wrapper tương thích cho API legacy đọc ID vật phẩm.
	public long Get物品ID => ItemId;

	public int FLD_Intrgration
	{
		get
		{
			try
			{
				if (ItemId != 0)
				{
					return World.Itme[(int)ItemId].FLD_INTEGxATION;
				}
			}
			catch
			{
			}
			return 0;
		}
	}

	// Trả về số lượng vật phẩm đang được lưu trong packet item.
	public int ItemQuantity => BitConverter.ToInt32(ItemBytes, 12);

	// wrapper tương thích cho API legacy đọc số lượng vật phẩm.
	public int Get物品数量 => ItemQuantity;

	public int 物品位置
	{
		get
		{
			return _itemSlot;
		}
		set
		{
			_itemSlot = value;
		}
	}

	// Trả về loại vật phẩm phục vụ các nghiệp vụ inventory.
	public int ItemType => GetItemType();

	// wrapper tương thích cho API legacy đọc loại vật phẩm.
	public int 物品类型 => ItemType;

	// Trả về trọng lượng của một đơn vị vật phẩm.
	public int SingleItemWeight => GetSingleItemWeight();

	// wrapper tương thích cho API legacy đọc trọng lượng đơn vị.
	public int 物品单个重量 => SingleItemWeight;

	// Trả về tổng trọng lượng vật phẩm theo số lượng hiện tại.
	public int ItemWeight => GetItemWeight();

	// wrapper tương thích cho API legacy đọc tổng trọng lượng.
	public int 物品总重量 => ItemWeight;

	// Truy cập vùng byte lưu trạng thái và payload nội bộ của vật phẩm.
	public byte[] ItemBytes
	{
		get
		{
			return _itemBytes;
		}
		set
		{
			锁定 = false;
			_itemBytes = value;
		}
	}

	public byte[] 物品数量
	{
		get
		{
			return GetItemQuantity();
		}
		set
		{
			SetItemQuantity(value);
		}
	}

	public byte[] 物品ID => 得到物品ID();

	public byte[] 物品全局ID => 得到全局ID();

	public byte[] 物品属性 => 得到物品属性();

	public Itimesx 属性1
	{
		get
		{
			byte[] dst = new byte[4];
			Buffer.BlockCopy(物品_byte, 20, dst, 0, 4);
			属性1 = new Itimesx(dst);
			return _attribute1;
		}
		set
		{
			_attribute1 = value;
		}
	}

	public Itimesx 属性2
	{
		get
		{
			byte[] dst = new byte[4];
			Buffer.BlockCopy(物品_byte, 24, dst, 0, 4);
			属性2 = new Itimesx(dst);
			return _attribute2;
		}
		set
		{
			_attribute2 = value;
		}
	}

	public Itimesx 属性3
	{
		get
		{
			byte[] dst = new byte[4];
			Buffer.BlockCopy(物品_byte, 28, dst, 0, 4);
			属性3 = new Itimesx(dst);
			return _attribute3;
		}
		set
		{
			_attribute3 = value;
		}
	}

	public Itimesx 属性4
	{
		get
		{
			byte[] dst = new byte[4];
			Buffer.BlockCopy(物品_byte, 32, dst, 0, 4);
			属性4 = new Itimesx(dst);
			return _attribute4;
		}
		set
		{
			_attribute4 = value;
		}
	}

	public int 物品防御力
	{
		get
		{
			return _itemDefense;
		}
		set
		{
			_itemDefense = value;
		}
	}

	public int 物品武功回避
	{
		get
		{
			return _itemSkillEvasion;
		}
		set
		{
			_itemSkillEvasion = value;
		}
	}

	public int 物品武功命中
	{
		get
		{
			return _itemSkillAccuracy;
		}
		set
		{
			_itemSkillAccuracy = value;
		}
	}

	public int 物品隐藏生命
	{
		get
		{
			return _itemHiddenHealth;
		}
		set
		{
			_itemHiddenHealth = value;
		}
	}

	public int 物品隐藏攻击
	{
		get
		{
			return _itemHiddenAttack;
		}
		set
		{
			_itemHiddenAttack = value;
		}
	}

	public int 物品对人战斗力
	{
		get
		{
			return _itemPlayerCombatPower;
		}
		set
		{
			_itemPlayerCombatPower = value;
		}
	}

	public int 物品隐藏战力
	{
		get
		{
			return _itemHiddenCombatPower;
		}
		set
		{
			_itemHiddenCombatPower = value;
		}
	}

	public int 物品隐藏防御
	{
		get
		{
			return _itemHiddenDefense;
		}
		set
		{
			_itemHiddenDefense = value;
		}
	}

	public int 物品隐藏经验
	{
		get
		{
			return _itemHiddenExperience;
		}
		set
		{
			_itemHiddenExperience = value;
		}
	}

	public int 物品增加负重
	{
		get
		{
			return _itemWeightIncrease;
		}
		set
		{
			_itemWeightIncrease = value;
		}
	}

	public int 物品对怪防御力
	{
		get
		{
			return _itemMonsterDefense;
		}
		set
		{
			_itemMonsterDefense = value;
		}
	}

	public int 物品增加罡气
	{
		get
		{
			return _itemQiIncrease;
		}
		set
		{
			_itemQiIncrease = value;
		}
	}

	public int 物品对怪攻击力
	{
		get
		{
			return _itemMonsterAttack;
		}
		set
		{
			_itemMonsterAttack = value;
		}
	}

	public int 强化锁定气功
	{
		get
		{
			return _enhancementLockedQigong;
		}
		set
		{
			_enhancementLockedQigong = value;
		}
	}

	public int 物品_中级附魂_追加_觉醒
	{
		get
		{
			return _itemSoulBindingAwakeningBonus;
		}
		set
		{
			_itemSoulBindingAwakeningBonus = value;
		}
	}

	public int SucTanCongCuaVatPhamTruoc
	{
		get
		{
			return _precedingItemAttack;
		}
		set
		{
			_precedingItemAttack = value;
		}
	}

	public int SucTanCongCuaVatPhamSau
	{
		get
		{
			return _itemTrailingAttack;
		}
		set
		{
			_itemTrailingAttack = value;
		}
	}

	public int 物品属性_障力增加
	{
		get
		{
			return _itemAttributeQiIncrease;
		}
		set
		{
			_itemAttributeQiIncrease = value;
		}
	}

	public int 物品属性强类型
	{
		get
		{
			return _itemAttributeEnhancementType;
		}
		set
		{
			_itemAttributeEnhancementType = value;
		}
	}

	public int 物品属性强
	{
		get
		{
			return _itemAttributeEnhancement;
		}
		set
		{
			_itemAttributeEnhancement = value;
		}
	}

	public int 物品属性阶段类型
	{
		get
		{
			return _itemAttributeStageType;
		}
		set
		{
			_itemAttributeStageType = value;
		}
	}

	public int 物品属性阶段数
	{
		get
		{
			return _itemAttributeStageCount;
		}
		set
		{
			_itemAttributeStageCount = value;
		}
	}

	public int 物品属性_攻击力增加
	{
		get
		{
			return _itemAttributeAttackIncrease;
		}
		set
		{
			_itemAttributeAttackIncrease = value;
		}
	}

	public int 物品属性_防御力增加
	{
		get
		{
			return _itemAttributeDefenseIncrease;
		}
		set
		{
			_itemAttributeDefenseIncrease = value;
		}
	}

	public int 物品属性_生命力增加
	{
		get
		{
			return _itemAttributeHealthIncrease;
		}
		set
		{
			_itemAttributeHealthIncrease = value;
		}
	}

	public int 物品属性_障力恢复量增加
	{
		get
		{
			return _itemAttributeQiRecoveryIncrease;
		}
		set
		{
			_itemAttributeQiRecoveryIncrease = value;
		}
	}

	public int 物品属性_内功力增加
	{
		get
		{
			return _itemAttributeInnerPowerIncrease;
		}
		set
		{
			_itemAttributeInnerPowerIncrease = value;
		}
	}

	public int 物品属性_命中率增加
	{
		get
		{
			return _itemAttributeAccuracyIncrease;
		}
		set
		{
			_itemAttributeAccuracyIncrease = value;
		}
	}

	public int 物品属性_回避率增加
	{
		get
		{
			return _itemAttributeEvasionIncrease;
		}
		set
		{
			_itemAttributeEvasionIncrease = value;
		}
	}

	public int 物品属性_武功攻击力
	{
		get
		{
			return _itemAttributeSkillAttack;
		}
		set
		{
			_itemAttributeSkillAttack = value;
		}
	}

	public double 物品属性_降低百分比攻击
	{
		get
		{
			return _itemAttributeAttackPercentReduction;
		}
		set
		{
			_itemAttributeAttackPercentReduction = value;
		}
	}

	public double 物品属性_降低百分比防御
	{
		get
		{
			return _itemAttributeDefensePercentReduction;
		}
		set
		{
			_itemAttributeDefensePercentReduction = value;
		}
	}

	public double 隐藏属性_增加百分比攻击
	{
		get
		{
			return _hiddenAttributeAttackPercentIncrease;
		}
		set
		{
			_hiddenAttributeAttackPercentIncrease = value;
		}
	}

	public double 隐藏属性_增加百分比防御
	{
		get
		{
			return _hiddenAttributeDefensePercentIncrease;
		}
		set
		{
			_hiddenAttributeDefensePercentIncrease = value;
		}
	}

	public double 物品对人战斗力百分比
	{
		get
		{
			return _itemPlayerCombatPowerPercent;
		}
		set
		{
			_itemPlayerCombatPowerPercent = value;
		}
	}

	public double 物品属性_对怪伤害
	{
		get
		{
			return _itemAttributeMonsterDamage;
		}
		set
		{
			_itemAttributeMonsterDamage = value;
		}
	}

	public double 物品属性_增加百分比命中
	{
		get
		{
			return _itemAttributeAccuracyPercentIncrease;
		}
		set
		{
			_itemAttributeAccuracyPercentIncrease = value;
		}
	}

	public double 物品属性_增加百分比回避
	{
		get
		{
			return _itemAttributeEvasionPercentIncrease;
		}
		set
		{
			_itemAttributeEvasionPercentIncrease = value;
		}
	}

	public double 物品属性_初始化愤怒概率百分比
	{
		get
		{
			return _itemAttributeInitialRageProbabilityPercent;
		}
		set
		{
			_itemAttributeInitialRageProbabilityPercent = value;
		}
	}

	public int 物品属性_愤怒值增加
	{
		get
		{
			return _itemAttributeRageIncrease;
		}
		set
		{
			_itemAttributeRageIncrease = value;
		}
	}

	public int 物品属性_全部气功等级增加
	{
		get
		{
			return _itemAttributeAllQigongLevelIncrease;
		}
		set
		{
			_itemAttributeAllQigongLevelIncrease = value;
		}
	}

	public int 隐藏属性_全部气功等级增加
	{
		get
		{
			return _hiddenAttributeAllQigongLevelIncrease;
		}
		set
		{
			_hiddenAttributeAllQigongLevelIncrease = value;
		}
	}

	public int 物品属性_升级成功率
	{
		get
		{
			return _itemAttributeUpgradeSuccessRate;
		}
		set
		{
			_itemAttributeUpgradeSuccessRate = value;
		}
	}

	public int 物品属性_追加伤害值
	{
		get
		{
			return _itemAttributeAdditionalDamage;
		}
		set
		{
			_itemAttributeAdditionalDamage = value;
		}
	}

	public int 物品属性_降低伤害值
	{
		get
		{
			return _itemAttributeDamageReduction;
		}
		set
		{
			_itemAttributeDamageReduction = value;
		}
	}

	public double 物品属性_追加中毒几率百分比
	{
		get
		{
			return _itemAttributePoisonChancePercent;
		}
		set
		{
			_itemAttributePoisonChancePercent = value;
		}
	}

	public double 物品属性_追加强化
	{
		get
		{
			return _itemAttributeAdditionalEnhancement;
		}
		set
		{
			_itemAttributeAdditionalEnhancement = value;
		}
	}

	public int 物品属性_武功防御力增加
	{
		get
		{
			return _itemAttributeSkillDefenseIncrease;
		}
		set
		{
			_itemAttributeSkillDefenseIncrease = value;
		}
	}

	public int 物品属性_获得金钱增加
	{
		get
		{
			return _itemAttributeMoneyGainIncrease;
		}
		set
		{
			_itemAttributeMoneyGainIncrease = value;
		}
	}

	public int 物品属性_死亡损失经验减少
	{
		get
		{
			return _itemAttributeDeathExperienceLossReduction;
		}
		set
		{
			_itemAttributeDeathExperienceLossReduction = value;
		}
	}

	public int 物品属性_经验获得增加
	{
		get
		{
			return _itemAttributeExperienceGainIncrease;
		}
		set
		{
			_itemAttributeExperienceGainIncrease = value;
		}
	}

	public int FLD_LEVEL
	{
		get
		{
			return _FLD_LEVEL;
		}
		set
		{
			_FLD_LEVEL = value;
		}
	}

	public int FLD_xESIDE2
	{
		get
		{
			return _FLD_xESIDE2;
		}
		set
		{
			_FLD_xESIDE2 = value;
		}
	}

	public int FLD_DEAL_LOCK
	{
		get
		{
			return _FLD_DEAL_LOCK;
		}
		set
		{
			_FLD_DEAL_LOCK = value;
		}
	}

	public int FLD_MAGIC0
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 16, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 16, 4);
		}
	}

	public int FLD_强化类型
	{
		get
		{
			int fLD_MAGIC = FLD_MAGIC0;
			if (fLD_MAGIC <= 0)
			{
				return 0;
			}
			string text = fLD_MAGIC.ToString();
			return int.Parse(text.Substring(text.Length - 8, 1));
		}
	}

	public int FLD_强化数量
	{
		get
		{
			int fLD_MAGIC = FLD_MAGIC0;
			if (fLD_MAGIC <= 0)
			{
				return 0;
			}
			string text = fLD_MAGIC.ToString();
			return int.Parse(text.Substring(text.Length - 2, 2));
		}
	}

	public int FLD_属性类型
	{
		get
		{
			int fLD_MAGIC = FLD_MAGIC0;
			if (fLD_MAGIC <= 0 || fLD_MAGIC <= 1000000000)
			{
				return 0;
			}
			string text = fLD_MAGIC.ToString();
			return int.Parse(text.Substring(text.Length - 4, 1));
		}
	}

	public int FLD_属性数量
	{
		get
		{
			int fLD_MAGIC = FLD_MAGIC0;
			if (fLD_MAGIC <= 0 || fLD_MAGIC <= 1000000000)
			{
				return 0;
			}
			string text = fLD_MAGIC.ToString();
			return int.Parse(text.Substring(text.Length - 3, 1));
		}
	}

	public int FLD_MAGIC1
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 20, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 20, 4);
		}
	}

	public int FLD_MAGIC2
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 24, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 24, 4);
		}
	}

	public int FLD_MAGIC3
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 28, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 28, 4);
		}
	}

	public int FLD_MAGIC4
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 32, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 32, 4);
		}
	}

	public int FLD_FJ_MAGIC0
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(物品_byte, 36, array, 0, 2);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 36, 2);
		}
	}

	public int FLD_FJ_MAGIC1
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(物品_byte, 38, array, 0, 2);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 38, 2);
		}
	}

	public int FLD_FJ_中级附魂
	{
		get
		{
			try
			{
				byte[] array = new byte[2];
				Buffer.BlockCopy(物品_byte, 40, array, 0, 2);
				return BitConverter.ToInt16(array, 0);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "FLD_FJ_中级附魂   Get出错：   [" + 得到物品string() + "]" + ex);
				return 0;
			}
		}
		set
		{
			try
			{
				if (value > 0)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(1), 0, 物品_byte, 38, 2);
				}
				else if (value == 0)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(0), 0, 物品_byte, 38, 2);
				}
				Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 40, 2);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "FLD_FJ_中级附魂   Set出错：   [" + 得到物品string() + "]" + ex);
			}
		}
	}

	public int FLD_FJ_MAGIC2
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(物品_byte, 42, array, 0, 2);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 42, 2);
		}
	}

	public int FLD_FJ_MAGIC3
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(物品_byte, 44, array, 0, 2);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 44, 2);
		}
	}

	public int FLD_FJ_MAGIC4
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(物品_byte, 46, array, 0, 2);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 46, 2);
		}
	}

	public int FLD_FJ_MAGIC5
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(物品_byte, 48, array, 0, 2);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 48, 2);
		}
	}

	public int FLD_JSSJ
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 56, array, 0, 4);
			DateTime dateTime = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(BitConverter.ToInt32(array, 0));
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 56, 4);
		}
	}

	public int FLD_KSSJ
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 52, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 52, 4);
		}
	}

	public int FLD_道具锁时间
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 72, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 72, 4);
		}
	}

	public int FLD_FJ_觉醒
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 62, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 62, 4);
		}
	}

	public int FLD_FJ_NJ
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(物品_byte, 60, array, 0, 2);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 60, 2);
		}
	}

	public int FLD_FJ_进化
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 68, array, 0, 2);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 68, 2);
		}
	}

	public int FLD_FJ_四神之力
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(物品_byte, 71, array, 0, 1);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 71, 1);
		}
	}

	// Nghiệp vụ: lấy mức cộng khí công đơn từ Huyết Thạch của item.
	// Nghiệp vụ: tra cứu bonus khí công đơn từ huyết thạch.
	public int GetSingleQiGongBonusFromBloodstone(int qigongId)
	{
		foreach (热血石加成 value in 物品属性_热血石加成.Values)
		{
			if (value.气功ID == qigongId)
			{
				return value.加成值;
			}
		}
		return 0;
	}

	// wrapper tương thích cho API legacy truy cập vùng byte vật phẩm.
	public byte[] 物品_byte
	{
		get => ItemBytes;
		set => ItemBytes = value;
	}

	// wrapper tương thích cho API lấy bonus khí công Huyết Thạch legacy.
	public int 得到装备热血石单气功加成值(int qigongId) => GetSingleQiGongBonusFromBloodstone(qigongId);

	// Nghiệp vụ: đọc vị trí lưu trữ của item.
	public int ItemPosition { get => 物品位置; set => 物品位置 = value; }
	// Nghiệp vụ: đọc tổng trọng lượng item.
	public int TotalItemWeight => 物品总重量;
	// Nghiệp vụ: truy xuất byte số lượng dùng khi ghi item.
	public byte[] ItemQuantityBytes { get => 物品数量; set => 物品数量 = value; }
	// Nghiệp vụ: tạo dữ liệu thuộc tính item theo định dạng game.
	public byte[] ItemAttributes => 物品属性;
	// Nghiệp vụ: đọc chỉ số phòng thủ vật phẩm.
	public int ItemDefense { get => 物品防御力; set => 物品防御力 = value; }
	// Nghiệp vụ: đọc chỉ số né võ công của vật phẩm.
	public int ItemSkillDodge { get => 物品武功回避; set => 物品武功回避 = value; }
	// Nghiệp vụ: đọc chỉ số chính xác võ công của vật phẩm.
	public int ItemSkillAccuracy { get => 物品武功命中; set => 物品武功命中 = value; }
	// Nghiệp vụ: đọc sinh lực ẩn cộng từ vật phẩm.
	public int HiddenHealth { get => 物品隐藏生命; set => 物品隐藏生命 = value; }
	// Nghiệp vụ: đọc sức tấn công ẩn cộng từ vật phẩm.
	public int HiddenAttack { get => 物品隐藏攻击; set => 物品隐藏攻击 = value; }
	// Nghiệp vụ: đọc chiến lực đối nhân của vật phẩm.
	public int PlayerCombatPower { get => 物品对人战斗力; set => 物品对人战斗力 = value; }
	// Nghiệp vụ: đọc chiến lực ẩn của vật phẩm.
	public int HiddenCombatPower { get => 物品隐藏战力; set => 物品隐藏战力 = value; }
	// Nghiệp vụ: đọc phòng thủ ẩn của vật phẩm.
	public int HiddenDefense { get => 物品隐藏防御; set => 物品隐藏防御 = value; }
	// Nghiệp vụ: đọc kinh nghiệm ẩn cộng từ vật phẩm.
	public int HiddenExperience { get => 物品隐藏经验; set => 物品隐藏经验 = value; }
	// Nghiệp vụ: đọc trọng lượng cộng thêm của vật phẩm.
	public int AddedWeight { get => 物品增加负重; set => 物品增加负重 = value; }

	// Nghiệp vụ: đọc phòng thủ của item khi đối đầu quái vật.
	public int MonsterDefense { get => 物品对怪防御力; set => 物品对怪防御力 = value; }
	// Nghiệp vụ: đọc lượng cương khí cộng thêm từ item.
	public int AddedGangQi { get => 物品增加罡气; set => 物品增加罡气 = value; }
	// Nghiệp vụ: đọc sức tấn công của item khi đối đầu quái vật.
	public int MonsterAttack { get => 物品对怪攻击力; set => 物品对怪攻击力 = value; }
	// Nghiệp vụ: đọc trạng thái khóa khí công khi cường hóa.
	public int QiGongLockState { get => 强化锁定气功; set => 强化锁定气功 = value; }
	// Nghiệp vụ: đọc lượng chướng lực cơ bản do thuộc tính item cung cấp.
	public int BarrierPowerBonus { get => 物品属性_障力增加; set => 物品属性_障力增加 = value; }
	// Nghiệp vụ: đọc loại thuộc tính cường hóa của item.
	public int EnhancementAttributeType { get => 物品属性强类型; set => 物品属性强类型 = value; }
	// Nghiệp vụ: đọc cấp độ cường hóa của item.
	public int EnhancementLevel { get => 物品属性强; set => 物品属性强 = value; }
	// Nghiệp vụ: đọc loại giai đoạn thuộc tính item.
	public int AttributeStageType { get => 物品属性阶段类型; set => 物品属性阶段类型 = value; }
	// Nghiệp vụ: đọc số giai đoạn thuộc tính item.
	public int AttributeStageCount { get => 物品属性阶段数; set => 物品属性阶段数 = value; }
	// Nghiệp vụ: đọc công vật lý cộng thêm từ thuộc tính item.
	public int AttributeAttackBonus { get => 物品属性_攻击力增加; set => 物品属性_攻击力增加 = value; }
	// Nghiệp vụ: đọc thủ vật lý cộng thêm từ thuộc tính item.
	public int AttributeDefenseBonus { get => 物品属性_防御力增加; set => 物品属性_防御力增加 = value; }
	// Nghiệp vụ: đọc sinh lực cộng thêm từ thuộc tính item.
	public int AttributeHealthBonus { get => 物品属性_生命力增加; set => 物品属性_生命力增加 = value; }
	// Nghiệp vụ: đọc lượng hồi phục chướng lực từ thuộc tính item.
	public int AttributeBarrierxecovery { get => 物品属性_障力恢复量增加; set => 物品属性_障力恢复量增加 = value; }
	// Nghiệp vụ: đọc nội công lực cộng thêm từ thuộc tính item.
	public int AttributeInternalPowerBonus { get => 物品属性_内功力增加; set => 物品属性_内功力增加 = value; }
	// Nghiệp vụ: đọc tỷ lệ chính xác cộng thêm từ thuộc tính item.
	public int AttributeAccuracyBonus { get => 物品属性_命中率增加; set => 物品属性_命中率增加 = value; }
	// Nghiệp vụ: đọc tỷ lệ né tránh cộng thêm từ thuộc tính item.
	public int AttributeEvasionBonus { get => 物品属性_回避率增加; set => 物品属性_回避率增加 = value; }
	// Nghiệp vụ: đọc công võ công cộng thêm từ thuộc tính item.
	public int AttributeSkillAttackBonus { get => 物品属性_武功攻击力; set => 物品属性_武功攻击力 = value; }
	// Nghiệp vụ: đọc phần trăm giảm công của thuộc tính item.
	public double AttributeAttackxeductionPercent { get => 物品属性_降低百分比攻击; set => 物品属性_降低百分比攻击 = value; }
	// Nghiệp vụ: đọc phần trăm giảm thủ của thuộc tính item.
	public double AttributeDefensexeductionPercent { get => 物品属性_降低百分比防御; set => 物品属性_降低百分比防御 = value; }
	// Nghiệp vụ: đọc phần trăm công ẩn cộng thêm từ item.
	public double HiddenAttackPercentBonus { get => 隐藏属性_增加百分比攻击; set => 隐藏属性_增加百分比攻击 = value; }
	// Nghiệp vụ: đọc phần trăm thủ ẩn cộng thêm từ item.
	public double HiddenDefensePercentBonus { get => 隐藏属性_增加百分比防御; set => 隐藏属性_增加百分比防御 = value; }

	// Nghiệp vụ: đọc phần trăm công ẩn của vật phẩm.
	public double HiddenAttackPercent => 隐藏属性_增加百分比攻击;
	// Nghiệp vụ: đọc phần trăm thủ ẩn của vật phẩm.
	public double HiddenDefensePercent => 隐藏属性_增加百分比防御;
	// Nghiệp vụ: đọc phần trăm chiến lực đối nhân của vật phẩm.
	public double PlayerCombatPowerPercent => 物品对人战斗力百分比;
	// Nghiệp vụ: đọc sát thương của vật phẩm khi đánh quái.
	public double MonsterDamage => 物品属性_对怪伤害;
	// Nghiệp vụ: đọc phần trăm chính xác cộng thêm của vật phẩm.
	public double AttributeAccuracyPercent => 物品属性_增加百分比命中;
	// Nghiệp vụ: đọc phần trăm né tránh cộng thêm của vật phẩm.
	public double AttributeEvasionPercent => 物品属性_增加百分比回避;
	// Nghiệp vụ: đọc xác suất khởi tạo trạng thái giận dữ.
	public double InitialxageChancePercent => 物品属性_初始化愤怒概率百分比;
	// Nghiệp vụ: đọc lượng giận dữ cộng thêm từ vật phẩm.
	public int xageValueBonus => 物品属性_愤怒值增加;
	// Nghiệp vụ: đọc cấp khí công cộng thêm từ thuộc tính item.
	public int AllQiGongLevelBonus => 物品属性_全部气功等级增加;
	// Nghiệp vụ: đọc cấp khí công ẩn cộng thêm từ item.
	public int HiddenAllQiGongLevelBonus => 隐藏属性_全部气功等级增加;
	// Nghiệp vụ: đọc tỷ lệ thành công nâng cấp item.
	public int UpgradeSuccessxate => 物品属性_升级成功率;
	// Nghiệp vụ: đọc sát thương cộng thêm của item.
	public int AdditionalDamage => 物品属性_追加伤害值;
	// Nghiệp vụ: đọc lượng sát thương bị giảm bởi item.
	public int Damagexeduction => 物品属性_降低伤害值;
	// Nghiệp vụ: đọc xác suất gây độc cộng thêm của item.
	public double AdditionalPoisonChancePercent => 物品属性_追加中毒几率百分比;
	// Nghiệp vụ: đọc mức cường hóa bổ sung của item.
	public double AdditionalEnhancement => 物品属性_追加强化;
	// Nghiệp vụ: đọc phòng thủ võ công cộng thêm của item.
	public int SkillDefenseBonus => 物品属性_武功防御力增加;
	// Nghiệp vụ: đọc lượng tiền nhận thêm từ item.
	public int MoneyGainBonus => 物品属性_获得金钱增加;
	// Nghiệp vụ: đọc phần kinh nghiệm mất khi chết được giảm.
	public int DeathExperienceLossxeduction => 物品属性_死亡损失经验减少;
	// Nghiệp vụ: đọc phần kinh nghiệm nhận thêm từ item.
	public int ExperienceGainBonus => 物品属性_经验获得增加;
	// Nghiệp vụ: đọc loại cường hóa lưu trong dữ liệu item.
	public int EnhancementType => FLD_强化类型;

	// Nghiệp vụ: đọc cấp độ item từ dữ liệu vật phẩm.
	public int ItemLevel { get => FLD_LEVEL; set => FLD_LEVEL = value; }
	// Nghiệp vụ: đọc nhóm vị trí sử dụng của item.
	public int ItemxesidenceType { get => FLD_xESIDE2; set => FLD_xESIDE2 = value; }
	// Nghiệp vụ: đọc trạng thái khóa giao dịch của item.
	public int DealLockState { get => FLD_DEAL_LOCK; set => FLD_DEAL_LOCK = value; }
	// Nghiệp vụ: đọc thuộc tính ma thuật cơ bản thứ nhất.
	public int MagicAttribute0 { get => FLD_MAGIC0; set => FLD_MAGIC0 = value; }
	// Nghiệp vụ: đọc loại cường hóa của item.
	public int EnhancementAttributeKind => FLD_强化类型;
	// Nghiệp vụ: đọc số lượng cường hóa của item.
	public int EnhancementAmount => FLD_强化数量;
	// Nghiệp vụ: đọc loại thuộc tính kích hoạt của item.
	public int TriggerAttributeType => FLD_属性类型;
	// Nghiệp vụ: đọc lượng thuộc tính kích hoạt của item.
	public int TriggerAttributeAmount => FLD_属性数量;
	// Nghiệp vụ: đọc thuộc tính ma thuật cơ bản thứ hai.
	public int MagicAttribute1 { get => FLD_MAGIC1; set => FLD_MAGIC1 = value; }
	// Nghiệp vụ: đọc thuộc tính ma thuật cơ bản thứ ba.
	public int MagicAttribute2 { get => FLD_MAGIC2; set => FLD_MAGIC2 = value; }
	// Nghiệp vụ: đọc thuộc tính ma thuật cơ bản thứ tư.
	public int MagicAttribute3 { get => FLD_MAGIC3; set => FLD_MAGIC3 = value; }
	// Nghiệp vụ: đọc thuộc tính ma thuật cơ bản thứ năm.
	public int MagicAttribute4 { get => FLD_MAGIC4; set => FLD_MAGIC4 = value; }
	// Nghiệp vụ: đọc thuộc tính phụ ma thuật thứ nhất.
	public int AuxiliaryMagicAttribute0 { get => FLD_FJ_MAGIC0; set => FLD_FJ_MAGIC0 = value; }
	// Nghiệp vụ: đọc thuộc tính phụ ma thuật thứ hai.
	public int AuxiliaryMagicAttribute1 { get => FLD_FJ_MAGIC1; set => FLD_FJ_MAGIC1 = value; }
	// Nghiệp vụ: đọc cấp phụ hồn trung cấp của item.
	public int IntermediateSoulAttachment { get => FLD_FJ_中级附魂; set => FLD_FJ_中级附魂 = value; }
	// Nghiệp vụ: đọc thuộc tính phụ ma thuật thứ ba.
	public int AuxiliaryMagicAttribute2 { get => FLD_FJ_MAGIC2; set => FLD_FJ_MAGIC2 = value; }
	// Nghiệp vụ: đọc thuộc tính phụ ma thuật thứ tư.
	public int AuxiliaryMagicAttribute3 { get => FLD_FJ_MAGIC3; set => FLD_FJ_MAGIC3 = value; }
	// Nghiệp vụ: đọc thuộc tính phụ ma thuật thứ năm.
	public int AuxiliaryMagicAttribute4 { get => FLD_FJ_MAGIC4; set => FLD_FJ_MAGIC4 = value; }
	// Nghiệp vụ: đọc thuộc tính phụ ma thuật thứ sáu.
	public int AuxiliaryMagicAttribute5 { get => FLD_FJ_MAGIC5; set => FLD_FJ_MAGIC5 = value; }
	// Nghiệp vụ: đọc thời điểm kết thúc hiệu lực item.
	public int ItemEndTime { get => FLD_JSSJ; set => FLD_JSSJ = value; }

	// Nghiệp vụ: đọc thuộc tính phụ ma thuật thứ bảy.
	public int AuxiliaryMagicAttribute6 { get => FLD_FJ_MAGIC5; set => FLD_FJ_MAGIC5 = value; }
	// Nghiệp vụ: đọc thời điểm bắt đầu hiệu lực item.
	public int ItemStartTime { get => FLD_KSSJ; set => FLD_KSSJ = value; }
	// Nghiệp vụ: đọc thời gian khóa thao tác item.
	public int ItemLockDuration { get => FLD_道具锁时间; set => FLD_道具锁时间 = value; }
	// Nghiệp vụ: đọc trạng thái thức tỉnh của item.
	public int AwakeningState { get => FLD_FJ_觉醒; set => FLD_FJ_觉醒 = value; }
	// Nghiệp vụ: đọc nội lực phụ hồn của item.
	public int SoulAttachmentPower { get => FLD_FJ_NJ; set => FLD_FJ_NJ = value; }
	// Nghiệp vụ: đọc cấp tiến hóa của item.
	public int EvolutionLevel { get => FLD_FJ_进化; set => FLD_FJ_进化 = value; }
	// Nghiệp vụ: đọc trạng thái sức mạnh Tứ Thần của item.
	public int FourGodsPowerState { get => FLD_FJ_四神之力; set => FLD_FJ_四神之力 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng sinh lực.
	public int BaseHealthBonus { get => 物品隐藏生命; set => 物品隐藏生命 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng công kích.
	public int BaseAttackBonus { get => 物品隐藏攻击; set => 物品隐藏攻击 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng phòng thủ.
	public int BaseDefenseBonus { get => 物品隐藏防御; set => 物品隐藏防御 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng kinh nghiệm.
	public int BaseExperienceBonus { get => 物品隐藏经验; set => 物品隐藏经验 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng trọng lượng.
	public int BaseWeightBonus { get => 物品增加负重; set => 物品增加负重 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng phòng thủ đối quái.
	public int BaseMonsterDefenseBonus { get => 物品对怪防御力; set => 物品对怪防御力 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng cương khí.
	public int BaseGangQiBonus { get => 物品增加罡气; set => 物品增加罡气 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng công đối quái.
	public int BaseMonsterAttackBonus { get => 物品对怪攻击力; set => 物品对怪攻击力 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng chiến lực đối nhân.
	public int BasePlayerCombatPowerBonus { get => 物品对人战斗力; set => 物品对人战斗力 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng chính xác võ công.
	public int BaseSkillAccuracyBonus { get => 物品武功命中; set => 物品武功命中 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng né võ công.
	public int BaseSkillDodgeBonus { get => 物品武功回避; set => 物品武功回避 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng công võ công.
	public int BaseSkillAttackBonus { get => 物品属性_武功攻击力; set => 物品属性_武功攻击力 = value; }
	// Nghiệp vụ: đọc thuộc tính cơ bản tăng phòng thủ võ công.
	public int BaseSkillDefenseBonus { get => 物品属性_武功防御力增加; set => 物品属性_武功防御力增加 = value; }

	// Nghiệp vụ: lấy dữ liệu byte đầy đủ của vật phẩm.
	public byte[] GetByte()
	{
		using 发包类 发包类 = new 发包类();
		发包类.Write(Get物品全局ID);
		if (物品绑定)
		{
			发包类.Write(Get物品ID + 20000);
		}
		else
		{
			发包类.Write(Get物品ID);
		}
		发包类.Write4(Get物品数量);
		发包类.Write4(FLD_MAGIC0);
		发包类.Write4(FLD_MAGIC1);
		发包类.Write4(FLD_MAGIC2);
		发包类.Write4(FLD_MAGIC3);
		发包类.Write4(FLD_MAGIC4);
		发包类.Write2(FLD_FJ_MAGIC0);
		发包类.Write2(FLD_FJ_MAGIC1);
		发包类.Write2(FLD_FJ_中级附魂);
		发包类.Write2(FLD_FJ_MAGIC2);
		发包类.Write2(FLD_FJ_MAGIC3);
		发包类.Write2(FLD_FJ_MAGIC4);
		发包类.Write2(FLD_FJ_MAGIC5);
		发包类.Write2(0);
		发包类.Write4(FLD_KSSJ);
		发包类.Write4(FLD_JSSJ);
		发包类.Write2(FLD_FJ_NJ);
		发包类.Write2(FLD_FJ_觉醒 + 物品_中级附魂_追加_觉醒);
		发包类.Write4((FLD_FJ_进化 == 2) ? 1 : 0);
		发包类.Write2(FLD_FJ_进化);
		发包类.Write2(0);
		发包类.Write4(FLD_FJ_四神之力);
		发包类.Write4(0);
		发包类.Write4(FLD_道具锁时间);
		发包类.Write4(0);
		发包类.Write4(0);
		return 发包类.ToArray3();
	}

	// Nghiệp vụ: tạo dữ liệu byte vật phẩm theo cờ định dạng.
	public byte[] GetBytePF(long pf)
	{
		using 发包类 发包类 = new 发包类();
		发包类.Write(Get物品全局ID);
		if (物品绑定)
		{
			发包类.Write(pf + 20000);
		}
		else
		{
			发包类.Write(pf);
		}
		发包类.Write4(Get物品数量);
		发包类.Write4(FLD_MAGIC0);
		发包类.Write4(FLD_MAGIC1);
		发包类.Write4(FLD_MAGIC2);
		发包类.Write4(FLD_MAGIC3);
		发包类.Write4(FLD_MAGIC4);
		发包类.Write2(FLD_FJ_MAGIC0);
		发包类.Write2(FLD_FJ_MAGIC1);
		发包类.Write2(FLD_FJ_中级附魂);
		发包类.Write2(FLD_FJ_MAGIC2);
		发包类.Write2(FLD_FJ_MAGIC3);
		发包类.Write2(FLD_FJ_MAGIC4);
		发包类.Write2(FLD_FJ_MAGIC5);
		发包类.Write2(0);
		发包类.Write4(FLD_KSSJ);
		发包类.Write4(FLD_JSSJ);
		发包类.Write2(FLD_FJ_NJ);
		发包类.Write2(FLD_FJ_觉醒 + 物品_中级附魂_追加_觉醒);
		发包类.Write4((FLD_FJ_进化 == 2) ? 1 : 0);
		发包类.Write2(FLD_FJ_进化);
		发包类.Write2(0);
		发包类.Write4(FLD_FJ_四神之力);
		发包类.Write4(0);
		发包类.Write4(FLD_道具锁时间);
		发包类.Write4(0);
		发包类.Write4(0);
		return 发包类.ToArray3();
	}

	// Nghiệp vụ: giải phóng tài nguyên và trạng thái vật phẩm.
	public void Dispose()
	{
	}

	// Nghiệp vụ: khởi tạo vật phẩm từ payload dữ liệu đã lưu.
	public LoaiVatPham(byte[] itemData)
	{
		物品_byte = itemData;
		物品属性_热血石加成 = new ConcurrentDictionary<int, 热血石加成>();
	}

	// Nghiệp vụ: khởi tạo vật phẩm từ payload và vị trí hành trang.
	public LoaiVatPham(byte[] itemData, int itemPosition)
	{
		物品_byte = itemData;
		物品位置 = itemPosition;
		物品属性_热血石加成 = new ConcurrentDictionary<int, 热血石加成>();
	}

	// Tạo chuỗi dữ liệu item dùng cho hiển thị và truyền trạng thái.
	// Nghiệp vụ: xây dựng chuỗi dữ liệu vật phẩm để lưu/truyền.
	public string BuildItemDataString()
	{
		try
		{
			return Converter.ToString(物品_byte);
		}
		catch
		{
			return string.Empty;
		}
	}

	// Tính trọng lượng của một đơn vị item.
	// Nghiệp vụ: lấy trọng lượng của một đơn vị vật phẩm.
	public int GetSingleItemWeight()
	{
		try
		{
			ItmeClass value;
			return World.Itme.TryGetValue(BitConverter.ToInt32(物品ID, 0), out value) ? value.FLD_WEIGHT : 0;
		}
		catch
		{
			return 0;
		}
	}

	// Tính tổng trọng lượng item theo số lượng hiện có.
	// Nghiệp vụ: tính tổng trọng lượng vật phẩm theo số lượng.
	public int GetItemWeight()
	{
		try
		{
			ItmeClass value;
			return World.Itme.TryGetValue(BitConverter.ToInt32(物品ID, 0), out value) ? (value.FLD_WEIGHT * BitConverter.ToInt32(物品数量, 0)) : 0;
		}
		catch
		{
			return 0;
		}
	}

	// Nghiệp vụ: cung cấp cầu nối tương thích dữ liệu thuộc tính cũ.
	public byte[] GetItemAttributesLegacyBridge()
	{
		return GetItemAttributes();
	}

	// Đọc payload thuộc tính item để sử dụng trong packet/gameplay.
	// Nghiệp vụ: lấy mảng thuộc tính hiện tại của vật phẩm.
	public byte[] GetItemAttributes()
	{
		byte[] array = new byte[60];
		Buffer.BlockCopy(物品_byte, 16, array, 0, 60);
		return array;
	}

	// Nghiệp vụ: cung cấp cầu nối tương thích mã toàn cục cũ.
	public byte[] GetGlobalItemIdLegacyBridge()
	{
		return GetGlobalItemId();
	}

	// Đọc global ID của item trong kho dữ liệu nhân vật.
	// Nghiệp vụ: lấy mã định danh toàn cục của vật phẩm.
	public byte[] GetGlobalItemId()
	{
		byte[] array = new byte[8];
		Buffer.BlockCopy(物品_byte, 0, array, 0, 8);
		return array;
	}

	// Nghiệp vụ: đọc ID vật phẩm từ vùng dữ liệu nhị phân của item.
	// Nghiệp vụ: lấy mã vật phẩm dùng trong gameplay.
	public byte[] GetItemId()
	{
		byte[] array = new byte[4];
		Buffer.BlockCopy(物品_byte, 8, array, 0, 4);
		return array;
	}

	// wrapper tương thích cho API đọc ID vật phẩm legacy.
	public byte[] 得到物品ID() => GetItemId();

	// Nghiệp vụ: đọc số lượng vật phẩm từ vùng dữ liệu nhị phân của item.
	// Nghiệp vụ: lấy số lượng vật phẩm hiện tại.
	public byte[] GetItemQuantity()
	{
		byte[] array = new byte[4];
		Buffer.BlockCopy(物品_byte, 12, array, 0, 4);
		return array;
	}

	// wrapper tương thích cho API đọc số lượng vật phẩm legacy.
	public byte[] 得到物品数量() => GetItemQuantity();

	// Nghiệp vụ: ghi số lượng mới vào dữ liệu nhị phân của item.
	// Nghiệp vụ: cập nhật số lượng vật phẩm theo dữ liệu byte.
	public void SetItemQuantity(byte[] quantity)
	{
		Buffer.BlockCopy(quantity, 0, 物品_byte, 12, 4);
	}

	// wrapper tương thích cho API ghi số lượng vật phẩm legacy.
	public void 设置物品数量(byte[] quantityData) => SetItemQuantity(quantityData);

	// Lấy loại nghiệp vụ của item từ bảng dữ liệu server.
	// Nghiệp vụ: xác định loại vật phẩm để chọn cách xử lý.
	public int GetItemType()
	{
		int key = BitConverter.ToInt32(GetItemId(), 0);
		return World.Itme[key].FLD_SIDE;
	}

	// Lấy nhóm vị trí trang bị của item để xử lý nghiệp vụ equip.
	// Nghiệp vụ: xác định nhóm vị trí lưu trữ của vật phẩm.
	public int GetItemPositionType()
	{
		byte[] value = GetItemId();
		ItmeClass value2;
		return World.Itme.TryGetValue(BitConverter.ToInt32(value, 0), out value2) ? value2.FLD_xESIDE2 : 0;
	}

	// Lấy tên hiển thị của item từ bảng dữ liệu server.
	// Nghiệp vụ: lấy tên hiển thị của vật phẩm.
	public string GetItemName()
	{
		ItmeClass value;
		return World.Itme.TryGetValue(BitConverter.ToInt32(物品ID, 0), out value) ? value.ItmeNAME : string.Empty;
	}

	// Nghiệp vụ: xóa toàn bộ thuộc tính tạm trước khi nạp lại dữ liệu vật phẩm.
	private void ClearItemAttributes()
	{
		SucTanCongCuaVatPhamTruoc = 0;
		SucTanCongCuaVatPhamSau = 0;
		物品属性_攻击力增加 = 0;
		物品属性_障力增加 = 0;
		物品防御力 = 0;
		物品武功回避 = 0;
		物品武功命中 = 0;
		物品增加负重 = 0;
		物品属性_防御力增加 = 0;
		物品属性_生命力增加 = 0;
		物品属性_障力恢复量增加 = 0;
		物品属性_内功力增加 = 0;
		物品属性_命中率增加 = 0;
		物品属性_回避率增加 = 0;
		物品属性_武功攻击力 = 0;
		物品属性_降低百分比防御 = 0.0;
		物品属性_降低百分比攻击 = 0.0;
		隐藏属性_增加百分比防御 = 0.0;
		物品对人战斗力百分比 = 0.0;
		隐藏属性_增加百分比攻击 = 0.0;
		物品属性_对怪伤害 = 0.0;
		物品属性_增加百分比命中 = 0.0;
		物品属性_增加百分比回避 = 0.0;
		物品属性_初始化愤怒概率百分比 = 0.0;
		物品属性_愤怒值增加 = 0;
		物品属性_追加中毒几率百分比 = 0.0;
		物品属性_降低伤害值 = 0;
		物品属性_全部气功等级增加 = 0;
		隐藏属性_全部气功等级增加 = 0;
		物品属性_升级成功率 = 0;
		物品属性_追加伤害值 = 0;
		物品属性_武功防御力增加 = 0;
		物品属性_获得金钱增加 = 0;
		物品属性_死亡损失经验减少 = 0;
		物品属性_经验获得增加 = 0;
		物品_中级附魂_追加_觉醒 = 0;
		FLD_xESIDE2 = 0;
		FLD_LEVEL = 0;
		物品属性_追加强化 = 0.0;
		物品对怪防御力 = 0;
		物品对怪攻击力 = 0;
		强化锁定气功 = 0;
		物品对人战斗力 = 0;
		物品增加罡气 = 0;
		if (物品属性_热血石加成 == null)
		{
			物品属性_热血石加成 = new ConcurrentDictionary<int, 热血石加成>();
		}
		else
		{
			物品属性_热血石加成.Clear();
		}
	}

	// Tính và nạp thuộc tính nghiệp vụ cho item linh thú.
	// Nghiệp vụ: tính thuộc tính vật phẩm dành cho linh thú.
	public void CalculatePetItemAttributes()
	{
		try
		{
			ClearItemAttributes();
			if (BitConverter.ToInt32(物品ID, 0) != 0)
			{
				LoadBaseItemAttack();
				byte[] array = new byte[4];
				Buffer.BlockCopy(物品_byte, 16, array, 0, 4);
				CalculatePetEnhancement(BitConverter.ToInt32(array, 0).ToString());
				for (int i = 0; i < 4; i++)
				{
					byte[] array2 = new byte[4];
					Buffer.BlockCopy(物品_byte, 20 + i * 4, array2, 0, 4);
					LoadBaseAttributes(BitConverter.ToInt32(array2, 0).ToString());
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "得到物品属性方法 出错：" + ex);
		}
	}

	// Tính phần thuộc tính cường hóa riêng của item linh thú.
	private void CalculatePetEnhancement(string enhancementLevel)
	{
		try
		{
			if (!World.Itme.TryGetValue(BitConverter.ToInt32(物品ID, 0), out var value))
			{
				return;
			}
			int length = enhancementLevel.Length;
			int num = length;
			if (num != 9)
			{
				return;
			}
			int num2 = 0;
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 20, array, 0, 4);
			string text = BitConverter.ToInt32(array, 0).ToString();
			if (text != "0")
			{
				num2 = int.Parse(text.Substring(text.Length - 2, 2));
			}
			物品属性强类型 = int.Parse(enhancementLevel.Substring(enhancementLevel.Length - 9, 2));
			物品属性强 = int.Parse(enhancementLevel) - int.Parse(enhancementLevel.Substring(0, 2)) * 10000000;
			if (物品属性强类型 != 19 || FLD_xESIDE2 != 16 || !World.Itme.TryGetValue(BitConverter.ToInt32(物品ID, 0), out value))
			{
				return;
			}
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			if (物品属性强 >= 0 && 物品属性强 <= World.SoLuongCuongHoaToiDaCuaLinhThu)
			{
				switch (num2)
				{
				case 0:
					if (物品属性强 % 2 == 0)
					{
						num4 = (int)((double)物品属性强 * 1.5) + 4;
						num3 = (int)((double)物品属性强 * 0.5) + 4;
					}
					else
					{
						num3 = (int)((double)物品属性强 * 0.5) + 5;
						num4 = (int)((double)物品属性强 * 1.5) + 5;
					}
					break;
				case 1:
					if (物品属性强 % 2 == 0)
					{
						num3 = (int)((double)物品属性强 * 0.6) + 5;
						num4 = 物品属性强 * 2 + 16;
					}
					else
					{
						num3 = (int)((double)物品属性强 * 0.6) + 6;
						num4 = 物品属性强 * 2 + 18;
					}
					break;
				case 2:
					if (物品属性强 % 2 == 0)
					{
						num3 = (int)((double)物品属性强 * 0.7) + 8;
						num4 = 物品属性强 * 4 + 32;
					}
					else
					{
						num3 = (int)((double)物品属性强 * 0.7) + 9;
						num4 = 物品属性强 * 4 + 32 + 4;
					}
					break;
				case 3:
					if (物品属性强 % 2 == 0)
					{
						num3 = 物品属性强 + 8;
						num4 = 物品属性强 * 8 + 64;
					}
					else
					{
						num3 = 物品属性强 + 9;
						num4 = 物品属性强 * 8 + 64 + 8;
					}
					break;
				case 4:
					if (物品属性强 % 2 == 0)
					{
						num3 = 物品属性强 + 8;
						num4 = 物品属性强 * 8 + 64;
						num5 = 物品属性强 * 5 + 40;
					}
					else
					{
						num3 = 物品属性强 + 9;
						num4 = 物品属性强 * 8 + 64 + 8;
						num5 = 物品属性强 * 5 + 40 + 5;
					}
					break;
				case 5:
					if (物品属性强 % 2 == 0)
					{
						num3 = 物品属性强 + 8;
						num4 = 物品属性强 * 8 + 64;
						num5 = 物品属性强 * 6 + 88;
					}
					else
					{
						num3 = 物品属性强 + 9;
						num4 = 物品属性强 * 8 + 64 + 8;
						num5 = 物品属性强 * 6 + 88 + 6;
					}
					break;
				case 6:
					if (物品属性强 % 2 == 0)
					{
						num3 = 物品属性强 + 8;
						num4 = 物品属性强 * 8 + 64;
						num5 = 物品属性强 * 7 + 136;
					}
					else
					{
						num3 = 物品属性强 + 9;
						num4 = 物品属性强 * 8 + 64 + 8;
						num5 = 物品属性强 * 7 + 136 + 7;
					}
					break;
				case 7:
					if (物品属性强 % 2 == 0)
					{
						num3 = 物品属性强 + 8;
						num4 = 物品属性强 * 8 + 64;
						num5 = 物品属性强 * 9 + 182;
					}
					else
					{
						num3 = 物品属性强 + 9;
						num4 = 物品属性强 * 8 + 64 + 8;
						num5 = 物品属性强 * 9 + 182 + 9;
					}
					break;
				}
			}
			SucTanCongCuaVatPhamTruoc += num3;
			SucTanCongCuaVatPhamSau += num3;
			物品防御力 += num3;
			物品对怪攻击力 += num4;
			物品对怪防御力 += num4;
			物品增加罡气 += num5;
			if (物品属性强 >= 2)
			{
				if (物品属性强 % 2 == 0)
				{
					物品属性_生命力增加 += 物品属性强 * 10 - ((物品属性强 - 1) * 5 - 5);
				}
				else
				{
					物品属性_生命力增加 += 物品属性强 * 10 - (物品属性强 - 1) * 5;
				}
				if (物品属性强 >= 100)
				{
					物品属性_生命力增加 += 550;
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "得到强化 出错：" + ex);
		}
	}

	// Nghiệp vụ: tạo dữ liệu byte cho vật phẩm mới.
	public static byte[] CreatNewItem(int PID, long ItemWordID, int number)
	{
		byte[] array = new byte[77];
		Buffer.BlockCopy(BitConverter.GetBytes(ItemWordID), 0, array, 0, 8);
		Buffer.BlockCopy(BitConverter.GetBytes(PID), 0, array, 8, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(number), 0, array, 12, 4);
		return array;
	}

	// Tính và nạp toàn bộ thuộc tính nghiệp vụ cho item thường.
	public void CalculateItemAttributes(int additionalEnhancement, int triggerAttributeIncrease)
	{
		CalculateItemAttributesCore(additionalEnhancement, triggerAttributeIncrease);
	}

	// Thực hiện lõi tính thuộc tính item với các tham số enhancement đã chuẩn hóa.
	private void CalculateItemAttributesCore(int additionalEnhancement, int triggeredAttributeUpgrade)
	{
		try
		{
			ClearItemAttributes();
			if (BitConverter.ToInt32(物品ID, 0) != 0)
			{
				LoadBaseItemAttack();
				物品属性_追加强化 = additionalEnhancement;
				byte[] array = new byte[4];
				Buffer.BlockCopy(物品_byte, 16, array, 0, 4);
				ApplyEnhancement(BitConverter.ToInt32(array, 0).ToString(), triggeredAttributeUpgrade);
				for (int i = 0; i < 4; i++)
				{
					byte[] array2 = new byte[4];
					Buffer.BlockCopy(物品_byte, 20 + i * 4, array2, 0, 4);
					LoadBaseAttributes(BitConverter.ToInt32(array2, 0).ToString());
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "得到物品属性方法   出错：" + ex);
		}
	}

	// Nạp các chỉ số tấn công cơ bản theo loại item.
	public void LoadBaseItemAttack()
	{
		try
		{
			if (BitConverter.ToInt32(物品ID, 0) == 0)
			{
				return;
			}
			ItmeClass itmeClass = World.Itme[BitConverter.ToInt32(物品ID, 0)];
			FLD_xESIDE2 = itmeClass.FLD_xESIDE2;
			FLD_DEAL_LOCK = itmeClass.FLD_DEAL_LOCK;
			FLD_LEVEL = itmeClass.FLD_LEVEL;
			switch (FLD_xESIDE2)
			{
			case 1:
			case 2:
			case 5:
			case 6:
				物品属性_障力增加 = itmeClass.FLD_LEVEL;
				if (FLD_FJ_进化 == 0)
				{
					物品防御力 = itmeClass.FLD_DF;
				}
				else if (FLD_FJ_进化 == 1)
				{
					物品防御力 = (int)((double)itmeClass.FLD_DF + (double)itmeClass.FLD_DF * 0.1);
				}
				else if (FLD_FJ_进化 == 2)
				{
					物品防御力 = (int)((double)itmeClass.FLD_DF + (double)itmeClass.FLD_DF * 0.153);
				}
				物品隐藏生命 = itmeClass.FLD_YCHP;
				物品隐藏攻击 = itmeClass.FLD_YCAT;
				物品隐藏防御 = itmeClass.FLD_YCDF;
				物品隐藏经验 = itmeClass.FLD_YCJY;
				物品隐藏战力 = itmeClass.FLD_YCZL;
				隐藏属性_全部气功等级增加 = itmeClass.FLD_YCQG;
				隐藏属性_增加百分比攻击 = (double)itmeClass.FLD_ATBFB * 0.01;
				隐藏属性_增加百分比防御 = (double)itmeClass.FLD_DFBFB * 0.01;
				break;
			case 4:
				物品属性_障力增加 = itmeClass.FLD_LEVEL;
				if (FLD_FJ_进化 == 0)
				{
					SucTanCongCuaVatPhamTruoc = itmeClass.FLD_AT;
					SucTanCongCuaVatPhamSau = itmeClass.FLD_AT_Max;
				}
				else if (FLD_FJ_进化 == 1)
				{
					SucTanCongCuaVatPhamTruoc = (int)((double)itmeClass.FLD_AT + (double)itmeClass.FLD_AT * 0.05);
					SucTanCongCuaVatPhamSau = (int)((double)itmeClass.FLD_AT_Max + (double)itmeClass.FLD_AT_Max * 0.05);
				}
				else if (FLD_FJ_进化 == 2)
				{
					SucTanCongCuaVatPhamTruoc = (int)((double)itmeClass.FLD_AT + (double)itmeClass.FLD_AT * 0.08);
					SucTanCongCuaVatPhamSau = (int)((double)itmeClass.FLD_AT_Max + (double)itmeClass.FLD_AT_Max * 0.08);
				}
				物品隐藏生命 = itmeClass.FLD_YCHP;
				物品隐藏攻击 = itmeClass.FLD_YCAT;
				物品隐藏防御 = itmeClass.FLD_YCDF;
				物品隐藏经验 = itmeClass.FLD_YCJY;
				物品隐藏战力 = itmeClass.FLD_YCZL;
				隐藏属性_全部气功等级增加 = itmeClass.FLD_YCQG;
				隐藏属性_增加百分比攻击 = (double)itmeClass.FLD_ATBFB * 0.01;
				隐藏属性_增加百分比防御 = (double)itmeClass.FLD_DFBFB * 0.01;
				break;
			case 13:
				SucTanCongCuaVatPhamTruoc = itmeClass.FLD_AT;
				SucTanCongCuaVatPhamSau = itmeClass.FLD_AT_Max;
				物品隐藏生命 = itmeClass.FLD_YCHP;
				物品隐藏攻击 = itmeClass.FLD_YCAT;
				物品隐藏防御 = itmeClass.FLD_YCDF;
				物品隐藏经验 = itmeClass.FLD_YCJY;
				物品隐藏战力 = itmeClass.FLD_YCZL;
				隐藏属性_全部气功等级增加 = itmeClass.FLD_YCQG;
				隐藏属性_增加百分比攻击 = (double)itmeClass.FLD_ATBFB * 0.01;
				隐藏属性_增加百分比防御 = (double)itmeClass.FLD_DFBFB * 0.01;
				break;
			case 7:
			case 8:
			case 10:
				物品属性_障力增加 = itmeClass.FLD_LEVEL;
				物品隐藏生命 = itmeClass.FLD_YCHP;
				物品隐藏攻击 = itmeClass.FLD_YCAT;
				物品隐藏防御 = itmeClass.FLD_YCDF;
				物品隐藏经验 = itmeClass.FLD_YCJY;
				物品隐藏战力 = itmeClass.FLD_YCZL;
				隐藏属性_全部气功等级增加 = itmeClass.FLD_YCQG;
				隐藏属性_增加百分比攻击 = (double)itmeClass.FLD_ATBFB * 0.01;
				隐藏属性_增加百分比防御 = (double)itmeClass.FLD_DFBFB * 0.01;
				break;
			case 12:
			case 14:
			case 15:
			case 16:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
				物品隐藏生命 = itmeClass.FLD_YCHP;
				物品隐藏攻击 = itmeClass.FLD_YCAT;
				物品隐藏防御 = itmeClass.FLD_YCDF;
				物品隐藏经验 = itmeClass.FLD_YCJY;
				物品隐藏战力 = itmeClass.FLD_YCZL;
				隐藏属性_全部气功等级增加 = itmeClass.FLD_YCQG;
				隐藏属性_增加百分比攻击 = (double)itmeClass.FLD_ATBFB * 0.01;
				隐藏属性_增加百分比防御 = (double)itmeClass.FLD_DFBFB * 0.01;
				break;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "得到物品基本攻击力出错：" + ex);
		}
	}

	// Nghiệp vụ: lấy mức điều chỉnh thuộc tính cơ bản theo loại đá và số lượng.
	private int GetBaseAttributeAdjustment(int attributeType, int quantity)
	{
		int 类型 = attributeType; int 数量 = quantity;
		foreach (石头属性调整类 value in World.石头属性调整.Values)
		{
			if (value.类型 == 类型 && value.数量 == 数量)
			{
				return value.加减;
			}
		}
		return 0;
	}

	// Nghiệp vụ: nạp nhóm thuộc tính cơ bản theo mã cường hóa của vật phẩm.
	private void LoadBaseAttributes(string enhancementCode)
	{
		string ysqh = enhancementCode;
		try
		{
			string text;
			switch (ysqh.Length)
			{
			default:
				return;
			case 9:
				text = ysqh.Substring(0, 2);
				break;
			case 8:
				text = ysqh.Substring(0, 1);
				break;
			}
			int num = ((World.是否支持扩展物品属性位数 == 0) ? ((!(text == "8")) ? int.Parse(ysqh.Substring(ysqh.Length - 3, 3)) : int.Parse(ysqh.Substring(ysqh.Length - 2, 2))) : ((!(text == "8")) ? (int.Parse(ysqh) - int.Parse(text) * 10000000) : int.Parse(ysqh.Substring(ysqh.Length - 2, 2))));
		num += GetBaseAttributeAdjustment(int.Parse(text), num);
			switch (int.Parse(text))
			{
			case 1:
				物品属性_攻击力增加 += num;
				SucTanCongCuaVatPhamTruoc += num;
				SucTanCongCuaVatPhamSau += num;
				break;
			case 2:
				物品属性_防御力增加 += num;
				物品防御力 += num;
				break;
			case 3:
				物品属性_生命力增加 += num;
				break;
			case 4:
				物品属性_内功力增加 += num;
				break;
			case 5:
				物品属性_命中率增加 += num;
				break;
			case 6:
				物品属性_回避率增加 += num;
				break;
			case 7:
				物品属性_武功攻击力 += num;
				break;
			case 8:
			{
				string text2 = ysqh.Substring(3, 3);
				if (text2 == null)
				{
					break;
				}
				string text3 = text2;
				string text4 = text3;
				if (text4 == "000")
				{
					物品属性_全部气功等级增加 += num;
					break;
				}
				int num2 = int.Parse(text2);
				if (物品属性_热血石加成.TryGetValue(num2, out var value))
				{
					value.加成值 += num;
					break;
				}
				value.气功ID = num2;
				value.加成值 = num;
				物品属性_热血石加成.TryAdd(num2, value);
				break;
			}
			case 9:
				物品属性_升级成功率 += num;
				break;
			case 10:
				物品属性_追加伤害值 += num;
				break;
			case 11:
				物品属性_武功防御力增加 += num;
				break;
			case 12:
				物品属性_获得金钱增加 += num;
				break;
			case 13:
				物品属性_死亡损失经验减少 += num;
				break;
			case 15:
				物品属性_经验获得增加 += num;
				break;
			case 18:
				物品武功命中 += num;
				break;
			case 20:
				物品武功回避 += num;
				break;
			case 14:
			case 16:
			case 17:
			case 19:
				break;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "得到基本属性 出错：" + ex);
		}
	}

	// Nghiệp vụ: tính lượng hồi phục nội lực cộng thêm của trang sức theo cấp cường hóa.
	private int GetAccessoryEnhancementBarrierRecovery(int level, int enhancementStage)
	{
		switch (level)
		{
		case 60:
		switch (enhancementStage)
			{
			case 1:
				return 14;
			case 2:
				return 19;
			case 3:
				return 25;
			case 4:
				return 30;
			case 5:
				return 36;
			case 6:
				return 43;
			case 7:
				return 49;
			case 8:
				return 61;
			case 9:
				return 64;
			case 10:
				return 76;
			}
			break;
		case 80:
		switch (enhancementStage)
			{
			case 1:
				return 16;
			case 2:
				return 21;
			case 3:
				return 27;
			case 4:
				return 33;
			case 5:
				return 40;
			case 6:
				return 47;
			case 7:
				return 55;
			case 8:
				return 67;
			case 9:
				return 71;
			case 10:
				return 84;
			}
			break;
		case 100:
		switch (enhancementStage)
			{
			case 1:
				return 18;
			case 2:
				return 24;
			case 3:
				return 31;
			case 4:
				return 38;
			case 5:
				return 45;
			case 6:
				return 53;
			case 7:
				return 61;
			case 8:
				return 76;
			case 9:
				return 80;
			case 10:
				return 95;
			}
			break;
		case 115:
		switch (enhancementStage)
			{
			case 1:
				return 19;
			case 2:
				return 26;
			case 3:
				return 33;
			case 4:
				return 40;
			case 5:
				return 48;
			case 6:
				return 57;
			case 7:
				return 66;
			case 8:
				return 81;
			case 9:
				return 85;
			case 10:
				return 101;
			}
			break;
		case 120:
		switch (enhancementStage)
			{
			case 1:
				return 8;
			case 2:
				return 17;
			case 3:
				return 27;
			case 4:
				return 38;
			case 5:
				return 0;
			case 6:
				return 63;
			case 7:
				return 77;
			case 8:
				return 92;
			case 9:
				return 108;
			case 10:
				return 125;
			}
			break;
		case 130:
		switch (enhancementStage)
			{
			case 1:
				return 10;
			case 2:
				return 21;
			case 3:
				return 33;
			case 4:
				return 46;
			case 5:
				return 60;
			case 6:
				return 75;
			case 7:
				return 91;
			case 8:
				return 108;
			case 9:
				return 126;
			case 10:
				return 145;
			}
			break;
		case 140:
		switch (enhancementStage)
			{
			case 1:
				return 13;
			case 2:
				return 27;
			case 3:
				return 42;
			case 4:
				return 58;
			case 5:
				return 75;
			case 6:
				return 93;
			case 7:
				return 112;
			case 8:
				return 132;
			case 9:
				return 153;
			case 10:
				return 175;
			}
			break;
		case 150:
		switch (enhancementStage)
			{
			case 1:
				return 16;
			case 2:
				return 33;
			case 3:
				return 51;
			case 4:
				return 70;
			case 5:
				return 90;
			case 6:
				return 111;
			case 7:
				return 133;
			case 8:
				return 156;
			case 9:
				return 180;
			case 10:
				return 205;
			}
			break;
		case 160:
		switch (enhancementStage)
			{
			case 1:
				return 19;
			case 2:
				return 39;
			case 3:
				return 60;
			case 4:
				return 82;
			case 5:
				return 105;
			case 6:
				return 129;
			case 7:
				return 154;
			case 8:
				return 180;
			case 9:
				return 207;
			case 10:
				return 235;
			}
			break;
		}
		return 0;
	}

	// Nghiệp vụ: tính điểm kháng lực của vật phẩm theo loại và cấp cường hóa.
	private int GetItemBarrierPower(ItmeClass item, int enhancementStage)
	{
		ItmeClass Itme = item; int 强化阶段 = enhancementStage;
		switch (FLD_xESIDE2)
		{
		case 1:
		{
			int num2 = 0;
			int num3 = 物品属性强 + (int)物品属性_追加强化;
			if (Itme.FLD_LEVEL <= 80)
			{
				num2 = 5;
			}
			else if (Itme.FLD_LEVEL == 90)
			{
				num2 = 10;
			}
			else if (Itme.FLD_LEVEL == 100)
			{
				num2 = 20;
			}
			else if (Itme.FLD_LEVEL == 110)
			{
				num2 = 30;
			}
			else if (Itme.FLD_LEVEL == 120)
			{
				num2 = 40;
			}
			else if (Itme.FLD_LEVEL == 130)
			{
				num2 = 50;
			}
			else if (Itme.FLD_LEVEL == 140)
			{
				num2 = 60;
			}
			else if (Itme.FLD_LEVEL == 150)
			{
				num2 = 70;
			}
			else if (Itme.FLD_LEVEL >= 160)
			{
				num2 = 80;
			}
			物品属性_障力增加 += num3 * num2;
			switch (num3)
			{
			case 6:
				物品属性_障力增加 += 155;
				break;
			case 7:
				物品属性_障力增加 += 195;
				break;
			case 8:
				物品属性_障力增加 += 260;
				break;
			case 9:
				物品属性_障力增加 += 375;
				break;
			case 10:
				物品属性_障力增加 += 615;
				break;
			case 11:
				物品属性_障力增加 += 905;
				break;
			case 12:
				物品属性_障力增加 += 1295;
				break;
			case 13:
				物品属性_障力增加 += 1685;
				break;
			case 14:
				物品属性_障力增加 += 2125;
				break;
			case 15:
				物品属性_障力增加 += 2565;
				break;
			}
			break;
		}
		case 2:
		case 5:
		{
			int num4 = 0;
			int num5 = 物品属性强 + (int)物品属性_追加强化;
			if (Itme.FLD_LEVEL <= 80)
			{
				num4 = 5;
			}
			else if (Itme.FLD_LEVEL == 90)
			{
				num4 = 7;
			}
			else if (Itme.FLD_LEVEL == 100)
			{
				num4 = 9;
			}
			else if (Itme.FLD_LEVEL == 110)
			{
				num4 = 11;
			}
			else if (Itme.FLD_LEVEL == 120)
			{
				num4 = 13;
			}
			else if (Itme.FLD_LEVEL == 130)
			{
				num4 = 15;
			}
			else if (Itme.FLD_LEVEL == 140)
			{
				num4 = 17;
			}
			else if (Itme.FLD_LEVEL == 150)
			{
				num4 = 22;
			}
			else if (Itme.FLD_LEVEL >= 160)
			{
				num4 = 27;
			}
			物品属性_障力增加 += num5 * num4;
			switch (num5)
			{
			case 6:
				物品属性_障力增加 += 5;
				break;
			case 7:
				物品属性_障力增加 += 15;
				break;
			case 8:
				物品属性_障力增加 += 33;
				break;
			case 9:
				物品属性_障力增加 += 55;
				break;
			case 10:
				物品属性_障力增加 += 124;
				break;
			case 11:
				物品属性_障力增加 += 207;
				break;
			case 12:
				物品属性_障力增加 += 305;
				break;
			case 13:
				物品属性_障力增加 += 443;
				break;
			case 14:
				物品属性_障力增加 += 611;
				break;
			case 15:
				物品属性_障力增加 += 814;
				break;
			}
			break;
		}
		case 6:
		{
			int num = 0;
			if (Itme.FLD_LEVEL <= 55)
			{
				num = 1;
			}
			else if (Itme.FLD_LEVEL <= 65)
			{
				num = 2;
			}
			else if (Itme.FLD_LEVEL <= 75)
			{
				num = 3;
			}
			else if (Itme.FLD_LEVEL <= 85)
			{
				num = 5;
			}
			else if (Itme.FLD_LEVEL == 95)
			{
				num = 7;
			}
			else if (Itme.FLD_LEVEL == 105)
			{
				num = 9;
			}
			else if (Itme.FLD_LEVEL == 115)
			{
				num = 11;
			}
			else if (Itme.FLD_LEVEL == 125)
			{
				num = 13;
			}
			else if (Itme.FLD_LEVEL == 130)
			{
				num = 14;
			}
			else if (Itme.FLD_LEVEL == 135)
			{
				num = 15;
			}
			else if (Itme.FLD_LEVEL == 140)
			{
				num = 16;
			}
			else if (Itme.FLD_LEVEL == 145)
			{
				num = 17;
			}
			else if (Itme.FLD_LEVEL == 150)
			{
				num = 18;
			}
			else if (Itme.FLD_LEVEL == 155)
			{
				num = 22;
			}
			else if (Itme.FLD_LEVEL >= 160)
			{
				num = 24;
			}
			物品属性_障力增加 += 物品属性强 * num;
			if (物品属性强 > 5)
			{
				switch (物品属性强)
				{
				case 6:
					物品属性_障力增加 += 5;
					break;
				case 7:
					物品属性_障力增加 += 15;
					break;
				case 8:
					物品属性_障力增加 += 33;
					break;
				case 9:
					物品属性_障力增加 += 55;
					break;
				case 10:
					物品属性_障力增加 += 124;
					break;
				case 11:
					物品属性_障力增加 += 207;
					break;
				case 12:
					物品属性_障力增加 += 305;
					break;
				case 13:
					物品属性_障力增加 += 443;
					break;
				case 14:
					物品属性_障力增加 += 611;
					break;
				case 15:
					物品属性_障力增加 += 814;
					break;
				}
			}
			break;
		}
		}
		return 0;
	}

	// Nghiệp vụ: tính các thuộc tính chiến đấu của vật phẩm loại vũ khí.
	private void CalculateWeaponAttributes(ItmeClass item)
	{
		ItmeClass Itme = item;
		try
		{
			switch (物品属性强)
			{
			case 1:
				SucTanCongCuaVatPhamTruoc += 6;
				SucTanCongCuaVatPhamSau += 6;
				物品武功命中++;
				break;
			case 2:
				SucTanCongCuaVatPhamTruoc += 12;
				SucTanCongCuaVatPhamSau += 12;
				物品武功命中 += 2;
				break;
			case 3:
				SucTanCongCuaVatPhamTruoc += 18;
				SucTanCongCuaVatPhamSau += 18;
				物品武功命中 += 3;
				break;
			case 4:
				SucTanCongCuaVatPhamTruoc += 24;
				SucTanCongCuaVatPhamSau += 24;
				物品武功命中 += 4;
				break;
			case 5:
				if (Itme.FLD_UP_LEVEL == 1)
				{
					SucTanCongCuaVatPhamTruoc += 32;
					SucTanCongCuaVatPhamSau += 32;
					物品武功命中 += 5;
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 30;
					SucTanCongCuaVatPhamSau += 30;
					物品武功命中 += 5;
				}
				break;
			case 6:
				if (Itme.FLD_UP_LEVEL == 1)
				{
					SucTanCongCuaVatPhamTruoc += 46;
					SucTanCongCuaVatPhamSau += 46;
					物品武功命中 += 7;
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 38;
					SucTanCongCuaVatPhamSau += 38;
					物品武功命中 += 7;
				}
				break;
			case 7:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 64;
						SucTanCongCuaVatPhamSau += 64;
						物品武功命中 += 9;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 52;
						SucTanCongCuaVatPhamSau += 52;
						物品武功命中 += 9;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 46;
					SucTanCongCuaVatPhamSau += 46;
					物品武功命中 += 9;
				}
				break;
			case 8:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 89;
						SucTanCongCuaVatPhamSau += 89;
						物品武功命中 += 11;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 72;
						SucTanCongCuaVatPhamSau += 72;
						物品武功命中 += 11;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 54;
					SucTanCongCuaVatPhamSau += 54;
					物品武功命中 += 11;
				}
				break;
			case 9:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 124;
						SucTanCongCuaVatPhamSau += 124;
						物品武功命中 += 13;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 102;
						SucTanCongCuaVatPhamSau += 102;
						物品武功命中 += 13;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 62;
					SucTanCongCuaVatPhamSau += 62;
					物品武功命中 += 13;
				}
				break;
			case 10:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 194;
						SucTanCongCuaVatPhamSau += 194;
						物品武功命中 += 15;
						物品属性_全部气功等级增加++;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 162;
						SucTanCongCuaVatPhamSau += 162;
						物品武功命中 += 15;
						物品属性_全部气功等级增加++;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 70;
					SucTanCongCuaVatPhamSau += 70;
					物品武功命中 += 15;
					物品属性_全部气功等级增加++;
				}
				break;
			case 11:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 212;
						SucTanCongCuaVatPhamSau += 212;
						物品武功命中 += 17;
						物品属性_全部气功等级增加 += 2;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 177;
						SucTanCongCuaVatPhamSau += 177;
						物品武功命中 += 17;
						物品属性_全部气功等级增加 += 2;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 85;
					SucTanCongCuaVatPhamSau += 85;
					物品武功命中 += 17;
					物品属性_全部气功等级增加 += 2;
				}
				break;
			case 12:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 242;
						SucTanCongCuaVatPhamSau += 242;
						物品武功命中 += 19;
						物品属性_全部气功等级增加 += 3;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 197;
						SucTanCongCuaVatPhamSau += 197;
						物品武功命中 += 19;
						物品属性_全部气功等级增加 += 3;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 105;
					SucTanCongCuaVatPhamSau += 105;
					物品武功命中 += 19;
					物品属性_全部气功等级增加 += 3;
				}
				break;
			case 13:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 277;
						SucTanCongCuaVatPhamSau += 277;
						物品武功命中 += 20;
						物品属性_全部气功等级增加 += 4;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 222;
						SucTanCongCuaVatPhamSau += 222;
						物品武功命中 += 20;
						物品属性_全部气功等级增加 += 3;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 130;
					SucTanCongCuaVatPhamSau += 130;
					物品武功命中 += 20;
					物品属性_全部气功等级增加 += 3;
				}
				break;
			case 14:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 347;
						SucTanCongCuaVatPhamSau += 347;
						物品武功命中 += 21;
						物品属性_全部气功等级增加 += 4;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 282;
						SucTanCongCuaVatPhamSau += 282;
						物品武功命中 += 21;
						物品属性_全部气功等级增加 += 3;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 190;
					SucTanCongCuaVatPhamSau += 190;
					物品武功命中 += 21;
					物品属性_全部气功等级增加 += 3;
				}
				break;
			case 15:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 417;
						SucTanCongCuaVatPhamSau += 417;
						物品武功命中 += 22;
						物品属性_全部气功等级增加 += 4;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 352;
						SucTanCongCuaVatPhamSau += 352;
						物品武功命中 += 22;
						物品属性_全部气功等级增加 += 3;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 260;
					SucTanCongCuaVatPhamSau += 260;
					物品武功命中 += 22;
					物品属性_全部气功等级增加 += 3;
				}
				break;
			case 16:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 452;
						SucTanCongCuaVatPhamSau += 452;
						物品武功命中 += 23;
						物品属性_全部气功等级增加 += 4;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 387;
						SucTanCongCuaVatPhamSau += 387;
						物品武功命中 += 23;
						物品属性_全部气功等级增加 += 3;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 295;
					SucTanCongCuaVatPhamSau += 295;
					物品武功命中 += 23;
					物品属性_全部气功等级增加 += 3;
				}
				强化锁定气功 += 2;
				break;
			case 17:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 487;
						SucTanCongCuaVatPhamSau += 487;
						物品武功命中 += 24;
						物品属性_全部气功等级增加 += 4;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 422;
						SucTanCongCuaVatPhamSau += 422;
						物品武功命中 += 24;
						物品属性_全部气功等级增加 += 3;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 330;
					SucTanCongCuaVatPhamSau += 330;
					物品武功命中 += 24;
					物品属性_全部气功等级增加 += 3;
				}
				强化锁定气功 += 2;
				break;
			case 18:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 522;
						SucTanCongCuaVatPhamSau += 522;
						物品武功命中 += 25;
						物品属性_全部气功等级增加 += 4;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 457;
						SucTanCongCuaVatPhamSau += 457;
						物品武功命中 += 25;
						物品属性_全部气功等级增加 += 3;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 365;
					SucTanCongCuaVatPhamSau += 365;
					物品武功命中 += 25;
					物品属性_全部气功等级增加 += 3;
				}
				强化锁定气功 += 2;
				break;
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						SucTanCongCuaVatPhamTruoc += 557;
						SucTanCongCuaVatPhamSau += 557;
						物品武功命中 += 26;
						物品属性_全部气功等级增加 += 4;
					}
					else
					{
						SucTanCongCuaVatPhamTruoc += 492;
						SucTanCongCuaVatPhamSau += 492;
						物品武功命中 += 26;
						物品属性_全部气功等级增加 += 3;
					}
				}
				else
				{
					SucTanCongCuaVatPhamTruoc += 400;
					SucTanCongCuaVatPhamSau += 400;
					物品武功命中 += 26;
					物品属性_全部气功等级增加 += 3;
				}
				强化锁定气功 += 2;
				break;
			}
			if (物品属性强 >= 7)
			{
				ConcurrentDictionary<int, Itimesx> concurrentDictionary = new ConcurrentDictionary<int, Itimesx>();
				concurrentDictionary.TryAdd(0, 属性1);
				concurrentDictionary.TryAdd(1, 属性2);
				concurrentDictionary.TryAdd(2, 属性3);
				concurrentDictionary.TryAdd(3, 属性4);
				for (int i = 0; i < 4; i++)
				{
					if (concurrentDictionary[i].属性类型 == 0)
					{
						continue;
					}
					int 属性数量 = concurrentDictionary[i].属性数量;
					switch (concurrentDictionary[i].属性类型)
					{
					case 7:
						if (物品属性强 == 7)
						{
							if (i < 2)
							{
								物品属性_武功攻击力++;
							}
						}
						else if (物品属性强 <= 12)
						{
							物品属性_武功攻击力 += 物品属性强 - 7;
						}
						else if (物品属性强 <= 14)
						{
							double num3 = Math.Round((double)属性数量 / 4.0);
							物品属性_武功攻击力 += 物品属性强 - 7 + (int)num3;
						}
						else
						{
							double num4 = Math.Round((double)属性数量 / 4.0);
							物品属性_武功攻击力 += 物品属性强 - 8 + (int)num4;
						}
						break;
					case 8:
						if (物品属性强 >= 13)
						{
							物品属性_全部气功等级增加++;
						}
						break;
					case 10:
						if (物品属性强 == 7)
						{
							if (i < 2)
							{
								物品属性_追加伤害值++;
							}
						}
						else if (物品属性强 <= 12)
						{
							物品属性_追加伤害值 += 物品属性强 - 7;
						}
						else if (物品属性强 <= 14)
						{
							物品属性_追加伤害值 += 物品属性强 - 7 + (int)Math.Round((double)属性数量 / 4.0);
						}
						else
						{
							物品属性_追加伤害值 += 物品属性强 - 8 + (int)Math.Round((double)属性数量 / 4.0);
						}
						break;
					case 3:
						if (物品属性强 == 7)
						{
							if (i < 2)
							{
								物品属性_生命力增加++;
							}
						}
						else if (物品属性强 <= 12)
						{
							物品属性_生命力增加 += 物品属性强 - 7;
						}
						else if (物品属性强 <= 14)
						{
							物品属性_生命力增加 += 物品属性强 - 7 + (int)Math.Round((double)属性数量 / 4.0);
						}
						else
						{
							物品属性_生命力增加 += 物品属性强 - 8 + (int)Math.Round((double)属性数量 / 4.0);
						}
						break;
					case 1:
						if (物品属性强 == 7)
						{
							if (i < 2)
							{
								SucTanCongCuaVatPhamTruoc++;
								SucTanCongCuaVatPhamSau++;
							}
						}
						else if (物品属性强 <= 12)
						{
							SucTanCongCuaVatPhamTruoc += 物品属性强 - 7;
							SucTanCongCuaVatPhamSau += 物品属性强 - 7;
						}
						else if (物品属性强 <= 14)
						{
							double num = Math.Round((double)属性数量 / 4.0);
							SucTanCongCuaVatPhamTruoc += 物品属性强 - 7 + (int)num;
							SucTanCongCuaVatPhamSau += 物品属性强 - 7 + (int)num;
						}
						else
						{
							double num2 = Math.Round((double)属性数量 / 4.0);
							SucTanCongCuaVatPhamTruoc += 物品属性强 - 8 + (int)num2;
							SucTanCongCuaVatPhamSau += 物品属性强 - 8 + (int)num2;
						}
						break;
					}
				}
				concurrentDictionary.Clear();
			}
			int 附魂加攻击 = World.PhuHonTangTanCong;
			int num5 = 1;
			if (FLD_FJ_觉醒 > 0)
			{
				int num6 = FLD_FJ_觉醒 * 附魂加攻击;
				int num7 = FLD_FJ_觉醒 * num5 / World.PhuHonTangSucChienDau;
				SucTanCongCuaVatPhamTruoc += num6;
				SucTanCongCuaVatPhamSau += num6;
				物品对人战斗力 += num7;
			}
		}
		catch
		{
		}
	}

	// Nghiệp vụ: tính các thuộc tính phòng thủ của vật phẩm loại trang phục.
	private void CalculateArmorAttributes(ItmeClass item)
	{
		ItmeClass Itme = item;
		try
		{
			switch (物品属性强)
			{
			case 1:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 6;
					}
					else
					{
						物品防御力 += 4;
					}
				}
				else
				{
					物品防御力 += 3;
				}
				break;
			case 2:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 16;
					}
					else
					{
						物品防御力 += 12;
					}
				}
				else
				{
					物品防御力 += 9;
				}
				break;
			case 3:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 30;
					}
					else
					{
						物品防御力 += 24;
					}
				}
				else
				{
					物品防御力 += 18;
				}
				break;
			case 4:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 48;
					}
					else
					{
						物品防御力 += 40;
					}
				}
				else
				{
					物品防御力 += 30;
				}
				break;
			case 5:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 70;
					}
					else
					{
						物品防御力 += 60;
					}
				}
				else
				{
					物品防御力 += 45;
				}
				break;
			case 6:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 98;
						物品属性_降低伤害值 += 5;
					}
					else
					{
						物品防御力 += 84;
						物品属性_降低伤害值 += 5;
					}
				}
				else
				{
					物品防御力 += 63;
					物品属性_生命力增加 += 5;
				}
				break;
			case 7:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 130;
						物品属性_降低伤害值 += 10;
					}
					else
					{
						物品防御力 += 112;
						物品属性_降低伤害值 += 10;
					}
					if (Itme.FLD_NJ != 0)
					{
						break;
					}
					switch (Itme.FLD_LEVEL)
					{
					case 140:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 70;
						}
						else
						{
							物品对怪防御力 += 70;
						}
						break;
					case 150:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 84;
						}
						else
						{
							物品对怪防御力 += 70;
						}
						break;
					case 160:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 98;
						}
						else
						{
							物品对怪防御力 += 84;
						}
						break;
					}
				}
				else
				{
					物品防御力 += 84;
					物品属性_生命力增加 += 10;
				}
				break;
			case 8:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 166;
						物品属性_降低伤害值 += 15;
					}
					else
					{
						物品防御力 += 144;
						物品属性_降低伤害值 += 15;
					}
					if (Itme.FLD_NJ != 0)
					{
						break;
					}
					switch (Itme.FLD_LEVEL)
					{
					case 140:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 84;
						}
						else
						{
							物品对怪防御力 += 70;
						}
						break;
					case 150:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 98;
						}
						else
						{
							物品对怪防御力 += 84;
						}
						break;
					case 160:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 112;
						}
						else
						{
							物品对怪防御力 += 98;
						}
						break;
					}
				}
				else
				{
					物品防御力 += 108;
					物品属性_生命力增加 += 15;
				}
				break;
			case 9:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 206;
						物品属性_降低伤害值 += 25;
						物品属性_生命力增加 += 100;
					}
					else
					{
						物品防御力 += 180;
						物品属性_降低伤害值 += 20;
						物品属性_生命力增加 += 80;
					}
					if (Itme.FLD_NJ != 0)
					{
						break;
					}
					switch (Itme.FLD_LEVEL)
					{
					case 140:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 84;
						}
						else
						{
							物品对怪防御力 += 70;
						}
						break;
					case 150:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 98;
						}
						else
						{
							物品对怪防御力 += 84;
						}
						break;
					case 160:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 112;
						}
						else
						{
							物品对怪防御力 += 98;
						}
						break;
					}
				}
				else
				{
					物品防御力 += 135;
					物品属性_生命力增加 += 20;
				}
				break;
			case 10:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 261;
						物品属性_降低伤害值 += 40;
						物品属性_生命力增加 += 200;
					}
					else
					{
						物品防御力 += 230;
						物品属性_降低伤害值 += 30;
						物品属性_生命力增加 += 160;
					}
					if (Itme.FLD_NJ != 0)
					{
						break;
					}
					switch (Itme.FLD_LEVEL)
					{
					case 140:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 163;
						}
						else
						{
							物品对怪防御力 += 143;
						}
						break;
					case 150:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 183;
						}
						else
						{
							物品对怪防御力 += 163;
						}
						break;
					case 160:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 203;
						}
						else
						{
							物品对怪防御力 += 183;
						}
						break;
					}
				}
				else
				{
					物品防御力 += 165;
					物品属性_生命力增加 += 30;
				}
				break;
			case 11:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 299;
						物品属性_降低伤害值 += 50;
						物品属性_生命力增加 += 200;
					}
					else
					{
						物品防御力 += 265;
						物品属性_降低伤害值 += 40;
						物品属性_生命力增加 += 160;
					}
					if (Itme.FLD_NJ != 0)
					{
						break;
					}
					switch (Itme.FLD_LEVEL)
					{
					case 140:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 198;
						}
						else
						{
							物品对怪防御力 += 176;
						}
						break;
					case 150:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 220;
						}
						else
						{
							物品对怪防御力 += 198;
						}
						break;
					case 160:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 245;
						}
						else
						{
							物品对怪防御力 += 220;
						}
						break;
					}
				}
				else
				{
					物品防御力 += 200;
					物品属性_生命力增加 += 40;
				}
				break;
			case 12:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 351;
						物品属性_降低伤害值 += 60;
						物品属性_生命力增加 += 200;
					}
					else
					{
						物品防御力 += 315;
						物品属性_降低伤害值 += 50;
						物品属性_生命力增加 += 160;
					}
					if (Itme.FLD_NJ != 0)
					{
						break;
					}
					switch (Itme.FLD_LEVEL)
					{
					case 140:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 233;
						}
						else
						{
							物品对怪防御力 += 209;
						}
						break;
					case 150:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 257;
						}
						else
						{
							物品对怪防御力 += 233;
						}
						break;
					case 160:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 281;
						}
						else
						{
							物品对怪防御力 += 257;
						}
						break;
					}
				}
				else
				{
					物品防御力 += 250;
					物品属性_生命力增加 += 50;
				}
				break;
			case 13:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 409;
						物品属性_降低伤害值 += 70;
						物品属性_生命力增加 += 460;
					}
					else
					{
						物品防御力 += 365;
						物品属性_降低伤害值 += 60;
						物品属性_生命力增加 += 420;
					}
					if (Itme.FLD_NJ != 0)
					{
						break;
					}
					switch (Itme.FLD_LEVEL)
					{
					case 140:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 268;
						}
						else
						{
							物品对怪防御力 += 242;
						}
						break;
					case 150:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 294;
						}
						else
						{
							物品对怪防御力 += 268;
						}
						break;
					case 160:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 324;
						}
						else
						{
							物品对怪防御力 += 294;
						}
						break;
					}
				}
				else
				{
					物品防御力 += 300;
					物品属性_生命力增加 += 260;
				}
				break;
			case 14:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 467;
						物品属性_降低伤害值 += 80;
						物品属性_生命力增加 += 560;
					}
					else
					{
						物品防御力 += 415;
						物品属性_降低伤害值 += 70;
						物品属性_生命力增加 += 520;
					}
					if (Itme.FLD_NJ != 0)
					{
						break;
					}
					switch (Itme.FLD_LEVEL)
					{
					case 140:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 303;
						}
						else
						{
							物品对怪防御力 += 275;
						}
						break;
					case 150:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 330;
						}
						else
						{
							物品对怪防御力 += 303;
						}
						break;
					case 160:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 360;
						}
						else
						{
							物品对怪防御力 += 330;
						}
						break;
					}
				}
				else
				{
					物品防御力 += 350;
					物品属性_生命力增加 += 260;
				}
				break;
			case 15:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 525;
						物品属性_降低伤害值 += 90;
						物品属性_生命力增加 += 710;
					}
					else
					{
						物品防御力 += 465;
						物品属性_降低伤害值 += 80;
						物品属性_生命力增加 += 670;
					}
					if (Itme.FLD_NJ != 0)
					{
						break;
					}
					switch (Itme.FLD_LEVEL)
					{
					case 140:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 343;
						}
						else
						{
							物品对怪防御力 += 308;
						}
						break;
					case 150:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 371;
						}
						else
						{
							物品对怪防御力 += 343;
						}
						break;
					case 160:
						if (Itme.FLD_UP_LEVEL == 1)
						{
							物品对怪防御力 += 403;
						}
						else
						{
							物品对怪防御力 += 371;
						}
						break;
					}
				}
				else
				{
					物品防御力 += 400;
					物品属性_生命力增加 += 260;
				}
				break;
			case 16:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 583;
						物品属性_降低伤害值 += 90;
						物品属性_生命力增加 += 710;
					}
					else
					{
						物品防御力 += 515;
						物品属性_降低伤害值 += 80;
						物品属性_生命力增加 += 670;
					}
					if (Itme.FLD_NJ == 0)
					{
						switch (Itme.FLD_LEVEL)
						{
						case 140:
							if (Itme.FLD_UP_LEVEL == 1)
							{
								物品对怪防御力 += 343;
							}
							else
							{
								物品对怪防御力 += 315;
							}
							break;
						case 150:
							if (Itme.FLD_UP_LEVEL == 1)
							{
								物品对怪防御力 += 371;
							}
							else
							{
								物品对怪防御力 += 343;
							}
							break;
						case 160:
							if (Itme.FLD_UP_LEVEL == 1)
							{
								物品对怪防御力 += 403;
							}
							else
							{
								物品对怪防御力 += 371;
							}
							break;
						}
					}
				}
				else
				{
					物品防御力 += 450;
					物品属性_生命力增加 += 260;
				}
				强化锁定气功 += 2;
				break;
			case 17:
			case 18:
			case 19:
			case 20:
				if (Itme.FLD_LEVEL >= 60)
				{
					if (Itme.FLD_UP_LEVEL == 1)
					{
						物品防御力 += 641;
						物品属性_降低伤害值 += 90;
						物品属性_生命力增加 += 710;
					}
					else
					{
						物品防御力 += 565;
						物品属性_降低伤害值 += 80;
						物品属性_生命力增加 += 670;
					}
					if (Itme.FLD_NJ == 0)
					{
						switch (Itme.FLD_LEVEL)
						{
						case 140:
							if (Itme.FLD_UP_LEVEL == 1)
							{
								物品对怪防御力 += 343;
							}
							else
							{
								物品对怪防御力 += 315;
							}
							break;
						case 150:
							if (Itme.FLD_UP_LEVEL == 1)
							{
								物品对怪防御力 += 371;
							}
							else
							{
								物品对怪防御力 += 343;
							}
							break;
						case 160:
							if (Itme.FLD_UP_LEVEL == 1)
							{
								物品对怪防御力 += 403;
							}
							else
							{
								物品对怪防御力 += 371;
							}
							break;
						}
					}
				}
				else
				{
					物品防御力 += 500;
					物品属性_生命力增加 += 260;
				}
				强化锁定气功 += 2;
				break;
			}
			int 附魂加防御 = World.PhuHonTangPhongThu;
			int num = 1;
			if (FLD_FJ_觉醒 > 0)
			{
				int num2 = FLD_FJ_觉醒 * 附魂加防御;
				int num3 = FLD_FJ_觉醒 * num / World.PhuHonTangSucChienDau;
				物品防御力 += num2;
				物品对人战斗力 += num3;
			}
		}
		catch
		{
		}
	}

	// Nghiệp vụ: áp dụng mã cường hóa và cập nhật thuộc tính kích hoạt tương ứng.
	private void ApplyEnhancement(string enhancementCode, int triggeredAttributeIncrease)
	{
		string ysqh = enhancementCode; int 触发属性提升 = triggeredAttributeIncrease;
		try
		{
			if (!World.Itme.TryGetValue(BitConverter.ToInt32(物品ID, 0), out var value))
			{
				return;
			}
			switch (ysqh.Length)
			{
			case 8:
				物品属性阶段类型 = 0;
				物品属性阶段数 = 0;
				物品属性强类型 = int.Parse(ysqh.Substring(ysqh.Length - 8, 1));
				物品属性强 = int.Parse(ysqh.Substring(ysqh.Length - 2, 2)) + (int)物品属性_追加强化;
				switch (物品属性强类型)
				{
				case 1:
					if (FLD_xESIDE2 == 10)
					{
						物品武功命中 += 物品属性强;
						if (value.FLD_LEVEL >= 160)
						{
							if (EnhancementLevel < 4)
							{
								SucTanCongCuaVatPhamTruoc += 物品属性强 * 13;
								SucTanCongCuaVatPhamSau += 物品属性强 * 13;
							}
							else
							{
								SucTanCongCuaVatPhamTruoc += 39 + (物品属性强 - 3) * 28;
								SucTanCongCuaVatPhamSau += 39 + (物品属性强 - 3) * 28;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(160, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(160, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 150)
						{
							if (EnhancementLevel < 4)
							{
								SucTanCongCuaVatPhamTruoc += 物品属性强 * 11;
								SucTanCongCuaVatPhamSau += 物品属性强 * 11;
							}
							else
							{
								SucTanCongCuaVatPhamTruoc += 30 + (物品属性强 - 3) * 25;
								SucTanCongCuaVatPhamSau += 30 + (物品属性强 - 3) * 25;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(150, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(150, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 140)
						{
							if (物品属性强 < 4)
							{
								SucTanCongCuaVatPhamTruoc += 物品属性强 * 9;
								SucTanCongCuaVatPhamSau += 物品属性强 * 9;
							}
							else
							{
								SucTanCongCuaVatPhamTruoc += 28 + (物品属性强 - 3) * 21;
								SucTanCongCuaVatPhamSau += 28 + (物品属性强 - 3) * 21;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(140, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(140, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 130)
						{
							if (物品属性强 < 4)
							{
								SucTanCongCuaVatPhamTruoc += 物品属性强 * 7;
								SucTanCongCuaVatPhamSau += 物品属性强 * 7;
							}
							else
							{
								SucTanCongCuaVatPhamTruoc += 26 + (物品属性强 - 3) * 17;
								SucTanCongCuaVatPhamSau += 26 + (物品属性强 - 3) * 17;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(130, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(130, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 120)
						{
							if (物品属性强 < 4)
							{
								SucTanCongCuaVatPhamTruoc += 物品属性强 * 6;
								SucTanCongCuaVatPhamSau += 物品属性强 * 6;
							}
							else
							{
								SucTanCongCuaVatPhamTruoc += 20 + (物品属性强 - 3) * 15;
								SucTanCongCuaVatPhamSau += 20 + (物品属性强 - 3) * 15;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(120, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(120, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 115)
						{
							if (物品属性强 < 4)
							{
								SucTanCongCuaVatPhamTruoc += 物品属性强 * 5;
								SucTanCongCuaVatPhamSau += 物品属性强 * 5;
							}
							else
							{
								SucTanCongCuaVatPhamTruoc += 15 + (物品属性强 - 3) * 9;
								SucTanCongCuaVatPhamSau += 15 + (物品属性强 - 3) * 9;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(115, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(115, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 100)
						{
							if (物品属性强 < 4)
							{
								SucTanCongCuaVatPhamTruoc += 物品属性强 * 4;
								SucTanCongCuaVatPhamSau += 物品属性强 * 4;
							}
							else
							{
								SucTanCongCuaVatPhamTruoc += 11 + (物品属性强 - 3) * 7;
								SucTanCongCuaVatPhamSau += 11 + (物品属性强 - 3) * 7;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(100, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(100, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 80)
						{
							if (物品属性强 < 4)
							{
								SucTanCongCuaVatPhamTruoc += 物品属性强 * 3;
								SucTanCongCuaVatPhamSau += 物品属性强 * 3;
							}
							else
							{
								SucTanCongCuaVatPhamTruoc += 9 + (物品属性强 - 3) * 5;
								SucTanCongCuaVatPhamSau += 9 + (物品属性强 - 3) * 5;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(80, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(80, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 60)
						{
							if (物品属性强 < 4)
							{
								SucTanCongCuaVatPhamTruoc += 物品属性强 * 2;
								SucTanCongCuaVatPhamSau += 物品属性强 * 2;
							}
							else
							{
								SucTanCongCuaVatPhamTruoc += 6 + (物品属性强 - 3) * 3;
								SucTanCongCuaVatPhamSau += 6 + (物品属性强 - 3) * 3;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(60, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(60, 物品属性强);
							}
						}
					}
					else
					{
						CalculateWeaponAttributes(value);
					}
					break;
				case 2:
					switch (FLD_xESIDE2)
					{
					case 1:
						CalculateArmorAttributes(value);
						GetItemBarrierPower(value, 物品属性强);
						break;
					case 2:
					case 5:
						switch (物品属性强)
						{
						case 1:
							物品防御力 += 3;
							break;
						case 2:
							物品防御力 += 6;
							break;
						case 3:
							物品防御力 += 9;
							break;
						case 4:
							物品防御力 += 12;
							break;
						case 5:
							物品防御力 += 15;
							break;
						case 6:
							物品防御力 += 19;
							if (value.FLD_LEVEL >= 60)
							{
								物品属性_降低伤害值 += 5;
							}
							else
							{
								物品属性_生命力增加 += 5;
							}
							break;
						case 7:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 25;
									物品属性_降低伤害值 += 10;
								}
								else
								{
									物品防御力 += 23;
									物品属性_降低伤害值 += 10;
								}
								if (value.FLD_NJ != 0)
								{
									break;
								}
								switch (value.FLD_LEVEL)
								{
								case 140:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 49;
									}
									else
									{
										物品对怪防御力 += 35;
									}
									break;
								case 150:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 63;
									}
									else
									{
										物品对怪防御力 += 49;
									}
									break;
								case 160:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 78;
									}
									else
									{
										物品对怪防御力 += 63;
									}
									break;
								}
							}
							else
							{
								物品防御力 += 23;
								物品属性_生命力增加 += 10;
							}
							break;
						case 8:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 34;
									物品属性_降低伤害值 += 15;
								}
								else
								{
									物品防御力 += 29;
									物品属性_降低伤害值 += 15;
								}
								if (value.FLD_NJ != 0)
								{
									break;
								}
								switch (value.FLD_LEVEL)
								{
								case 140:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 49;
									}
									else
									{
										物品对怪防御力 += 35;
									}
									break;
								case 150:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 63;
									}
									else
									{
										物品对怪防御力 += 49;
									}
									break;
								case 160:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 78;
									}
									else
									{
										物品对怪防御力 += 63;
									}
									break;
								}
							}
							else
							{
								物品防御力 += 28;
								物品属性_生命力增加 += 15;
							}
							break;
						case 9:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 46;
									物品属性_生命力增加 += 100;
									物品属性_降低伤害值 += 25;
								}
								else
								{
									物品防御力 += 38;
									物品属性_生命力增加 += 80;
									物品属性_降低伤害值 += 20;
								}
								if (value.FLD_NJ != 0)
								{
									break;
								}
								switch (value.FLD_LEVEL)
								{
								case 140:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 49;
									}
									else
									{
										物品对怪防御力 += 35;
									}
									break;
								case 150:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 63;
									}
									else
									{
										物品对怪防御力 += 49;
									}
									break;
								case 160:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 78;
									}
									else
									{
										物品对怪防御力 += 63;
									}
									break;
								}
							}
							else
							{
								物品防御力 += 35;
								物品属性_生命力增加 += 20;
							}
							break;
						case 10:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 64;
									物品属性_生命力增加 += 200;
									物品属性_降低伤害值 += 40;
								}
								else
								{
									物品防御力 += 53;
									物品属性_生命力增加 += 160;
									物品属性_降低伤害值 += 30;
								}
								if (value.FLD_NJ != 0)
								{
									break;
								}
								switch (value.FLD_LEVEL)
								{
								case 140:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 113;
									}
									else
									{
										物品对怪防御力 += 93;
									}
									break;
								case 150:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 133;
									}
									else
									{
										物品对怪防御力 += 113;
									}
									break;
								case 160:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 154;
									}
									else
									{
										物品对怪防御力 += 133;
									}
									break;
								}
							}
							else
							{
								物品防御力 += 48;
								物品属性_生命力增加 += 30;
							}
							break;
						case 11:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 79;
									物品属性_生命力增加 += 200;
									物品属性_降低伤害值 += 50;
								}
								else
								{
									物品防御力 += 68;
									物品属性_生命力增加 += 160;
									物品属性_降低伤害值 += 40;
								}
								if (value.FLD_NJ != 0)
								{
									break;
								}
								switch (value.FLD_LEVEL)
								{
								case 140:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 143;
									}
									else
									{
										物品对怪防御力 += 121;
									}
									break;
								case 150:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 165;
									}
									else
									{
										物品对怪防御力 += 143;
									}
									break;
								case 160:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 188;
									}
									else
									{
										物品对怪防御力 += 165;
									}
									break;
								}
							}
							else
							{
								物品防御力 += 62;
								物品属性_生命力增加 += 40;
							}
							break;
						case 12:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 94;
									物品属性_生命力增加 += 200;
									物品属性_降低伤害值 += 60;
								}
								else
								{
									物品防御力 += 83;
									物品属性_生命力增加 += 160;
									物品属性_降低伤害值 += 50;
								}
								if (value.FLD_NJ != 0)
								{
									break;
								}
								switch (value.FLD_LEVEL)
								{
								case 140:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 173;
									}
									else
									{
										物品对怪防御力 += 149;
									}
									break;
								case 150:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 197;
									}
									else
									{
										物品对怪防御力 += 173;
									}
									break;
								case 160:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 222;
									}
									else
									{
										物品对怪防御力 += 197;
									}
									break;
								}
							}
							else
							{
								物品防御力 += 77;
								物品属性_生命力增加 += 50;
							}
							break;
						case 13:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 109;
									物品属性_生命力增加 += 460;
									物品属性_降低伤害值 += 70;
								}
								else
								{
									物品防御力 += 98;
									物品属性_生命力增加 += 420;
									物品属性_降低伤害值 += 60;
								}
								if (value.FLD_NJ != 0)
								{
									break;
								}
								switch (value.FLD_LEVEL)
								{
								case 140:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 203;
									}
									else
									{
										物品对怪防御力 += 177;
									}
									break;
								case 150:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 229;
									}
									else
									{
										物品对怪防御力 += 203;
									}
									break;
								case 160:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 257;
									}
									else
									{
										物品对怪防御力 += 229;
									}
									break;
								}
							}
							else
							{
								物品防御力 += 92;
								物品属性_生命力增加 += 260;
							}
							break;
						case 14:
							if (value.FLD_LEVEL >= 130)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 129;
									物品属性_生命力增加 += 560;
									物品属性_降低伤害值 += 80;
								}
								else
								{
									物品防御力 += 118;
									物品属性_生命力增加 += 520;
									物品属性_降低伤害值 += 70;
								}
								if (value.FLD_NJ != 0)
								{
									break;
								}
								switch (value.FLD_LEVEL)
								{
								case 140:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 233;
									}
									else
									{
										物品对怪防御力 += 205;
									}
									break;
								case 150:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 261;
									}
									else
									{
										物品对怪防御力 += 233;
									}
									break;
								case 160:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 288;
									}
									else
									{
										物品对怪防御力 += 261;
									}
									break;
								}
							}
							else if (value.FLD_LEVEL >= 60)
							{
								物品防御力 += 113;
								物品属性_生命力增加 += 520;
								物品属性_降低伤害值 += 70;
							}
							else
							{
								物品防御力 += 107;
								物品属性_生命力增加 += 260;
							}
							break;
						case 15:
							if (value.FLD_LEVEL >= 130)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 149;
									物品属性_生命力增加 += 710;
									物品属性_降低伤害值 += 90;
								}
								else
								{
									物品防御力 += 138;
									物品属性_生命力增加 += 670;
									物品属性_降低伤害值 += 80;
								}
								if (value.FLD_NJ != 0)
								{
									break;
								}
								switch (value.FLD_LEVEL)
								{
								case 140:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 263;
									}
									else
									{
										物品对怪防御力 += 233;
									}
									break;
								case 150:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 293;
									}
									else
									{
										物品对怪防御力 += 263;
									}
									break;
								case 160:
									if (value.FLD_UP_LEVEL == 1)
									{
										物品对怪防御力 += 323;
									}
									else
									{
										物品对怪防御力 += 293;
									}
									break;
								}
							}
							else if (value.FLD_LEVEL >= 60)
							{
								物品防御力 += 128;
								物品属性_生命力增加 += 670;
								物品属性_降低伤害值 += 80;
							}
							else
							{
								物品防御力 += 122;
								物品属性_生命力增加 += 260;
							}
							break;
						case 16:
							if (value.FLD_LEVEL >= 130)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 169;
									物品属性_生命力增加 += 710;
									物品属性_降低伤害值 += 90;
								}
								else
								{
									物品防御力 += 158;
									物品属性_生命力增加 += 670;
									物品属性_降低伤害值 += 80;
								}
								if (value.FLD_NJ == 0)
								{
									switch (value.FLD_LEVEL)
									{
									case 140:
										if (value.FLD_UP_LEVEL == 1)
										{
											物品对怪防御力 += 263;
										}
										else
										{
											物品对怪防御力 += 233;
										}
										break;
									case 150:
										if (value.FLD_UP_LEVEL == 1)
										{
											物品对怪防御力 += 293;
										}
										else
										{
											物品对怪防御力 += 263;
										}
										break;
									case 160:
										if (value.FLD_UP_LEVEL == 1)
										{
											物品对怪防御力 += 323;
										}
										else
										{
											物品对怪防御力 += 293;
										}
										break;
									}
								}
							}
							else if (value.FLD_LEVEL >= 60)
							{
								物品防御力 += 143;
								物品属性_生命力增加 += 670;
								物品属性_降低伤害值 += 80;
							}
							else
							{
								物品防御力 += 137;
								物品属性_生命力增加 += 260;
							}
							强化锁定气功 += 2;
							break;
						case 17:
						case 18:
						case 19:
						case 20:
							if (value.FLD_LEVEL >= 130)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 189;
									物品属性_生命力增加 += 710;
									物品属性_降低伤害值 += 90;
								}
								else
								{
									物品防御力 += 178;
									物品属性_生命力增加 += 670;
									物品属性_降低伤害值 += 80;
								}
								if (value.FLD_NJ == 0)
								{
									switch (value.FLD_LEVEL)
									{
									case 140:
										if (value.FLD_UP_LEVEL == 1)
										{
											物品对怪防御力 += 263;
										}
										else
										{
											物品对怪防御力 += 233;
										}
										break;
									case 150:
										if (value.FLD_UP_LEVEL == 1)
										{
											物品对怪防御力 += 293;
										}
										else
										{
											物品对怪防御力 += 263;
										}
										break;
									case 160:
										if (value.FLD_UP_LEVEL == 1)
										{
											物品对怪防御力 += 323;
										}
										else
										{
											物品对怪防御力 += 293;
										}
										break;
									}
								}
							}
							else if (value.FLD_LEVEL >= 60)
							{
								物品防御力 += 158;
								物品属性_生命力增加 += 670;
								物品属性_降低伤害值 += 80;
							}
							else
							{
								物品防御力 += 152;
								物品属性_生命力增加 += 260;
							}
							强化锁定气功 += 2;
							break;
						}
						GetItemBarrierPower(value, 物品属性强);
						break;
					case 6:
						switch (物品属性强)
						{
						case 1:
							物品防御力 += 3;
							break;
						case 2:
							物品防御力 += 6;
							break;
						case 3:
							物品防御力 += 9;
							break;
						case 4:
							物品防御力 += 12;
							break;
						case 5:
							物品防御力 += 15;
							break;
						case 6:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 19;
									物品属性_生命力增加 += 45;
								}
								else
								{
									物品防御力 += 19;
									物品属性_生命力增加 += 40;
								}
							}
							else
							{
								物品防御力 += 18;
								物品属性_生命力增加 += 30;
							}
							break;
						case 7:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 24;
									物品属性_生命力增加 += 90;
								}
								else
								{
									物品防御力 += 23;
									物品属性_生命力增加 += 80;
								}
								if (value.FLD_NJ == 0)
								{
									switch (value.FLD_LEVEL)
									{
									case 135:
									case 145:
										物品对怪防御力 += 35;
										break;
									case 160:
										物品对怪防御力 += 49;
										break;
									}
								}
							}
							else
							{
								物品防御力 += 21;
								物品属性_生命力增加 += 60;
							}
							break;
						case 8:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 32;
									物品属性_生命力增加 += 155;
								}
								else
								{
									物品防御力 += 29;
									物品属性_生命力增加 += 140;
								}
								if (value.FLD_NJ == 0)
								{
									switch (value.FLD_LEVEL)
									{
									case 135:
									case 145:
										物品对怪防御力 += 35;
										break;
									case 160:
										物品对怪防御力 += 49;
										break;
									}
								}
							}
							else
							{
								物品防御力 += 25;
								物品属性_生命力增加 += 110;
							}
							break;
						case 9:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 44;
									物品属性_生命力增加 += 220;
								}
								else
								{
									物品防御力 += 38;
									物品属性_生命力增加 += 200;
								}
								if (value.FLD_NJ == 0)
								{
									switch (value.FLD_LEVEL)
									{
									case 135:
									case 145:
										物品对怪防御力 += 35;
										break;
									case 160:
										物品对怪防御力 += 49;
										break;
									}
								}
							}
							else
							{
								物品防御力 += 31;
								物品属性_生命力增加 += 160;
							}
							break;
						case 10:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 62;
									物品属性_生命力增加 += 330;
								}
								else
								{
									物品防御力 += 53;
									物品属性_生命力增加 += 300;
								}
								if (value.FLD_NJ == 0)
								{
									switch (value.FLD_LEVEL)
									{
									case 135:
									case 145:
										物品对怪防御力 += 93;
										break;
									case 160:
										物品对怪防御力 += 113;
										break;
									}
								}
							}
							else
							{
								物品防御力 += 43;
								物品属性_生命力增加 += 250;
							}
							break;
						case 11:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 77;
									物品属性_生命力增加 += 330;
								}
								else
								{
									物品防御力 += 68;
									物品属性_生命力增加 += 300;
								}
								if (value.FLD_NJ == 0)
								{
									switch (value.FLD_LEVEL)
									{
									case 135:
									case 145:
										物品对怪防御力 += 121;
										break;
									case 160:
										物品对怪防御力 += 143;
										break;
									}
								}
							}
							else
							{
								物品防御力 += 58;
								物品属性_生命力增加 += 250;
							}
							break;
						case 12:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 92;
									物品属性_生命力增加 += 330;
								}
								else
								{
									物品防御力 += 83;
									物品属性_生命力增加 += 300;
								}
								if (value.FLD_NJ == 0)
								{
									switch (value.FLD_LEVEL)
									{
									case 135:
									case 145:
										物品对怪防御力 += 149;
										break;
									case 160:
										物品对怪防御力 += 173;
										break;
									}
								}
							}
							else
							{
								物品防御力 += 73;
								物品属性_生命力增加 += 250;
							}
							break;
						case 13:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 107;
									物品属性_生命力增加 += 590;
								}
								else
								{
									物品防御力 += 98;
									物品属性_生命力增加 += 560;
								}
								if (value.FLD_NJ == 0)
								{
									switch (value.FLD_LEVEL)
									{
									case 135:
									case 145:
										物品对怪防御力 += 177;
										break;
									case 160:
										物品对怪防御力 += 203;
										break;
									}
								}
							}
							else
							{
								物品防御力 += 88;
								物品属性_生命力增加 += 510;
							}
							break;
						case 14:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 127;
									物品属性_生命力增加 += 710;
								}
								else
								{
									物品防御力 += 118;
									物品属性_生命力增加 += 610;
								}
								if (value.FLD_NJ == 0)
								{
									switch (value.FLD_LEVEL)
									{
									case 135:
									case 145:
										物品对怪防御力 += 205;
										break;
									case 160:
										物品对怪防御力 += 233;
										break;
									}
								}
							}
							else
							{
								物品防御力 += 108;
								物品属性_生命力增加 += 510;
							}
							break;
						case 15:
						case 16:
						case 17:
						case 18:
						case 19:
						case 20:
							if (value.FLD_LEVEL >= 60)
							{
								if (value.FLD_UP_LEVEL == 1)
								{
									物品防御力 += 147;
									物品属性_生命力增加 += 950;
								}
								else
								{
									物品防御力 += 138;
									物品属性_生命力增加 += 810;
								}
								if (value.FLD_NJ == 0)
								{
									switch (value.FLD_LEVEL)
									{
									case 135:
									case 145:
										物品对怪防御力 += 233;
										break;
									case 160:
										物品对怪防御力 += 263;
										break;
									}
								}
							}
							else
							{
								物品防御力 += 128;
								物品属性_生命力增加 += 510;
							}
							break;
						}
						GetItemBarrierPower(value, 物品属性强);
						break;
					case 7:
						if (value.FLD_LEVEL >= 150)
						{
							if (物品属性强 >= 10)
							{
								物品武功回避 += 物品属性强 + 10;
							}
							else if (物品属性强 >= 9)
							{
								物品武功回避 += 物品属性强 + 6;
							}
							else if (物品属性强 >= 8)
							{
								物品武功回避 += 物品属性强 + 4;
							}
							else if (物品属性强 >= 7)
							{
								物品武功回避 += 物品属性强 + 2;
							}
							else if (物品属性强 >= 6)
							{
								物品武功回避 += 物品属性强 + 1;
							}
							else
							{
								物品武功回避 += 物品属性强;
							}
						}
						if (value.FLD_LEVEL >= 160)
						{
							if (物品属性强 < 4)
							{
								物品防御力 += 物品属性强 * 13;
							}
							else
							{
								物品防御力 += 39 + (物品属性强 - 3) * 28;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(160, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(160, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 150)
						{
							if (物品属性强 < 4)
							{
								物品防御力 += 物品属性强 * 11;
							}
							else
							{
								物品防御力 += 30 + (物品属性强 - 3) * 25;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(150, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(150, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 140)
						{
							if (物品属性强 < 4)
							{
								物品防御力 += 物品属性强 * 9;
							}
							else
							{
								物品防御力 += 28 + (物品属性强 - 3) * 21;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(140, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(140, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 130)
						{
							if (物品属性强 < 4)
							{
								物品防御力 += EnhancementLevel * 7;
							}
							else
							{
								物品防御力 += 26 + (EnhancementLevel - 3) * 17;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(130, EnhancementLevel);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(130, EnhancementLevel);
							}
						}
						else if (value.FLD_LEVEL >= 120)
						{
							if (EnhancementLevel < 4)
							{
								物品防御力 += EnhancementLevel * 6;
							}
							else
							{
								物品防御力 += 20 + (EnhancementLevel - 3) * 15;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(120, EnhancementLevel);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(120, EnhancementLevel);
							}
						}
						else if (value.FLD_LEVEL >= 115)
						{
							if (EnhancementLevel < 4)
							{
								物品防御力 += EnhancementLevel * 5;
							}
							else
							{
								物品防御力 += 15 + (EnhancementLevel - 3) * 9;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(115, EnhancementLevel);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(115, EnhancementLevel);
							}
						}
						else if (value.FLD_LEVEL >= 100)
						{
							if (EnhancementLevel < 5)
							{
								物品防御力 += EnhancementLevel * 4;
							}
							else
							{
								物品防御力 += 11 + (EnhancementLevel - 4) * 7;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(100, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(100, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 80)
						{
							if (物品属性强 < 4)
							{
								物品防御力 += EnhancementLevel * 3;
							}
							else
							{
								物品防御力 += 9 + (EnhancementLevel - 3) * 5;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += GetAccessoryEnhancementBarrierRecovery(80, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += GetAccessoryEnhancementBarrierRecovery(80, 物品属性强);
							}
						}
						else if (value.FLD_LEVEL >= 60)
						{
							if (物品属性强 < 4)
							{
								物品防御力 += 物品属性强 * 2;
							}
							else
							{
								物品防御力 += 6 + (物品属性强 - 3) * 3;
							}
							if (value.FLD_xESIDE1 == 11)
							{
								物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(60, 物品属性强);
							}
							else
							{
								物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(60, 物品属性强);
							}
						}
						break;
					case 8:
					case 9:
					case 10:
					case 11:
					case 12:
					case 13:
						break;
					case 14:
						switch (物品属性强)
						{
						case 1:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 4;
							}
							else
							{
								物品防御力 += 3;
							}
							break;
						case 2:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 8;
							}
							else
							{
								物品防御力 += 6;
							}
							break;
						case 3:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 12;
							}
							else
							{
								物品防御力 += 9;
							}
							break;
						case 4:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 16;
							}
							else
							{
								物品防御力 += 12;
							}
							break;
						case 5:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 20;
							}
							else
							{
								物品防御力 += 15;
							}
							break;
						case 6:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 25;
								物品属性_生命力增加 += 5;
								物品对人战斗力百分比 = 0.03;
							}
							else
							{
								物品防御力 += 19;
								物品属性_生命力增加 += 5;
							}
							break;
						case 7:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 30;
								物品属性_生命力增加 += 10;
								物品对人战斗力百分比 = 0.06;
							}
							else
							{
								物品防御力 += 23;
								物品属性_生命力增加 += 10;
							}
							break;
						case 8:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 37;
								物品属性_生命力增加 += 15;
								物品对人战斗力百分比 = 0.09;
							}
							else
							{
								物品防御力 += 29;
								物品属性_生命力增加 += 15;
							}
							break;
						case 9:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 47;
								物品属性_生命力增加 += 20;
								物品对人战斗力百分比 = 0.12;
							}
							else
							{
								物品防御力 += 38;
								物品属性_生命力增加 += 20;
							}
							break;
						case 10:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 63;
								物品属性_生命力增加 += 30;
								物品对人战斗力百分比 = 0.15;
							}
							else
							{
								物品防御力 += 53;
								物品属性_生命力增加 += 30;
							}
							break;
						case 11:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 70;
								物品属性_生命力增加 += 40;
								物品对人战斗力百分比 = 0.15;
							}
							else
							{
								物品防御力 += 59;
								物品属性_生命力增加 += 40;
							}
							break;
						case 12:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 77;
								物品属性_生命力增加 += 50;
								物品对人战斗力百分比 = 0.15;
							}
							else
							{
								物品防御力 += 65;
								物品属性_生命力增加 += 50;
							}
							break;
						case 13:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 84;
								物品属性_生命力增加 += 260;
								物品对人战斗力百分比 = 0.15;
							}
							else
							{
								物品防御力 += 71;
								物品属性_生命力增加 += 260;
							}
							break;
						case 14:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 91;
								物品属性_生命力增加 += 260;
								物品对人战斗力百分比 = 0.15;
							}
							else
							{
								物品防御力 += 77;
								物品属性_生命力增加 += 260;
							}
							break;
						case 15:
						case 16:
						case 17:
						case 18:
						case 19:
						case 20:
							if (value.FLD_XW >= 35)
							{
								物品防御力 += 98;
								物品属性_生命力增加 += 260;
								物品对人战斗力百分比 = 0.15;
							}
							else
							{
								物品防御力 += 83;
								物品属性_生命力增加 += 260;
							}
							break;
						}
						break;
					case 3:
					case 4:
						break;
					}
					break;
				case 3:
					if (FLD_xESIDE2 != 8)
					{
						break;
					}
					if (value.FLD_LEVEL >= 160)
					{
						物品属性_生命力增加 += 物品属性强 * 160;
						if (value.FLD_xESIDE1 == 11)
						{
							物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(160, 物品属性强);
						}
						else
						{
							物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(160, 物品属性强);
						}
					}
					else if (value.FLD_LEVEL >= 150)
					{
						物品属性_生命力增加 += 物品属性强 * 130;
						if (value.FLD_xESIDE1 == 11)
						{
							物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(150, 物品属性强);
						}
						else
						{
							物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(150, 物品属性强);
						}
					}
					else if (value.FLD_LEVEL >= 140)
					{
						物品属性_生命力增加 += 物品属性强 * 100;
						if (value.FLD_xESIDE1 == 11)
						{
							物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(140, 物品属性强);
						}
						else
						{
							物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(140, 物品属性强);
						}
					}
					else if (value.FLD_LEVEL >= 130)
					{
						物品属性_生命力增加 += 物品属性强 * 80;
						if (value.FLD_xESIDE1 == 11)
						{
							物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(130, 物品属性强);
						}
						else
						{
							物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(130, 物品属性强);
						}
					}
					else if (value.FLD_LEVEL >= 120)
					{
						物品属性_生命力增加 += 物品属性强 * 70;
						if (value.FLD_xESIDE1 == 11)
						{
							物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(120, 物品属性强);
						}
						else
						{
							物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(120, 物品属性强);
						}
					}
					else if (value.FLD_LEVEL >= 115)
					{
						物品属性_生命力增加 += 物品属性强 * 50;
						if (value.FLD_xESIDE1 == 11)
						{
							物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(115, 物品属性强);
						}
						else
						{
							物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(115, 物品属性强);
						}
					}
					else if (value.FLD_LEVEL >= 100)
					{
						物品属性_生命力增加 += 物品属性强 * 40;
						if (value.FLD_xESIDE1 == 11)
						{
							物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(100, 物品属性强);
						}
						else
						{
							物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(100, 物品属性强);
						}
					}
					else if (value.FLD_LEVEL >= 80)
					{
						物品属性_生命力增加 += 物品属性强 * 15;
						if (value.FLD_xESIDE1 == 11)
						{
							物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(80, 物品属性强);
						}
						else
						{
							物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(80, 物品属性强);
						}
					}
					else if (value.FLD_LEVEL >= 60)
					{
						物品属性_生命力增加 += 物品属性强 * 5;
						if (value.FLD_xESIDE1 == 11)
						{
							物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(60, 物品属性强);
						}
						else
						{
							物品属性_追加伤害值 += 得到首饰强化增加障力恢复量(60, 物品属性强);
						}
					}
					break;
				case 4:
					物品属性强 = int.Parse(ysqh.Substring(ysqh.Length - 3, 3));
					if (物品属性强 >= World.SoLuongCuongHoaToiDaCuaAoChoang)
					{
						物品属性强 = World.SoLuongCuongHoaToiDaCuaAoChoang;
					}
					if (物品属性强 > 1)
					{
						if ((物品属性强 & 1) == 1)
						{
							物品防御力 += (物品属性强 - 1) / 2 + 5;
							SucTanCongCuaVatPhamTruoc += (物品属性强 - 1) / 2 + 5;
							SucTanCongCuaVatPhamSau += (物品属性强 - 1) / 2 + 5;
							物品属性_生命力增加 += (物品属性强 - 1) / 2 * 10 + 550;
							物品属性_获得金钱增加 += (物品属性强 - 1) * 2;
						}
						else
						{
							物品防御力 += 物品属性强 / 2 + 5;
							SucTanCongCuaVatPhamTruoc += 物品属性强 / 2 + 5;
							SucTanCongCuaVatPhamSau += 物品属性强 / 2 + 5;
							物品属性_生命力增加 += 物品属性强 / 2 * 10 + 550;
							物品属性_获得金钱增加 += 物品属性强 * 2;
						}
						if (物品属性强 > 4)
						{
							物品武功命中 += 物品属性强 / 2;
							物品武功回避 += 物品属性强 / 2;
						}
						if (物品属性强 >= 99)
						{
							物品防御力 += (物品属性强 - 98) * 3;
							SucTanCongCuaVatPhamTruoc += (物品属性强 - 98) * 3;
							物品属性_生命力增加 += (物品属性强 - 98) * 20;
						}
						if (物品属性强 >= 500)
						{
							物品属性_武功攻击力 += 物品属性强 - 499;
						}
					}
					else
					{
						物品防御力 += 5;
					}
					物品增加负重 += 物品属性强;
					物品对人战斗力 += 物品属性强 / World.CuongHoaTangThemLucChien;
					break;
				}
				break;
			case 9:
				物品属性阶段类型 = 0;
				AttributeStageCount = 0;
				EnhancementAttributeType = int.Parse(ysqh.Substring(ysqh.Length - 9, 1));
				物品属性强 = int.Parse(ysqh.Substring(ysqh.Length - 3, 3)) + (int)物品属性_追加强化;
				if (EnhancementAttributeType != 4)
				{
					break;
				}
				if (物品属性强 >= World.SoLuongCuongHoaToiDaCuaAoChoang)
				{
					物品属性强 = World.SoLuongCuongHoaToiDaCuaAoChoang;
				}
				if (物品属性强 > 1)
				{
					if ((物品属性强 & 1) == 1)
					{
						物品防御力 += (物品属性强 - 1) / 2 + 5;
						SucTanCongCuaVatPhamTruoc += (物品属性强 - 1) / 2 + 5;
						SucTanCongCuaVatPhamSau += (物品属性强 - 1) / 2 + 5;
						物品属性_生命力增加 += (物品属性强 - 1) / 2 * 10 + 550;
						物品属性_获得金钱增加 += (物品属性强 - 1) * 2;
					}
					else
					{
						物品防御力 += 物品属性强 / 2 + 5;
						SucTanCongCuaVatPhamTruoc += 物品属性强 / 2 + 5;
						SucTanCongCuaVatPhamSau += 物品属性强 / 2 + 5;
						物品属性_生命力增加 += 物品属性强 / 2 * 10 + 550;
						物品属性_获得金钱增加 += 物品属性强 * 2;
					}
					if (物品属性强 > 4)
					{
						物品武功命中 += 物品属性强 / 2;
						物品武功回避 += 物品属性强 / 2;
					}
					if (物品属性强 >= 99)
					{
						物品防御力 += (物品属性强 - 98) * 3;
						SucTanCongCuaVatPhamTruoc += (物品属性强 - 98) * 3;
						物品属性_生命力增加 += (物品属性强 - 98) * 20;
					}
					if (物品属性强 >= 500)
					{
						物品属性_武功攻击力 += 物品属性强 - 499;
					}
				}
				else
				{
					物品防御力 += 5;
				}
				物品增加负重 += 物品属性强;
				物品对人战斗力 += 物品属性强 / World.CuongHoaTangThemLucChien;
				break;
			case 10:
				物品属性阶段类型 = int.Parse(ysqh.Substring(ysqh.Length - 4, 1));
				AttributeStageCount = int.Parse(ysqh.Substring(ysqh.Length - 3, 1)) + 1;
				EnhancementAttributeType = int.Parse(ysqh.Substring(ysqh.Length - 8, 1));
				物品属性强 = int.Parse(ysqh.Substring(ysqh.Length - 2, 2)) + (int)物品属性_追加强化;
				if (EnhancementAttributeType == 1)
				{
					if (value.FLD_xESIDE2 != 4)
					{
						break;
					}
					CalculateWeaponAttributes(value);
					if (物品属性强 > 5 && 物品属性阶段类型 != 0)
					{
						AttributeStageCount += EnhancementLevel - 5;
					}
					int num = 1;
					if (触发属性提升 == 2)
					{
						num = 2;
					}
					if (AttributeStageType != 0 && AttributeStageCount > 0)
					{
						switch (物品属性阶段类型)
						{
						case 1:
							物品属性_降低百分比防御 = (double)AttributeStageCount * 0.01 * (double)num;
							物品属性_对怪伤害 = (double)AttributeStageCount * 0.005 * (double)num;
							break;
						case 2:
							物品属性_初始化愤怒概率百分比 = AttributeStageCount * num;
							break;
						case 3:
							物品属性_增加百分比命中 += (double)AttributeStageCount * 0.01 * (double)num;
							break;
						case 4:
							物品属性_武功攻击力 += (int)((double)AttributeStageCount * 0.5) * num;
							break;
						case 5:
							物品属性_追加伤害值 += AttributeStageCount * 3 * num;
							break;
						case 6:
							物品属性_追加中毒几率百分比 += (double)物品属性阶段数 * 0.01 * (double)num;
							SucTanCongCuaVatPhamTruoc += 物品属性阶段数 * 3 * num;
							SucTanCongCuaVatPhamSau += 物品属性阶段数 * 3 * num;
							break;
						}
					}
				}
				else
				{
					if (EnhancementAttributeType != 2 || value.FLD_xESIDE2 != 1)
					{
						break;
					}
					CalculateArmorAttributes(value);
						GetItemBarrierPower(value, 物品属性强);
					int num2 = 1;
					if (触发属性提升 == 2)
					{
						num2 = 2;
					}
					if (AttributeStageType != 0 && AttributeStageCount > 0)
					{
						switch (物品属性阶段类型)
						{
						case 1:
							物品属性_降低百分比攻击 = (double)AttributeStageCount * 0.01 * (double)num2;
							物品属性_对怪伤害 = (double)AttributeStageCount * 0.005 * (double)num2;
							break;
						case 2:
							物品属性_愤怒值增加 = AttributeStageCount * num2;
							break;
						case 3:
							物品属性_增加百分比回避 += (double)AttributeStageCount * 0.01 * (double)num2;
							break;
						case 4:
							物品属性_武功防御力增加 += AttributeStageCount * 8 * num2;
							break;
						case 5:
							物品防御力 += AttributeStageCount * 3 * num2;
							break;
						case 6:
							物品属性_追加中毒几率百分比 += (double)物品属性阶段数 * 0.01 * (double)num2;
							break;
						}
					}
				}
				break;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "得到强化出错：" + ex);
		}
	}

	// Nghiệp vụ: truy cập thuộc tính item thứ nhất bằng API English canonical.
	public Itimesx Attribute1 { get => 属性1; set => 属性1 = value; }
	// Nghiệp vụ: truy cập thuộc tính item thứ hai bằng API English canonical.
	public Itimesx Attribute2 { get => 属性2; set => 属性2 = value; }
	// Nghiệp vụ: truy cập thuộc tính item thứ ba bằng API English canonical.
	public Itimesx Attribute3 { get => 属性3; set => 属性3 = value; }
	// Nghiệp vụ: truy cập thuộc tính item thứ tư bằng API English canonical.
	public Itimesx Attribute4 { get => 属性4; set => 属性4 = value; }
		// wrapper tương thích cho caller legacy tạo chuỗi item.
		public string 得到物品string() => BuildItemDataString();
		// wrapper tương thích cho caller legacy lấy trọng lượng đơn vị.
		public int 得到物品单个重量() => GetSingleItemWeight();
		// wrapper tương thích cho caller legacy lấy tổng trọng lượng.
		public int 得到物品重量() => GetItemWeight();
		// wrapper tương thích cho caller legacy lấy thuộc tính item.
		public byte[] 得到物品属性() => GetItemAttributes();
		// wrapper tương thích cho caller legacy lấy global ID item.
		public byte[] 得到全局ID() => GetGlobalItemId();
		// wrapper tương thích cho caller legacy lấy loại item.
		public int 得到物品类型() => GetItemType();
		// wrapper tương thích cho caller legacy lấy nhóm vị trí item.
		public int 得到物品位置类型() => GetItemPositionType();
		// wrapper tương thích cho caller legacy lấy tên item.
		public string 得到物品名称() => GetItemName();
		// wrapper tương thích cho caller legacy tính thuộc tính linh thú.
		public void 得到灵兽物品属性方法() => CalculatePetItemAttributes();
		// wrapper tương thích cho caller legacy tính thuộc tính item.
		public void 得到物品属性方法(int additionalEnhancement, int triggeredAttributeUpgrade) => CalculateItemAttributesCore(additionalEnhancement, triggeredAttributeUpgrade);
		// wrapper tương thích cho caller legacy nạp tấn công cơ bản.
		public void 得到物品基本攻击力() => LoadBaseItemAttack();
		// wrapper tương thích cho caller legacy tính hồi phục nội lực trang sức.
		private int 得到首饰强化增加障力恢复量(int level, int enhancementStage) => GetAccessoryEnhancementBarrierRecovery(level, enhancementStage);
}
