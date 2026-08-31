using System;

namespace xxjhServer;

public class LoaiVoCong : IDisposable
{
	private int _skillLevel;

	private int _FLD_PID;

	private string _FLD_NAME;

	// Nghiệp vụ: lưu mức nguy hại tăng thêm theo từng cấp võ công.
	private string _FLD_DamagePerLevel;

	private int _FLD_ZX;

	private int _FLD_JOB;

	private int _FLD_JOBLEVEL;

	private int _FLD_LEVEL;

	private int _FLD_MP;

	private int _FLD_NEEDEXP;

	private int _FLD_AT;

	public int FLD_TYPE;

	private int _FLD_EFFExT;

	private int _FLD_INDEX;

	// Nghiệp vụ: lưu số lượng mục tiêu mà võ công có thể tấn công.
	private int _FLD_AttackTargetCount;

	// Nghiệp vụ: lưu loại võ công để chọn quy tắc xử lý tương ứng.
	private int _FLD_SkillType;

	private int _FLD_TIME;

	private int _FLD_DEATHTIME;

	private int _FLD_CDTIME;

	private int _FLD_CDTIME2;

	// Nghiệp vụ: lưu cấp tối đa người chơi có thể học của võ công.
	private int _FLD_MaxSkillLevel;

	// Nghiệp vụ: lưu lượng MP cộng thêm theo từng cấp võ công.
	private int _FLD_ManaPerLevel;

	// Nghiệp vụ: lưu lượng lịch luyện cộng thêm theo từng cấp võ công.
	private int _FLD_ExperiencePerLevel;

	// Nghiệp vụ: lưu lượng nguy hại cộng thêm theo từng cấp võ công.
	private int _FLD_DamageBonusPerLevel;

	// Nghiệp vụ: lưu số điểm võ công nhận được theo từng cấp.
	private int _FLD_SkillPointsPerLevel;

	// Nghiệp vụ: lưu cấp tu luyện cộng thêm theo từng cấp võ công.
	private int _FLD_TrainingLevelPerSkillLevel;

	// Nghiệp vụ: cấp hiện tại của võ công trong dữ liệu nhân vật.
	public int SkillLevel { get => _skillLevel; set => _skillLevel = value; }
	// wrapper tương thích cho cấp võ công legacy.
	public int 武功_等级
	{
		get
		{
			return SkillLevel;
		}
		set
		{
			SkillLevel = value;
		}
	}

	public int FLD_PID
	{
		get
		{
			return _FLD_PID;
		}
		set
		{
			_FLD_PID = value;
		}
	}

	public string FLD_NAME
	{
		get
		{
			return _FLD_NAME;
		}
		set
		{
			_FLD_NAME = value;
		}
	}

	public string FLD_每级危害
	{
		get
		{
			return _FLD_DamagePerLevel;
		}
		set
		{
			_FLD_DamagePerLevel = value;
		}
	}

	public int FLD_ZX
	{
		get
		{
			return _FLD_ZX;
		}
		set
		{
			_FLD_ZX = value;
		}
	}

	public int FLD_JOB
	{
		get
		{
			return _FLD_JOB;
		}
		set
		{
			_FLD_JOB = value;
		}
	}

