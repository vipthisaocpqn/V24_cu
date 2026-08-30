using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using NLua;

namespace xxjhServer;

public class ScriptClass
{
	public ConcurrentDictionary<int, LuaFunction> 任务事件列表 = new ConcurrentDictionary<int, LuaFunction>();

	public string 脚本目录 = "script";

	public LuaFunction 怪物死亡事件;

	public LuaFunction 打开物品事件;

	public Lua pLuaVM;

	private string _更新HP_MP_SP;

	private string _xemoveQuestItem;

	private string _HasExactQuestItemQuantity;

	private string _计算人物基本数据;

	private string _学习技能提示;

	private string _设置人物元宝;

	private string _设置人物会员;

	private string _设置玩家等级;

	private string _物品使用;

	private string _删除物品;

	private string _GetInventoryItemPosition;

	private string _学习升天武功书;

	private string _初始话已装备物品;

	private string _更新经验和历练;

	private string _更新金钱和负重;

	private string _更新武功和状态;

	private string _新学气功;

	private string _人物转职业;

	private string _GetInventoryEmptySlotPosition;

	private string _GetInventoryEmptySlotPositions;

	private string _GetQuestStage;

	private string _GetWorldItme;

	private string _GetPlayerThis;

	private string _增加物品Script;

	private string _HasQuestItem;

	private string _SetQuestItem;

	private string _增加物品带属性;

	private string _SendQuestPrompt;

	private string _系统提示;

	private string _SetQuestData;

	private string _学习技能;

	private string _发送六转技能书;

	private string _发送七转技能书;

	private string _发送八转技能书;

	private string _发送九转技能书;

	private string _发送公告;

	private string _追加状态物品;

	private string _GetInventoryEmptySlotCount;

	private string _GetPlayer_Name;

	private string _GetPlayer_Level;

	private string _GetPlayer_Job;

	private string _GetPlayer_Zx;

	private string _GetPlayer_Job_Level;

	private string _GetPlayer_Qigong_Point;

	private string _SetPlayer_Money;

	private string _GetPlayer_Sex;

	private string _GetPlayer_Wx;

	private string _SetPlayer_Wx;

	private string _GetWorldItme_Level;

	private string _GetWorldItme_Zx;

	private string _GetWorldItme_xeside1;

	private string _GetWorldItme_Job_Level;

	private string _SetPlayer_ExpErience;

	private string _GetPlayer_ExpErience;

	/// <summary>
	/// 【ScriptClass()】(hàm dựng) — Khởi tạo bộ máy Lua script của server.
	/// Chức năng: gọi 注册脚本API (đăng ký toàn bộ hàm C# thành hàm Lua), đặt 脚本目录 = StartupPath\Script,
	/// quét nạp mọi file .lua (GetUrlDirectory) rồi 注册事件 (bắt các hàm trigger Lua).
	/// LƯU Ý: các field _Xxx chứa TÊN HÀM dùng cho reflection RegenerateRobotisterFunction — không đổi tên hàm API.
	/// Liên quan: 注册脚本API, GetUrlDirectory, 注册事件, Form1.WriteLine("Nạp script hoàn tất").
	/// </summary>
	public ScriptClass()
	{
		注册脚本API();
		脚本目录 = Application.StartupPath + "\\Script";
		GetUrlDirectory(脚本目录);
		Form1.WriteLine(2, "Nạp script hoàn tất");
		注册事件();
	}

	/// <summary>
	/// 【注册事件】(đăng ký sự kiện) — Bắt 2 hàm trigger Lua từ pLuaVM: OpenItmeTrigGer (mở item) → 打开物品事件,
	/// DestroyMonster (quái chết) → 怪物死亡事件; dùng khi script sự kiện gọi vào game.
	/// Liên quan: pLuaVM.GetFunction, 打开物品事件/怪物死亡事件 (delegate gọi từ game loop).
	/// </summary>
	public void 注册事件()
	{
		打开物品事件 = pLuaVM.GetFunction("OpenItmeTrigGer");
		怪物死亡事件 = pLuaVM.GetFunction("DestroyMonster");
	}

	/// <summary>
	/// 【SetUrlFile】— Nạp 1 file Lua vào máy ảo (pLuaVM.DoFile) nếu phần mở rộng là .lua; lỗi ghi log "加载Lua脚本出错".
	/// Liên quan: GetUrlDirectory (gọi cho từng file), pLuaVM.
	/// </summary>
	// Nghiệp vụ: cấu hình file URL được script sử dụng.
	// Nghiệp vụ: thiết lập đường dẫn file dữ liệu cho script.
	public void SetUrlFile(string Url)
	{
		if (!(Path.GetExtension(Url) == ".lua"))
		{
			return;
		}
		try
		{
			pLuaVM.DoFile(Url);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			Form1.WriteLine(2, "加载Lua脚本出错" + ex.Message);
		}
	}

	/// <summary>
	/// 【GetUrlDirectory】— Duyệt thư mục script: nạp mọi file .lua (SetUrlFile) rồi đệ quy xuống thư mục con (GetUrlDirectoryS).
	/// Liên quan: SetUrlFile, GetUrlDirectoryS, ScriptClass() (gọi với 脚本目录).
	/// </summary>
	// Nghiệp vụ: lấy thư mục URL phục vụ script hiện tại.
	// Nghiệp vụ: lấy thư mục dữ liệu script theo đường dẫn cấu hình.
	public void GetUrlDirectory(string url)
	{
		if (!Directory.Exists(url))
		{
			return;
		}
		string[] files = Directory.GetFiles(url);
		string[] array = files;
		string[] array2 = array;
		foreach (string urlFile in array2)
		{
			try
			{
				SetUrlFile(urlFile);
			}
			catch (Exception value)
			{
				Console.Write(value);
			}
		}
		GetUrlDirectoryS(url);
	}

	/// <summary>
	/// 【GetUrlDirectoryS】— Đệ quy duyệt các thư mục con của thư mục script (gọi lại GetUrlDirectory cho từng thư mục).
	/// Liên quan: GetUrlDirectory.
	/// </summary>
	// Nghiệp vụ: lấy chuỗi thư mục URL theo biến thể script.
	// Nghiệp vụ: lấy danh sách thư mục script mở rộng.
	public void GetUrlDirectoryS(string url)
	{
		string[] directories = Directory.GetDirectories(url);
		string[] array = directories;
		string[] array2 = array;
		foreach (string url2 in array2)
		{
			GetUrlDirectory(url2);
		}
	}

	/// <summary>
	/// 【初始化函数名】(khởi tạo tên hàm) — GỌI MỌI hàm API với tham số "đánh dấu" (UserWorldId == 1, txt == "1"...):
	/// mỗi hàm trong nhánh đánh dấu chỉ ghi TÊN CHÍNH NÓ vào field _Xxx (qua StackTrace.GetFrame(0)) — không tác động game.
	/// Sau đó 注册脚本API dùng các field _Xxx làm tên phương thức cho reflection RegenerateRobotisterFunction.
	/// CẢNH BÁO: đây là cơ chế sống còn của binding Lua — không xóa/thay đổi các lời gọi này.
	/// Liên quan: 注册脚本API (bước 1), mọi hàm API của lớp (pattern if (UserWorldId == 1) { _Xxx = ...; return; }).
	/// </summary>
	public void 初始化函数名()
	{
		SendSixthPromotionSkillBook(1, 1);
		SendSeventhPromotionSkillBook(1, 1);
		SendEighthPromotionSkillBook(1, 1);
		SendNinthPromotionSkillBook(1, 1);
		UpdateHealthManaSp(1);
		xemoveQuestItem(1, 1, 1);
		HasExactQuestItemQuantity(1, 1, 1);
		CalculateCharacterBaseData(1);
		学习技能提示(1);
		设置人物元宝(1, 1, 1);
		设置人物会员(1, 1);
		设置玩家等级(1, 1);
		物品使用(1, 1, 1);
		删除物品(1, 1, 1);
		GetInventoryItemPosition(1, 1);
		学习升天武功书(1, 1, 1);
		InitializeEquippedItems(1);
		UpdateExperienceAndTraining(1);
		UpdateMoneyAndWeight(1);
		UpdateSkillsAndStatus(1);
		新学气功(1, 1);
		ChangeCharacterClass(1, 1, 1);
		GetInventoryEmptySlotPosition(1);
		GetInventoryEmptySlotPositions(1, 1);
		GetQuestStage(1, 1);
		GetWorldItme(0);
		GetPlayerThis(1);
		AddItemFromScript(1, 1, 1, 1);
		HasQuestItem(1, 1, 1);
		SetQuestItem(1, 1, 1);
		增加物品带属性(1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1);
		SendQuestPrompt(1, 1, 1, 1);
		SendSystemMessage(1, "1", 1, "1");
		SetQuestData(1, 1, 1);
		LearnSkill(1, 1, 1);
		AddItemStatus(1, 1, 1, 1, 1, 1);
		SendAnnouncement("1", 1);
		GetInventoryEmptySlotCount(1);
		GetPlayer_Name(1);
		GetPlayer_Level(1);
		GetPlayer_Job(1);
		GetPlayer_Zx(1);
		GetPlayer_Job_Level(1);
		GetPlayer_Qigong_Point(1);
		SetPlayer_Money(1, 1);
		GetPlayer_Sex(1);
		GetPlayer_Wx(1);
		SetPlayer_Wx(1, 0);
		GetWorldItme_Level(0);
		GetWorldItme_Zx(0);
		GetWorldItme_xeside1(0);
		GetWorldItme_Job_Level(0);
		SetPlayer_ExpErience(1, 0);
		GetPlayer_ExpErience(1);
	}

