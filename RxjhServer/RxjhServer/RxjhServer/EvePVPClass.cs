using System;
using System.Timers;
using xxjhServer.DbClss;

namespace xxjhServer;

public class EvePVPClass : IDisposable
{
	private readonly System.Timers.Timer _pvpTimer1;

	private System.Timers.Timer _pvpTimer2;

	private System.Timers.Timer _pvpTimer3;

	private System.Timers.Timer _pvpTimer4;

	private System.Timers.Timer _pvpTimer5;

	private System.Timers.Timer _pvpTimer6;

	private readonly DateTime kssj;

	// Nghiệp vụ: timer thứ nhất điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer1 { get => _pvpTimer1; }
	// Nghiệp vụ: timer thứ hai điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer2 { get => _pvpTimer2; }
	// Nghiệp vụ: timer thứ ba điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer3 { get => _pvpTimer3; }
	// Nghiệp vụ: timer thứ tư điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer4 { get => _pvpTimer4; }
	// Nghiệp vụ: timer thứ năm điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer5 { get => _pvpTimer5; }
	// Nghiệp vụ: timer thứ sáu điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer6 { get => _pvpTimer6; }

	private DateTime kssjgj;

	private int kssjint;

	private Players PlayerA;

	private Players PlayerB;

	// Nghiệp vụ: khởi tạo một trận PVP giữa hai người chơi được ghép cặp.
	public EvePVPClass(Players playerA, Players playerB)
	{
		try
		{
			PlayerA = playerA;
			PlayerA.PVPScore = 0;
			PlayerA.SoLanChayTronTrongPVP = 0;
			PlayerB = playerB;
			PlayerB.PVPScore = 0;
			PlayerB.SoLanChayTronTrongPVP = 0;
			kssj = DateTime.Now.AddMinutes(2.0);
			World.Eve90进程 = 1;
			_pvpTimer1 = new System.Timers.Timer(10000.0);
			_pvpTimer1.Elapsed += HandlePvpTimer1;
			_pvpTimer1.Enabled = true;
			_pvpTimer1.AutoReset = true;
			HandlePvpTimer1(null, null);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP EveClass 出错：" + ex);
		}
	}

