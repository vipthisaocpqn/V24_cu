using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Timers;

namespace xxjhServer;

public class boss攻城 : IDisposable
{
	// wrapper tương thích cho đếm ngược công thành BOSS.
	// wrapper tương thích: phát cảnh báo đếm ngược công thành Boss.
	public void 发送BOSS攻城快开始公告(object timerSource, ElapsedEventArgs timerEvent) => BroadcastBossSiegeCountdown(timerSource, timerEvent);
	// wrapper tương thích cho kết thúc công thành BOSS.
	// wrapper tương thích: kết thúc sự kiện công thành Boss.
	public void BOSS战攻城结束(object timerSource, ElapsedEventArgs timerEvent) => EndBossSiegeEvent(timerSource, timerEvent);
	private System.Timers.Timer timer_0;

	private System.Timers.Timer timer_1;

	private DateTime dateTime_0;

	private DateTime iqOqpBruKS;

	private ConcurrentDictionary<int, NpcClass> dictionary_0;

	private int int_0;

	public boss攻城()
	{
		dictionary_0 = new ConcurrentDictionary<int, NpcClass>();
		dictionary_0.Clear();
		dateTime_0 = DateTime.Now.AddMinutes(World.BOSS攻城倒计时);
		timer_0 = new System.Timers.Timer(60000.0);
		timer_0.Elapsed += BroadcastBossSiegeCountdown;
		timer_0.Enabled = true;
		timer_0.AutoReset = true;
		BroadcastBossSiegeCountdown(null, null);
	}

	// Phát đếm ngược và khởi động sự kiện công thành BOSS.
	public void BroadcastBossSiegeCountdown(object sender, ElapsedEventArgs e)
	{
		try
		{
			int num = (int)dateTime_0.Subtract(DateTime.Now).TotalSeconds;
			if (num > 0)
			{
				foreach (Players value in World.allConnectedChars.Values)
				{
					value.SendOtherActivityCountdown(num);
					value.SendSystemMessage("离BOSS大军入侵[" + 坐标Class.GetMapName(World.BOSS攻城地图编号) + "]还剩下" + num / 60 + "分钟.请各位大侠做好迎战准备", 6, "公告");
				}
				return;
			}
			timer_0.Enabled = false;
			timer_0.Close();
			timer_0.Dispose();
			iqOqpBruKS = DateTime.Now.AddMinutes(World.BOSS攻城时间);
			timer_1 = new System.Timers.Timer(60000.0);
		timer_1.Elapsed += EndBossSiegeEvent;
			timer_1.Enabled = true;
			try
			{
				foreach (攻城怪物 item in World.攻城怪物列表)
				{
					NpcClass npcClass = World.AddBossEveNpc(item.FLD_PID, item.FLD_X, item.FLD_Y, item.FLD_MID);
					if (npcClass != null && !dictionary_0.ContainsKey(npcClass.FLD_INDEX))
					{
						dictionary_0.TryAdd(npcClass.FLD_INDEX, npcClass);
					}
					int_0 = item.FLD_MID;
				}
				World.BroadcastSystemNotice("BOSS攻城开始。大家有" + World.BOSS攻城时间 + "分钟的时间来清理BOSS", 6, "公告");
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "BOSS攻城战 时间结束事件1 出错：" + ex);
			}
		}
		catch (Exception ex2)
		{
			Form1.WriteLine(1, "BOSS攻城战 时间结束事件1 出错：" + ex2);
		}
	}

	// Kết thúc sự kiện công thành BOSS và giải phóng timer.
	public void EndBossSiegeEvent(object sender, ElapsedEventArgs e)
	{
		try
		{
			int num = 0;
			int num2 = (int)iqOqpBruKS.Subtract(DateTime.Now).TotalSeconds;
			if (num2 > 0)
			{
				foreach (NpcClass value in dictionary_0.Values)
				{
					if (!value.NPC死亡)
					{
						num++;
					}
				}
				if (num <= 0)
				{
					return;
				}
				{
					foreach (Players value2 in World.allConnectedChars.Values)
					{
						value2.SendOtherActivityCountdown(num2);
						value2.SendSystemMessage("怪物们的攻势异常凶猛,各位侠士加油!再坚持" + num2 / 60 + "分钟!", 6, "公告");
					}
					return;
				}
			}
			timer_1.Enabled = false;
			timer_1.Close();
			timer_1.Dispose();
			foreach (NpcClass value3 in dictionary_0.Values)
			{
				if (!value3.NPC死亡)
				{
					num++;
				}
			}
			if (num > 0)
			{
				World.BroadcastSystemNotice("非常遗憾，怪物们已经占领[" + 坐标Class.GetMapName(int_0) + "]你们的安全正在受到威胁，请在下一次战斗中务必把可恶的怪物消灭掉", 6, "公告");
				Dispose();
			}
			else
			{
				World.BroadcastSystemNotice("[" + 坐标Class.GetMapName(int_0) + "]保卫战中获得胜利", 6, "公告");
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "计算BOSS攻城的怪物所剩数量出错：" + ex);
		}
	}

	public void Dispose()
	{
		try
		{
			List<NpcClass> list = new List<NpcClass>();
			foreach (NpcClass value in dictionary_0.Values)
			{
				list.Add(value);
			}
			if (list != null)
			{
				foreach (NpcClass item in list)
				{
					item.BroadcastInstantDeathData();
				}
				list.Clear();
			}
			dictionary_0.Clear();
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
			World.boss攻城 = null;
			Form1.WriteLine(22, "BOSS攻城活动结束");
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "BOSS攻城结束出错:" + ex.Message);
		}
	}
}