	/// <summary>
	/// 【注册脚本API】(đăng ký API script) — Tạo máy ảo Lua (pLuaVM = new Lua()) và RegenerateRobotisterFunction ánh xạ
	/// TÊN LUA ↔ hàm C# qua reflection (dùng field _Xxx do 初始化函数名 điền): SendMissionMsg→任务提示数据发送,
	/// SendSysMsg→系统提示, AddQuest/AddMission→设置任务数据, AddItme→增加物品Script, DelItme→删除物品,
	/// GetPlayer→GetPlayerThis, SetPlayerLevel→设置玩家等级, UpHpMpSp→更新HP_MP_SP... (~45 hàm, nhóm num=1..4).
	/// CẢNH BÁO: TÊN LUA và chuỗi tên hàm trong GetMethod là "reflection contract" với các file .lua — KHÔNG ĐỔI.
	/// Lỗi đăng ký ghi log "注册脚本API出错" kèm bước num.
	/// Liên quan: 初始化函数名 (bắt buộc chạy trước), pLuaVM, thư mục Script\.
	/// </summary>
	public void 注册脚本API()
	{
		int num = 0;
		try
		{
			num = 1;
			初始化函数名();
			pLuaVM = new Lua();
			num = 2;
			pLuaVM.RegisterFunction("SendMissionMsg", this, GetType().GetMethod(_SendQuestPrompt));
			num = 3;
			pLuaVM.RegisterFunction("SendSysMsg", this, GetType().GetMethod(_系统提示));
			pLuaVM.RegisterFunction("SendKongfuMsg", this, GetType().GetMethod(_学习技能提示));
			pLuaVM.RegisterFunction("SendNoticeMsg", this, GetType().GetMethod(_发送公告));
			pLuaVM.RegisterFunction("AddQuest", this, GetType().GetMethod(_SetQuestData));
			pLuaVM.RegisterFunction("AddMission", this, GetType().GetMethod(_SetQuestData));
			pLuaVM.RegisterFunction("AddStKongfu", this, GetType().GetMethod(_学习升天武功书));
			pLuaVM.RegisterFunction("AddQigong", this, GetType().GetMethod(_新学气功));
			pLuaVM.RegisterFunction("AddSkill", this, GetType().GetMethod(_学习技能));
			pLuaVM.RegisterFunction("AddSkillBook6", this, GetType().GetMethod(_发送六转技能书));
			pLuaVM.RegisterFunction("AddSkillBook7", this, GetType().GetMethod(_发送七转技能书));
			pLuaVM.RegisterFunction("AddSkillBook8", this, GetType().GetMethod(_发送八转技能书));
			pLuaVM.RegisterFunction("AddSkillBook9", this, GetType().GetMethod(_发送九转技能书));
			pLuaVM.RegisterFunction("AddItme", this, GetType().GetMethod(_增加物品Script));
			pLuaVM.RegisterFunction("AddItmeProp", this, GetType().GetMethod(_增加物品带属性));
			pLuaVM.RegisterFunction("DelItme", this, GetType().GetMethod(_删除物品));
			pLuaVM.RegisterFunction("AddQuestItme", this, GetType().GetMethod(_SetQuestItem));
			pLuaVM.RegisterFunction("DelQuestItme", this, GetType().GetMethod(_xemoveQuestItem));
			pLuaVM.RegisterFunction("GetWorldItme", this, GetType().GetMethod(_GetWorldItme));
			pLuaVM.RegisterFunction("GetPlayer", this, GetType().GetMethod(_GetPlayerThis));
			pLuaVM.RegisterFunction("GetQuestLevel", this, GetType().GetMethod(_GetQuestStage));
			pLuaVM.RegisterFunction("GetPackage", this, GetType().GetMethod(_GetInventoryEmptySlotPosition));
			pLuaVM.RegisterFunction("GetPackagenum", this, GetType().GetMethod(_GetInventoryEmptySlotCount));
			pLuaVM.RegisterFunction("GetPackages", this, GetType().GetMethod(_GetInventoryEmptySlotPositions));
			pLuaVM.RegisterFunction("GetPakItme", this, GetType().GetMethod(_GetInventoryItemPosition));
			pLuaVM.RegisterFunction("GetQuestItme", this, GetType().GetMethod(_HasQuestItem));
			pLuaVM.RegisterFunction("SetPlayerTransfer", this, GetType().GetMethod(_人物转职业));
			pLuaVM.RegisterFunction("SetQigong", this, GetType().GetMethod(_新学气功));
			pLuaVM.RegisterFunction("SetPlayerLevel", this, GetType().GetMethod(_设置玩家等级));
			pLuaVM.RegisterFunction("SetPlayerVIP", this, GetType().GetMethod(_设置人物会员));
			pLuaVM.RegisterFunction("SetPlayerxxpiont", this, GetType().GetMethod(_设置人物元宝));
			pLuaVM.RegisterFunction("UpGongFu", this, GetType().GetMethod(_更新武功和状态));
			pLuaVM.RegisterFunction("UpMoney", this, GetType().GetMethod(_更新金钱和负重));
			pLuaVM.RegisterFunction("UpExp", this, GetType().GetMethod(_更新经验和历练));
			pLuaVM.RegisterFunction("UpYzbItme", this, GetType().GetMethod(_初始话已装备物品));
			pLuaVM.RegisterFunction("UpUseItme", this, GetType().GetMethod(_物品使用));
			pLuaVM.RegisterFunction("CheckQitemNum", this, GetType().GetMethod(_HasExactQuestItemQuantity));
			pLuaVM.RegisterFunction("UpHpMpSp", this, GetType().GetMethod(_更新HP_MP_SP));
			pLuaVM.RegisterFunction("UpPlayerBase", this, GetType().GetMethod(_计算人物基本数据));
			pLuaVM.RegisterFunction("AddStateItems", this, GetType().GetMethod(_追加状态物品));
			num = 3;
			pLuaVM.RegisterFunction("GetPlayer_Name", this, GetType().GetMethod(_GetPlayer_Name));
			pLuaVM.RegisterFunction("GetPlayer_Level", this, GetType().GetMethod(_GetPlayer_Level));
			pLuaVM.RegisterFunction("GetPlayer_Job", this, GetType().GetMethod(_GetPlayer_Job));
			pLuaVM.RegisterFunction("GetPlayer_Zx", this, GetType().GetMethod(_GetPlayer_Zx));
			pLuaVM.RegisterFunction("GetPlayer_Job_Level", this, GetType().GetMethod(_GetPlayer_Job_Level));
			pLuaVM.RegisterFunction("GetPlayer_Qigong_Point", this, GetType().GetMethod(_GetPlayer_Qigong_Point));
			pLuaVM.RegisterFunction("GetPlayer_Sex", this, GetType().GetMethod(_GetPlayer_Sex));
			pLuaVM.RegisterFunction("SetPlayer_Money", this, GetType().GetMethod(_SetPlayer_Money));
			pLuaVM.RegisterFunction("GetPlayer_Wx", this, GetType().GetMethod(_GetPlayer_Wx));
			pLuaVM.RegisterFunction("SetPlayer_Wx", this, GetType().GetMethod(_SetPlayer_Wx));
			num = 4;
			pLuaVM.RegisterFunction("GetWorldItme_Level", this, GetType().GetMethod(_GetWorldItme_Level));
			pLuaVM.RegisterFunction("GetWorldItme_Zx", this, GetType().GetMethod(_GetWorldItme_Zx));
			pLuaVM.RegisterFunction("GetWorldItme_xeside1", this, GetType().GetMethod(_GetWorldItme_xeside1));
			pLuaVM.RegisterFunction("GetWorldItme_Job_Level", this, GetType().GetMethod(_GetWorldItme_Job_Level));
			pLuaVM.RegisterFunction("SetPlayer_ExpErience", this, GetType().GetMethod(_SetPlayer_ExpErience));
			pLuaVM.RegisterFunction("GetPlayer_ExpErience", this, GetType().GetMethod(_GetPlayer_ExpErience));
		}
		catch (Exception ex)
		{
			Form1.WriteLine(2, num + "|注册脚本API出错-" + ex.Message);
		}
	}

	/// <summary>
	/// 【GetWorldItme_Level】(Lua: GetWorldItme_Level) — Đọc level yêu cầu của item theo ID từ World.Itme.
	/// Pattern script-API: 物品ID == 0 → chỉ ghi tên hàm vào _GetWorldItme_Level (phục vụ reflection), trả 0.
	/// Liên quan: World.Itme (ItmeClass.FLD_LEVEL), 注册脚本API.
	/// </summary>
	// Nghiệp vụ: tra cứu cấp độ yêu cầu của vật phẩm thế giới.
	// Nghiệp vụ: đọc cấp độ yêu cầu của vật phẩm trong world.
	public int GetWorldItme_Level(int itemId)
	{
		return GetWorldItme_LevelCore(itemId);
	}

	// Nghiệp vụ: đọc level yêu cầu của item và giữ đúng tên callback Lua khi đăng ký reflection.
	// Nghiệp vụ: thực hiện lõi tra cứu cấp độ vật phẩm thế giới.
	// Nghiệp vụ: thực hiện lõi tra cứu cấp độ vật phẩm world.
	public int GetWorldItme_LevelCore(int itemId)
	{
		if (itemId == 0)
		{
			_GetWorldItme_Level = nameof(GetWorldItme_Level);
			return 0;
		}
		ItmeClass value;
		return World.Itme.TryGetValue(itemId, out value) ? value.FLD_LEVEL : 0;
	}

	/// <summary>
	/// 【GetWorldItme_Zx】(Lua: GetWorldItme_Zx) — Đọc yêu cầu chính-tà (FLD_ZX) của item theo ID.
	/// Pattern: 物品ID == 0 → ghi tên vào _GetWorldItme_Zx, trả 0.
	/// Liên quan: World.Itme (ItmeClass), 注册脚本API.
	/// </summary>
	// Nghiệp vụ: tra cứu cấp chuyển chức của vật phẩm thế giới.
	// Nghiệp vụ: đọc thuộc tính phe/phái của vật phẩm world.
	public int GetWorldItme_Zx(int itemId)
	{
		return GetWorldItme_ZxCore(itemId);
	}

	// Nghiệp vụ: đọc yêu cầu chính-tà của item và giữ đúng tên callback Lua khi đăng ký reflection.
	// Nghiệp vụ: thực hiện lõi tra cứu chuyển chức vật phẩm.
	// Nghiệp vụ: thực hiện lõi tra cứu phe/phái vật phẩm.
	public int GetWorldItme_ZxCore(int itemId)
	{
		if (itemId == 0)
		{
			_GetWorldItme_Zx = nameof(GetWorldItme_Zx);
			return 0;
		}
		ItmeClass value;
		return World.Itme.TryGetValue(itemId, out value) ? value.FLD_ZX : 0;
	}

	/// <summary>
	/// 【GetWorldItme_xeside1】(Lua: GetWorldItme_xeside1) — Đọc FLD_xESIDE1 (loại đeo/trang bị) của item theo ID.
	/// Pattern: 物品ID == 0 → ghi tên vào _GetWorldItme_xeside1, trả 0.
	/// Liên quan: World.Itme, 注册脚本API.
	/// </summary>
	// Nghiệp vụ: tra cứu phe/phái của vật phẩm thế giới.
	// Nghiệp vụ: đọc thuộc tính phụ thứ nhất của vật phẩm world.
	public int GetWorldItme_xeside1(int itemId)
	{
		return GetWorldItme_xeside1Core(itemId);
	}

