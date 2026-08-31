using System;
using System.Timers;
using xxjhServer.DbClss;

namespace xxjhServer;

public class 帮派战_血战
{
	private readonly object AsyncLock = new object();

	// Bộ định thời giai đoạn chuẩn bị bang chiến huyết chiến.
	private readonly System.Timers.Timer _preparationTimer;

	// Bộ định thời chờ bắt đầu giao chiến bang chiến huyết chiến.
	private System.Timers.Timer _battleStartTimer;

	// Mốc thời gian kết thúc giai đoạn chuẩn bị.
	private readonly DateTime _preparationDeadline;

	// Mốc thời gian bắt đầu giao chiến.
	private DateTime _battleStartTime;

	public 帮战Class 帮战主方;

	public 帮战Class 帮战客方;

	public int 主方分数;

	public int 客方分数;

	public int 结束;

	public int 结束2;

	public 帮派战_血战(帮战Class 主方, 帮战Class 客方)
	{
		try
		{
			帮战主方 = 主方;
			帮战客方 = 客方;
			主方分数 = 0;
			客方分数 = 0;
			结束 = 0;
			using (new Lock(帮战主方.ApplicantCharacters, "帮战客方.申请人物列表"))
			{
				foreach (Players value in 帮战主方.ApplicantCharacters.Values)
				{
					value.SendGuildWarMatchSuccessAnnouncement(0);
				}
			}
			using (new Lock(帮战客方.ApplicantCharacters, "帮战客方.申请人物列表"))
			{
				foreach (Players value2 in 帮战客方.ApplicantCharacters.Values)
				{
					value2.SendGuildWarMatchSuccessAnnouncement(0);
				}
			}
			_preparationDeadline = DateTime.Now.AddMinutes(1.0);
			_preparationTimer = new System.Timers.Timer(60000.0);
			_preparationTimer.Elapsed += HandleBloodGuildWarPreparationTimer;
			_preparationTimer.Enabled = true;
			_preparationTimer.AutoReset = true;
			HandleBloodGuildWarPreparationTimer(null, null);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "血帮战 准备记时器结束事件 出错：" + ex);
		}
	}

	// Nghiệp vụ: xử lý thời gian chuẩn bị của bang chiến huyết chiến.
	public void HandleBloodGuildWarPreparationTimer(object source, ElapsedEventArgs e)
	{
		try
		{
			TimeSpan timeSpan = _preparationDeadline.Subtract(DateTime.Now);
			int num = (int)timeSpan.TotalSeconds;
			using (new Lock(帮战主方.ApplicantCharacters, "帮战客方.申请人物列表"))
			{
				foreach (Players value in 帮战主方.ApplicantCharacters.Values)
				{
					value.SendGuildWarPreparationAnnouncement(timeSpan.Minutes.ToString());
				}
			}
			using (new Lock(帮战客方.ApplicantCharacters, "帮战客方.申请人物列表"))
			{
				foreach (Players value2 in 帮战客方.ApplicantCharacters.Values)
				{
					value2.SendGuildWarPreparationAnnouncement(timeSpan.Minutes.ToString());
				}
			}
			if (num > 0)
			{
				return;
			}
			_preparationTimer.Enabled = false;
			_preparationTimer.Close();
			_preparationTimer.Dispose();
			_battleStartTime = DateTime.Now.AddMinutes(10.0);
			_battleStartTimer = new System.Timers.Timer(1000.0);
			_battleStartTimer.Elapsed += HandleBloodGuildWarTimer;
			_battleStartTimer.Enabled = true;
			_battleStartTimer.AutoReset = true;
			using (new Lock(帮战主方.ApplicantCharacters, "帮战客方.申请人物列表"))
			{
				foreach (Players value3 in 帮战主方.申请人物列表.Values)
				{
					value3.MoveCharacter(787f, -787f, 15f, 7101);
					value3.SendGuildWarStartPrompt(0, 0);
				}
			}
			using (new Lock(帮战客方.申请人物列表, "帮战客方.申请人物列表"))
			{
				foreach (Players value4 in 帮战客方.申请人物列表.Values)
				{
					value4.MoveCharacter(-787f, 787f, 15f, 7101);
					value4.SendGuildWarStartPrompt(0, 0);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "血帮战 准备记时器结束事件 出错：" + ex);
		}
	}

	// Nghiệp vụ: cập nhật điểm và thời hạn giao chiến của bang chiến huyết chiến.
	public void HandleBloodGuildWarTimer(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = 0;
			int num2 = 0;
			using (new Lock(帮战主方.申请人物列表, "帮战客方.申请人物列表"))
			{
				foreach (Players value in 帮战主方.ApplicantCharacters.Values)
				{
					if (value.关起来 == 1)
					{
						num++;
					}
					value.UpdateGuildWarScore(主方分数, 客方分数);
				}
			}
			using (new Lock(帮战客方.ApplicantCharacters, "帮战客方.申请人物列表"))
			{
				foreach (Players value2 in 帮战客方.ApplicantCharacters.Values)
				{
					if (value2.关起来 == 1)
					{
						num2++;
					}
					value2.UpdateGuildWarScore(主方分数, 客方分数);
				}
			}
			if ((int)_battleStartTime.Subtract(DateTime.Now).TotalSeconds <= 0)
			{
				结束 = 1;
				_battleStartTimer.Enabled = false;
				_battleStartTimer.Close();
				_battleStartTimer.Dispose();
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "血帮战 开始对战记时器结束事件 出错：" + ex);
		}
	}

	// wrapper tương thích cho timer chuẩn bị bang chiến huyết chiến.
	public void 准备记时器结束事件(object source, ElapsedEventArgs e) => HandleBloodGuildWarPreparationTimer(source, e);
	// wrapper tương thích cho timer giao chiến bang chiến huyết chiến.
	public void 开始对战记时器结束事件(object source, ElapsedEventArgs e) => HandleBloodGuildWarTimer(source, e);

	public void Dispose()
	{
		if (结束2 == 1)
		{
			return;
		}
		try
		{
			if (主方分数 > 客方分数)
			{
				using (new Lock(帮战主方.ApplicantCharacters, "帮战客方.申请人物列表"))
				{
					foreach (Players value in 帮战主方.申请人物列表.Values)
					{
						if (value.CapDo_NhanVat_TrongBangHoi == 6)
						{
							value.AuditGoldData(100, 1, "血战");
							value.Player_Money += 90000000L;
							xxjhClass.UpdateGuildWarBet(value.Userid, value.UserName, 帮战主方.申请帮派ID, 1);
							value.UpdateMoneyAndWeight();
						}
						if (结束 == 1)
						{
							value.SendGuildWarStartPrompt(13, 1);
						}
						else if (结束 == 2)
						{
							value.SendSystemMessage("其中一方的帮主退出地图，帮战强制结束。", 9, "系统提示");
						}
						value.SendGuildWarStartPrompt(12, 3);
					value.MoveCharacter(0f, 0f, 15f, 1201);
					}
				}
				using (new Lock(帮战客方.申请人物列表, "帮战客方.申请人物列表"))
				{
					foreach (Players value2 in 帮战客方.申请人物列表.Values)
					{
						if (value2.CapDo_NhanVat_TrongBangHoi == 6)
						{
							xxjhClass.UpdateGuildWarBet(value2.Userid, value2.UserName, 帮战客方.申请帮派ID, -1);
						}
						if (结束 == 1)
						{
							value2.SendGuildWarStartPrompt(13, -1);
						}
						else if (结束 == 2)
						{
							value2.SendSystemMessage("其中一方的帮主退出地图，帮战强制结束。", 9, "系统提示");
						}
						value2.SendGuildWarStartPrompt(12, 3);
					value2.MoveCharacter(0f, 0f, 15f, 1201);
					}
				}
			}
			else if (客方分数 > 主方分数)
			{
				using (new Lock(帮战主方.申请人物列表, "帮战客方.申请人物列表"))
				{
					foreach (Players value3 in 帮战主方.ApplicantCharacters.Values)
					{
						if (value3.CapDo_NhanVat_TrongBangHoi == 6)
						{
							xxjhClass.UpdateGuildWarBet(value3.Userid, value3.UserName, 帮战主方.申请帮派ID, -1);
						}
						if (结束 == 1)
						{
							value3.SendGuildWarStartPrompt(13, -1);
						}
						else if (结束 == 2)
						{
							value3.SendSystemMessage("其中一方的帮主退出地图，帮战强制结束。", 9, "系统提示");
						}
						value3.SendGuildWarStartPrompt(12, 3);
					value3.MoveCharacter(0f, 0f, 15f, 1201);
					}
				}
				using (new Lock(帮战客方.ApplicantCharacters, "帮战客方.申请人物列表"))
				{
					foreach (Players value4 in 帮战客方.ApplicantCharacters.Values)
					{
						if (value4.CapDo_NhanVat_TrongBangHoi == 6)
						{
							value4.AuditGoldData(100, 1, "血战");
							value4.Player_Money += 90000000L;
							xxjhClass.UpdateGuildWarBet(value4.Userid, value4.UserName, 帮战客方.申请帮派ID, 1);
							value4.UpdateMoneyAndWeight();
						}
						if (结束 == 1)
						{
							value4.SendGuildWarStartPrompt(13, 1);
						}
						else if (结束 == 2)
						{
							value4.SendSystemMessage("其中一方的帮主退出地图，帮战强制结束。", 9, "系统提示");
						}
						value4.SendGuildWarStartPrompt(12, 3);
					value4.MoveCharacter(0f, 0f, 15f, 1201);
					}
				}
			}
			else if (客方分数 == 主方分数)
			{
				using (new Lock(帮战主方.ApplicantCharacters, "帮战客方.申请人物列表"))
				{
					foreach (Players value5 in 帮战主方.ApplicantCharacters.Values)
					{
						if (value5.CapDo_NhanVat_TrongBangHoi == 6)
						{
							value5.AuditGoldData(50, 1, "血战");
							value5.Player_Money += 45000000L;
							xxjhClass.UpdateGuildWarBet(value5.Userid, value5.UserName, 帮战主方.申请帮派ID, 0);
							value5.UpdateMoneyAndWeight();
						}
						if (结束 == 1)
						{
							value5.SendGuildWarStartPrompt(13, 0);
						}
						else if (结束 == 2)
						{
							value5.SendSystemMessage("其中一方的帮主退出地图，帮战强制结束。", 9, "系统提示");
						}
						value5.SendGuildWarStartPrompt(12, 3);
					value5.MoveCharacter(0f, 0f, 15f, 1201);
					}
				}
				using (new Lock(帮战客方.ApplicantCharacters, "帮战客方.申请人物列表"))
				{
					foreach (Players value6 in 帮战客方.ApplicantCharacters.Values)
					{
						if (value6.CapDo_NhanVat_TrongBangHoi == 6)
						{
							value6.AuditGoldData(50, 1, "血战");
							value6.Player_Money += 45000000L;
							xxjhClass.UpdateGuildWarBet(value6.Userid, value6.UserName, 帮战客方.申请帮派ID, 0);
							value6.UpdateMoneyAndWeight();
						}
						if (结束 == 1)
						{
							value6.SendGuildWarStartPrompt(13, 0);
						}
						else if (结束 == 2)
						{
							value6.SendSystemMessage("其中一方的帮主退出地图，帮战强制结束。", 9, "系统提示");
						}
						value6.SendGuildWarStartPrompt(12, 3);
					value6.MoveCharacter(0f, 0f, 15f, 1201);
					}
				}
			}
			Form1.WriteLine(88, "帮战结束 地图ID:7101 结束ID:" + 结束 + " 主帮派ID:" + 帮战主方.申请帮派ID + " 主帮派名字:" + 帮战主方.申请帮派名称 + " 帮主:" + 帮战主方.帮主名称 + " 人数:" + 帮战主方.申请人物列表.Count + " 分数:" + 主方分数 + " ---- 客帮派ID:" + 帮战客方.申请帮派ID + " 客帮派名字:" + 帮战客方.申请帮派名称 + " 帮主:" + 帮战客方.帮主名称 + " 人数:" + 帮战客方.申请人物列表.Count + " 分数:" + 客方分数);
			结束2 = 1;
			if (_preparationTimer != null)
			{
				_preparationTimer.Enabled = false;
				_preparationTimer.Close();
				_preparationTimer.Dispose();
			}
			if (_battleStartTimer != null)
			{
				_battleStartTimer.Enabled = false;
				_battleStartTimer.Close();
				_battleStartTimer.Dispose();
			}
			if (帮战主方 != null)
			{
				if (帮战主方.申请人物列表 != null)
				{
					帮战主方.申请人物列表.Clear();
					帮战主方.申请人物列表 = null;
				}
				帮战主方 = null;
			}
			if (帮战客方 != null)
			{
				if (帮战客方.申请人物列表 != null)
				{
					帮战客方.申请人物列表.Clear();
					帮战客方.申请人物列表 = null;
				}
				帮战客方 = null;
			}
			World.血战 = null;
			结束2 = 1;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "血帮战 Dispose() 出错：" + ex);
		}
	}
}
