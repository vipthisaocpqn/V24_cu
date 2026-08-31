using System;
using System.Timers;
using xxjhServer.DbClss;

namespace xxjhServer;

public class EvePVPClass : IDisposable
{
	private readonly System.Timers.Timer pvpTimer1;

	private System.Timers.Timer pvpTimer2;

	private System.Timers.Timer pvpTimer3;

	private System.Timers.Timer pvpTimer4;

	private System.Timers.Timer pvpTimer5;

	private System.Timers.Timer pvpTimer6;

	private readonly DateTime kssj;

	// Nghiệp vụ: timer thứ nhất điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer1 { get => pvpTimer1; }
	// Nghiệp vụ: timer thứ hai điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer2 { get => pvpTimer2; }
	// Nghiệp vụ: timer thứ ba điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer3 { get => pvpTimer3; }
	// Nghiệp vụ: timer thứ tư điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer4 { get => pvpTimer4; }
	// Nghiệp vụ: timer thứ năm điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer5 { get => pvpTimer5; }
	// Nghiệp vụ: timer thứ sáu điều phối vòng đấu PVP.
	private System.Timers.Timer PvpTimer6 { get => pvpTimer6; }

	private DateTime eventStartTimeValue;

	private int eventStartState;

	private Players firstPlayer;

	private Players secondPlayer;

