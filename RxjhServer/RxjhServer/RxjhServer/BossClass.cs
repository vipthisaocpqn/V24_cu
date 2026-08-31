using System;
using System.Timers;

namespace xxjhServer;

public class BossClass : IDisposable
{
	private System.Timers.Timer nanlinCountdownTimer;

	private System.Timers.Timer nanlinStartTimer;

	private System.Timers.Timer nanlinEndTimer;

	private DateTime nanlinDeadline;

	private float bossSpawnX = 0f;

	private float bossSpawnY = 0f;

	public BossClass()
	{
		nanlinDeadline = DateTime.Now.AddMinutes(5.0);
		nanlinCountdownTimer = new System.Timers.Timer(60000.0);
		nanlinCountdownTimer.Elapsed += BroadcastNanlinZhongliCountdown;
		nanlinCountdownTimer.Enabled = true;
		nanlinCountdownTimer.AutoReset = true;
		BroadcastNanlinZhongliCountdown(null, null);
		nanlinStartTimer = new System.Timers.Timer(300000.0);
		nanlinStartTimer.Elapsed += StartNanlinZhongliEvent;
		nanlinStartTimer.Enabled = true;
	}

	// Phát thông báo đếm ngược trước khi sự kiện Nam Lâm Chung Ly bắt đầu.
	public void BroadcastNanlinZhongliCountdown(object y1, ElapsedEventArgs y2)
	{
		try
		{
			int num = (int)nanlinDeadline.Subtract(DateTime.Now).TotalSeconds;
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
		nanlinCountdownTimer.Enabled = false;
		nanlinCountdownTimer.Close();
		nanlinCountdownTimer.Dispose();
		nanlinStartTimer.Enabled = false;
		nanlinStartTimer.Close();
		nanlinStartTimer.Dispose();
		nanlinEndTimer = new System.Timers.Timer((double)World.南林钟离总时间 * 60000.0);
		nanlinEndTimer.Elapsed += EndNanlinZhongliEvent;
		nanlinEndTimer.Enabled = true;
		switch (xNG.Next(1, 24))
		{
		case 1:
			bossSpawnX = -1885f;
			bossSpawnY = -105f;
			break;
		case 2:
			bossSpawnX = -1705f;
			bossSpawnY = -431f;
			break;
		case 3:
			bossSpawnX = -1785f;
			bossSpawnY = -1142f;
			break;
		case 4:
			bossSpawnX = -2109f;
			bossSpawnY = -1609f;
			break;
		case 5:
			bossSpawnX = -1536f;
			bossSpawnY = -2005f;
			break;
		case 6:
			bossSpawnX = -863f;
			bossSpawnY = -1498f;
			break;
		case 7:
			bossSpawnX = 836f;
			bossSpawnY = -1717f;
			break;
		case 8:
			bossSpawnX = 1613f;
			bossSpawnY = -1567f;
			break;
		case 9:
			bossSpawnX = 2272f;
			bossSpawnY = -2128f;
			break;
		case 10:
			bossSpawnX = 1456f;
			bossSpawnY = -176f;
			break;
		case 11:
			bossSpawnX = 2032f;
			bossSpawnY = -112f;
			break;
		case 12:
			bossSpawnX = 1408f;
			bossSpawnY = 208f;
			break;
		case 13:
			bossSpawnX = 1984f;
			bossSpawnY = 1184f;
			break;
		case 14:
			bossSpawnX = 1232f;
			bossSpawnY = 1328f;
			break;
		case 15:
			bossSpawnX = 1008f;
			bossSpawnY = 1536f;
			break;
		case 16:
			bossSpawnX = 752f;
			bossSpawnY = 1504f;
			break;
		case 17:
			bossSpawnX = 320f;
			bossSpawnY = 1936f;
			break;
		case 18:
			bossSpawnX = 80f;
			bossSpawnY = 1856f;
			break;
		case 19:
			bossSpawnX = -560f;
			bossSpawnY = 1856f;
			break;
		case 20:
			bossSpawnX = -1120f;
			bossSpawnY = 992f;
			break;
		case 21:
			bossSpawnX = -2288f;
			bossSpawnY = 2020f;
			break;
		case 22:
			bossSpawnX = -2160f;
			bossSpawnY = 1600f;
			break;
		case 23:
			bossSpawnX = -1840f;
			bossSpawnY = 912f;
			break;
		}
		string[] array = World.南林钟离一参数.Split(';');
		World.AddBossEveNpc(int.Parse(array[0]), bossSpawnX, bossSpawnY, int.Parse(array[1]));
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
		nanlinEndTimer.Enabled = false;
		nanlinEndTimer.Close();
		nanlinEndTimer.Dispose();
		Dispose();
	}

	public void Dispose()
	{
		if (nanlinCountdownTimer != null)
		{
			nanlinCountdownTimer.Enabled = false;
			nanlinCountdownTimer.Close();
			nanlinCountdownTimer.Dispose();
		}
		if (nanlinStartTimer != null)
		{
			nanlinStartTimer.Enabled = false;
			nanlinStartTimer.Close();
			nanlinStartTimer.Dispose();
		}
		if (nanlinEndTimer != null)
		{
			nanlinEndTimer.Enabled = false;
			nanlinEndTimer.Close();
			nanlinEndTimer.Dispose();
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