	public int FLD_JOBLEVEL
	{
		get
		{
			return _FLD_JOBLEVEL;
		}
		set
		{
			_FLD_JOBLEVEL = value;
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

	public int FLD_MP
	{
		get
		{
			return _FLD_MP;
		}
		set
		{
			_FLD_MP = value;
		}
	}

	public int FLD_NEEDEXP
	{
		get
		{
			return _FLD_NEEDEXP;
		}
		set
		{
			_FLD_NEEDEXP = value;
		}
	}

	public int FLD_AT
	{
		get
		{
			return _FLD_AT;
		}
		set
		{
			_FLD_AT = value;
		}
	}

	public int FLD_EFFExT
	{
		get
		{
			return _FLD_EFFExT;
		}
		set
		{
			_FLD_EFFExT = value;
		}
	}

	public int FLD_INDEX
	{
		get
		{
			return _FLD_INDEX;
		}
		set
		{
			_FLD_INDEX = value;
		}
	}

	public int FLD_攻击数量
	{
		get
		{
			return _FLD_AttackTargetCount;
		}
		set
		{
			_FLD_AttackTargetCount = value;
		}
	}

	public int FLD_武功类型
	{
		get
		{
			return _FLD_SkillType;
		}
		set
		{
			_FLD_SkillType = value;
		}
	}

	public int FLD_TIME
	{
		get
		{
			return _FLD_TIME;
		}
		set
		{
			_FLD_TIME = value;
		}
	}

	public int FLD_DEATHTIME
	{
		get
		{
			return _FLD_DEATHTIME;
		}
		set
		{
			_FLD_DEATHTIME = value;
		}
	}

	public int FLD_CDTIME
	{
		get
		{
			return _FLD_CDTIME;
		}
		set
		{
			_FLD_CDTIME = value;
		}
	}

	public int FLD_CDTIME2
	{
		get
		{
			return _FLD_CDTIME2;
		}
		set
		{
			_FLD_CDTIME2 = value;
		}
	}

	public int FLD_武功最高级别
	{
		get
		{
			return _FLD_MaxSkillLevel;
		}
		set
		{
			_FLD_MaxSkillLevel = value;
		}
	}

	public int FLD_每级加MP
	{
		get
		{
			return _FLD_ManaPerLevel;
		}
		set
		{
			_FLD_ManaPerLevel = value;
		}
	}

	public int FLD_每级加历练
	{
		get
		{
			return _FLD_ExperiencePerLevel;
		}
		set
		{
			_FLD_ExperiencePerLevel = value;
		}
	}

	public int FLD_每级加危害
	{
		get
		{
			return _FLD_DamageBonusPerLevel;
		}
		set
		{
			_FLD_DamageBonusPerLevel = value;
		}
	}

	public int FLD_每级武功点数
	{
		get
		{
			return _FLD_SkillPointsPerLevel;
		}
		set
		{
			_FLD_SkillPointsPerLevel = value;
		}
	}

	public int FLD_每级加修炼等级
	{
		get
		{
			return _FLD_TrainingLevelPerSkillLevel;
		}
		set
		{
			_FLD_TrainingLevelPerSkillLevel = value;
		}
	}

	// Nghiệp vụ: tạo mã byte của võ công để truyền vào dữ liệu game.
	public byte[] SkillIdBytes => BitConverter.GetBytes(FLD_PID);
	// wrapper tương thích cho mã byte võ công legacy.
	public byte[] 武功ID_byte => SkillIdBytes;

	// Nghiệp vụ: khởi tạo đối tượng võ công mặc định trước khi nạp dữ liệu.
	public LoaiVoCong()
	{
	}

	public LoaiVoCong(int FLD_PID_)
	{
		FLD_PID = FLD_PID_;
		InitializeSkill(FLD_PID);
	}

	public void Dispose()
	{
	}

	// Khởi tạo dữ liệu võ công theo ID kỹ năng.
	public void InitializeSkill(int id)
	{
		if (World.TBL_KONGFU.TryGetValue(id, out var value))
		{
			FLD_NAME = value.FLD_NAME;
			FLD_AT = value.FLD_AT;
			FLD_EFFExT = value.FLD_EFFExT;
			FLD_INDEX = value.FLD_INDEX;
			FLD_JOB = value.FLD_JOB;
			FLD_JOBLEVEL = value.FLD_JOBLEVEL;
			FLD_LEVEL = value.FLD_LEVEL;
			FLD_MP = value.FLD_MP;
			FLD_NEEDEXP = value.FLD_NEEDEXP;
			FLD_PID = value.FLD_PID;
			FLD_TYPE = value.FLD_TYPE;
			FLD_ZX = value.FLD_ZX;
			FLD_攻击数量 = value.FLD_攻击数量;
			FLD_武功类型 = value.FLD_武功类型;
			FLD_每级加MP = value.FLD_每级加MP;
			FLD_每级加历练 = value.FLD_每级加历练;
			FLD_每级加危害 = value.FLD_每级加危害;
			FLD_每级武功点数 = value.FLD_每级武功点数;
			FLD_DEATHTIME = value.FLD_DEATHTIME;
			FLD_CDTIME = value.FLD_CDTIME;
			FLD_武功最高级别 = value.FLD_武功最高级别;
			FLD_每级加修炼等级 = value.FLD_每级加修炼等级;
			FLD_每级危害 = value.FLD_每级危害;
		}
	}

	public int GetAt(int pid, int Level)
	{
		try
		{
			if (World.TBL_KONGFU.TryGetValue(pid, out var value))
			{
				return int.Parse(value.FLD_每级危害.Split(';')[Level - 1]);
			}
		}
		catch
		{
		}
		return 0;
	}

	public static LoaiVoCong GetWg(int characterAlignment, int characterJob, int skillType, int skillIndex)
	{
		int alignment = characterAlignment; int job = characterJob; int skillTypeValue = skillType; int skillIndexValue = skillIndex;
		foreach (LoaiVoCong value in World.TBL_KONGFU.Values)
		{
			if (value.FLD_ZX == 0)
			{
				if (value.FLD_JOB == job && value.FLD_INDEX == skillIndexValue && value.FLD_武功类型 == skillTypeValue)
				{
					return value;
				}
			}
			else if (value.FLD_ZX == alignment && value.FLD_JOB == job && value.FLD_INDEX == skillIndexValue && value.FLD_武功类型 == skillTypeValue)
			{
				return value;
			}
		}
		return null;
	}

	public static LoaiVoCong GetWg(int skillId)
	{
		int skillIdentifier = skillId;
		foreach (LoaiVoCong value in World.TBL_KONGFU.Values)
		{
			if (value.FLD_PID == skillIdentifier)
			{
				return value;
			}
		}
		return null;
	}

	public static bool GetsfeWg(Players Playe, int wgid)
	{
		if (World.TBL_KONGFU.TryGetValue(wgid, out var value) && value != null && Playe.VoCongMoi[value.FLD_武功类型, value.FLD_INDEX] != null)
		{
			return Playe.VoCongMoi[value.FLD_武功类型, value.FLD_INDEX].FLD_PID == wgid;
		}
		return false;
	}

	// Kiểm tra điều kiện để nhân vật có thể tu luyện võ công.
	// Nghiệp vụ: kiểm tra điều kiện người chơi trước khi luyện kỹ năng.
	public static bool CheckSkillTrainingRequirements(Players player, int skillType, int skillIndex)
	{
		Players Playe = player; int FLD_武功类型 = skillType; int FLD_INDEX = skillIndex;
		LoaiVoCong wg = GetWg(Playe.Player_Zx, Playe.Player_Job, FLD_武功类型, FLD_INDEX);
		if (wg != null)
		{
			if ((wg.FLD_ZX != 0 && Playe.Player_Zx != wg.FLD_ZX) || (wg.FLD_JOB != 0 && Playe.Player_Job != wg.FLD_JOB) || (wg.FLD_JOBLEVEL != 0 && Playe.Player_Job_leve < wg.FLD_JOBLEVEL) || (wg.FLD_LEVEL != 0 && Playe.Player_Level < wg.FLD_LEVEL))
			{
				return false;
			}
			if (Playe.VoCongMoi[FLD_武功类型, FLD_INDEX] != null)
			{
				Playe.SendSystemMessage("武功 " + wg.FLD_NAME + " 不能重复修炼。");
				return false;
			}
		}
		return true;
	}

	// Dạy võ công cho nhân vật từ sách kỹ năng tương ứng.
	public static void LearnSkillFromBook(Players player, int skillType, int skillIndex)
	{
		Players Playe = player; int FLD_武功类型 = skillType; int FLD_INDEX = skillIndex;
		LoaiVoCong wg = GetWg(Playe.Player_Zx, Playe.Player_Job, FLD_武功类型, FLD_INDEX);
		if (wg != null)
		{
			Playe.VoCongMoi[wg.FLD_武功类型, wg.FLD_INDEX] = new LoaiVoCong(wg.FLD_PID);
			if (wg.FLD_武功类型 == 3)
			{
				Playe.VoCongMoi[wg.FLD_武功类型, wg.FLD_INDEX].SkillLevel = 1;
			}
			if ((Playe.Player_Job == 8 || Playe.Player_Job == 9) && (wg.FLD_武功类型 == 0 || wg.FLD_武功类型 == 3))
			{
				Playe.VoCongMoi[wg.FLD_武功类型, wg.FLD_INDEX].SkillLevel = 1;
			}
		}
	}

	// wrapper tương thích cho khởi tạo võ công.
	public void 初始化武功(int id) => InitializeSkill(id);
	// wrapper tương thích cho kiểm tra điều kiện tu luyện.
	public static bool 检查修炼条件(Players player, int skillType, int skillIndex) => CheckSkillTrainingRequirements(player, skillType, skillIndex);
	// wrapper tương thích cho học võ công từ sách.
	public static void 学习武功书(Players player, int skillType, int skillIndex) => LearnSkillFromBook(player, skillType, skillIndex);
}
