using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Timers;

namespace xxjhServer;

public class 伏魔洞副本 : IDisposable
{
	private readonly System.Timers.Timer _fumoPreparationTimer;

	private System.Timers.Timer _fumoCompletionTimer;

	private readonly DateTime _preparationDeadline;

	private int _preparationCountdownSeconds = 0;

	public DateTime bossgcsj;

	private int _completionCountdownSeconds = 0;

	private readonly ConcurrentDictionary<int, NpcClass> instanceMonsters;

	private readonly 组队Class participatingParty;

	public 伏魔洞副本(组队Class 组队)
	{
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "EventClass-");
			}
			participatingParty = 组队;
			foreach (Players value in participatingParty.组队列表.Values)
			{
				value.SendSystemMessage("伏魔洞副本申请成功,一分钟后将被传送到伏魔洞1层");
			}
			instanceMonsters = new ConcurrentDictionary<int, NpcClass>();
			instanceMonsters.Clear();
			World.伏魔洞副怪是否死亡 = 0;
			_preparationDeadline = DateTime.Now.AddMinutes(1.0);
			_fumoPreparationTimer = new System.Timers.Timer(20000.0);
			_fumoPreparationTimer.Elapsed += HandleFumoPreparationTimer;
			_fumoPreparationTimer.Enabled = true;
			_fumoPreparationTimer.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "伏魔洞副本出错1：" + ex);
		}
	}

	// Nghiệp vụ: xử lý thời gian chuẩn bị của phó bản Phục Ma động.
	public void HandleFumoPreparationTimer(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "伏魔洞副本出错2");
		}
		try
		{
			int num = (_preparationCountdownSeconds = (int)_preparationDeadline.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in participatingParty.组队列表.Values)
			{
					value.SendOtherActivityCountdown(_preparationCountdownSeconds);
			}
			if (_preparationCountdownSeconds > 0)
			{
				return;
			}
			_fumoPreparationTimer.Enabled = false;
			_fumoPreparationTimer.Close();
			_fumoPreparationTimer.Dispose();
			foreach (Players value2 in participatingParty.组队列表.Values)
			{
				if (value2.HoiPhucTheLuc >= 20)
				{
					value2.HoiPhucTheLuc -= 20;
					value2.MoveCharacter(-100f, 397f, 15f, 21001);
					value2.LuuDuLieuNhanVat();
					value2.UpdateSkillsAndStatus();
				}
				else
				{
					value2.SendSystemMessage("精力不足20点,武剑刀/冰宫护卫/机关装置/每天可以恢复100点精力");
				}
			}
			try
			{
				foreach (伏魔洞怪物 item in World.伏魔洞怪物列表)
				{
					NpcClass npcClass = World.AddBossEveNpc(item.FLD_PID, item.FLD_X, item.FLD_Y, item.FLD_MID);
					if (npcClass != null && !instanceMonsters.ContainsKey(npcClass.FLD_INDEX))
					{
						instanceMonsters.TryAdd(npcClass.FLD_INDEX, npcClass);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "伏魔洞副本出错3：" + ex);
			}
			bossgcsj = DateTime.Now.AddMinutes(30.0);
			_fumoCompletionTimer = new System.Timers.Timer(30000.0);
			_fumoCompletionTimer.Elapsed += HandleFumoCompletionTimer;
			_fumoCompletionTimer.Enabled = true;
			_fumoCompletionTimer.AutoReset = true;
		}
		catch
		{
			Form1.WriteLine(22, "队伍被解散伏魔洞副本结束-1");
			Dispose();
		}
	}

	// Nghiệp vụ: xử lý thời gian kết thúc và dọn phó bản Phục Ma động.
	public void HandleFumoCompletionTimer(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "伏魔洞副本出错4");
		}
		try
		{
			int num = (_completionCountdownSeconds = (int)bossgcsj.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in participatingParty.组队列表.Values)
			{
				if (value.NhanVatToaDo_BanDo == 21001)
				{
					value.SendOtherActivityCountdown(_completionCountdownSeconds);
				}
			}
			if (_completionCountdownSeconds <= 0)
			{
				_fumoCompletionTimer.Enabled = false;
				_fumoCompletionTimer.Close();
				_fumoCompletionTimer.Dispose();
				Dispose();
			}
		}
		catch
		{
			Form1.WriteLine(22, "队伍被解散伏魔洞副本结束-2");
			Dispose();
		}
	}

	public void Dispose()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "伏魔洞副本出错6");
		}
		List<NpcClass> list = new List<NpcClass>();
		foreach (NpcClass value in instanceMonsters.Values)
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
		instanceMonsters.Clear();
		if (_fumoPreparationTimer != null)
		{
			_fumoPreparationTimer.Enabled = false;
			_fumoPreparationTimer.Close();
			_fumoPreparationTimer.Dispose();
		}
		if (_fumoCompletionTimer != null)
		{
			_fumoCompletionTimer.Enabled = false;
			_fumoCompletionTimer.Close();
			_fumoCompletionTimer.Dispose();
		}
		foreach (Players value2 in World.allConnectedChars.Values)
		{
			if (value2.NhanVatToaDo_BanDo == 21001)
			{
					value2.MoveCharacter(0f, 300f, 15f, 20001);
					value2.SendOtherActivityCountdown(5);
			}
		}
		World.BroadcastSystemNotice("伏魔洞副本已结束.其他队伍可以继续参加！", 6, "公告");
		World.伏魔洞副本 = null;
		World.伏魔洞副怪是否死亡 = 0;
		Form1.WriteLine(22, "伏魔洞组队副本活动结束");
	}

	// wrapper tương thích cho timer chuẩn bị Phục Ma động.
	public void 时间结束事件1(object source, ElapsedEventArgs e) => HandleFumoPreparationTimer(source, e);
	// wrapper tương thích cho timer kết thúc Phục Ma động.
	public void 时间结束事件2(object source, ElapsedEventArgs e) => HandleFumoCompletionTimer(source, e);
}
