using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Timers;

namespace xxjhServer;

public class 冰宫内城副本 : IDisposable
{
	// wrapper tương thích cho timer Băng Cung 1.
	public void 时间结束事件1(object source, ElapsedEventArgs e) => HandleIcePalaceTimer1(source, e);
	// wrapper tương thích cho timer Băng Cung 2.
	public void 时间结束事件2(object source, ElapsedEventArgs e) => HandleIcePalaceTimer2(source, e);
	private readonly System.Timers.Timer _icePreparationTimer;

	private System.Timers.Timer _iceCompletionTimer;

	private readonly DateTime _preparationDeadline;

	private int _preparationCountdownSeconds = 0;

	public DateTime bossgcsj;

	private int _completionCountdownSeconds = 0;

	private readonly ConcurrentDictionary<int, NpcClass> instanceMonsters;

	private readonly 组队Class participatingParty;

	public 冰宫内城副本(组队Class 组队)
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
				value.SendSystemMessage("冰宫内城副本申请成功,一分钟后将被传送到冰宫内城");
			}
			instanceMonsters = new ConcurrentDictionary<int, NpcClass>();
			instanceMonsters.Clear();
			World.冰宫内城副怪是否死亡 = 0;
			_preparationDeadline = DateTime.Now.AddMinutes(1.0);
			_icePreparationTimer = new System.Timers.Timer(20000.0);
			_icePreparationTimer.Elapsed += HandleIcePalaceTimer1;
			_icePreparationTimer.Enabled = true;
			_icePreparationTimer.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "冰宫内城副本出错1：" + ex);
		}
	}

	// Xử lý timer mở đầu của phụ bản Băng Cung nội thành.
	// Điều phối giai đoạn khởi động phụ bản cung băng nội thành.
	// Nghiệp vụ: xử lý mốc timer đầu tiên của phó bản băng cung nội thành.
	public void HandleIcePalaceTimer1(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "冰宫内城副本出错2");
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
			_icePreparationTimer.Enabled = false;
			_icePreparationTimer.Close();
			_icePreparationTimer.Dispose();
			foreach (Players value2 in participatingParty.组队列表.Values)
			{
				if (value2.HoiPhucTheLuc >= 20)
				{
					value2.HoiPhucTheLuc -= 20;
					value2.MoveCharacter(-1f, 181f, 15f, 5201);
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
				foreach (冰宫内城怪物 item in World.冰宫内城怪物列表)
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
				Form1.WriteLine(1, "冰宫内城副本出错3：" + ex);
			}
			bossgcsj = DateTime.Now.AddMinutes(30.0);
			_iceCompletionTimer = new System.Timers.Timer(30000.0);
			_iceCompletionTimer.Elapsed += HandleIcePalaceTimer2;
			_iceCompletionTimer.Enabled = true;
			_iceCompletionTimer.AutoReset = true;
		}
		catch
		{
			Form1.WriteLine(22, "队伍被解散冰宫内城副本结束-1");
			Dispose();
		}
	}

	// Xử lý timer kết thúc của phụ bản Băng Cung nội thành.
	// Kết thúc phụ bản cung băng và xử lý dọn quái, phần thưởng.
	// Nghiệp vụ: xử lý mốc timer thứ hai của phó bản băng cung nội thành.
	public void HandleIcePalaceTimer2(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "冰宫内城副本出错4");
		}
		try
		{
			int num = (_completionCountdownSeconds = (int)bossgcsj.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in participatingParty.组队列表.Values)
			{
				if (value.NhanVatToaDo_BanDo == 5201)
				{
					value.SendOtherActivityCountdown(_completionCountdownSeconds);
				}
			}
			if (_completionCountdownSeconds <= 0)
			{
				_iceCompletionTimer.Enabled = false;
				_iceCompletionTimer.Close();
				_iceCompletionTimer.Dispose();
				Dispose();
			}
		}
		catch
		{
			Form1.WriteLine(22, "队伍被解散冰宫内城副本结束-2");
			Dispose();
		}
	}

	public void Dispose()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "冰宫内城副本出错6");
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
		if (_icePreparationTimer != null)
		{
			_icePreparationTimer.Enabled = false;
			_icePreparationTimer.Close();
			_icePreparationTimer.Dispose();
		}
		if (_iceCompletionTimer != null)
		{
			_iceCompletionTimer.Enabled = false;
			_iceCompletionTimer.Close();
			_iceCompletionTimer.Dispose();
		}
		foreach (Players value2 in World.allConnectedChars.Values)
		{
			if (value2.NhanVatToaDo_BanDo == 5201)
			{
					value2.MoveCharacter(-1979f, 2133f, 15f, 5001);
					value2.SendOtherActivityCountdown(5);
			}
		}
		World.BroadcastSystemNotice("冰宫内城副本已结束.其他队伍可以继续参加！", 6, "公告");
		World.冰宫内城副本 = null;
		World.冰宫内城副怪是否死亡 = 0;
		Form1.WriteLine(22, "冰宫内城组队副本活动结束");
	}
}
