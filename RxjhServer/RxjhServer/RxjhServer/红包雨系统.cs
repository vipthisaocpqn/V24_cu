using System;
using System.Timers;

namespace xxjhServer;

public class 红包雨系统 : IDisposable
{
	private System.Timers.Timer _redPacketStartTimer;

	private System.Timers.Timer _redPacketRoundTimer;

	private DateTime _startDeadline;

	private int _countdownSeconds;

	private DateTime _roundDeadline;

	private int _roundCountdownSeconds;

	public 红包雨系统()
	{
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "EventClass-");
			}
			World.BroadcastSystemNotice("天降红包活动" + World.DemNguocMuaLiXi + "分钟后开启，大家提早回泫勃派城内来吧，奖励丰富！", 6, "公告");
			_startDeadline = DateTime.Now.AddMinutes(World.DemNguocMuaLiXi);
			_redPacketStartTimer = new System.Timers.Timer(10000.0);
			_redPacketStartTimer.Elapsed += HandlexainTimer1;
			_redPacketStartTimer.Enabled = true;
			_redPacketStartTimer.AutoReset = true;
			HandlexainTimer1(null, null);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "红包雨 出错：" + ex);
		}
	}

	// Xử lý timer 1 của workflow 红包雨系统 theo trạng thái nghiệp vụ hiện hữu.
	// Phát lượt thưởng đầu tiên của sự kiện mưa lì xì theo timer.
	public void HandlexainTimer1(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "红包雨_时间结束事件1");
		}
		try
		{
			int num = (_countdownSeconds = (int)_startDeadline.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendOtherActivityCountdown(_countdownSeconds);
			}
			if (_countdownSeconds > 0)
			{
				return;
			}
			_redPacketStartTimer.Enabled = false;
			_redPacketStartTimer.Close();
			_redPacketStartTimer.Dispose();
			World.红包雨进程 = 1;
			World.BroadcastSystemNotice("天降红包活动已开启，大家回泫勃派城内跑起来吧，奖励丰富！", 6, "公告");
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (value2.NhanVatToaDo_BanDo == 101)
				{
					value2.UpdateServerTimeAndScene();
				}
			}
			_roundDeadline = DateTime.Now.AddMinutes(World.TongThoiGianMuaLiXi);
			_redPacketRoundTimer = new System.Timers.Timer(10000.0);
			_redPacketRoundTimer.Elapsed += HandlexainTimer2;
			_redPacketRoundTimer.Enabled = true;
			_redPacketRoundTimer.AutoReset = true;
			HandlexainTimer2(null, null);
		}
		catch (Exception)
		{
		}
	}

	// Xử lý timer 2 của workflow 红包雨系统 theo trạng thái nghiệp vụ hiện hữu.
	// Hoàn tất lượt thưởng và dọn trạng thái sự kiện mưa lì xì.
	public void HandlexainTimer2(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "红包雨_时间结束事件1");
		}
		try
		{
			int num = (_roundCountdownSeconds = (int)_roundDeadline.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendOtherActivityCountdown(num);
			}
			if (_roundCountdownSeconds > 0)
			{
				return;
			}
			_redPacketRoundTimer.Enabled = false;
			_redPacketRoundTimer.Close();
			_redPacketRoundTimer.Dispose();
			World.红包雨进程 = 0;
			World.BroadcastSystemNotice("天降红包活动已结束，期待下次天降红包活动！", 6, "公告");
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (value2.NhanVatToaDo_BanDo == 101)
				{
					value2.UpdateServerTimeAndScene();
				}
			}
			World.红包雨.Dispose();
		}
		catch (Exception)
		{
		}
	}

	public void Dispose()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "EventClass-Dispose");
		}
		World.红包雨进程 = 0;
		if (_redPacketStartTimer != null)
		{
			_redPacketStartTimer.Enabled = false;
			_redPacketStartTimer.Close();
			_redPacketStartTimer.Dispose();
		}
		if (_redPacketRoundTimer != null)
		{
			_redPacketRoundTimer.Enabled = false;
			_redPacketRoundTimer.Close();
			_redPacketRoundTimer.Dispose();
		}
	World.红包雨 = null;
	}

	// Chinese wrapper tương thích cho timer 1.
	public void 时间结束事件1(object source, ElapsedEventArgs e) => HandlexainTimer1(source, e);
	// Chinese wrapper tương thích cho timer 2.
	public void 时间结束事件2(object source, ElapsedEventArgs e) => HandlexainTimer2(source, e);
}
