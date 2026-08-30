using System;
using System.Timers;

namespace xxjhServer;

public class 异口同声 : IDisposable
{
	private readonly DateTime dateTime_0;

	private DateTime dateTime_1;

	private int int_0;

	private readonly System.Timers.Timer timer_0;

	private System.Timers.Timer timer_1;

	public 异口同声()
	{
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "异口同声-");
			}
			dateTime_0 = DateTime.Now.AddMinutes(2.0);
			timer_0 = new System.Timers.Timer(60000.0);
			timer_0.Elapsed += HandleSameVoiceTimer1;
			timer_0.Enabled = true;
			timer_0.AutoReset = true;
			HandleSameVoiceTimer1(null, null);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "异口同声 异口同声 出错：" + ex);
		}
	}

	public void Dispose()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异口同声-Dispose");
		}
		if (timer_0 != null)
		{
			timer_0.Enabled = false;
			timer_0.Close();
			timer_0.Dispose();
		}
		if (timer_1 != null)
		{
			timer_1.Enabled = false;
			timer_1.Close();
			timer_1.Dispose();
		}
		World.开启异口同声 = null;
		World.异口同声开启中 = 0;
		Form1.WriteLine(22, "异口同声活动结束");
	}

	// Xử lý timer 1 của workflow 异口同声 theo trạng thái nghiệp vụ hiện hữu.
	public void HandleSameVoiceTimer1(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异口同声时间结束事件1");
		}
		try
		{
			int kssjint = (int_0 = (int)dateTime_0.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendOtherActivityCountdown(kssjint);
				value.异口同声将出现消息();
			}
			if (int_0 <= 0)
			{
				World.异口同声开启中 = 1;
				timer_0.Enabled = false;
				timer_0.Close();
				timer_0.Dispose();
				dateTime_1 = DateTime.Now.AddMinutes(World.ThoiGianKetThucNguoiChoiMayMan);
				timer_1 = new System.Timers.Timer(60000.0);
				timer_1.Elapsed += HandleSameVoiceTimer2;
				timer_1.Enabled = true;
				timer_1.AutoReset = true;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "异口同声 时间结束事件1 出错：" + ex);
		}
	}

	// Xử lý timer 2 của workflow 异口同声 theo trạng thái nghiệp vụ hiện hữu.
	public void HandleSameVoiceTimer2(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异口同声时间结束事件2");
		}
		try
		{
			int num = (int)dateTime_1.Subtract(DateTime.Now).TotalSeconds;
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.异口同声提示信息发送(World.NoiDungNguoiChoiMayMan);
			}
			if (num <= 0)
			{
				timer_1.Enabled = false;
				timer_1.Close();
				timer_1.Dispose();
				World.BroadcastSystemNotice("异口同声活动结束，请关注下次公告开启！！", 6, "公告");
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "异口同声 时间结束事件2 出错：" + ex);
		}
	}

	// Chinese wrapper tương thích cho timer 1.
	public void 时间结束事件1(object source, ElapsedEventArgs e) => HandleSameVoiceTimer1(source, e);
	// Chinese wrapper tương thích cho timer 2.
	public void 时间结束事件2(object source, ElapsedEventArgs e) => HandleSameVoiceTimer2(source, e);
}
