using System;
using System.Data;
using System.Timers;
using xxjhServer.DbClss;

namespace xxjhServer;

public class 大乱斗系统 : IDisposable
{
	private System.Timers.Timer _brawlPreparationTimer;

	private System.Timers.Timer _brawlBattleTimer;

	private DateTime _preparationDeadline;

	private int _countdownSeconds;

	private DateTime _secondDeadline;

	private int _secondCountdownSeconds;

	public 大乱斗系统()
	{
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "大乱斗错误1");
			}
			World.大乱斗Top.Clear();
			_preparationDeadline = DateTime.Now.AddMinutes(World.DemNguocDaiLoanDau);
			_brawlPreparationTimer = new System.Timers.Timer(10000.0);
			_brawlPreparationTimer.Elapsed += HandleBrawlTimer1;
			_brawlPreparationTimer.Enabled = true;
			_brawlPreparationTimer.AutoReset = true;
			HandleBrawlTimer1(null, null);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "大乱斗错误2" + ex);
		}
	}

	// Xử lý timer 1 của workflow 大乱斗系统 theo trạng thái nghiệp vụ hiện hữu.
	// Khởi động giai đoạn đầu đại loạn đấu và cập nhật trạng thái trận.
	public void HandleBrawlTimer1(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "大乱斗错误3");
		}
		try
		{
			int num = (_countdownSeconds = (int)_preparationDeadline.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo != 2351)
				{
					value.SendOtherActivityCountdown(num);
					value.SendSystemMessage("请速去泫勃派西大宝找神秘商人NPC进入大乱斗", 10, "系统提示");
					value.SendSystemMessage("请速去泫勃派西大宝找神秘商人NPC进入大乱斗", 3, "系统提示");
					value.SendSystemMessage("请速去泫勃派西大宝找神秘商人NPC进入大乱斗", 7, "系统提示");
				}
			}
			if (_countdownSeconds <= 0)
			{
				_brawlPreparationTimer.Enabled = false;
				_brawlPreparationTimer.Close();
				_brawlPreparationTimer.Dispose();
				World.大乱斗进程 = 1;
				_secondDeadline = DateTime.Now.AddMinutes(World.TongThoiGianDaiLoanDau);
				_brawlBattleTimer = new System.Timers.Timer(60000.0);
				_brawlBattleTimer.Elapsed += HandleBrawlTimer2;
				_brawlBattleTimer.Enabled = true;
				_brawlBattleTimer.AutoReset = true;
				HandleBrawlTimer2(null, null);
			}
		}
		catch (Exception)
		{
		}
	}

	// Xử lý timer 2 của workflow 大乱斗系统 theo trạng thái nghiệp vụ hiện hữu.
	// Kết thúc đại loạn đấu và xử lý kết quả người chơi.
	public void HandleBrawlTimer2(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "大乱斗错误4");
		}
		try
		{
			int num = (_secondCountdownSeconds = (int)_secondDeadline.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 2351)
				{
					value.SendOtherActivityCountdown(num);
				}
			}
			if (_secondCountdownSeconds > 0)
			{
				return;
			}
			_brawlBattleTimer.Enabled = false;
			_brawlBattleTimer.Close();
			_brawlBattleTimer.Dispose();
			foreach (大乱斗TopClass value2 in World.大乱斗Top.Values)
			{
				string text = "正";
				text = ((value2.势力 != 1) ? "邪" : "正");
				DBA.ExeSqlCommand($"INSExT INTO 荣誉乱斗排行 (人物名,帮派,势力,等级,杀人数,分区信息)values('{value2.人物名}','{value2.帮派}','{text}',{value2.等级},{value2.杀人数},'{World.MaPhanKhu}')");
			}
			string sqlCommand = string.Format("Select TOP 10 * from 荣誉乱斗排行 where 分区信息='" + World.MaPhanKhu + "'  Order By 杀人数 Desc");
			DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "GameServer");
			if (dBToDataTable != null)
			{
				if (dBToDataTable.Rows.Count > 0)
				{
					for (int i = 0; i < dBToDataTable.Rows.Count; i++)
					{
						foreach (Players value3 in World.allConnectedChars.Values)
						{
							if (value3.UserName == dBToDataTable.Rows[i]["人物名"].ToString())
							{
								value3.大乱斗奖励(i);
							}
						}
					}
				}
				dBToDataTable.Dispose();
			}
			foreach (Players value4 in World.allConnectedChars.Values)
			{
				if (value4.NhanVatToaDo_BanDo == 2351)
				{
					value4.GrantEventReward(9);
				}
			}
			Dispose();
		}
		catch (Exception)
		{
		}
	}

	public void Dispose()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "大乱斗错误5");
		}
		World.大乱斗进程 = 0;
		World.BroadcastSystemNotice("大乱斗点动已结束，期待下次大乱斗！", 10, "系统提示");
		if (_brawlPreparationTimer != null)
		{
			_brawlPreparationTimer.Enabled = false;
			_brawlPreparationTimer.Close();
			_brawlPreparationTimer.Dispose();
		}
		if (_brawlBattleTimer != null)
		{
			_brawlBattleTimer.Enabled = false;
			_brawlBattleTimer.Close();
			_brawlBattleTimer.Dispose();
		}
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.NhanVatToaDo_BanDo == 2351)
			{
				value.MoveCharacter(170f, 1805f, 15f, 101);
				value.SetPvpMode(0);
			}
		}
		if (World.大乱斗Top != null)
		{
			World.大乱斗Top.Clear();
		}
	World.大乱斗 = null;
	Form1.WriteLine(22, "大乱斗活动结束");
	}

	// Chinese wrapper tương thích cho timer 1.
	public void 时间结束事件1(object source, ElapsedEventArgs e) => HandleBrawlTimer1(source, e);
	// Chinese wrapper tương thích cho timer 2.
	public void 时间结束事件2(object source, ElapsedEventArgs e) => HandleBrawlTimer2(source, e);
}
