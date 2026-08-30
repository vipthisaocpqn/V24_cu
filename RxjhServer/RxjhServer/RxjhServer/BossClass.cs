using System;
using System.Timers;

namespace xxjhServer;

public class BossClass : IDisposable
{
	private System.Timers.Timer _nanlinCountdownTimer;

	private System.Timers.Timer _nanlinStartTimer;

	private System.Timers.Timer _nanlinEndTimer;

	private DateTime _nanlinDeadline;

	private float x = 0f;

	private float y = 0f;

	public BossClass()
	{
		_nanlinDeadline = DateTime.Now.AddMinutes(5.0);
		_nanlinCountdownTimer = new System.Timers.Timer(60000.0);
		_nanlinCountdownTimer.Elapsed += BroadcastNanlinZhongliCountdown;
		_nanlinCountdownTimer.Enabled = true;
		_nanlinCountdownTimer.AutoReset = true;
		BroadcastNanlinZhongliCountdown(null, null);
		_nanlinStartTimer = new System.Timers.Timer(300000.0);
		_nanlinStartTimer.Elapsed += StartNanlinZhongliEvent;
		_nanlinStartTimer.Enabled = true;
	}

	// Phát thông báo đếm ngược trước khi sự kiện Nam Lâm Chung Ly bắt đầu.
	public void BroadcastNanlinZhongliCountdown(object y1, ElapsedEventArgs y2)
	{
		try
		{
			int num = (int)_nanlinDeadline.Subtract(DateTime.Now).TotalSeconds;
			if (num == 0 || num <= 60)
			{
				return;
			}
			string[] array = World.南林钟离一参数.Split(';');
			try
			{
				if (World.MonSter.TryGetValue(int.Parse(array[0]), out var value))
				{
					World.BroadcastSystemNotice(num / 60 + " Sau … phuìt, taòi…" + World.IDMayChu + " bản đồ : " + 坐标Class.getmapname(int.Parse(array[1])) + "SeÞ laÌm mõìi" + value.Name + "BOSS", 6, "Thông baìo");
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "南林钟离 时间结束事件1 出错：" + ex);
			}
		}
		catch (Exception ex2)
		{
			Form1.WriteLine(1, "南林钟离 时间结束事件1 出错：" + ex2);
		}
	}

	// Khởi tạo boss và trạng thái chiến đấu của sự kiện Nam Lâm Chung Ly.
	public void StartNanlinZhongliEvent(object y1, ElapsedEventArgs y2)
	{
		_nanlinCountdownTimer.Enabled = false;
		_nanlinCountdownTimer.Close();
		_nanlinCountdownTimer.Dispose();
		_nanlinStartTimer.Enabled = false;
		_nanlinStartTimer.Close();
		_nanlinStartTimer.Dispose();
		_nanlinEndTimer = new System.Timers.Timer((double)World.南林钟离总时间 * 60000.0);
		_nanlinEndTimer.Elapsed += EndNanlinZhongliEvent;
		_nanlinEndTimer.Enabled = true;
		switch (xNG.Next(1, 24))
		{
		case 1:
			x = -1885f;
			y = -105f;
			break;
		case 2:
			x = -1705f;
			y = -431f;
			break;
		case 3:
			x = -1785f;
			y = -1142f;
			break;
		case 4:
			x = -2109f;
			y = -1609f;
			break;
		case 5:
			x = -1536f;
			y = -2005f;
			break;
		case 6:
			x = -863f;
			y = -1498f;
			break;
		case 7:
			x = 836f;
			y = -1717f;
			break;
		case 8:
			x = 1613f;
			y = -1567f;
			break;
		case 9:
			x = 2272f;
			y = -2128f;
			break;
		case 10:
			x = 1456f;
			y = -176f;
			break;
		case 11:
			x = 2032f;
			y = -112f;
			break;
		case 12:
			x = 1408f;
			y = 208f;
			break;
		case 13:
			x = 1984f;
			y = 1184f;
			break;
		case 14:
			x = 1232f;
			y = 1328f;
			break;
		case 15:
			x = 1008f;
			y = 1536f;
			break;
		case 16:
			x = 752f;
			y = 1504f;
			break;
		case 17:
			x = 320f;
			y = 1936f;
			break;
		case 18:
			x = 80f;
			y = 1856f;
			break;
		case 19:
			x = -560f;
			y = 1856f;
			break;
		case 20:
			x = -1120f;
			y = 992f;
			break;
		case 21:
			x = -2288f;
			y = 2020f;
			break;
		case 22:
			x = -2160f;
			y = 1600f;
			break;
		case 23:
			x = -1840f;
			y = 912f;
			break;
		}
		string[] array = World.南林钟离一参数.Split(';');
		World.AddBossEveNpc(int.Parse(array[0]), x, y, int.Parse(array[1]));
		try
		{
			if (World.MonSter.TryGetValue(int.Parse(array[0]), out var value))
			{
				World.BroadcastSystemNotice("现在" + 坐标Class.getmapname(int.Parse(array[1])) + "出现偷灵宠（蛋）的" + value.Name + "，去南林寻找钟离吧。", 6, "公告");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "南林钟离 时间结束事件1 出错：" + ex);
		}
	}

	// Kết thúc timer và giải phóng tài nguyên sự kiện Nam Lâm Chung Ly.
	public void EndNanlinZhongliEvent(object y1, ElapsedEventArgs y2)
	{
		_nanlinEndTimer.Enabled = false;
		_nanlinEndTimer.Close();
		_nanlinEndTimer.Dispose();
		Dispose();
	}

	public void Dispose()
	{
		if (_nanlinCountdownTimer != null)
		{
			_nanlinCountdownTimer.Enabled = false;
			_nanlinCountdownTimer.Close();
			_nanlinCountdownTimer.Dispose();
		}
		if (_nanlinStartTimer != null)
		{
			_nanlinStartTimer.Enabled = false;
			_nanlinStartTimer.Close();
			_nanlinStartTimer.Dispose();
		}
		if (_nanlinEndTimer != null)
		{
			_nanlinEndTimer.Enabled = false;
			_nanlinEndTimer.Close();
			_nanlinEndTimer.Dispose();
		}
		World.南林钟离 = null;
	}

	// wrapper tương thích cho callback đếm ngược Nam Lâm Chung Ly.
	// wrapper tương thích cho callback thông báo đếm ngược Nam Lâm Chung Ly legacy.
	// wrapper tương thích: phát đếm ngược sự kiện Nam Lâm Chung Ly.
	public void 发送距离南林钟离开始时间公告(object timerSource, ElapsedEventArgs timerEvent) => BroadcastNanlinZhongliCountdown(timerSource, timerEvent);
	// wrapper tương thích cho callback bắt đầu Nam Lâm Chung Ly.
	// wrapper tương thích cho callback bắt đầu sự kiện Nam Lâm Chung Ly legacy.
	// wrapper tương thích: bắt đầu sự kiện Nam Lâm Chung Ly.
	public void 南林钟离开始(object timerSource, ElapsedEventArgs timerEvent) => StartNanlinZhongliEvent(timerSource, timerEvent);
	// wrapper tương thích cho callback kết thúc Nam Lâm Chung Ly.
	// wrapper tương thích cho callback kết thúc sự kiện Nam Lâm Chung Ly legacy.
	// wrapper tương thích: kết thúc trận Nam Lâm Chung Ly.
	public void 南林钟离战结束(object timerSource, ElapsedEventArgs timerEvent) => EndNanlinZhongliEvent(timerSource, timerEvent);
}
