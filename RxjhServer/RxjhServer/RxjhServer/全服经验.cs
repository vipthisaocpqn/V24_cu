using System;
using System.Timers;

namespace xxjhServer;

public class 全服经验 : IDisposable
{
	private readonly DateTime dateTime_0;

	private int int_0;

	private readonly System.Timers.Timer timer_0;

	public 全服经验()
	{
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "全服双倍");
			}
			dateTime_0 = DateTime.Now.AddMinutes(World.ThoiGianKetThucThuongGapDoi);
			timer_0 = new System.Timers.Timer(600000.0);
			timer_0.Elapsed += HandleGlobalExperienceTimer;
			timer_0.Enabled = true;
			timer_0.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "全服双倍 出错：" + ex);
		}
	}

	public void Dispose()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "EventClass-Dispose");
		}
		if (timer_0 != null)
		{
			timer_0.Enabled = false;
			timer_0.Close();
			timer_0.Dispose();
		}
		World.开启全服经验 = null;
		Form1.WriteLine(22, "全服双倍活动结束");
	}

	// Nghiệp vụ: cập nhật thời gian hiệu lực kinh nghiệm toàn server.
	public void HandleGlobalExperienceTimer(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "EventClass_时间结束事件1");
		}
		try
		{
			int num = (int_0 = (int)dateTime_0.Subtract(DateTime.Now).TotalSeconds);
			string text = string.Format(World.NoiDungThongBaoThuongGapDoi, int_0 / 60);
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendSystemMessage(text ?? "", 10, "全服双倍活动");
			}
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				value2.SendSystemMessage("现在是" + World.HeSoKinhNghiemKhiThuongGapDoi + "倍经验时间！尽情的升级吧。", 10, "系统提示");
				value2.SendSystemMessage("现在是" + World.HeSoTiLeRotVatPhamKhiThuongGapDoi + "倍爆率时间！尽情的刷宝吧。", 10, "系统提示");
				value2.SendSystemMessage("现在是" + World.HeSoVoHuanKhiThuongGapDoi + "倍武勋时间！尽情的战斗吧。", 10, "系统提示");
			}
			if (int_0 <= 0)
			{
				timer_0.Enabled = false;
				timer_0.Close();
				timer_0.Dispose();
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "全服经验 时间结束事件1 出错：" + ex);
		}
	}

	// wrapper tương thích cho timer kinh nghiệm toàn server.
	public void 时间结束事件1(object sender, ElapsedEventArgs e) => HandleGlobalExperienceTimer(sender, e);
}
