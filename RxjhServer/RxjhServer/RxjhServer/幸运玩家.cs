using System;
using System.Collections.Generic;
using System.Timers;

namespace xxjhServer;

public class 幸运玩家 : IDisposable
{
	private DateTime dateTime_0;

	private System.Timers.Timer timer_0;

	private System.Timers.Timer timer_1;

	private System.Timers.Timer timer_2;

	public 幸运玩家()
	{
		dateTime_0 = DateTime.Now.AddMinutes(2.0);
		timer_0 = new System.Timers.Timer(10000.0);
		timer_0.Elapsed += HandleLuckyPlayerCountdown;
		timer_0.Enabled = true;
		timer_0.AutoReset = true;
		HandleLuckyPlayerCountdown(null, null);
		timer_1 = new System.Timers.Timer(90000.0);
		timer_1.Elapsed += StartLuckyPlayerEvent;
		timer_1.Enabled = true;
	}

	public void Dispose()
	{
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
		if (timer_2 != null)
		{
			timer_2.Enabled = false;
			timer_2.Close();
			timer_2.Dispose();
		}
		World.开启幸运玩家 = null;
		Form1.WriteLine(22, "Kết thúc sự kiện Người Chơi May Mắn");
	}

	// Phát thời gian đếm ngược trước khi bắt đầu sự kiện Người Chơi May Mắn.
	public void HandleLuckyPlayerCountdown(object sender, ElapsedEventArgs e)
	{
		try
		{
			int num = (int)dateTime_0.Subtract(DateTime.Now).TotalSeconds;
			if (num == 0)
			{
				return;
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendOtherActivityCountdown(num);
				value.ThongBaoHeThong("Còn lại đến khi mở thưởng may mắn: " + num + " Giây. Xin chú ý!!", 10, "Hệ Thống");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "Sự kiện kết thúc thời gian thưởng may mắn 1 gặp lỗi: " + ex);
		}
	}

	// Chuyển sự kiện Người Chơi May Mắn sang giai đoạn trao thưởng.
	public void StartLuckyPlayerEvent(object sender, ElapsedEventArgs e)
	{
		timer_0.Enabled = false;
		timer_0.Close();
		timer_0.Dispose();
		timer_1.Enabled = false;
		timer_1.Close();
		timer_1.Dispose();
		timer_2 = new System.Timers.Timer(30000.0);
		timer_2.Elapsed += CompleteLuckyPlayerEvent;
		timer_2.Enabled = true;
		List<MonSterClss> list = new List<MonSterClss>();
		try
		{
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.ThongBaoHeThong("Thưởng may mắn bắt đầu sau 30 giây, xem bạn có phải là Người Chơi May Mắn không?", 3, "Hệ Thống");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "Sự kiện kết thúc thời gian thưởng may mắn 1 lỗi:" + ex);
		}
	}

	// Chọn người chơi và trao phần thưởng khi sự kiện kết thúc.
	public void CompleteLuckyPlayerEvent(object sender, ElapsedEventArgs e)
	{
		timer_2.Enabled = false;
		timer_2.Close();
		timer_2.Dispose();
		try
		{
			List<Players> list = new List<Players>();
			foreach (Players value in World.allConnectedChars.Values)
			{
				list.Add(value);
			}
			Players players = list[new Random().Next(0, World.allConnectedChars.Count)];
			string[] array = World.幸运奖奖励.Split(';');
			string[] array2 = World.幸运奖奖励单件物品.Split(';');
			int num = players.GetInventoryEmptySlot(players);
			players.AuditGoldData(int.Parse(array[0]), 1, "Lucky");
			if (num != -1)
			{
				players.AddItemWithAttributes(int.Parse(array2[0]), num, int.Parse(array2[1]), int.Parse(array2[2]), int.Parse(array2[3]), int.Parse(array2[4]), int.Parse(array2[5]), int.Parse(array2[6]), int.Parse(array2[7]), int.Parse(array2[8]), int.Parse(array2[9]), int.Parse(array2[10]), int.Parse(array2[11]));
			}
			else
			{
				players.ThongBaoHeThong("Bạn đã được hệ thống chọn ngẫu nhiên, trở thành Người Chơi May Mắn hôm nay!", 22, "May Mắn");
				players.ThongBaoHeThong("Hệ thống tặng bạn Cash:" + Convert.ToInt32(array[0]), 22, "May Mắn");
				players.ThongBaoHeThong("Hệ thống tặng bạn Võ Huân:" + Convert.ToInt32(array[1]), 22, "May Mắn");
			}
			players.LuuDuLieuNhanVat();
			Dispose();
			World.GuiThongBaoDacBiet(string.Concat("Chúc mừng người chơi: [", players.UserName, "] Trở thành", DateTime.Now, " Người chơi may mắn."), 6, "Thông Báo");
		}
		catch
		{
		}
	}

	// wrapper tương thích cho callback đếm ngược may mắn legacy.
	// wrapper tương thích: phát đếm ngược giải thưởng người may mắn.
	public void 发送幸运奖开始时间公告(object timerSource, ElapsedEventArgs timerEvent) => HandleLuckyPlayerCountdown(timerSource, timerEvent);
	// wrapper tương thích cho callback bắt đầu may mắn legacy.
	// wrapper tương thích: bắt đầu sự kiện người chơi may mắn.
	public void 幸运奖开始(object timerSource, ElapsedEventArgs timerEvent) => StartLuckyPlayerEvent(timerSource, timerEvent);
	// wrapper tương thích cho callback kết thúc may mắn legacy.
	// wrapper tương thích: hoàn tất sự kiện người chơi may mắn.
	public void 幸运奖战结束(object timerSource, ElapsedEventArgs timerEvent) => CompleteLuckyPlayerEvent(timerSource, timerEvent);
}
