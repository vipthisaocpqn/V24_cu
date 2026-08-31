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
	private System.Timers.Timer countdownTimer;

	private System.Timers.Timer eventEndTimer;

	private DateTime eventDeadline;

	private DateTime eventStartTime;

	private ConcurrentDictionary<int, NpcClass> siegeNpcs;

	private int eventState;

	public boss攻城()
	{
		siegeNpcs = new ConcurrentDictionary<int, NpcClass>();
		siegeNpcs.Clear();
		eventDeadline = DateTime.Now.AddMinutes(World.BOSS攻城倒计时);
		countdownTimer = new System.Timers.Timer(60000.0);
		countdownTimer.Elapsed += BroadcastBossSiegeCountdown;
		countdownTimer.Enabled = true;
		countdownTimer.AutoReset = true;
		BroadcastBossSiegeCountdown(null, null);
	}

	// Phát đếm ngược và khởi động sự kiện công thành BOSS.
	public void BroadcastBossSiegeCountdown(object sender, ElapsedEventArgs e)
	{
		try
		{
			int num = (int)eventDeadline.Subtract(DateTime.Now).TotalSeconds;
			if (num > 0)
			{
				foreach (Players value in World.allConnectedChars.Values)
				{
					value.SendOtherActivityCountdown(num);
					value.SendSystemMessage("离BOSS大军入侵[" + 坐标Class.GetMapName(World.BOSS攻城地图编号) + "]还剩下" + num / 60 + "分钟.请各位大侠做好迎战准备", 6, "公告");
				}
				return;
			}
			countdownTimer.Enabled = false;
			countdownTimer.Close();
			countdownTimer.Dispose();
			eventStartTime = DateTime.Now.AddMinutes(World.BOSS攻城时间);
			eventEndTimer = new System.Timers.Timer(60000.0);
		eventEndTimer.Elapsed += EndBossSiegeEvent;
			eventEndTimer.Enabled = true;
			try
			{
				foreach (攻城怪物 item in World.攻城怪物列表)
				{
					NpcClass npcClass = World.AddBossEveNpc(item.FLD_PID, item.FLD_X, item.FLD_Y, item.FLD_MID);
					if (npcClass != null && !siegeNpcs.ContainsKey(npcClass.FLD_INDEX))
					{
						siegeNpcs.TryAdd(npcClass.FLD_INDEX, npcClass);
					}
					eventState = item.FLD_MID;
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
			int num2 = (int)eventStartTime.Subtract(DateTime.Now).TotalSeconds;
			if (num2 > 0)
			{
				foreach (NpcClass value in siegeNpcs.Values)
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
			eventEndTimer.Enabled = false;
			eventEndTimer.Close();
			eventEndTimer.Dispose();
			foreach (NpcClass value3 in siegeNpcs.Values)
			{
				if (!value3.NPC死亡)
				{
					num++;
				}
			}
			if (num > 0)
			{
				World.BroadcastSystemNotice("非常遗憾，怪物们已经占领[" + 坐标Class.GetMapName(eventState) + "]你们的安全正在受到威胁，请在下一次战斗中务必把可恶的怪物消灭掉", 6, "公告");
				Dispose();
			}
			else
			{
				World.BroadcastSystemNotice("[" + 坐标Class.GetMapName(eventState) + "]保卫战中获得胜利", 6, "公告");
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
			foreach (NpcClass value in siegeNpcs.Values)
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
			siegeNpcs.Clear();
			if (countdownTimer != null)
			{
				countdownTimer.Enabled = false;
				countdownTimer.Close();
				countdownTimer.Dispose();
			}
			if (eventEndTimer != null)
			{
				eventEndTimer.Enabled = false;
				eventEndTimer.Close();
				eventEndTimer.Dispose();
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