	// Nghiệp vụ: khởi tạo một trận PVP giữa hai người chơi được ghép cặp.
	public EvePVPClass(Players playerA, Players playerB)
	{
		try
		{
			firstPlayer = playerA;
			firstPlayer.PVPScore = 0;
			firstPlayer.SoLanChayTronTrongPVP = 0;
			secondPlayer = playerB;
			secondPlayer.PVPScore = 0;
			secondPlayer.SoLanChayTronTrongPVP = 0;
			kssj = DateTime.Now.AddMinutes(2.0);
			World.Eve90进程 = 1;
			pvpTimer1 = new System.Timers.Timer(10000.0);
			pvpTimer1.Elapsed += HandlePvpTimer1;
			pvpTimer1.Enabled = true;
			pvpTimer1.AutoReset = true;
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
			eventStartState = num;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (!value.Client.IsOfflineTraining)
				{
					if (value.NhanVatToaDo_BanDo == 2301)
					{
						value.SendOtherActivityCountdown(eventStartState);
					}
					value.SendSystemMessage("<" + firstPlayer.UserName + "> 和 [" + secondPlayer.UserName + "]即将在高级竞技场较量,系统将在" + eventStartState + "秒后计分。", 2, "PVP战报");
					value.SendSystemMessage("玩家可以输入指令<!押注 单>或者[!押注 双]下注.本次下注数量为" + World.SoLuongCuocMaNguoiChoiDuocPhep + "元宝", 13, "系统公告");
				}
			}
			if (eventStartState <= 0)
			{
				if (firstPlayer.IsInPvpTrainingArea(firstPlayer))
				{
					firstPlayer.MoveCharacter(120f, 0f, 15f, 2301);
				}
				if (secondPlayer.IsInPvpTrainingArea(secondPlayer))
				{
					secondPlayer.MoveCharacter(120f, 0f, 15f, 2301);
				}
				firstPlayer.SendSystemMessage("开始计分...", 6, "公告");
				secondPlayer.SendSystemMessage("开始计分...", 6, "公告");
				pvpTimer1.Enabled = false;
				pvpTimer1.Close();
				pvpTimer1.Dispose();
				World.Eve90进程 = 3;
				eventStartTimeValue = DateTime.Now.AddMinutes(5.0);
				pvpTimer2 = new System.Timers.Timer(60000.0);
				pvpTimer2.Elapsed += HandlePvpTimer2;
				pvpTimer2.Enabled = true;
				pvpTimer2.AutoReset = true;
				pvpTimer6 = new System.Timers.Timer(1000.0);
				pvpTimer6.Elapsed += HandlePvpTimer6;
				pvpTimer6.Enabled = true;
				pvpTimer6.AutoReset = true;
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
			int num = (World.Eve90时间 = (int)eventStartTimeValue.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 2301)
				{
						value.SendOtherActivityCountdown(num);
				}
				value.SendSystemMessage(firstPlayer.UserName + "-><" + firstPlayer.PVPScore + "> VS " + secondPlayer.UserName + "->[" + secondPlayer.PVPScore + "] 比赛结束倒计时" + World.Eve90时间 + "秒！", 13, "比赛实况");
			}
			if (num <= 0 || !firstPlayer.Client.xunning || !secondPlayer.Client.xunning)
			{
				pvpTimer2.Enabled = false;
				pvpTimer2.Close();
				pvpTimer2.Dispose();
				pvpTimer6.Enabled = false;
				pvpTimer6.Close();
				pvpTimer6.Dispose();
				World.Eve90进程 = 4;
				pvpTimer3 = new System.Timers.Timer(10000.0);
				pvpTimer3.Elapsed += HandlePvpTimer3;
				pvpTimer3.Enabled = true;
				pvpTimer3.AutoReset = false;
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
			if (!firstPlayer.Client.xunning && !secondPlayer.Client.xunning)
			{
				foreach (Players value in World.allConnectedChars.Values)
				{
				if (!value.Client.IsOfflineTraining)
					{
						value.SendSystemMessage("很遗憾！由于双方中场退出,比赛结束!", 7, "PVP战报");
					}
				}
				DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, firstPlayer.UserName, secondPlayer.UserName, firstPlayer.PVPScore, secondPlayer.PVPScore, firstPlayer.SoLanChayTronTrongPVP, secondPlayer.SoLanChayTronTrongPVP, 0, 0, "双方弃权", World.MaPhanKhu), "GameLog");
			}
			else if (!firstPlayer.Client.xunning)
			{
				secondPlayer.AuditGoldData(num, 1, "个人赛");
				xxjhClass.RecordTreasureShopTransaction(secondPlayer.Userid, secondPlayer.UserName, 0.0, "擂台赛P胜利", 1, num, World.MaPhanKhu);
				foreach (Players value2 in World.allConnectedChars.Values)
				{
				if (!value2.Client.IsOfflineTraining)
					{
						value2.SendSystemMessage("很遗憾！由于<" + firstPlayer.UserName + ">中场退出,[" + secondPlayer.UserName + "]获胜,高级竞技比赛结束!", 2, "PVP战报");
					}
				}
				DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, firstPlayer.UserName, secondPlayer.UserName, firstPlayer.PVPScore, secondPlayer.PVPScore, firstPlayer.SoLanChayTronTrongPVP, secondPlayer.SoLanChayTronTrongPVP, 0, num, firstPlayer.UserName + " 退出比赛", World.MaPhanKhu), "GameLog");
				xxjhClass.Set个人荣誉数据(4, secondPlayer.UserName, secondPlayer.Player_Job, secondPlayer.Player_Level, secondPlayer.Player_Zx, secondPlayer.TenBangHoi, string.Empty, secondPlayer.PVPScore, secondPlayer.ID_KhuVucNhanVat);
			}
			else if (!secondPlayer.Client.xunning)
			{
				firstPlayer.AuditGoldData(num, 1, "个人赛");
				xxjhClass.RecordTreasureShopTransaction(firstPlayer.Userid, firstPlayer.UserName, 0.0, "擂台赛胜利", 1, num, World.MaPhanKhu);
				foreach (Players value3 in World.allConnectedChars.Values)
				{
				if (!value3.Client.IsOfflineTraining)
					{
						value3.SendSystemMessage("很遗憾！由于<" + secondPlayer.UserName + ">中场退出,[" + firstPlayer.UserName + "]获胜,高级竞技比赛结束!", 2, "PVP战报");
					}
				}
				DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, firstPlayer.UserName, secondPlayer.UserName, firstPlayer.PVPScore, secondPlayer.PVPScore, firstPlayer.SoLanChayTronTrongPVP, secondPlayer.SoLanChayTronTrongPVP, num, 0, secondPlayer.UserName + " 退出比赛", World.MaPhanKhu), "GameLog");
				xxjhClass.Set个人荣誉数据(4, firstPlayer.UserName, firstPlayer.Player_Job, firstPlayer.Player_Level, firstPlayer.Player_Zx, firstPlayer.TenBangHoi, string.Empty, firstPlayer.PVPScore, firstPlayer.ID_KhuVucNhanVat);
			}
			else if (firstPlayer.PVPScore > secondPlayer.PVPScore)
			{
				firstPlayer.AuditGoldData(num, 1, "个人赛");
				xxjhClass.RecordTreasureShopTransaction(firstPlayer.Userid, firstPlayer.UserName, 0.0, "擂台赛胜利", 1, num, World.MaPhanKhu);
				foreach (Players value4 in World.allConnectedChars.Values)
				{
				if (!value4.Client.IsOfflineTraining)
					{
						value4.SendSystemMessage("高级竞技比赛结束,<" + firstPlayer.UserName + ">[" + firstPlayer.PVPScore + "] VS <" + secondPlayer.UserName + ">[" + secondPlayer.PVPScore + "] 获胜方获得" + num + "元宝。", 2, "PVP战报");
					}
				}
				firstPlayer.FLD_PVP_Piont++;
				DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, firstPlayer.UserName, secondPlayer.UserName, firstPlayer.PVPScore, secondPlayer.PVPScore, firstPlayer.SoLanChayTronTrongPVP, secondPlayer.SoLanChayTronTrongPVP, num, 0, firstPlayer.UserName + " 获胜", World.MaPhanKhu), "GameLog");
				xxjhClass.Set个人荣誉数据(4, firstPlayer.UserName, firstPlayer.Player_Job, firstPlayer.Player_Level, firstPlayer.Player_Zx, firstPlayer.TenBangHoi, string.Empty, firstPlayer.PVPScore, firstPlayer.ID_KhuVucNhanVat);
			}
			else if (firstPlayer.PVPScore == secondPlayer.PVPScore)
			{
				if (firstPlayer.SoLanChayTronTrongPVP > secondPlayer.SoLanChayTronTrongPVP)
				{
					secondPlayer.AuditGoldData(num, 1, "个人赛");
					xxjhClass.RecordTreasureShopTransaction(secondPlayer.Userid, secondPlayer.UserName, 0.0, "擂台赛胜利", 1, num, World.MaPhanKhu);
					foreach (Players value5 in World.allConnectedChars.Values)
					{
				if (!value5.Client.IsOfflineTraining)
						{
							value5.SendSystemMessage("高级竞技比赛结束，双方分数相同。因" + firstPlayer.UserName + "逃跑次数过多 系统判定" + secondPlayer.UserName + "胜出,获得" + num + "元宝！", 2, "PVP战报");
						}
					}
					secondPlayer.FLD_PVP_Piont++;
					DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, firstPlayer.UserName, secondPlayer.UserName, firstPlayer.PVPScore, secondPlayer.PVPScore, firstPlayer.SoLanChayTronTrongPVP, secondPlayer.SoLanChayTronTrongPVP, 0, num, "分数相同," + secondPlayer.UserName + " 获胜", World.MaPhanKhu), "GameLog");
					xxjhClass.Set个人荣誉数据(4, secondPlayer.UserName, secondPlayer.Player_Job, secondPlayer.Player_Level, secondPlayer.Player_Zx, secondPlayer.TenBangHoi, string.Empty, secondPlayer.PVPScore, secondPlayer.ID_KhuVucNhanVat);
				}
				else if (firstPlayer.SoLanChayTronTrongPVP == secondPlayer.SoLanChayTronTrongPVP)
				{
							firstPlayer.AuditGoldData((int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), 1, "个人赛");
					xxjhClass.RecordTreasureShopTransaction(firstPlayer.Userid, firstPlayer.UserName, 0.0, "擂台赛返还", 1, (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), World.MaPhanKhu);
							secondPlayer.AuditGoldData((int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), 1, "个人赛");
					xxjhClass.RecordTreasureShopTransaction(secondPlayer.Userid, secondPlayer.UserName, 0.0, "擂台赛返还", 1, (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), World.MaPhanKhu);
					foreach (Players value6 in World.allConnectedChars.Values)
					{
				if (!value6.Client.IsOfflineTraining)
						{
							value6.SendSystemMessage("高级竞技比赛结束，双方打成平局。下次再较量过吧！", 2, "PVP战报");
						}
					}
					DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, firstPlayer.UserName, secondPlayer.UserName, firstPlayer.PVPScore, secondPlayer.PVPScore, firstPlayer.SoLanChayTronTrongPVP, secondPlayer.SoLanChayTronTrongPVP, (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), "平局", World.MaPhanKhu), "GameLog");
					xxjhClass.Set个人荣誉数据(4, firstPlayer.UserName, firstPlayer.Player_Job, firstPlayer.Player_Level, firstPlayer.Player_Zx, firstPlayer.TenBangHoi, string.Empty, firstPlayer.PVPScore, firstPlayer.ID_KhuVucNhanVat);
					xxjhClass.Set个人荣誉数据(4, secondPlayer.UserName, secondPlayer.Player_Job, secondPlayer.Player_Level, secondPlayer.Player_Zx, secondPlayer.TenBangHoi, string.Empty, secondPlayer.PVPScore, secondPlayer.ID_KhuVucNhanVat);
				}
				else
				{
				firstPlayer.AuditGoldData(num, 1, "个人赛");
					xxjhClass.RecordTreasureShopTransaction(firstPlayer.Userid, firstPlayer.UserName, 0.0, "擂台赛获得", 1, num, World.MaPhanKhu);
					foreach (Players value7 in World.allConnectedChars.Values)
					{
				if (!value7.Client.IsOfflineTraining)
						{
							value7.SendSystemMessage("高级竞技比赛结束，双方分数相同。因" + secondPlayer.UserName + "逃跑次数过多 系统判定" + firstPlayer.UserName + "胜出,获得" + num + "元宝！", 2, "PVP战报");
						}
					}
					firstPlayer.FLD_PVP_Piont++;
					DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, firstPlayer.UserName, secondPlayer.UserName, firstPlayer.PVPScore, secondPlayer.PVPScore, firstPlayer.SoLanChayTronTrongPVP, secondPlayer.SoLanChayTronTrongPVP, num, 0, "分数相同," + firstPlayer.UserName + " 获胜", World.MaPhanKhu), "GameLog");
					xxjhClass.Set个人荣誉数据(4, firstPlayer.UserName, firstPlayer.Player_Job, firstPlayer.Player_Level, firstPlayer.Player_Zx, firstPlayer.TenBangHoi, string.Empty, firstPlayer.PVPScore, firstPlayer.ID_KhuVucNhanVat);
				}
			}
			else
			{
				secondPlayer.AuditGoldData(num, 1, "个人赛");
				xxjhClass.RecordTreasureShopTransaction(secondPlayer.Userid, secondPlayer.UserName, 0.0, "擂台赛获得", 1, num, World.MaPhanKhu);
				foreach (Players value8 in World.allConnectedChars.Values)
				{
				if (!value8.Client.IsOfflineTraining)
					{
						value8.SendSystemMessage("高级竞技比赛结束,<" + secondPlayer.UserName + ">[" + secondPlayer.PVPScore + "] VS <" + firstPlayer.UserName + ">[" + firstPlayer.PVPScore + "] 获胜方获得" + num + "元宝。", 2, "PVP战报");
					}
				}
				secondPlayer.FLD_PVP_Piont++;
				DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, firstPlayer.UserName, secondPlayer.UserName, firstPlayer.PVPScore, secondPlayer.PVPScore, firstPlayer.SoLanChayTronTrongPVP, secondPlayer.SoLanChayTronTrongPVP, 0, num, secondPlayer.UserName + " 获胜", World.MaPhanKhu), "GameLog");
				xxjhClass.Set个人荣誉数据(4, secondPlayer.UserName, secondPlayer.Player_Job, secondPlayer.Player_Level, secondPlayer.Player_Zx, secondPlayer.TenBangHoi, string.Empty, secondPlayer.PVPScore, secondPlayer.ID_KhuVucNhanVat);
			}
			int num2 = World.CalculatePlayerBetResult(firstPlayer.PVPScore, secondPlayer.PVPScore, 90);
			foreach (Players value9 in World.allConnectedChars.Values)
			{
				if (!value9.Client.IsOfflineTraining)
				{
					value9.SendSystemMessage("普通竞技比赛结束,本场比赛幸运数字为: " + num2 + string.Empty, 3, "单双数公布");
				}
			}
			World.Eve90进程 = 5;
			eventStartTimeValue = DateTime.Now.AddMinutes(1.0);
			pvpTimer3.Enabled = false;
			pvpTimer3.Close();
			pvpTimer3.Dispose();
			pvpTimer4 = new System.Timers.Timer(30000.0);
			pvpTimer4.Elapsed += HandlePvpTimer4;
			pvpTimer4.Enabled = true;
			pvpTimer4.AutoReset = true;
			pvpTimer5 = new System.Timers.Timer(30000.0);
			pvpTimer5.Elapsed += HandlePvpTimer5;
			pvpTimer5.Enabled = true;
			pvpTimer5.AutoReset = true;
			pvpTimer6.Enabled = false;
			pvpTimer6.Close();
			pvpTimer6.Dispose();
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
			if ((World.Eve90时间 = (int)eventStartTimeValue.Subtract(DateTime.Now).TotalSeconds) <= 0 || !firstPlayer.Client.xunning || !secondPlayer.Client.xunning)
			{
				pvpTimer4.Enabled = false;
				pvpTimer4.Close();
				pvpTimer4.Dispose();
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
			pvpTimer5.Enabled = false;
			pvpTimer5.Close();
			pvpTimer5.Dispose();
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
			if (firstPlayer.Client == null || !firstPlayer.Client.xunning || secondPlayer.Client == null || !secondPlayer.Client.xunning)
			{
				return;
			}
			if (firstPlayer.IsInPvpTrainingArea(firstPlayer))
			{
				if (firstPlayer.CheDoPKCuaNhanVat != 2)
				{
					firstPlayer.SetPvpMode(2);
				}
			}
			else
			{
				if (firstPlayer.SoLanChayTronTrongPVP > World.允许逃跑次数)
				{
					if (firstPlayer.PVPScore > 0)
					{
						firstPlayer.PVPScore--;
						firstPlayer.SendSystemMessage("你已累计逃跑" + firstPlayer.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除一分！", 13, "系统警告");
					}
					else if (firstPlayer.PVPScore == 0)
					{
						if (firstPlayer.FLD_RXPIONT >= World.SauKhiTruHetDiemSeTruCash)
						{
							firstPlayer.AuditGoldData(World.SauKhiTruHetDiemSeTruCash, 0, "个人赛");
							xxjhClass.RecordTreasureShopTransaction(firstPlayer.Userid, firstPlayer.UserName, 0.0, "擂台赛逃跑扣除", 1, World.SauKhiTruHetDiemSeTruCash, World.MaPhanKhu);
							firstPlayer.SendSystemMessage("你当前分数为零且已累计逃跑" + firstPlayer.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruCash + "元宝！", 13, "系统警告");
						}
						else if (firstPlayer.Player_Money >= World.SauKhiTruHetDiemSeTruTien)
						{
							firstPlayer.Player_Money -= World.SauKhiTruHetDiemSeTruTien;
							firstPlayer.UpdateMoneyAndWeight();
							firstPlayer.SendSystemMessage("你当前分数为零且已累计逃跑" + firstPlayer.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruTien + "金钱！", 13, "系统警告");
						}
					}
				}
				else if (firstPlayer.SoLanChayTronTrongPVP >= 5)
				{
					firstPlayer.SendSystemMessage("你已累计逃跑" + firstPlayer.SoLanChayTronTrongPVP + "次,超过" + World.允许逃跑次数 + "次后每次逃跑将扣除一分。分数为零将扣除元宝或金钱！", 13, "系统警告");
				}
				firstPlayer.SoLanChayTronTrongPVP++;
				firstPlayer.MoveCharacter(120f, 0f, 15f, 2301);
			}
			if (secondPlayer.IsInPvpTrainingArea(secondPlayer))
			{
				if (secondPlayer.CheDoPKCuaNhanVat != 2)
				{
					secondPlayer.SetPvpMode(2);
				}
			}
			else
			{
				if (secondPlayer.SoLanChayTronTrongPVP > World.允许逃跑次数)
				{
					if (secondPlayer.PVPScore > 0)
					{
						secondPlayer.PVPScore--;
						secondPlayer.SendSystemMessage("你已累计逃跑" + secondPlayer.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除一分！", 13, "警告");
					}
					else if (secondPlayer.PVPScore == 0)
					{
						if (secondPlayer.FLD_RXPIONT >= World.SauKhiTruHetDiemSeTruCash)
						{
							secondPlayer.AuditGoldData(World.SauKhiTruHetDiemSeTruCash, 0, "个人赛");
							xxjhClass.RecordTreasureShopTransaction(secondPlayer.Userid, secondPlayer.UserName, 0.0, "擂台赛逃跑扣除", 1, World.SauKhiTruHetDiemSeTruCash, World.MaPhanKhu);
							secondPlayer.SendSystemMessage("你当前分数为零且已累计逃跑" + secondPlayer.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruCash + "元宝！", 13, "警告");
						}
						else if (secondPlayer.Player_Money >= World.SauKhiTruHetDiemSeTruTien)
						{
							secondPlayer.Player_Money -= World.SauKhiTruHetDiemSeTruTien;
							secondPlayer.UpdateMoneyAndWeight();
							secondPlayer.SendSystemMessage("你当前分数为零且已累计逃跑" + secondPlayer.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruTien + "金钱！", 13, "警告");
						}
					}
				}
				else if (secondPlayer.SoLanChayTronTrongPVP >= 5)
				{
					secondPlayer.SendSystemMessage("你已累计逃跑" + secondPlayer.SoLanChayTronTrongPVP + "次,超过" + World.允许逃跑次数 + "次后每次逃跑将扣除一分。分数为零将扣除元宝或金钱！", 13, "警告");
				}
				secondPlayer.SoLanChayTronTrongPVP++;
				secondPlayer.MoveCharacter(120f, 0f, 15f, 2301);
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 2301 && value.ID_ToanServerCuaNhanVat != firstPlayer.ID_ToanServerCuaNhanVat && value.ID_ToanServerCuaNhanVat != secondPlayer.ID_ToanServerCuaNhanVat)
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
		if (pvpTimer1 != null)
		{
			pvpTimer1.Enabled = false;
			pvpTimer1.Close();
			pvpTimer1.Dispose();
		}
		if (pvpTimer2 != null)
		{
			pvpTimer2.Enabled = false;
			pvpTimer2.Close();
			pvpTimer2.Dispose();
		}
		if (pvpTimer3 != null)
		{
			pvpTimer3.Enabled = false;
			pvpTimer3.Close();
			pvpTimer3.Dispose();
		}
		if (pvpTimer4 != null)
		{
			pvpTimer4.Enabled = false;
			pvpTimer4.Close();
			pvpTimer4.Dispose();
		}
		if (pvpTimer6 != null)
		{
			pvpTimer6.Enabled = false;
			pvpTimer6.Close();
			pvpTimer6.Dispose();
		}
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.NhanVatToaDo_BanDo == 2301)
			{
				value.MoveCharacter(-75f, 15f, 15f, 1201);
				value.SetPvpMode(0);
			}
		}
		firstPlayer = null;
		secondPlayer = null;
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
