using System.Collections;

namespace xxjhServer;

public class ConfigClass
{
	private int _partyEnabled;

	private int _tradingEnabled;

	private int _voiceMessageEnabled;

	private int _originalClothingEnabled;

	private int _equipmentLookupEnabled;

	private int _petExperienceRate;

	private int _martialHonorEnabled;

	private int _hairStyleEnabled;

	private int _confessionEnabled;

	private int _searchEnabled;

	private int _vegetableWeaponEnabled;

	// wrapper tương thích cho cấu hình tổ đội legacy.
	public int 组队
	{
		get
		{
			return _partyEnabled;
		}
		set
		{
			_partyEnabled = value;
		}
	}

	// wrapper tương thích cho cấu hình giao dịch legacy.
	public int 交易
	{
		get
		{
			return _tradingEnabled;
		}
		set
		{
			_tradingEnabled = value;
		}
	}

	// wrapper tương thích cho cấu hình truyền âm legacy.
	public int 传音
	{
		get
		{
			return _voiceMessageEnabled;
		}
		set
		{
			_voiceMessageEnabled = value;
		}
	}

	// wrapper tương thích cho cấu hình trang phục nguyên bản legacy.
	public int 原著衣服
	{
		get
		{
			return _originalClothingEnabled;
		}
		set
		{
			_originalClothingEnabled = value;
		}
	}

	// wrapper tương thích cho cấu hình tra cứu trang bị legacy.
	public int 查装备
	{
		get
		{
			return _equipmentLookupEnabled;
		}
		set
		{
			_equipmentLookupEnabled = value;
		}
	}

	// wrapper tương thích cho hệ số kinh nghiệm thú nuôi legacy.
	public int 宠物经验
	{
		get
		{
			return _petExperienceRate;
		}
		set
		{
			_petExperienceRate = value;
		}
	}

	// wrapper tương thích cho công tắc võ huân legacy.
	public int 武勋开关
	{
		get
		{
			return _martialHonorEnabled;
		}
		set
		{
			_martialHonorEnabled = value;
		}
	}

	// wrapper tương thích cho công tắc kiểu tóc legacy.
	public int 头发开关
	{
		get
		{
			return _hairStyleEnabled;
		}
		set
		{
			_hairStyleEnabled = value;
		}
	}

	// wrapper tương thích cho công tắc tỏ tình legacy.
	public int 告白开关
	{
		get
		{
			return _confessionEnabled;
		}
		set
		{
			_confessionEnabled = value;
		}
	}

	// wrapper tương thích cho công tắc tìm kiếm legacy.
	public int 搜索开关
	{
		get
		{
			return _searchEnabled;
		}
		set
		{
			_searchEnabled = value;
		}
	}

	// wrapper tương thích cho công tắc vũ khí rau củ legacy.
	public int 蔬菜武器开关
	{
		get
		{
			return _vegetableWeaponEnabled;
		}
		set
		{
			_vegetableWeaponEnabled = value;
		}
	}

