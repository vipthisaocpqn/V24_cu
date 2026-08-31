using System;
using System.Data;
using System.Timers;
using xxjhServer.DbClss;

namespace xxjhServer;

public class 比武泡点系统 : IDisposable
{
	private System.Timers.Timer _arenaStartTimer;

	private System.Timers.Timer _arenaRoundTimer;

	private DateTime _startDeadline;

	private int _countdownSeconds;

	private DateTime _roundDeadline;

	private int _roundCountdownSeconds;

	public 比武泡点系统()
	{
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "比武泡点错误1");
			}
			World.比武泡点Top.Clear();
			_startDeadline = DateTime.Now.AddMinutes(World.DemNguocCamDiemTrongDauVo);
			_arenaStartTimer = new System.Timers.Timer(10000.0);
			_arenaStartTimer.Elapsed += HandleArenaPointTimer1;
			_arenaStartTimer.Enabled = true;
			_arenaStartTimer.AutoReset = true;
			HandleArenaPointTimer1(null, null);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "比武泡点错误2" + ex);
		}
	}

	// Xử lý timer 1 của workflow 比武泡点系统 theo trạng thái nghiệp vụ hiện hữu.
	public void HandleArenaPointTimer1(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "比武泡点错误3");
		}
		try
		{
			int num = (_countdownSeconds = (int)_startDeadline.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo != 101 || !value.IsInOfflineDoubleExperienceArea(value))
				{
					value.SendOtherActivityCountdown(num);
					value.SendSystemMessage("要参加比武泡点的请速去泫勃派南门擂台", 10, "系统提示");
					value.SendSystemMessage("要参加比武泡点的请速去泫勃派南门擂台", 3, "系统提示");
					value.SendSystemMessage("要参加比武泡点的请速去泫勃派南门擂台", 7, "系统提示");
				}
			}
			if (_countdownSeconds <= 0)
			{
				_arenaStartTimer.Enabled = false;
				_arenaStartTimer.Close();
				_arenaStartTimer.Dispose();
				World.比武泡点进程 = 1;
				_roundDeadline = DateTime.Now.AddMinutes(World.TongThoiGianCamDiemTrongDauVo);
				_arenaRoundTimer = new System.Timers.Timer(60000.0);
				_arenaRoundTimer.Elapsed += HandleArenaPointTimer2;
				_arenaRoundTimer.Enabled = true;
				_arenaRoundTimer.AutoReset = true;
				HandleArenaPointTimer2(null, null);
			}
		}
		catch (Exception)
		{
		}
	}

	// Xử lý timer 2 của workflow 比武泡点系统 theo trạng thái nghiệp vụ hiện hữu.
	public void HandleArenaPointTimer2(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "比武泡点错误4");
		}
		try
		{
			int num = (_roundCountdownSeconds = (int)_roundDeadline.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 101 && value.IsInOfflineDoubleExperienceArea(value))
				{
					value.SendOtherActivityCountdown(num);
				}
			}
			if (_roundCountdownSeconds > 0)
			{
				return;
			}
			_arenaRoundTimer.Enabled = false;
			_arenaRoundTimer.Close();
			_arenaRoundTimer.Dispose();
			foreach (比武泡点TopClass value2 in World.比武泡点Top.Values)
			{
				string text = "正";
				text = ((value2.势力 != 1) ? "邪" : "正");
				DBA.ExeSqlCommand($"INSERT INTO 荣誉比武排行 (人物名,帮派,势力,等级,杀人数,分区信息)values('{value2.人物名}','{value2.帮派}','{text}',{value2.等级},{value2.杀人数},'{World.MaPhanKhu}')");
			}
			string sqlCommand = string.Format("Select TOP 10 * from 荣誉比武排行 where 分区信息='" + World.MaPhanKhu + "'  Order By 杀人数 Desc");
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
								value3.比武泡点奖励(i);
							}
						}
					}
				}
				dBToDataTable.Dispose();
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
			Form1.WriteLine(0, "比武泡点错误5");
		}
		World.比武泡点进程 = 0;
		World.BroadcastSystemNotice("比武活泡点动已结束，期待下次比武泡点！", 10, "系统提示");
		if (_arenaStartTimer != null)
		{
			_arenaStartTimer.Enabled = false;
			_arenaStartTimer.Close();
			_arenaStartTimer.Dispose();
		}
		if (_arenaRoundTimer != null)
		{
			_arenaRoundTimer.Enabled = false;
			_arenaRoundTimer.Close();
			_arenaRoundTimer.Dispose();
		}
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.IsInOfflineDoubleExperienceArea(value))
			{
				value.MoveCharacter(401f, 1366f, 15f, 101);
				value.SetPvpMode(0);
			}
			value.KinhNghiemThemTuTyVo = 0.0;
		}
		if (World.比武泡点Top != null)
		{
			World.比武泡点Top.Clear();
		}
	World.比武泡点 = null;
	Form1.WriteLine(22, "比武泡点活动结束");
	}

	// Chinese wrapper tương thích cho timer 1.
	public void 时间结束事件1(object source, ElapsedEventArgs e) => HandleArenaPointTimer1(source, e);
	// Chinese wrapper tương thích cho timer 2.
	public void 时间结束事件2(object source, ElapsedEventArgs e) => HandleArenaPointTimer2(source, e);
}