	// Nghiệp vụ: đọc loại vị trí trang bị của item và giữ đúng tên callback Lua.
	// Nghiệp vụ: thực hiện lõi tra cứu phe/phái vật phẩm.
	// Nghiệp vụ: thực hiện lõi tra cứu thuộc tính phụ vật phẩm.
	public int GetWorldItme_xeside1Core(int itemId)
	{
		if (itemId == 0)
		{
			_GetWorldItme_xeside1 = nameof(GetWorldItme_xeside1);
			return 0;
		}
		ItmeClass value;
		return World.Itme.TryGetValue(itemId, out value) ? value.FLD_xESIDE1 : 0;
	}

	/// <summary>
	/// 【GetWorldItme_Job_Level】(Lua: GetWorldItme_Job_Level) — Đọc yêu cầu bậc chuyển-nghề (FLD_JOB_LEVEL) của item.
	/// Pattern: 物品ID == 0 → ghi tên vào _GetWorldItme_Job_Level, trả 0.
	/// Liên quan: World.Itme, 注册脚本API.
	/// </summary>
	// Nghiệp vụ: tra cứu cấp nghề yêu cầu của vật phẩm.
	// Nghiệp vụ: đọc cấp nghề yêu cầu của vật phẩm world.
	public int GetWorldItme_Job_Level(int itemId)
	{
		return GetWorldItme_Job_LevelCore(itemId);
	}

	// Nghiệp vụ: đọc bậc chuyển nghề yêu cầu của item và giữ đúng tên callback Lua.
	// Nghiệp vụ: thực hiện lõi tra cứu cấp nghề vật phẩm.
	// Nghiệp vụ: thực hiện lõi tra cứu cấp nghề vật phẩm.
	public int GetWorldItme_Job_LevelCore(int itemId)
	{
		if (itemId == 0)
		{
			_GetWorldItme_Job_Level = nameof(GetWorldItme_Job_Level);
			return 0;
		}
		ItmeClass value;
		return World.Itme.TryGetValue(itemId, out value) ? value.FLD_JOB_LEVEL : 0;
	}

	/// <summary>
	/// 【SetPlayer_ExpErience】(Lua: SetPlayer_ExpErience) — Cộng历练 cho người chơi (Player_ExpErience += ExpErience).
	/// Pattern: UserWorldId == 1 → chỉ ghi tên hàm vào _SetPlayer_ExpErience (reflection), không tác động.
	/// Liên quan: World.allConnectedChars, Players.Player_ExpErience, 注册脚本API.
	/// </summary>
	// Nghiệp vụ: cập nhật kinh nghiệm nhân vật theo world id.
	// Nghiệp vụ: cập nhật kinh nghiệm của người chơi theo world ID.
	public void SetPlayer_ExpErience(int userWorldId, int experienceAmount)
	{
		SetPlayer_ExpErienceCore(userWorldId, experienceAmount);
	}

	// Nghiệp vụ: cộng điểm kinh nghiệm/历练 cho người chơi hoặc đăng ký callback Lua.
	// Nghiệp vụ: thực hiện lõi ghi kinh nghiệm nhân vật.
	// Nghiệp vụ: thực hiện lõi cập nhật kinh nghiệm người chơi.
	public void SetPlayer_ExpErienceCore(int userWorldId, int experienceAmount)
	{
		Players value;
		if (userWorldId == 1)
		{
			_SetPlayer_ExpErience = nameof(SetPlayer_ExpErience);
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.Player_ExpErience += experienceAmount;
		}
	}

	/// <summary>
	/// 【GetPlayer_ExpErience】(Lua: GetPlayer_ExpErience) — Đọc历练 hiện tại của người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetPlayer_ExpErience, trả 0.
	/// Liên quan: World.allConnectedChars, Players.Player_ExpErience.
	/// </summary>
	// Nghiệp vụ: lấy kinh nghiệm hiện tại của nhân vật.
	// Nghiệp vụ: đọc lượng kinh nghiệm hiện tại của người chơi.
	public int GetPlayer_ExpErience(int userWorldId)
	{
		return GetPlayer_ExpErienceCore(userWorldId);
	}

	// Nghiệp vụ: đọc điểm kinh nghiệm/历练 của người chơi hoặc đăng ký callback Lua.
	// Nghiệp vụ: thực hiện lõi đọc kinh nghiệm nhân vật.
	// Nghiệp vụ: thực hiện lõi đọc kinh nghiệm người chơi.
	public int GetPlayer_ExpErienceCore(int userWorldId)
	{
		if (userWorldId == 1)
		{
			_GetPlayer_ExpErience = nameof(GetPlayer_ExpErience);
			return 0;
		}
		Players value;
		return World.allConnectedChars.TryGetValue(userWorldId, out value) ? value.Player_ExpErience : 0;
	}

	/// <summary>
	/// 【SetPlayer_Wx】(Lua: SetPlayer_Wx) — Cộng武勋 qua 武勋加减(wx, 1, "GM工具3").
	/// Pattern: UserWorldId == 1 → ghi tên vào _SetPlayer_Wx.
	/// Liên quan: Players.武勋加减.
	/// </summary>
	// Nghiệp vụ: cập nhật võ huân của nhân vật.
	// Nghiệp vụ: cập nhật võ công/võ huân của người chơi.
	public void SetPlayer_Wx(int userWorldId, int martialMerit)
	{
		SetPlayer_WxCore(userWorldId, martialMerit);
	}

	// Nghiệp vụ: cộng điểm võ huân cho người chơi hoặc đăng ký callback Lua.
	// Nghiệp vụ: thực hiện lõi ghi võ huân nhân vật.
	// Nghiệp vụ: thực hiện lõi cập nhật võ công người chơi.
	public void SetPlayer_WxCore(int userWorldId, int martialMerit)
	{
		Players value;
		if (userWorldId == 1)
		{
			_SetPlayer_Wx = nameof(SetPlayer_Wx);
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.武勋加减(martialMerit, 1, "GM工具3");
		}
	}

	/// <summary>
	/// 【GetPlayer_Wx】(Lua: GetPlayer_Wx) — Đọc điểm武勋 (Player_WuXun) của người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetPlayer_Wx, trả 0.
	/// Liên quan: Players.Player_WuXun.
	/// </summary>
	// Nghiệp vụ: lấy võ huân hiện tại của nhân vật.
	// Nghiệp vụ: đọc chỉ số võ công/võ huân của người chơi.
	public int GetPlayer_Wx(int userWorldId)
	{
		return GetPlayer_WxCore(userWorldId);
	}

	// Nghiệp vụ: đọc điểm võ huân của người chơi hoặc đăng ký callback Lua.
	// Nghiệp vụ: thực hiện lõi đọc võ huân nhân vật.
	// Nghiệp vụ: thực hiện lõi đọc chỉ số võ công người chơi.
	public int GetPlayer_WxCore(int userWorldId)
	{
		if (userWorldId == 1)
		{
			_GetPlayer_Wx = nameof(GetPlayer_Wx);
			return 0;
		}
		Players value;
		return World.allConnectedChars.TryGetValue(userWorldId, out value) ? value.Player_WuXun : 0;
	}