	// Nghiệp vụ: bật hoặc tắt chức năng tổ đội trong game.
	// Nghiệp vụ: bật hoặc tắt chức năng tổ đội trong game.
	public int PartyEnabled { get => _partyEnabled; set => _partyEnabled = value; }
	// Nghiệp vụ: bật hoặc tắt chức năng giao dịch người chơi.
	// Nghiệp vụ: bật hoặc tắt chức năng giao dịch người chơi.
	public int TradingEnabled { get => _tradingEnabled; set => _tradingEnabled = value; }
	// Nghiệp vụ: bật hoặc tắt kênh truyền âm thanh toàn server.
	// Nghiệp vụ: bật hoặc tắt kênh truyền âm thanh toàn server.
	public int VoiceMessageEnabled { get => _voiceMessageEnabled; set => _voiceMessageEnabled = value; }
	// Nghiệp vụ: bật hoặc tắt trang phục nguyên bản của nhân vật.
	// Nghiệp vụ: bật hoặc tắt trang phục nguyên bản của nhân vật.
	public int OriginalClothingEnabled { get => _originalClothingEnabled; set => _originalClothingEnabled = value; }
	// Nghiệp vụ: bật hoặc tắt khả năng tra cứu trang bị.
	// Nghiệp vụ: bật hoặc tắt khả năng tra cứu trang bị.
	public int EquipmentLookupEnabled { get => _equipmentLookupEnabled; set => _equipmentLookupEnabled = value; }
	// Nghiệp vụ: cấu hình kinh nghiệm nhận được của thú nuôi.
	// Nghiệp vụ: cấu hình kinh nghiệm nhận được của thú nuôi.
	public int PetExperienceRate { get => _petExperienceRate; set => _petExperienceRate = value; }
	// wrapper tương thích cho tên English cũ bị sai chính tả.
	public int PetExperiencexate { get => PetExperienceRate; set => PetExperienceRate = value; }
	// Nghiệp vụ: bật hoặc tắt hệ thống võ huân.
	// Nghiệp vụ: bật hoặc tắt hệ thống võ huân.
	public int MartialHonorEnabled { get => _martialHonorEnabled; set => _martialHonorEnabled = value; }
	// Nghiệp vụ: bật hoặc tắt chức năng thay đổi kiểu tóc.
	// Nghiệp vụ: bật hoặc tắt chức năng thay đổi kiểu tóc.
	public int HairStyleEnabled { get => _hairStyleEnabled; set => _hairStyleEnabled = value; }
	// Nghiệp vụ: bật hoặc tắt chức năng tỏ tình.
	// Nghiệp vụ: bật hoặc tắt chức năng tỏ tình.
	public int ConfessionEnabled { get => _confessionEnabled; set => _confessionEnabled = value; }
	// Nghiệp vụ: bật hoặc tắt chức năng tìm kiếm người chơi.
	// Nghiệp vụ: bật hoặc tắt chức năng tìm kiếm người chơi.
	public int SearchEnabled { get => _searchEnabled; set => _searchEnabled = value; }
	// Nghiệp vụ: bật hoặc tắt nhóm vũ khí rau củ theo cấu hình game.
	// Nghiệp vụ: bật hoặc tắt nhóm vũ khí rau củ theo cấu hình game.
	public int VegetableWeaponEnabled { get => _vegetableWeaponEnabled; set => _vegetableWeaponEnabled = value; }

	// Nghiệp vụ: tạo bitmask tính năng vật phẩm theo cấu hình máy chủ và mã vật phẩm.
	public static int GetConfig(ConfigClass Config, int MID)
	{
		int Flags = 0;
		if (Config.HairStyleEnabled == 1)
		{
			SetFlags(ref Flags, 7, value: true);
		}
		else if (Config.HairStyleEnabled == 3)
		{
			SetFlags(ref Flags, 7, value: true);
		}
		switch (MID)
		{
		case 41001:
			SetFlags(ref Flags, 4, value: true);
			break;
		case 801:
			SetFlags(ref Flags, 4, value: true);
			break;
		default:
		if (Config.OriginalClothingEnabled == 1)
			{
				SetFlags(ref Flags, 4, value: true);
			}
		else if (Config.OriginalClothingEnabled == 2)
			{
				SetFlags(ref Flags, 6, value: true);
			}
			break;
		}
		return Flags;
	}

	// Nghiệp vụ: cập nhật một cờ tính năng trong bitmask cấu hình.
	public static void SetFlags(ref int Flags, int ItemFlag, bool value)
	{
		BitArray bitArray = new BitArray(new int[1] { Flags });
		bitArray.Set(ItemFlag, value);
		Flags = 0;
		for (int i = 0; i < bitArray.Length; i++)
		{
			if (bitArray.Get(i))
			{
				Flags |= 1 << i;
			}
		}
	}
}