	// Xử lý chu kỳ timer 1 của sự kiện PvP.
	// Khởi động và chuyển trạng thái trận PVP theo timer đầu tiên.
	public void HandlePvpTimer1(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = (int)kssj.Subtract(DateTime.Now).TotalSeconds;
			if (num <= 0)
			{
				World.Eve90进程 = 2;
				num = 0;
			}
			kssjint = num;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (!value.Client.IsOfflineTraining)
				{
					if (value.NhanVatToaDo_BanDo == 2301)
					{
						value.SendOtherActivityCountdown(kssjint);
					}
					value.SendSystemMessage("<" + PlayerA.UserName + "> 和 [" + PlayerB.UserName + "]即将在高级竞技场较量,系统将在" + kssjint + "秒后计分。", 2, "PVP战报");
					value.SendSystemMessage("玩家可以输入指令<!押注 单>或者[!押注 双]下注.本次下注数量为" + World.SoLuongCuocMaNguoiChoiDuocPhep + "元宝", 13, "系统公告");
				}
			}
			if (kssjint <= 0)
			{
				if (PlayerA.IsInPvpTrainingArea(PlayerA))
				{
					PlayerA.MoveCharacter(120f, 0f, 15f, 2301);
				}
				if (PlayerB.IsInPvpTrainingArea(PlayerB))
				{
					PlayerB.MoveCharacter(120f, 0f, 15f, 2301);
				}
				PlayerA.SendSystemMessage("开始计分...", 6, "公告");
				PlayerB.SendSystemMessage("开始计分...", 6, "公告");
				_pvpTimer1.Enabled = false;
				_pvpTimer1.Close();
				_pvpTimer1.Dispose();
				World.Eve90进程 = 3;
				kssjgj = DateTime.Now.AddMinutes(5.0);
				_pvpTimer2 = new System.Timers.Timer(60000.0);
				_pvpTimer2.Elapsed += HandlePvpTimer2;
				_pvpTimer2.Enabled = true;
				_pvpTimer2.AutoReset = true;
				_pvpTimer6 = new System.Timers.Timer(1000.0);
				_pvpTimer6.Elapsed += HandlePvpTimer6;
				_pvpTimer6.Enabled = true;
				_pvpTimer6.AutoReset = true;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件1 出错：" + ex);
		}
	}

	// Xử lý chu kỳ timer 2 của sự kiện PvP.
	// Điều phối giai đoạn giữa của trận PVP và lịch timer tiếp theo.
	public void HandlePvpTimer2(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = (World.Eve90时间 = (int)kssjgj.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 2301)
				{
						value.SendOtherActivityCountdown(num);
				}
				value.SendSystemMessage(PlayerA.UserName + "-><" + PlayerA.PVPScore + "> VS " + PlayerB.UserName + "->[" + PlayerB.PVPScore + "] 比赛结束倒计时" + World.Eve90时间 + "秒！", 13, "比赛实况");
			}
			if (num <= 0 || !PlayerA.Client.xunning || !PlayerB.Client.xunning)
			{
				_pvpTimer2.Enabled = false;
				_pvpTimer2.Close();
				_pvpTimer2.Dispose();
				_pvpTimer6.Enabled = false;
				_pvpTimer6.Close();
				_pvpTimer6.Dispose();
				World.Eve90进程 = 4;
				_pvpTimer3 = new System.Timers.Timer(10000.0);
				_pvpTimer3.Elapsed += HandlePvpTimer3;
				_pvpTimer3.Enabled = true;
				_pvpTimer3.AutoReset = false;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件2 出错：" + ex);
		}
	}

	// Xử lý chu kỳ timer 3 của sự kiện PvP.
	// Xử lý kết quả trung gian và chuyển trận PVP sang giai đoạn kế tiếp.
	public void HandlePvpTimer3(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = (int)((double)(World.PhiToiThieuDeVaoTran * 2) * (1.0 - World.TyLeHoaHongCuaSan));
			if (!PlayerA.Client.xunning && !PlayerB.Client.xunning)
			{
				foreach (Players value in World.allConnectedChars.Values)
				{
				if (!value.Client.IsOfflineTraining)
					{
						value.SendSystemMessage("很遗憾！由于双方中场退出,比赛结束!", 7, "PVP战报");
					}
				}
				DBA.ExeSqlCommand(string.Format("INSExT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, 0, 0, "双方弃权", World.MaPhanKhu), "GameLog");
			}
			else if (!PlayerA.Client.xunning)
			{
				PlayerB.AuditGoldData(num, 1, "个人赛");
				xxjhClass.RecordTreasureShopTransaction(PlayerB.Userid, PlayerB.UserName, 0.0, "擂台赛P胜利", 1, num, World.MaPhanKhu);
				foreach (Players value2 in World.allConnectedChars.Values)
				{
				if (!value2.Client.IsOfflineTraining)
					{
						value2.SendSystemMessage("很遗憾！由于<" + PlayerA.UserName + ">中场退出,[" + PlayerB.UserName + "]获胜,高级竞技比赛结束!", 2, "PVP战报");
					}
				}
				DBA.ExeSqlCommand(string.Format("INSExT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, 0, num, PlayerA.UserName + " 退出比赛", World.MaPhanKhu), "GameLog");
				xxjhClass.Set个人荣誉数据(4, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TenBangHoi, string.Empty, PlayerB.PVPScore, PlayerB.ID_KhuVucNhanVat);
			}
			else if (!PlayerB.Client.xunning)
			{
				PlayerA.AuditGoldData(num, 1, "个人赛");
				xxjhClass.RecordTreasureShopTransaction(PlayerA.Userid, PlayerA.UserName, 0.0, "擂台赛胜利", 1, num, World.MaPhanKhu);
				foreach (Players value3 in World.allConnectedChars.Values)
				{
				if (!value3.Client.IsOfflineTraining)
					{
						value3.SendSystemMessage("很遗憾！由于<" + PlayerB.UserName + ">中场退出,[" + PlayerA.UserName + "]获胜,高级竞技比赛结束!", 2, "PVP战报");
					}
				}
				DBA.ExeSqlCommand(string.Format("INSExT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, num, 0, PlayerB.UserName + " 退出比赛", World.MaPhanKhu), "GameLog");
				xxjhClass.Set个人荣誉数据(4, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TenBangHoi, string.Empty, PlayerA.PVPScore, PlayerA.ID_KhuVucNhanVat);
			}
			else if (PlayerA.PVPScore > PlayerB.PVPScore)
			{
				PlayerA.AuditGoldData(num, 1, "个人赛");
				xxjhClass.RecordTreasureShopTransaction(PlayerA.Userid, PlayerA.UserName, 0.0, "擂台赛胜利", 1, num, World.MaPhanKhu);
				foreach (Players value4 in World.allConnectedChars.Values)
				{
				if (!value4.Client.IsOfflineTraining)
					{
						value4.SendSystemMessage("高级竞技比赛结束,<" + PlayerA.UserName + ">[" + PlayerA.PVPScore + "] VS <" + PlayerB.UserName + ">[" + PlayerB.PVPScore + "] 获胜方获得" + num + "元宝。", 2, "PVP战报");
					}
				}
				PlayerA.FLD_PVP_Piont++;
				DBA.ExeSqlCommand(string.Format("INSExT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, num, 0, PlayerA.UserName + " 获胜", World.MaPhanKhu), "GameLog");
				xxjhClass.Set个人荣誉数据(4, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TenBangHoi, string.Empty, PlayerA.PVPScore, PlayerA.ID_KhuVucNhanVat);
			}
			else if (PlayerA.PVPScore == PlayerB.PVPScore)
			{
				if (PlayerA.SoLanChayTronTrongPVP > PlayerB.SoLanChayTronTrongPVP)
				{
					PlayerB.AuditGoldData(num, 1, "个人赛");
					xxjhClass.RecordTreasureShopTransaction(PlayerB.Userid, PlayerB.UserName, 0.0, "擂台赛胜利", 1, num, World.MaPhanKhu);
					foreach (Players value5 in World.allConnectedChars.Values)
					{
				if (!value5.Client.IsOfflineTraining)
						{
							value5.SendSystemMessage("高级竞技比赛结束，双方分数相同。因" + PlayerA.UserName + "逃跑次数过多 系统判定" + PlayerB.UserName + "胜出,获得" + num + "元宝！", 2, "PVP战报");
						}
					}
					PlayerB.FLD_PVP_Piont++;
					DBA.ExeSqlCommand(string.Format("INSExT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, 0, num, "分数相同," + PlayerB.UserName + " 获胜", World.MaPhanKhu), "GameLog");
					xxjhClass.Set个人荣誉数据(4, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TenBangHoi, string.Empty, PlayerB.PVPScore, PlayerB.ID_KhuVucNhanVat);
				}
				else if (PlayerA.SoLanChayTronTrongPVP == PlayerB.SoLanChayTronTrongPVP)
				{
							PlayerA.AuditGoldData((int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), 1, "个人赛");
					xxjhClass.RecordTreasureShopTransaction(PlayerA.Userid, PlayerA.UserName, 0.0, "擂台赛返还", 1, (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), World.MaPhanKhu);
							PlayerB.AuditGoldData((int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), 1, "个人赛");
					xxjhClass.RecordTreasureShopTransaction(PlayerB.Userid, PlayerB.UserName, 0.0, "擂台赛返还", 1, (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), World.MaPhanKhu);
					foreach (Players value6 in World.allConnectedChars.Values)
					{
				if (!value6.Client.IsOfflineTraining)
						{
							value6.SendSystemMessage("高级竞技比赛结束，双方打成平局。下次再较量过吧！", 2, "PVP战报");
						}
					}
					DBA.ExeSqlCommand(string.Format("INSExT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), "平局", World.MaPhanKhu), "GameLog");
					xxjhClass.Set个人荣誉数据(4, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TenBangHoi, string.Empty, PlayerA.PVPScore, PlayerA.ID_KhuVucNhanVat);
					xxjhClass.Set个人荣誉数据(4, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TenBangHoi, string.Empty, PlayerB.PVPScore, PlayerB.ID_KhuVucNhanVat);
				}
				else
				{
				PlayerA.AuditGoldData(num, 1, "个人赛");
					xxjhClass.RecordTreasureShopTransaction(PlayerA.Userid, PlayerA.UserName, 0.0, "擂台赛获得", 1, num, World.MaPhanKhu);
					foreach (Players value7 in World.allConnectedChars.Values)
					{
				if (!value7.Client.IsOfflineTraining)
						{
							value7.SendSystemMessage("高级竞技比赛结束，双方分数相同。因" + PlayerB.UserName + "逃跑次数过多 系统判定" + PlayerA.UserName + "胜出,获得" + num + "元宝！", 2, "PVP战报");
						}
					}
					PlayerA.FLD_PVP_Piont++;
					DBA.ExeSqlCommand(string.Format("INSExT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, num, 0, "分数相同," + PlayerA.UserName + " 获胜", World.MaPhanKhu), "GameLog");
					xxjhClass.Set个人荣誉数据(4, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TenBangHoi, string.Empty, PlayerA.PVPScore, PlayerA.ID_KhuVucNhanVat);
				}
			}
			else
			{
				PlayerB.AuditGoldData(num, 1, "个人赛");
				xxjhClass.RecordTreasureShopTransaction(PlayerB.Userid, PlayerB.UserName, 0.0, "擂台赛获得", 1, num, World.MaPhanKhu);
				foreach (Players value8 in World.allConnectedChars.Values)
				{
				if (!value8.Client.IsOfflineTraining)
					{
						value8.SendSystemMessage("高级竞技比赛结束,<" + PlayerB.UserName + ">[" + PlayerB.PVPScore + "] VS <" + PlayerA.UserName + ">[" + PlayerA.PVPScore + "] 获胜方获得" + num + "元宝。", 2, "PVP战报");
					}
				}
				PlayerB.FLD_PVP_Piont++;
				DBA.ExeSqlCommand(string.Format("INSExT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, 0, num, PlayerB.UserName + " 获胜", World.MaPhanKhu), "GameLog");
				xxjhClass.Set个人荣誉数据(4, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TenBangHoi, string.Empty, PlayerB.PVPScore, PlayerB.ID_KhuVucNhanVat);
			}
			int num2 = World.CalculatePlayerBetResult(PlayerA.PVPScore, PlayerB.PVPScore, 90);
			foreach (Players value9 in World.allConnectedChars.Values)
			{
				if (!value9.Client.IsOfflineTraining)
				{
					value9.SendSystemMessage("普通竞技比赛结束,本场比赛幸运数字为: " + num2 + string.Empty, 3, "单双数公布");
				}
			}
			World.Eve90进程 = 5;
			kssjgj = DateTime.Now.AddMinutes(1.0);
			_pvpTimer3.Enabled = false;
			_pvpTimer3.Close();
			_pvpTimer3.Dispose();
			_pvpTimer4 = new System.Timers.Timer(30000.0);
			_pvpTimer4.Elapsed += HandlePvpTimer4;
			_pvpTimer4.Enabled = true;
			_pvpTimer4.AutoReset = true;
			_pvpTimer5 = new System.Timers.Timer(30000.0);
			_pvpTimer5.Elapsed += HandlePvpTimer5;
			_pvpTimer5.Enabled = true;
			_pvpTimer5.AutoReset = true;
			_pvpTimer6.Enabled = false;
			_pvpTimer6.Close();
			_pvpTimer6.Dispose();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件3 出错：" + ex);
			Dispose();
		}
	}

	// Xử lý chu kỳ timer 4 của sự kiện PvP.
	// Kết thúc nhánh timer thứ tư và cập nhật trạng thái trận PVP.
	public void HandlePvpTimer4(object source, ElapsedEventArgs e)
	{
		try
		{
			if ((World.Eve90时间 = (int)kssjgj.Subtract(DateTime.Now).TotalSeconds) <= 0 || !PlayerA.Client.xunning || !PlayerB.Client.xunning)
			{
				_pvpTimer4.Enabled = false;
				_pvpTimer4.Close();
				_pvpTimer4.Dispose();
				World.Eve90进程 = 6;
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件4 出错：" + ex);
		}
	}

	// Xử lý chu kỳ timer 5 của sự kiện PvP.
	// Xử lý nhánh timer thứ năm trong chu kỳ trận PVP.
	public void HandlePvpTimer5(object source, ElapsedEventArgs e)
	{
		try
		{
			_pvpTimer5.Enabled = false;
			_pvpTimer5.Close();
			_pvpTimer5.Dispose();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件5 出错：" + ex);
		}
	}

	// Xử lý chu kỳ timer 6 của sự kiện PvP.
	// Đóng chu kỳ timer cuối và hoàn tất dọn dẹp trận PVP.
	public void HandlePvpTimer6(object source, ElapsedEventArgs e)
	{
		try
		{
			if (PlayerA.Client == null || !PlayerA.Client.xunning || PlayerB.Client == null || !PlayerB.Client.xunning)
			{
				return;
			}
			if (PlayerA.IsInPvpTrainingArea(PlayerA))
			{
				if (PlayerA.CheDoPKCuaNhanVat != 2)
				{
					PlayerA.SetPvpMode(2);
				}
			}
			else
			{
				if (PlayerA.SoLanChayTronTrongPVP > World.允许逃跑次数)
				{
					if (PlayerA.PVPScore > 0)
					{
						PlayerA.PVPScore--;
						PlayerA.SendSystemMessage("你已累计逃跑" + PlayerA.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除一分！", 13, "系统警告");
					}
					else if (PlayerA.PVPScore == 0)
					{
						if (PlayerA.FLD_xXPIONT >= World.SauKhiTruHetDiemSeTruCash)
						{
							PlayerA.AuditGoldData(World.SauKhiTruHetDiemSeTruCash, 0, "个人赛");
							xxjhClass.RecordTreasureShopTransaction(PlayerA.Userid, PlayerA.UserName, 0.0, "擂台赛逃跑扣除", 1, World.SauKhiTruHetDiemSeTruCash, World.MaPhanKhu);
							PlayerA.SendSystemMessage("你当前分数为零且已累计逃跑" + PlayerA.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruCash + "元宝！", 13, "系统警告");
						}
						else if (PlayerA.Player_Money >= World.SauKhiTruHetDiemSeTruTien)
						{
							PlayerA.Player_Money -= World.SauKhiTruHetDiemSeTruTien;
							PlayerA.UpdateMoneyAndWeight();
							PlayerA.SendSystemMessage("你当前分数为零且已累计逃跑" + PlayerA.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruTien + "金钱！", 13, "系统警告");
						}
					}
				}
				else if (PlayerA.SoLanChayTronTrongPVP >= 5)
				{
					PlayerA.SendSystemMessage("你已累计逃跑" + PlayerA.SoLanChayTronTrongPVP + "次,超过" + World.允许逃跑次数 + "次后每次逃跑将扣除一分。分数为零将扣除元宝或金钱！", 13, "系统警告");
				}
				PlayerA.SoLanChayTronTrongPVP++;
				PlayerA.MoveCharacter(120f, 0f, 15f, 2301);
			}
			if (PlayerB.IsInPvpTrainingArea(PlayerB))
			{
				if (PlayerB.CheDoPKCuaNhanVat != 2)
				{
					PlayerB.SetPvpMode(2);
				}
			}
			else
			{
				if (PlayerB.SoLanChayTronTrongPVP > World.允许逃跑次数)
				{
					if (PlayerB.PVPScore > 0)
					{
						PlayerB.PVPScore--;
						PlayerB.SendSystemMessage("你已累计逃跑" + PlayerB.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除一分！", 13, "警告");
					}
					else if (PlayerB.PVPScore == 0)
					{
						if (PlayerB.FLD_xXPIONT >= World.SauKhiTruHetDiemSeTruCash)
						{
							PlayerB.AuditGoldData(World.SauKhiTruHetDiemSeTruCash, 0, "个人赛");
							xxjhClass.RecordTreasureShopTransaction(PlayerB.Userid, PlayerB.UserName, 0.0, "擂台赛逃跑扣除", 1, World.SauKhiTruHetDiemSeTruCash, World.MaPhanKhu);
							PlayerB.SendSystemMessage("你当前分数为零且已累计逃跑" + PlayerB.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruCash + "元宝！", 13, "警告");
						}
						else if (PlayerB.Player_Money >= World.SauKhiTruHetDiemSeTruTien)
						{
							PlayerB.Player_Money -= World.SauKhiTruHetDiemSeTruTien;
							PlayerB.UpdateMoneyAndWeight();
							PlayerB.SendSystemMessage("你当前分数为零且已累计逃跑" + PlayerB.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruTien + "金钱！", 13, "警告");
						}
					}
				}
				else if (PlayerB.SoLanChayTronTrongPVP >= 5)
				{
					PlayerB.SendSystemMessage("你已累计逃跑" + PlayerB.SoLanChayTronTrongPVP + "次,超过" + World.允许逃跑次数 + "次后每次逃跑将扣除一分。分数为零将扣除元宝或金钱！", 13, "警告");
				}
				PlayerB.SoLanChayTronTrongPVP++;
				PlayerB.MoveCharacter(120f, 0f, 15f, 2301);
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 2301 && value.ID_ToanServerCuaNhanVat != PlayerA.ID_ToanServerCuaNhanVat && value.ID_ToanServerCuaNhanVat != PlayerB.ID_ToanServerCuaNhanVat)
				{
					value.MoveCharacter(-75f, 15f, 15f, 1201);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件6 出错：" + ex);
			Dispose();
		}
	}

	public void Dispose()
	{
		World.Eve90进程 = 0;
		World.Eve90时间 = 0;
		if (_pvpTimer1 != null)
		{
			_pvpTimer1.Enabled = false;
			_pvpTimer1.Close();
			_pvpTimer1.Dispose();
		}
		if (_pvpTimer2 != null)
		{
			_pvpTimer2.Enabled = false;
			_pvpTimer2.Close();
			_pvpTimer2.Dispose();
		}
		if (_pvpTimer3 != null)
		{
			_pvpTimer3.Enabled = false;
			_pvpTimer3.Close();
			_pvpTimer3.Dispose();
		}
		if (_pvpTimer4 != null)
		{
			_pvpTimer4.Enabled = false;
			_pvpTimer4.Close();
			_pvpTimer4.Dispose();
		}
		if (_pvpTimer6 != null)
		{
			_pvpTimer6.Enabled = false;
			_pvpTimer6.Close();
			_pvpTimer6.Dispose();
		}
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.NhanVatToaDo_BanDo == 2301)
			{
				value.MoveCharacter(-75f, 15f, 15f, 1201);
				value.SetPvpMode(0);
			}
		}
		PlayerA = null;
		PlayerB = null;
		World.擂台赛甲方 = null;
		World.擂台赛乙方 = null;
		World.EVEPVP = null;
		Form1.WriteLine(22, "个人单挑战活动结束");
	}

	// wrapper tương thích cho timer PvP 1.
	// wrapper tương thích cho callback timer bắt đầu trận PVP legacy.
	// wrapper tương thích: xử lý timer PvP số 1.
	public void 时间结束事件1(object timerSource, ElapsedEventArgs timerEvent) => HandlePvpTimer1(timerSource, timerEvent);
	// wrapper tương thích cho timer PvP 2.
	// wrapper tương thích cho callback timer cập nhật trận PVP legacy.
	// wrapper tương thích: xử lý timer PvP số 2.
	public void 时间结束事件2(object timerSource, ElapsedEventArgs timerEvent) => HandlePvpTimer2(timerSource, timerEvent);
	// wrapper tương thích cho timer PvP 3.
	// wrapper tương thích cho callback timer kết thúc trận PVP legacy.
	// wrapper tương thích: xử lý timer PvP số 3.
	public void 时间结束事件3(object timerSource, ElapsedEventArgs timerEvent) => HandlePvpTimer3(timerSource, timerEvent);
	// wrapper tương thích cho timer PvP 4.
	// wrapper tương thích cho callback timer kết toán trận PVP legacy.
	// wrapper tương thích: xử lý timer PvP số 4.
	public void 时间结束事件4(object timerSource, ElapsedEventArgs timerEvent) => HandlePvpTimer4(timerSource, timerEvent);
	// wrapper tương thích cho timer PvP 5.
	// wrapper tương thích cho callback timer dọn trạng thái PVP legacy.
	// wrapper tương thích: xử lý timer PvP số 5.
	public void 时间结束事件5(object timerSource, ElapsedEventArgs timerEvent) => HandlePvpTimer5(timerSource, timerEvent);
	// wrapper tương thích cho timer PvP 6.
	// wrapper tương thích cho callback timer kiểm tra bỏ chạy PVP legacy.
	// wrapper tương thích: xử lý timer PvP số 6.
	public void 时间结束事件6(object timerSource, ElapsedEventArgs timerEvent) => HandlePvpTimer6(timerSource, timerEvent);
}
