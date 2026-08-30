using System;
using System.Timers;

namespace xxjhServer;

public class 红包雨系统 : IDisposable
{
	private System.Timers.Timer 时间1;

	private System.Timers.Timer 时间2;

	private DateTime kssj;

	private int kssjint;

	private DateTime kssj1;

	private int kssjint1;

	public 红包雨系统()
	{
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "EventClass-");
			}
			World.BroadcastSystemNotice("天降红包活动" + World.DemNguocMuaLiXi + "分钟后开启，大家提早回泫勃派城内来吧，奖励丰富！", 6, "公告");
			kssj = DateTime.Now.AddMinutes(World.DemNguocMuaLiXi);
			时间1 = new System.Timers.Timer(10000.0);
			时间1.Elapsed += HandlexainTimer1;
			时间1.Enabled = true;
			时间1.AutoReset = true;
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
			int num = (kssjint = (int)kssj.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendOtherActivityCountdown(kssjint);
			}
			if (kssjint > 0)
			{
				return;
			}
			时间1.Enabled = false;
			时间1.Close();
			时间1.Dispose();
			World.红包雨进程 = 1;
			World.BroadcastSystemNotice("天降红包活动已开启，大家回泫勃派城内跑起来吧，奖励丰富！", 6, "公告");
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (value2.NhanVatToaDo_BanDo == 101)
				{
					value2.UpdateServerTimeAndScene();
				}
			}
			kssj1 = DateTime.Now.AddMinutes(World.TongThoiGianMuaLiXi);
			时间2 = new System.Timers.Timer(10000.0);
			时间2.Elapsed += HandlexainTimer2;
			时间2.Enabled = true;
			时间2.AutoReset = true;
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
			int num = (kssjint1 = (int)kssj1.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendOtherActivityCountdown(num);
			}
			if (kssjint1 > 0)
			{
				return;
			}
			时间2.Enabled = false;
			时间2.Close();
			时间2.Dispose();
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
		if (时间1 != null)
		{
			时间1.Enabled = false;
			时间1.Close();
			时间1.Dispose();
		}
		if (时间2 != null)
		{
			时间2.Enabled = false;
			时间2.Close();
			时间2.Dispose();
		}
	World.红包雨 = null;
	}

	// Chinese wrapper tương thích cho timer 1.
	public void 时间结束事件1(object source, ElapsedEventArgs e) => HandlexainTimer1(source, e);
	// Chinese wrapper tương thích cho timer 2.
	public void 时间结束事件2(object source, ElapsedEventArgs e) => HandlexainTimer2(source, e);
}