	/// <summary>
	/// 【GetPlayer_Sex】(Lua: GetPlayer_Sex) — Đọc giới tính (Player_Sex) của người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetPlayer_Sex, trả 0.
	/// Liên quan: Players.Player_Sex.
	/// </summary>
	// Nghiệp vụ: đọc giới tính nhân vật theo world ID.
	public int GetPlayer_Sex(int userWorldId)
	{
		return GetPlayer_SexCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: đọc giới tính nhân vật hoặc đăng ký callback Lua tương ứng.
	/// </summary>
	// Nghiệp vụ: đọc lõi giới tính của nhân vật theo world id.
	// Nghiệp vụ: thực hiện lõi tra cứu giới tính nhân vật.
	public int GetPlayer_SexCore(int userWorldId)
	{
		if (userWorldId == 1)
		{
			_GetPlayer_Sex = nameof(GetPlayer_Sex);
			return 0;
		}
		Players value;
		return World.allConnectedChars.TryGetValue(userWorldId, out value) ? value.Player_Sex : 0;
	}

	/// <summary>
	/// 【GetPlayer_Name】(Lua: GetPlayer_Name) — Đọc tên nhân vật (UserName); không tìm thấy trả chuỗi rỗng.
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetPlayer_Name.
	/// Liên quan: World.allConnectedChars, Players.UserName.
	/// </summary>
	// Nghiệp vụ: lấy tên nhân vật phục vụ script.
	// Nghiệp vụ: đọc tên nhân vật theo world ID.
	public string GetPlayer_Name(int userWorldId)
	{
		return GetPlayer_NameCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: đọc tên nhân vật hoặc đăng ký callback Lua tương ứng.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi tra cứu tên nhân vật.
	// Nghiệp vụ: thực hiện lõi tra cứu tên nhân vật.
	public string GetPlayer_NameCore(int userWorldId)
	{
		if (userWorldId == 1)
		{
			_GetPlayer_Name = nameof(GetPlayer_Name);
			return string.Empty;
		}
		Players value;
		return (!World.allConnectedChars.TryGetValue(userWorldId, out value)) ? string.Empty : value.UserName;
	}

	/// <summary>
	/// 【GetPlayer_Qigong_Point】(Lua: GetPlayer_Qigong_Point) — Đọc điểm khí công (Player_Qigong_point).
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetPlayer_Qigong_Point, trả 0.
	/// Liên quan: Players.Player_Qigong_point.
	/// </summary>
	// Nghiệp vụ: lấy điểm khí công của nhân vật.
	// Nghiệp vụ: đọc điểm khí công của nhân vật.
	public int GetPlayer_Qigong_Point(int userWorldId)
	{
		return GetPlayer_Qigong_PointCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: đọc điểm khí công hoặc đăng ký callback Lua tương ứng.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi đọc điểm khí công.
	// Nghiệp vụ: thực hiện lõi tra cứu điểm khí công.
	public int GetPlayer_Qigong_PointCore(int userWorldId)
	{
		if (userWorldId == 1)
		{
			_GetPlayer_Qigong_Point = nameof(GetPlayer_Qigong_Point);
			return 0;
		}
		Players value;
		return World.allConnectedChars.TryGetValue(userWorldId, out value) ? value.Player_Qigong_point : 0;
	}

	/// <summary>
	/// 【SetPlayer_Money】(Lua: SetPlayer_Money) — Cộng vàng (Player_Money += money).
	/// Pattern: UserWorldId == 1 → ghi tên vào _SetPlayer_Money.
	/// Liên quan: Players.Player_Money.
	/// </summary>
	// Nghiệp vụ: cập nhật tiền của nhân vật theo world id.
	// Nghiệp vụ: cập nhật tiền của nhân vật theo world ID.
	public void SetPlayer_Money(int userWorldId, int money)
	{
		SetPlayer_MoneyCore(userWorldId, money);
	}

	/// <summary>
	/// Nghiệp vụ: cộng vàng cho nhân vật hoặc đăng ký callback Lua tương ứng.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi ghi tiền nhân vật.
	// Nghiệp vụ: thực hiện lõi cập nhật tiền nhân vật.
	public void SetPlayer_MoneyCore(int userWorldId, int money)
	{
		Players value;
		if (userWorldId == 1)
		{
			_SetPlayer_Money = nameof(SetPlayer_Money);
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.Player_Money += money;
		}
	}

	/// <summary>
	/// 【GetPlayer_Level】(Lua: GetPlayer_Level) — Đọc cấp độ (Player_Level) của người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetPlayer_Level, trả 0.
	/// Liên quan: Players.Player_Level.
	/// </summary>
	// Nghiệp vụ: lấy cấp độ hiện tại của nhân vật.
	// Nghiệp vụ: đọc cấp độ hiện tại của nhân vật.
	public int GetPlayer_Level(int userWorldId)
	{
		return GetPlayer_LevelCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: đọc cấp độ nhân vật hoặc đăng ký callback Lua tương ứng.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi đọc cấp độ nhân vật.
	// Nghiệp vụ: thực hiện lõi tra cứu cấp độ nhân vật.
	public int GetPlayer_LevelCore(int userWorldId)
	{
		if (userWorldId == 1)
		{
			_GetPlayer_Level = nameof(GetPlayer_Level);
			return 0;
		}
		Players value;
		return World.allConnectedChars.TryGetValue(userWorldId, out value) ? value.Player_Level : 0;
	}

	/// <summary>
	/// 【GetPlayer_Job】(Lua: GetPlayer_Job) — Đọc nghề (Player_Job: 1 Đao/2 Kiếm/3 Thương/4 Cung/5 Đ.Phu...).
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetPlayer_Job, trả 0.
	/// Liên quan: Players.Player_Job.
	/// </summary>
	// Nghiệp vụ: lấy nghề hiện tại của nhân vật.
	// Nghiệp vụ: đọc nghề nghiệp của nhân vật.
	public int GetPlayer_Job(int userWorldId)
	{
		return GetPlayer_JobCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: đọc nghề nhân vật hoặc đăng ký callback Lua tương ứng.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi đọc nghề nhân vật.
	// Nghiệp vụ: thực hiện lõi tra cứu nghề nghiệp.
	public int GetPlayer_JobCore(int userWorldId)
	{
		if (userWorldId == 1)
		{
			_GetPlayer_Job = nameof(GetPlayer_Job);
			return 0;
		}
		Players value;
		return World.allConnectedChars.TryGetValue(userWorldId, out value) ? value.Player_Job : 0;
	}

	/// <summary>
	/// 【GetPlayer_Zx】(Lua: GetPlayer_Zx) — Đọc chính-tà (Player_Zx: 1 Chính/2 Tà).
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetPlayer_Zx, trả 0.
	/// Liên quan: Players.Player_Zx.
	/// </summary>
	// Nghiệp vụ: lấy cấp chuyển chức của nhân vật.
	// Nghiệp vụ: đọc phe/phái của nhân vật.
	public int GetPlayer_Zx(int userWorldId)
	{
		return GetPlayer_ZxCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: đọc phe chính-tà của nhân vật hoặc đăng ký callback Lua tương ứng.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi đọc cấp chuyển chức.
	// Nghiệp vụ: thực hiện lõi tra cứu phe/phái nhân vật.
	public int GetPlayer_ZxCore(int userWorldId)
	{
		if (userWorldId == 1)
		{
			_GetPlayer_Zx = nameof(GetPlayer_Zx);
			return 0;
		}
		Players value;
		return World.allConnectedChars.TryGetValue(userWorldId, out value) ? value.Player_Zx : 0;
	}

	/// <summary>
	/// 【GetPlayer_Job_Level】(Lua: GetPlayer_Job_Level) — Đọc bậc chuyển-nghề (Player_Job_leve).
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetPlayer_Job_Level, trả 0.
	/// Liên quan: Players.Player_Job_leve.
	/// </summary>
	// Nghiệp vụ: lấy cấp nghề hiện tại của nhân vật.
	// Nghiệp vụ: đọc cấp nghề của nhân vật.
	public int GetPlayer_Job_Level(int UserWorldId)
	{
		return GetPlayer_Job_LevelCore(UserWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: đọc bậc chuyển nghề của nhân vật hoặc đăng ký callback Lua tương ứng.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi đọc cấp nghề nhân vật.
	// Nghiệp vụ: thực hiện lõi tra cứu cấp nghề.
	public int GetPlayer_Job_LevelCore(int UserWorldId)
	{
		if (UserWorldId == 1)
		{
			_GetPlayer_Job_Level = nameof(GetPlayer_Job_Level);
			return 0;
		}
		Players value;
		return World.allConnectedChars.TryGetValue(UserWorldId, out value) ? value.Player_Job_leve : 0;
	}

	/// <summary>
	/// 【xemoveQuestItem】(Lua: DelQuestItme) — Trừ số lượng item nhiệm vụ của người chơi (gọi Players.xemoveQuestItem).
	/// Pattern: UserWorldId == 1 → ghi tên vào _xemoveQuestItem.
	/// Liên quan: Players.xemoveQuestItem, 删除任务物品 (wrapper tương thích).
	/// </summary>
	// Nghiệp vụ: xóa vật phẩm nhiệm vụ qua API script.
	// Nghiệp vụ: loại bỏ vật phẩm nhiệm vụ khỏi nhân vật.
	public void xemoveQuestItem(int UserWorldId, int itemId, int itemQuantity)
	{
		Players value;
		if (UserWorldId == 1)
		{
			_xemoveQuestItem = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(UserWorldId, out value))
		{
			value.xemoveQuestItem(itemId, itemQuantity);
		}
	}

	/// <summary>
	/// 【删除任务物品】(xóa item nhiệm vụ) — wrapper tương thích của xemoveQuestItem (cùng chữ ký).
	/// Liên quan: xemoveQuestItem (implementation + Lua DelQuestItme).
	/// </summary>
	public void 删除任务物品(int userWorldId, int itemId, int quantity)
	{
		xemoveQuestItem(userWorldId, itemId, quantity);
	}

	/// <summary>
	/// 【CalculateCharacterBaseData】(Lua: UpPlayerBase) — Gọi Players.CalculateCharacterBaseData tính lại chỉ số cơ bản
	/// (xử lý lên cấp, đồng bộ chỉ số). Pattern: UserWorldId == 1 → ghi tên vào _CalculateCharacterBaseData.
	/// Liên quan: Players.CalculateCharacterBaseData, 计算人物基本数据 (wrapper tương thích).
	/// </summary>
	// Nghiệp vụ: tính lại dữ liệu cơ bản của nhân vật từ script.
	// Nghiệp vụ: tính toán lại chỉ số cơ bản của nhân vật.
	public void CalculateCharacterBaseData(int userWorldId)
	{
		CalculateCharacterBaseDataCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: tính lại chỉ số cơ bản của nhân vật hoặc đăng ký callback Lua tương ứng.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi tính dữ liệu cơ bản nhân vật.
	// Nghiệp vụ: thực hiện lõi tính chỉ số cơ bản nhân vật.
	public void CalculateCharacterBaseDataCore(int userWorldId)
	{
		Players value;
		if (userWorldId == 1)
		{
			_计算人物基本数据 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.CalculateCharacterBaseData();
		}
	}

	/// <summary>
	/// 【计算人物基本数据】(tính dữ liệu cơ bản) — wrapper tương thích của CalculateCharacterBaseData.
	/// Liên quan: CalculateCharacterBaseData (Lua: UpPlayerBase).
	/// </summary>
	public void 计算人物基本数据(int userWorldId)
	{
		CalculateCharacterBaseData(userWorldId);
	}

	/// <summary>
	/// 【UpdateHealthManaSp】(Lua: UpHpMpSp) — Gọi Players.UpdateHealthManaSp cập nhật HP/MP/SP hiển thị client.
	/// Pattern: UserWorldId == 1 → ghi tên vào _UpdateHealthManaSp.
	/// Liên quan: Players.UpdateHealthManaSp, 更新HP_MP_SP (wrapper tương thích).
	/// </summary>
	// Nghiệp vụ: cập nhật HP/MP/SP nhân vật qua script.
	// Nghiệp vụ: cập nhật HP, MP và SP của nhân vật.
	// Nghiệp vụ: cập nhật HP, MP và SP của người chơi qua script.
	public void UpdateHealthManaSp(int userWorldId)
	{
		UpdateHealthManaSpCore(userWorldId);
	}

	/// <summary>
	/// 【更新HP_MP_SP】(cập nhật HP/MP/SP) — wrapper tương thích của UpdateHealthManaSp.
	/// Liên quan: UpdateHealthManaSp (Lua: UpHpMpSp).
	/// </summary>
	public void 更新HP_MP_SP(int userWorldId)
	{
		UpdateHealthManaSpCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: cập nhật HP/MP/SP của nhân vật hoặc đăng ký callback Lua tương ứng.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi đồng bộ HP/MP/SP nhân vật.
	// Nghiệp vụ: thực hiện lõi đồng bộ HP, MP và SP.
	public void UpdateHealthManaSpCore(int UserWorldId)
	{
		Players value;
		if (UserWorldId == 1)
		{
			_更新HP_MP_SP = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(UserWorldId, out value))
		{
			value.UpdateHealthManaSp();
		}
	}

	/// <summary>
	/// 【HasExactQuestItemQuantity】(Lua: CheckQitemNum) — Kiểm tra người chơi có ĐỦ đúng số lượng item nhiệm vụ không.
	/// Pattern: UserWorldId == 1 → ghi tên vào _HasExactQuestItemQuantity, trả false.
	/// Liên quan: Players (kiểm tra túi nhiệm vụ), 检查任务物品数量 (wrapper tương thích).
	/// </summary>
	// Nghiệp vụ: kiểm tra chính xác số lượng vật phẩm nhiệm vụ của nhân vật.
	// Nghiệp vụ: kiểm tra đủ số lượng vật phẩm nhiệm vụ yêu cầu.
	public bool HasExactQuestItemQuantity(int UserWorldId, int itemId, int itemQuantity)
	{
		if (UserWorldId == 1)
		{
			_HasExactQuestItemQuantity = new StackTrace().GetFrame(0).GetMethod().Name;
			return false;
		}
		Players value;
		return World.allConnectedChars.TryGetValue(UserWorldId, out value) && value.HasExactQuestItemQuantity(itemId, itemQuantity);
	}

	/// <summary>
	/// 【检查任务物品数量】(kiểm tra số lượng item nhiệm vụ) — wrapper tương thích của HasExactQuestItemQuantity.
	/// Liên quan: HasExactQuestItemQuantity (Lua: CheckQitemNum).
	/// </summary>
	public bool 检查任务物品数量(int userWorldId, int itemId, int quantity)
	{
		return HasExactQuestItemQuantity(userWorldId, itemId, quantity);
	}

	/// <summary>
	/// 【AddItemStatus】(Lua: AddStateItems) — Thêm trạng thái buff (追加状态) cho người chơi: itemTypeId/duration/amount/
	/// amountType/inventoryPosition; thân hàm gọi 追加状态物品.
	/// Pattern: UserWorldId == 1 → ghi tên vào _AddItemStatus.
	/// Liên quan: 追加状态物品, Players (thêm trạng thái), 注册脚本API.
	/// </summary>
	// Nghiệp vụ: thêm hiệu ứng trạng thái vật phẩm qua script.
	// Nghiệp vụ: thêm trạng thái hiệu lực cho vật phẩm trong hành trang.
	public void AddItemStatus(int userWorldId, int itemTypeId, int duration, int amount, int amountType, int inventoryPosition)
	{
		追加状态物品(userWorldId, itemTypeId, duration, amount, amountType, inventoryPosition);
	}

	/// <summary>
	/// 【追加状态物品】(thêm item trạng thái) — wrapper tương thích của AddItemStatus (buff từ script).
	/// Liên quan: AddItemStatus (Lua: AddStateItems).
	/// </summary>
	public void 追加状态物品(int userWorldId, int itemTypeId, int duration, int amount, int amountType, int inventoryPosition)
	{
		Players value;
		if (userWorldId == 1)
		{
			_追加状态物品 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			if (value.DanhSachTrangThaiThemMoi.Count > 0)
			{
				value.ThongBaoSuDungThuocMoi();
				return;
			}
			value.ApplyAdditionalItemStatus(itemTypeId, duration, amount, amountType);
			value.CalculateCharacterEquipmentData();
			value.UpdateSkillsAndStatus();
			value.xeduceItemAttributeQuantity(inventoryPosition, 1);
		}
	}

	/// <summary>
	/// 【学习技能提示】(Lua: SendKongfuMsg) — Gửi prompt học kỹ năng cho người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _学习技能提示.
	/// Liên quan: Players (gửi prompt kỹ năng), 注册脚本API.
	/// </summary>
	// Nghiệp vụ: gửi prompt học kỹ năng hoặc đăng ký callback Lua tương ứng.
	// Nghiệp vụ: gửi prompt học kỹ năng cho nhân vật.
	// Nghiệp vụ: gửi thông báo kết quả hoặc yêu cầu học kỹ năng.
	public void LearnSkillPrompt(int userWorldId)
	{
		Players value;
		if (userWorldId == 1)
		{
			_学习技能提示 = nameof(LearnSkillPrompt);
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.学习技能提示();
		}
	}

	/// <summary>
	/// Nghiệp vụ: wrapper tương thích gửi prompt học kỹ năng bằng tên Chinese cũ.
	/// </summary>
	public void 学习技能提示(int userWorldId)
	{
		LearnSkillPrompt(userWorldId);
	}

	/// <summary>
	/// 【设置人物元宝】(Lua: SetPlayerxxpiont) — Thêm/trừ ngân của người chơi theo 操作类型 (gọi 检察元宝数据).
	/// Pattern: UserWorldId == 1 → ghi tên vào _设置人物元宝.
	/// Liên quan: Players.检察元宝数据.
	/// </summary>
	// Nghiệp vụ: cộng hoặc trừ nguyên bảo theo loại thao tác của script.
	// Nghiệp vụ: cộng hoặc trừ tiền tệ premium của nhân vật.
	// Nghiệp vụ: cộng hoặc trừ tiền premium của người chơi.
	public void SetPlayerPremiumCurrency(int UserWorldId, int amount, int operationType)
	{
		Players value;
		if (UserWorldId == 1)
		{
			_设置人物元宝 = nameof(SetPlayerPremiumCurrency);
		}
		else if (World.allConnectedChars.TryGetValue(UserWorldId, out value))
		{
			value.检察元宝数据(amount, operationType, "脚本");
		}
	}

	/// <summary>
	/// <summary>
	/// Nghiệp vụ: wrapper tương thích điều chỉnh nguyên bảo theo chữ ký Chinese cũ.
	/// </summary>
	public void 设置人物元宝(int userWorldId, int premiumCurrencyAmount, int operationType)
	{
		SetPlayerPremiumCurrency(userWorldId, premiumCurrencyAmount, operationType);
	}

	/// 【设置人物会员】(Lua: SetPlayerVIP) — Đặt/gia hạn VIP cho người chơi theo 会员时间 (ngày).
	/// Pattern: UserWorldId == 1 → ghi tên vào _设置人物会员.
	/// Liên quan: Players.FLD_VIP/FLD_VIPTIM.
	/// </summary>
	// Nghiệp vụ: đặt hoặc gia hạn thời hạn hội viên cho nhân vật.
	// Nghiệp vụ: cập nhật thời hạn thành viên của nhân vật.
	// Nghiệp vụ: cập nhật thời hạn thành viên của người chơi.
	public void SetPlayerMembership(int UserWorldId, int membershipMonths)
	{
		Players value;
		if (UserWorldId == 1)
		{
			_设置人物会员 = nameof(SetPlayerMembership);
		}
		else if (World.allConnectedChars.TryGetValue(UserWorldId, out value))
		{
			DateTime fLD_VIPTIM = value.FLD_VIPTIM;
			DateTime fLD_VIPTIM2 = ((!(fLD_VIPTIM < DateTime.Now)) ? fLD_VIPTIM.AddMonths(membershipMonths) : DateTime.Now.AddMonths(membershipMonths));
			value.FLD_VIP = 1;
			value.FLD_VIPTIM = fLD_VIPTIM2;
			value.SaveMembershipData();
		}
	}

	/// <summary>
	/// <summary>
	/// Nghiệp vụ: wrapper tương thích gia hạn hội viên theo chữ ký Chinese cũ.
	/// </summary>
	public void 设置人物会员(int userWorldId, int membershipMonths)
	{
		SetPlayerMembership(userWorldId, membershipMonths);
	}

	/// 【设置玩家等级】(Lua: SetPlayerLevel) — Đặt level người chơi (kèm tính lại chỉ số/cập nhật client).
	/// Pattern: UserWorldId == 1 → ghi tên vào _设置玩家等级.
	/// Liên quan: Players.Player_Level, CalculateCharacterBaseData.
	/// </summary>
	// Nghiệp vụ: đặt cấp độ nhân vật và đồng bộ lại chỉ số, kinh nghiệm, tiền và bang hội.
	// Nghiệp vụ: thiết lập cấp độ nhân vật theo yêu cầu script.
	// Nghiệp vụ: đặt cấp độ nhân vật theo yêu cầu script.
	public void SetPlayerLevel(int UserWorldId, int level)
	{
		Players value;
		if (UserWorldId == 1)
		{
			_设置玩家等级 = nameof(SetPlayerLevel);
		}
		else if (World.allConnectedChars.TryGetValue(UserWorldId, out value))
		{
			if (World.TuDongPhanChiaChinhTa == 1)
			{
				value.Player_Zx = new Random().Next(1, 3);
			}
			value.Player_Job_leve = World.CapDoChuyenChucKhiDangNhap;
			value.Player_WuXun = World.ThietLapVoHuanKhiDangNhap;
			value.Player_Money = World.SoLuongVangKhiDangNhap;
			value.Player_ExpErience = World.SoLuongKyNangKhiDangNhap;
			value.DiemVoCongThangThien = World.DiemKhiCongThangThienKhiDangNhap;
			value.KinhNghiemNhanVat = 0L;
			value.Player_Level = level;
			value.CalculateCharacterBaseData3();
			value.UpdateExperienceAndTraining();
			value.UpdateMoneyAndWeight();
			value.LuuDuLieuNhanVat();
			value.SaveGuildData();
		}
	}

	/// <summary>
	/// <summary>
	/// Nghiệp vụ: wrapper tương thích đặt cấp độ người chơi theo chữ ký Chinese cũ.
	/// </summary>
	public void 设置玩家等级(int userWorldId, int level)
	{
		SetPlayerLevel(userWorldId, level);
	}

	/// 【物品使用】(Lua: UpUseItme) — Dùng vật phẩm tại 位置 với 数量 (kích hoạt hiệu ứng item).
	/// Pattern: UserWorldId == 1 → ghi tên vào _物品使用.
	/// Liên quan: Players (xử lý dùng item), TuiOTrangBi.
	/// </summary>
	public void 物品使用(int userWorldId, int inventoryPosition, int quantity)
	{
		Players value;
		if (userWorldId == 1)
		{
			_物品使用 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.SuDungVatPham(1, inventoryPosition, quantity);
		}
	}

	/// <summary>
	/// 【删除物品】(Lua: DelItme) — Xóa 数 lượng item tại 位置 khỏi túi người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _删除物品.
	/// Liên quan: Players.xemoveItem/TuiOTrangBi.
	/// </summary>
	public void 删除物品(int userWorldId, int inventoryPosition, int quantity)
	{
		Players value;
		if (userWorldId == 1)
		{
			_删除物品 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.减去物品(inventoryPosition, quantity);
		}
	}

	/// <summary>
	/// 【GetInventoryItemPosition】(Lua: GetPakItme) — Tìm vị trí ô chứa itemId trong túi người chơi (-1 nếu không có).
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetInventoryItemPosition, trả -1.
	/// Liên quan: Players.GetInventoryItemPosition, 得到包裹物品 (wrapper tương thích).
	/// </summary>
	// Nghiệp vụ: tìm vị trí vật phẩm trong hành trang nhân vật.
	// Nghiệp vụ: tìm vị trí vật phẩm trong hành trang người chơi.
	public int GetInventoryItemPosition(int userWorldId, int itemId)
	{
		if (userWorldId == 1)
		{
			_GetInventoryItemPosition = new StackTrace().GetFrame(0).GetMethod().Name;
			return 0;
		}
		if (World.allConnectedChars.TryGetValue(userWorldId, out var value))
		{
			return value.GetInventoryItemPosition(itemId);
		}
		return -1;
	}

	/// <summary>
	/// 【得到包裹物品】(lấy item túi) — Wrapper ZH của GetInventoryItemPosition.
	/// Liên quan: GetInventoryItemPosition (Lua: GetPakItme).
	/// </summary>
	public int 得到包裹物品(int userWorldId, int itemId)
	{
		return GetInventoryItemPosition(userWorldId, itemId);
	}

	/// <summary>
	/// 【学习升天武功书】(Lua: AddStKongfu) — Học sách武功 thăng thiên theo FLD_武功类型 + FLD_INDEX.
	/// Pattern: UserWorldId == 1 → ghi tên vào _学习升天武功书.
	/// Liên quan: Players (học kỹ năng thăng thiên).
	/// </summary>
	public void 学习升天武功书(int userWorldId, int skillType, int skillIndex)
	{
		Players value;
		if (userWorldId == 1)
		{
			_学习升天武功书 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			LoaiVoCong.LearnSkillFromBook(value, skillType, skillIndex);
		}
	}

	/// <summary>
	/// 【InitializeEquippedItems】(Lua: UpYzbItme) — Gửi lại toàn bộ trang bị đang mặc cho client (đồng bộ hình nhân vật).
	/// Pattern: UserWorldId == 1 → ghi tên vào _InitializeEquippedItems.
	/// Liên quan: Players.InitializeEquippedItems, 初始话已装备物品 (wrapper tương thích).
	/// </summary>
	// Nghiệp vụ: khởi tạo trang bị đang mặc của nhân vật.
	// Nghiệp vụ: khởi tạo trạng thái các trang bị đang mặc.
	public void InitializeEquippedItems(int userWorldId)
	{
		InitializeEquippedItemsCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: đồng bộ toàn bộ trang bị đang mặc hoặc đăng ký callback Lua tương ứng.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi khởi tạo dữ liệu trang bị.
	// Nghiệp vụ: thực hiện lõi nạp các trang bị đang mặc.
	public void InitializeEquippedItemsCore(int userWorldId)
	{
		Players value;
		if (userWorldId == 1)
		{
			_初始话已装备物品 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.InitializeEquippedItems();
		}
	}

	/// <summary>
	/// 【初始话已装备物品】(khởi tạo item đã mặc — chính tả lệch 初始话) — wrapper tương thích của InitializeEquippedItems.
	/// Liên quan: InitializeEquippedItems (Lua: UpYzbItme).
	/// </summary>
	public void 初始话已装备物品(int userWorldId)
	{
		InitializeEquippedItems(userWorldId);
	}

	/// <summary>
	/// 【UpdateExperienceAndTraining】(Lua: UpExp) — Cập nhật kinh nghiệm/历练 hiển thị client.
	/// Pattern: UserWorldId == 1 → ghi tên vào _UpdateExperienceAndTraining.
	/// Liên quan: Players.UpdateExperienceAndTraining, 更新经验和历练 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: cập nhật kinh nghiệm và tu luyện qua script.
	// Nghiệp vụ: cập nhật kinh nghiệm và trạng thái luyện công.
	public void UpdateExperienceAndTraining(int userWorldId)
	{
		UpdateExperienceAndTrainingCore(userWorldId);
	}

	/// <summary>
	/// 【更新经验和历练】(cập nhật kinh nghiệm và历练) — wrapper tương thích của UpdateExperienceAndTraining.
	/// Liên quan: UpdateExperienceAndTraining (Lua: UpExp).
	/// </summary>
	public void 更新经验和历练(int userWorldId)
	{
		UpdateExperienceAndTrainingCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: cập nhật kinh nghiệm và历练 cho người chơi hoặc đăng ký tên callback Lua.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi đồng bộ kinh nghiệm và tu luyện.
	// Nghiệp vụ: thực hiện lõi đồng bộ kinh nghiệm và luyện công.
	public void UpdateExperienceAndTrainingCore(int userWorldId)
	{
		Players value;
		if (userWorldId == 1)
		{
			_更新经验和历练 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.UpdateExperienceAndTraining();
		}
	}

	/// <summary>
	/// 【UpdateMoneyAndWeight】(Lua: UpMoney) — Cập nhật tiền/tải trọng hiển thị client.
	/// Pattern: UserWorldId == 1 → ghi tên vào _UpdateMoneyAndWeight.
	/// Liên quan: Players.UpdateMoneyAndWeight, 更新金钱和负重 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: cập nhật tiền và tải trọng nhân vật.
	// Nghiệp vụ: cập nhật tiền và tải trọng hành trang.
	public void UpdateMoneyAndWeight(int userWorldId)
	{
		UpdateMoneyAndWeightCore(userWorldId);
	}

	/// <summary>
	/// 【更新金钱和负重】(cập nhật tiền và tải trọng) — wrapper tương thích của UpdateMoneyAndWeight.
	/// Liên quan: UpdateMoneyAndWeight (Lua: UpMoney).
	/// </summary>
	public void 更新金钱和负重(int userWorldId)
	{
		UpdateMoneyAndWeightCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: cập nhật tiền và tải trọng cho người chơi hoặc đăng ký tên callback Lua.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi đồng bộ tiền và tải trọng.
	// Nghiệp vụ: thực hiện lõi đồng bộ tiền và tải trọng.
	public void UpdateMoneyAndWeightCore(int userWorldId)
	{
		Players value;
		if (userWorldId == 1)
		{
			_更新金钱和负重 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.UpdateMoneyAndWeight();
		}
	}

	/// <summary>
	/// 【UpdateSkillsAndStatus】(Lua: UpGongFu) — Cập nhật kỹ năng + trạng thái chỉ số toàn diện cho client.
	/// Pattern: UserWorldId == 1 → ghi tên vào _UpdateSkillsAndStatus.
	/// Liên quan: Players.UpdateSkillsAndStatus, 更新武功和状态 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: cập nhật kỹ năng và trạng thái nhân vật qua script.
	// Nghiệp vụ: cập nhật kỹ năng và trạng thái nhân vật.
	public void UpdateSkillsAndStatus(int userWorldId)
	{
		UpdateSkillsAndStatusCore(userWorldId);
	}

	/// <summary>
	/// 【更新武功和状态】(cập nhật武功 và trạng thái) — wrapper tương thích của UpdateSkillsAndStatus.
	/// Liên quan: UpdateSkillsAndStatus (Lua: UpGongFu).
	/// </summary>
	public void 更新武功和状态(int userWorldId)
	{
		UpdateSkillsAndStatusCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: cập nhật kỹ năng và trạng thái chỉ số cho người chơi hoặc callback Lua.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi đồng bộ kỹ năng và trạng thái.
	// Nghiệp vụ: thực hiện lõi đồng bộ kỹ năng và trạng thái.
	public void UpdateSkillsAndStatusCore(int userWorldId)
	{
		Players value;
		if (userWorldId == 1)
		{
			_更新武功和状态 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.UpdateSkillsAndStatus();
		}
	}

	/// <summary>
	/// 【新学气功】(Lua: AddQigong) — Học khí công mới tại 气功位置 cho người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _新学气功.
	/// Liên quan: Players (học khí công), LearnSkill.
	/// </summary>
	public void 新学气功(int userWorldId, int qigongPosition)
	{
		Players value;
		if (userWorldId == 1)
		{
			_新学气功 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.LearnNewQigong(qigongPosition, 0);
		}
	}

	/// <summary>
	/// 【ChangeCharacterClass】(Lua: SetPlayerTransfer) — Đổi chính-tà + bậc chuyển-nghề của người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _ChangeCharacterClass.
	/// Liên quan: Players.Player_Zx/Player_Job_leve, 人物转职业 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: thay đổi nghề và phe nhân vật từ script.
	// Nghiệp vụ: đổi hệ phái nhân vật qua API script.
	public void ChangeCharacterClass(int userWorldId, int alignment, int jobLevel)
	{
		Players value;
		if (userWorldId == 1)
		{
			_人物转职业 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.ChangeCharacterClass(alignment, jobLevel);
		}
	}

	/// <summary>
	/// 【人物转职业】(chuyển nghề nhân vật) — Wrapper ZH của ChangeCharacterClass.
	/// Liên quan: ChangeCharacterClass (Lua: SetPlayerTransfer).
	/// </summary>
	public void 人物转职业(int userWorldId, int alignment, int transferType)
	{
		ChangeCharacterClass(userWorldId, alignment, transferType);
	}

	/// <summary>
	/// 【GetInventoryEmptySlotPosition】(Lua: GetPackage) — Tìm ô trống đầu tiên trong túi người chơi (-1 nếu đầy).
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetInventoryEmptySlotPosition, trả -1.
	/// Liên quan: Players.GetInventoryEmptySlotPosition, 得到包裹空位位置 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: lấy vị trí trống đầu tiên trong hành trang.
	// Nghiệp vụ: tìm một ô trống đầu tiên trong hành trang.
	public int GetInventoryEmptySlotPosition(int userWorldId)
	{
		return GetInventoryEmptySlotPositionCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: tìm ô trống đầu tiên trong túi hoặc đăng ký callback Lua.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi tìm ô trống trong hành trang.
	// Nghiệp vụ: thực hiện lõi tìm ô trống hành trang.
	public int GetInventoryEmptySlotPositionCore(int userWorldId)
	{
		if (userWorldId == 1)
		{
			_GetInventoryEmptySlotPosition = new StackTrace().GetFrame(0).GetMethod().Name;
			return 0;
		}
		Players value;
		return (!World.allConnectedChars.TryGetValue(userWorldId, out value)) ? (-1) : value.GetInventoryEmptySlotPosition();
	}

	/// <summary>
	/// 【得到包裹空位位置】(lấy vị trí ô trống túi) — wrapper tương thích của GetInventoryEmptySlotPosition.
	/// Liên quan: GetInventoryEmptySlotPosition (Lua: GetPackage).
	/// </summary>
	public int GetPackageEmptyPosition(int userWorldId)
	{
		return GetInventoryEmptySlotPosition(userWorldId);
	}

	/// <summary>
	/// 【GetInventoryEmptySlotCount】(Lua: GetPackagenum) — Đếm số ô trống túi của người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetInventoryEmptySlotCount, trả 0.
	/// Liên quan: Players.GetInventoryEmptySlotCount, 得到包裹空位数 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: đếm số ô trống trong hành trang nhân vật.
	// Nghiệp vụ: đếm số ô trống còn lại trong hành trang.
	public int GetInventoryEmptySlotCount(int userWorldId)
	{
		return GetInventoryEmptySlotCountCore(userWorldId);
	}

	/// <summary>
	/// Nghiệp vụ: đếm số ô trống trong túi hoặc đăng ký callback Lua.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi đếm ô trống hành trang.
	// Nghiệp vụ: thực hiện lõi đếm ô trống hành trang.
	public int GetInventoryEmptySlotCountCore(int userWorldId)
	{
		if (userWorldId == 1)
		{
			_GetInventoryEmptySlotCount = new StackTrace().GetFrame(0).GetMethod().Name;
			return -1;
		}
		Players value;
		return (!World.allConnectedChars.TryGetValue(userWorldId, out value)) ? (-1) : value.GetInventoryEmptySlotCount();
	}

	/// <summary>
	/// 【得到包裹空位数】(đếm ô trống túi) — wrapper tương thích của GetInventoryEmptySlotCount.
	/// Liên quan: GetInventoryEmptySlotCount (Lua: GetPackagenum).
	/// </summary>
	public int GetPackageEmptySlotCount(int userWorldId)
	{
		return GetInventoryEmptySlotCount(userWorldId);
	}

	/// <summary>
	/// 【GetInventoryEmptySlotPositions】(Lua: GetPackages) — Lấy tối đa `count` ô trống túi (danh sách index).
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetInventoryEmptySlotPositions, trả list rỗng.
	/// Liên quan: Players.GetInventoryEmptySlotPositions, 得到包裹空位位置组 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: lấy danh sách vị trí trống đủ cho số lượng vật phẩm cần thêm.
	// Nghiệp vụ: lấy danh sách vị trí ô trống theo số lượng yêu cầu.
	public List<int> GetInventoryEmptySlotPositions(int UserWorldId, int count)
	{
		return GetInventoryEmptySlotPositionsCore(UserWorldId, count);
	}

	/// <summary>
	/// Nghiệp vụ: lấy danh sách các ô trống trong túi hoặc đăng ký callback Lua.
	/// </summary>
	// Nghiệp vụ: thực hiện lõi truy vấn nhóm vị trí trống hành trang.
	// Nghiệp vụ: thực hiện lõi lấy các vị trí ô trống.
	public List<int> GetInventoryEmptySlotPositionsCore(int UserWorldId, int count)
	{
		if (UserWorldId == 1)
		{
			_GetInventoryEmptySlotPositions = new StackTrace().GetFrame(0).GetMethod().Name;
			return null;
		}
		Players value;
		return (!World.allConnectedChars.TryGetValue(UserWorldId, out value)) ? new List<int>() : value.GetInventoryEmptySlotPositions(count);
	}

	/// <summary>
	/// 【得到包裹空位位置组】(nhóm vị trí ô trống túi) — wrapper tương thích của GetInventoryEmptySlotPositions.
	/// Liên quan: GetInventoryEmptySlotPositions (Lua: GetPackages).
	/// </summary>
	public List<int> GetPackageEmptyPositionGroup(int userWorldId, int quantity)
	{
		return GetInventoryEmptySlotPositions(userWorldId, quantity);
	}

	/// <summary>
	/// 【GetQuestStage】(Lua: GetQuestLevel) — Đọc giai đoạn hiện tại của nhiệm vụ questId của người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetQuestStage, trả 0.
	/// Liên quan: Players (dữ liệu nhiệm vụ), Get任务阶段 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: lấy phase nhiệm vụ của nhân vật.
	// Nghiệp vụ: đọc giai đoạn nhiệm vụ của người chơi.
	public int GetQuestStage(int userWorldId, int questId)
	{
		if (userWorldId == 1)
		{
			_GetQuestStage = new StackTrace().GetFrame(0).GetMethod().Name;
			return 0;
		}
		Players value;
		return World.allConnectedChars.TryGetValue(userWorldId, out value) ? value.GetQuestStage(questId) : 0;
	}

	/// <summary>
	/// 【Get任务阶段】(lấy giai đoạn nhiệm vụ) — Wrapper ZH của GetQuestStage.
	/// Liên quan: GetQuestStage (Lua: GetQuestLevel).
	/// </summary>
	public int Get任务阶段(int userWorldId, int questId)
	{
		return GetQuestStage(userWorldId, questId);
	}

	/// <summary>
	/// 【GetWorldItme】(Lua: GetWorldItme) — Lấy template ItmeClass của item theo ID từ World.Itme (null nếu không có).
	/// Pattern: 物品ID == 0 → ghi tên vào _GetWorldItme, trả null.
	/// Liên quan: World.Itme, ItmeClass.
	/// </summary>
	// Nghiệp vụ: lấy đối tượng vật phẩm thế giới cho script.
	// Nghiệp vụ: tra cứu dữ liệu vật phẩm world theo ID.
	public ItmeClass GetWorldItme(int itemId)
	{
		if (itemId == 0)
		{
			_GetWorldItme = new StackTrace().GetFrame(0).GetMethod().Name;
			return null;
		}
		ItmeClass value;
		return (!World.Itme.TryGetValue(itemId, out value)) ? null : value;
	}

	/// <summary>
	/// 【GetPlayerThis】(Lua: GetPlayer) — Trả về đối tượng Players của người chơi (để script thao tác trực tiếp).
	/// Pattern: UserWorldId == 1 → ghi tên vào _GetPlayerThis, trả null.
	/// Liên quan: World.allConnectedChars.
	/// </summary>
	// Nghiệp vụ: lấy đối tượng nhân vật theo world id.
	// Nghiệp vụ: lấy đối tượng người chơi theo world ID.
	public Players GetPlayerThis(int userWorldId)
	{
		if (userWorldId == 1)
		{
			_GetPlayerThis = new StackTrace().GetFrame(0).GetMethod().Name;
			return null;
		}
		Players value;
		return (!World.allConnectedChars.TryGetValue(userWorldId, out value)) ? null : value;
	}

	/// <summary>
	/// 【AddItemFromScript】(Lua: AddItme) — Thêm item (itemId/position/quantity) vào túi người chơi từ script.
	/// Pattern: UserWorldId == 1 → ghi tên vào _AddItemFromScript.
	/// Liên quan: Players.AddItemFromScript, 增加物品Script (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: thêm vật phẩm vào hành trang qua script.
	// Nghiệp vụ: thêm vật phẩm vào nhân vật từ script.
	public void AddItemFromScript(int userWorldId, int itemId, int position, int quantity)
	{
		增加物品Script(userWorldId, itemId, position, quantity);
	}

	/// <summary>
	/// 【增加物品Script】(thêm item từ script) — Wrapper ZH của AddItemFromScript.
	/// Liên quan: AddItemFromScript (Lua: AddItme).
	/// </summary>
	public void 增加物品Script(int userWorldId, int itemId, int inventoryPosition, int quantity)
	{
		Players value;
		if (userWorldId == 1)
		{
			_增加物品Script = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.AddItemFromScript(itemId, inventoryPosition, quantity);
		}
	}

	/// <summary>
	/// 【HasQuestItem】(Lua: GetQuestItme) — Kiểm tra người chơi có item nhiệm vụ (đủ số lượng) hay không.
	/// Pattern: UserWorldId == 1 → ghi tên vào _HasQuestItem, trả false.
	/// Liên quan: Players (túi nhiệm vụ), 得到任务物品 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: kiểm tra nhân vật có đủ vật phẩm nhiệm vụ.
	// Nghiệp vụ: kiểm tra nhân vật có đủ vật phẩm nhiệm vụ.
	public bool HasQuestItem(int userWorldId, int itemId, int itemQuantity)
	{
		if (userWorldId == 1)
		{
			_HasQuestItem = new StackTrace().GetFrame(0).GetMethod().Name;
			return false;
		}
		Players value;
		return World.allConnectedChars.TryGetValue(userWorldId, out value) && value.HasQuestItem(itemId, itemQuantity);
	}

	/// <summary>
	/// 【得到任务物品】(lấy item nhiệm vụ) — Wrapper ZH của HasQuestItem.
	/// Liên quan: HasQuestItem (Lua: GetQuestItme).
	/// </summary>
	public bool 得到任务物品(int userWorldId, int itemId, int quantity)
	{
		return HasQuestItem(userWorldId, itemId, quantity);
	}

	/// <summary>
	/// 【SetQuestItem】(Lua: AddQuestItme) — Thêm item nhiệm vụ vào túi nhiệm vụ của người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _SetQuestItem.
	/// Liên quan: Players (túi nhiệm vụ), 增加任务物品 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: cập nhật số lượng vật phẩm nhiệm vụ qua script.
	// Nghiệp vụ: thiết lập hoặc cập nhật vật phẩm nhiệm vụ.
	public void SetQuestItem(int userWorldId, int itemId, int itemQuantity)
	{
		Players value;
		if (userWorldId == 1)
		{
			_SetQuestItem = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.SetQuestItem(itemId, itemQuantity);
		}
	}

	/// <summary>
	/// 【增加任务物品】(thêm item nhiệm vụ) — Wrapper ZH của SetQuestItem.
	/// Liên quan: SetQuestItem (Lua: AddQuestItme).
	/// </summary>
	public void 增加任务物品(int userWorldId, int itemId, int quantity)
	{
		SetQuestItem(userWorldId, itemId, quantity);
	}

	/// <summary>
	/// 【增加物品带属性】(thêm item kèm thuộc tính) — Thêm item với đủ mã thuộc tính (MAGIC0-4, 初级附魂, 中级附魂, 进化,
	/// 绑定, 使用天数) vào túi người chơi qua Players.增加物品带属性; Lua gọi khi phần thưởng cần item "đẹp".
	/// Pattern: UserWorldId == 1 → ghi tên vào _增加物品带属性.
	/// Liên quan: Players.AddItemWithAttributes, 注册脚本API (AddItmeProp).
	/// </summary>
	public void 增加物品带属性(int userWorldId, int itemId, int inventoryPosition, int quantity, int itemAttribute0, int itemAttribute1, int itemAttribute2, int itemAttribute3, int itemAttribute4, int primarySoul, int advancedSoul, int evolutionLevel, int bindingFlag, int usableDays)
	{
		Players value;
		if (userWorldId == 1)
		{
			_增加物品带属性 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.AddItemWithAttributes(itemId, inventoryPosition, quantity, itemAttribute0, itemAttribute1, itemAttribute2, itemAttribute3, itemAttribute4, primarySoul, advancedSoul, evolutionLevel, bindingFlag, usableDays);
		}
	}

	/// <summary>
	/// 【SendQuestPrompt】(Lua: SendMissionMsg) — Gửi prompt nhiệm vụ (questId/operationId/stageId) cho người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _SendQuestPrompt.
	/// Liên quan: Players.SendQuestPrompt, 任务提示数据发送 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: gửi prompt tiến độ nhiệm vụ tới nhân vật.
	// Nghiệp vụ: gửi prompt thao tác nhiệm vụ tới người chơi.
	public void SendQuestPrompt(int userWorldId, int questId, int operationId, int stageId)
	{
		Players value;
		if (userWorldId == 1)
		{
			_SendQuestPrompt = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.SendQuestPrompt(questId, operationId, stageId);
		}
	}

	/// <summary>
	/// 【任务提示数据发送】(gửi dữ liệu prompt nhiệm vụ) — Wrapper ZH của SendQuestPrompt.
	/// Liên quan: SendQuestPrompt (Lua: SendMissionMsg).
	/// </summary>
	public void 任务提示数据发送(int userWorldId, int questId, int operationId, int questStageId)
	{
		SendQuestPrompt(userWorldId, questId, operationId, questStageId);
	}

	/// <summary>
	/// 【SendSystemMessage】(Lua: SendSysMsg) — Gửi thông báo hệ thống cho người chơi (message/messageType/senderName);
	/// thân hàm gọi 系统提示.
	/// Liên quan: 系统提示, 注册脚本API.
	/// </summary>
	// Nghiệp vụ: gửi thông báo hệ thống tới nhân vật qua script.
	// Nghiệp vụ: gửi thông báo hệ thống tới người chơi.
	public void SendSystemMessage(int userWorldId, string message, int messageType, string senderName)
	{
		系统提示(userWorldId, message, messageType, senderName);
	}

	/// <summary>
	/// 【系统提示】(thông báo hệ thống) — Gửi SendSystemMessage cho người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _系统提示.
	/// LƯU Ý (bug gốc): thân hàm đang gửi chuỗi cứng "没有2转或装备栏没有空位了..." thay vì tham số msg — giữ nguyên hành vi.
	/// Liên quan: SendSystemMessage (Lua: SendSysMsg).
	/// </summary>
	public void 系统提示(int UserWorldId, string msg, int msgType, string name)
	{
		Players value;
		if (UserWorldId == 1)
		{
			_系统提示 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(UserWorldId, out value))
		{
			value.SendSystemMessage("没有2转或装备栏没有空位了，请清理后打开礼包", msgType, "系统提示");
		}
	}

	/// <summary>
	/// 【SetQuestData】(Lua: AddQuest/AddMission) — Đặt dữ liệu nhiệm vụ (questId → stageId) cho người chơi.
	/// Pattern: UserWorldId == 1 → ghi tên vào _SetQuestData.
	/// Liên quan: Players.SetQuestData, 设置任务数据 (wrapper ZH).
	/// </summary>
	// Nghiệp vụ: thiết lập dữ liệu nhiệm vụ theo phase.
	// Nghiệp vụ: cập nhật dữ liệu tiến độ nhiệm vụ.
	public void SetQuestData(int userWorldId, int questId, int stageId)
	{
		Players value;
		if (userWorldId == 1)
		{
			_SetQuestData = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.SetQuestData(questId, stageId);
		}
	}

	/// <summary>
	/// 【设置任务数据】(đặt dữ liệu nhiệm vụ) — Wrapper ZH của SetQuestData.
	/// Liên quan: SetQuestData (Lua: AddQuest/AddMission).
	/// </summary>
	public void 设置任务数据(int userWorldId, int questId, int questStageId)
	{
		SetQuestData(userWorldId, questId, questStageId);
	}

	/// <summary>
	/// 【LearnSkill】(Lua: AddSkill) — Học kỹ năng (skillType + skillIndex) cho người chơi.
	/// Pattern: userWorldId == 1 → ghi tên vào _学习技能.
	/// Liên quan: Players.LearnSkill, 学习技能 (wrapper ZH), 新学气功 (Lua: AddQigong).
	/// </summary>
	// Nghiệp vụ: học kỹ năng cho nhân vật qua script.
	// Nghiệp vụ: học kỹ năng cho người chơi qua script.
	public void LearnSkill(int userWorldId, int skillType, int skillIndex)
	{
		Players value;
		if (userWorldId == 1)
		{
			_学习技能 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.LearnSkill(skillType, skillIndex);
		}
	}

	/// <summary>
	/// 【学习技能】(học kỹ năng) — Wrapper ZH của LearnSkill.
	/// Liên quan: LearnSkill (Lua: AddSkill).
	/// </summary>
	public void 学习技能(int userWorldId, int skillType, int skillIndex)
	{
		LearnSkill(userWorldId, skillType, skillIndex);
	}

	/// <summary>
	/// 【发送六转技能书】(Lua: AddSkillBook6) — Gửi sách kỹ năng 6 chuyển vào ô 空位 (Players.SendSixthJobSkillBook).
	/// Pattern: UserWorldId == 1 → ghi tên vào _发送六转技能书.
	/// Liên quan: Players.SendSixthJobSkillBook.
	/// </summary>
	public void 发送六转技能书(int userWorldId, int inventoryPosition)
	{
		Players value;
		if (userWorldId == 1)
		{
			_发送六转技能书 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.SendSixthJobSkillBook(inventoryPosition);
		}
	}

	/// <summary>
	/// 【发送七转技能书】(Lua: AddSkillBook7) — Gửi sách kỹ năng 7 chuyển vào ô 空位 (Players.SendSeventhJobSkillBook).
	/// Pattern: UserWorldId == 1 → ghi tên vào _发送七转技能书.
	/// Liên quan: Players.SendSeventhJobSkillBook.
	/// </summary>
	public void 发送七转技能书(int userWorldId, int inventoryPosition)
	{
		Players value;
		if (userWorldId == 1)
		{
			_发送七转技能书 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.SendSeventhJobSkillBook(inventoryPosition);
		}
	}

	/// <summary>
	/// 【发送八转技能书】(Lua: AddSkillBook8) — Gửi sách kỹ năng 8 chuyển vào ô 空位 (Players.SendEighthJobSkillBook).
	/// Pattern: UserWorldId == 1 → ghi tên vào _发送八转技能书.
	/// Liên quan: Players.SendEighthJobSkillBook.
	/// </summary>
	public void 发送八转技能书(int userWorldId, int inventoryPosition)
	{
		Players value;
		if (userWorldId == 1)
		{
			_发送八转技能书 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.SendEighthJobSkillBook(inventoryPosition);
		}
	}

	/// <summary>
	/// 【发送九转技能书】(Lua: AddSkillBook9) — Gửi sách kỹ năng 9 chuyển vào ô 空位 (Players.SendNinthJobSkillBook).
	/// Pattern: UserWorldId == 1 → ghi tên vào _发送九转技能书.
	/// Liên quan: Players.SendNinthJobSkillBook.
	/// </summary>
	public void 发送九转技能书(int userWorldId, int inventoryPosition)
	{
		Players value;
		if (userWorldId == 1)
		{
			_发送九转技能书 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else if (World.allConnectedChars.TryGetValue(userWorldId, out value))
		{
			value.SendNinthJobSkillBook(inventoryPosition);
		}
	}

	/// <summary>
	/// 【SendAnnouncement】(Lua: SendNoticeMsg) — Gửi công báo toàn server (World.conn.SendGlobalAnnouncement(ggid, txt));
	/// thân hàm gọi 发送公告.
	/// Liên quan: 发送公告, World.conn.
	/// </summary>
	// Nghiệp vụ: phát thông báo hệ thống theo mã nội dung.
	// Nghiệp vụ: phát thông báo hệ thống theo mã announcement.
	public void SendAnnouncement(string message, int announcementId)
	{
		发送公告(message, announcementId);
	}

	/// <summary>
	/// 【发送公告】(gửi công báo) — Gửi công báo toàn server qua World.conn.SendGlobalAnnouncement(ggid, txt).
	/// Pattern script-API: txt == "1" → chỉ ghi tên hàm vào _发送公告 (reflection), không gửi.
	/// Liên quan: SendAnnouncement (Lua: SendNoticeMsg), World.conn.SendGlobalAnnouncement.
	/// </summary>
	public void 发送公告(string txt, int ggid)
	{
		if (txt == "1")
		{
			_发送公告 = new StackTrace().GetFrame(0).GetMethod().Name;
		}
		else
		{
			World.conn.SendGlobalAnnouncement(ggid, txt);
		}
	}

	// Nghiệp vụ: cấp sách kỹ năng chuyển chức lần sáu qua API English.
	// Nghiệp vụ: gửi sách kỹ năng chuyển chức lần sáu.
	public void SendSixthPromotionSkillBook(int userWorldId, int inventoryPosition) => 发送六转技能书(userWorldId, inventoryPosition);
	// Nghiệp vụ: cấp sách kỹ năng chuyển chức lần bảy qua API English.
	// Nghiệp vụ: gửi sách kỹ năng chuyển chức lần bảy.
	public void SendSeventhPromotionSkillBook(int userWorldId, int inventoryPosition) => 发送七转技能书(userWorldId, inventoryPosition);
	// Nghiệp vụ: cấp sách kỹ năng chuyển chức lần tám qua API English.
	// Nghiệp vụ: gửi sách kỹ năng chuyển chức lần tám.
	// Nghiệp vụ: gửi sách kỹ năng chuyển chức lần tám qua script.
	public void SendEighthPromotionSkillBook(int userWorldId, int inventoryPosition) => 发送八转技能书(userWorldId, inventoryPosition);
	// Nghiệp vụ: cấp sách kỹ năng chuyển chức lần chín qua API English.
	// Nghiệp vụ: gửi sách kỹ năng chuyển chức lần chín.
	// Nghiệp vụ: gửi sách kỹ năng chuyển chức lần chín qua script.
	public void SendNinthPromotionSkillBook(int userWorldId, int inventoryPosition) => 发送九转技能书(userWorldId, inventoryPosition);
	// Nghiệp vụ: gửi dữ liệu prompt nhiệm vụ qua tên English chuẩn.
	// Nghiệp vụ: chuyển tiếp dữ liệu prompt nhiệm vụ cho script.
	// Nghiệp vụ: chuyển tiếp dữ liệu prompt nhiệm vụ cho client.
	public void SendQuestPromptData(int userWorldId, int questId, int operationId, int stageId) => SendQuestPrompt(userWorldId, questId, operationId, stageId);
	// Nghiệp vụ: cập nhật vật phẩm từ API script English.
	// Nghiệp vụ: thêm vật phẩm có thuộc tính từ script vào hành trang.
	public void AddAttributedItemFromScript(int userWorldId, int itemId, int inventoryPosition, int quantity) => AddItemFromScript(userWorldId, itemId, inventoryPosition, quantity);
	// Nghiệp vụ: truy vấn phase task bằng tên English chuẩn hóa.
	// Nghiệp vụ: đọc giai đoạn nhiệm vụ theo task ID cho script.
	public int GetTaskStage(int userWorldId, int taskId) => GetQuestStage(userWorldId, taskId);
}
