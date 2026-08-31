using System;
using System.Collections.Generic;
using System.Data;
using System.Timers;
using xxjhServer.DbClss;

namespace xxjhServer;

public class EventClass : IDisposable
{
	// wrapper tương thích cho loại người chơi điểm thấp trong chiến tranh thế lực.
	public void 势力战踢人(int score) => RemoveLowScoreFactionWarPlayers(score);
	private readonly DateTime _preparationDeadline;

	private DateTime _battleStartDeadline;

	// Nghiệp vụ: lưu thời điểm kết thúc giai đoạn chiến tranh thế lực.
	public DateTime FactionWarActiveEndTime;

	// Nghiệp vụ: lưu trạng thái thắng/thua của chiến tranh thế lực.
	public int FactionWarResultState;

	// Nghiệp vụ: thời điểm kết thúc sự kiện chiến tranh thế lực đang chạy.
	public DateTime FactionWarEndTime { get => FactionWarActiveEndTime; set => FactionWarActiveEndTime = value; }
	// Nghiệp vụ: trạng thái thắng của phe trong sự kiện chiến tranh thế lực.
	public int FactionWarVictoryState { get => FactionWarResultState; set => FactionWarResultState = value; }

	// wrapper tương thích cho thời điểm kết thúc chiến tranh thế lực legacy.
	public DateTime 势力战进行中结束时间 { get => FactionWarActiveEndTime; set => FactionWarActiveEndTime = value; }
	// wrapper tương thích cho kết quả chiến tranh thế lực legacy.
	public int 势力战胜利状态 { get => FactionWarResultState; set => FactionWarResultState = value; }

	private System.Timers.Timer _factionTimer0;

	private System.Timers.Timer _factionTimer1;

	private System.Timers.Timer _factionTimer2;

	private System.Timers.Timer _factionTimer3;

	private System.Timers.Timer _factionTimer4;

	private List<NpcClass> _eventNpcs;

	public EventClass()
	{
		_eventNpcs = new List<NpcClass>();
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "EventClass-");
			}
			World.势力战正派申请人数 = 0;
			World.势力战正派参战人数 = 0;
			World.势力战正分数 = 0;
			World.势力战邪派申请人数 = 0;
			World.势力战邪派参战人数 = 0;
			World.势力战邪分数 = 0;
			World.申请势力人物列表.Clear();
			World.EventTop.Clear();
			World.势力战进程 = 1;
			if (World.PhatThongBaoTheLucChienSangMayChuKhac == 1)
			{
				if (World.IDMayChu == 1)
				{
					string text = World.ThoiGianChuanBiTheLucChien + "分钟后将在银币广场,开启" + World.势力战参加最低转职 + "～" + World.势力战参加最高转职 + "转势力战.请要参加的玩家前往银币广场参加";
					World.conn.SendText("全线公告|" + 3 + "|" + text + "|势力战");
				}
				else
				{
					string text2 = World.ThoiGianChuanBiTheLucChien + "分钟后将在" + World.IDNhomMayChu + "线,开启" + World.势力战参加最低转职 + "～" + World.势力战参加最高转职 + "转势力战.请要参加的玩家前往" + World.IDNhomMayChu + "线参加";
					World.conn.SendText("全线公告|" + 3 + "|" + text2 + "|势力战");
				}
			}
			_preparationDeadline = DateTime.Now.AddMinutes(World.ThoiGianChuanBiTheLucChien);
			_factionTimer0 = new System.Timers.Timer(10000.0);
			_factionTimer0.Elapsed += EndFactionWarTimer0;
			_factionTimer0.Enabled = true;
			_factionTimer0.AutoReset = true;
			FactionWarResultState = 0;
			EndFactionWarTimer0(null, null);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "势力战 EventClass 出错：" + ex);
		}
	}

	// Xử lý chu kỳ timer 0 của hệ thống chiến tranh thế lực.
	public void EndFactionWarTimer0(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "EventClass_时间结束事件1");
		}
		try
		{
			int num = (int)_preparationDeadline.Subtract(DateTime.Now).TotalSeconds;
			if (num > 0)
			{
				if (World.PhatThongBaoTheLucChienSangMayChuKhac == 1)
				{
					if (World.IDMayChu == 1)
					{
						string text = num + "秒后将在银币广场,开启" + World.势力战参加最低转职 + "～" + World.势力战参加最高转职 + "转势力战.请要参加的玩家前往银币广场参加";
						World.conn.SendText("全线提示|" + int.Parse(World.MauThongBaoxoiDoMoHopVaGietNguoi[3]) + "|" + text + "|" + World.IDMayChu);
					}
					else
					{
						string text2 = num + "秒后将在" + World.IDNhomMayChu + "线,开启" + World.势力战参加最低转职 + "～" + World.势力战参加最高转职 + "转势力战.请要参加的玩家前往" + World.IDNhomMayChu + "线参加";
						World.conn.SendText("全线提示|" + int.Parse(World.MauThongBaoxoiDoMoHopVaGietNguoi[3]) + "|" + text2 + "|" + World.IDMayChu);
					}
				}
				{
					foreach (Players value in World.allConnectedChars.Values)
					{
						if (!World.申请势力人物列表.ContainsKey(value.UserName))
						{
							if (value.Player_Job_leve >= World.势力战参加最低转职 && value.Player_Job_leve <= World.势力战参加最高转职 && value.CoTuChoiTLCHayKhong != 1 && !value.Client.IsOfflineTraining && !value.Client.IsBot && !value.Client.IsCloudTraining)
							{
								势力战系统.SendFactionWarFiveMinuteNotice(value);
								if (num / 60 != 0)
								{
									value.SendSystemMessage("离势力大战开始及参加申请还剩下" + num / 60 + "分钟。请点此报名");
								}
								else
								{
									value.SendSystemMessage("势力大战离开始不足一分钟。请尽快报名");
								}
							}
						}
						else if (num / 60 != 0)
						{
							value.SendSystemMessage("离势力大战开始及参加还剩下" + num / 60 + "分钟。你已经报名不要下线");
						}
						else
						{
							value.SendSystemMessage("势力大战离开始不足一分钟。你已经报名不要下线");
						}
					}
					return;
				}
			}
			World.势力战进程 = 2;
			World.势力战正分数 = 0;
			World.势力战邪分数 = 0;
			_factionTimer0.Enabled = false;
			_factionTimer0.Close();
			_factionTimer0.Dispose();
			_battleStartDeadline = DateTime.Now.AddMinutes(World.ThoiGianChuanBiTheLucChien);
			_factionTimer1 = new System.Timers.Timer(10000.0);
			_factionTimer1.Elapsed += EndFactionWarTimer1;
			_factionTimer1.Enabled = true;
			_factionTimer1.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "势力战 时间结束事件0 出错：" + ex);
		}
	}

	// Xử lý chu kỳ timer 1 của hệ thống chiến tranh thế lực.
	public void EndFactionWarTimer1(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "EventClass_时间结束事件1");
		}
		try
		{
			int num = (int)_battleStartDeadline.Subtract(DateTime.Now).TotalSeconds;
			if (num > 0)
			{
				foreach (Players value in World.allConnectedChars.Values)
				{
					if (value.CoTuChoiTLCHayKhong == 0 && value.Player_Job_leve >= World.势力战参加最低转职 && value.Player_Job_leve <= World.势力战参加最高转职 && !value.Client.IsOfflineTraining && !value.Client.IsBot && !value.Client.IsCloudTraining)
					{
						if (World.申请势力人物列表.ContainsKey(value.UserName))
						{
							if (value.NhanVatToaDo_BanDo == 801)
							{
							势力战系统.SendFactionWarRecord(value);
							势力战系统.SendFactionWarStartingSoon(value, num);
							}
						}
						else
						{
						势力战系统.SendFactionWarFiveMinuteNotice(value);
						}
					}
				}
				return;
			}
			foreach (Players value2 in World.申请势力人物列表.Values)
			{
				if (value2.NhanVatToaDo_BanDo == 801)
				{
					if (value2.Player_Zx == 1)
					{
						World.势力战正派参战人数++;
					}
					else
					{
						World.势力战邪派参战人数++;
					}
					势力战系统.SendFactionWarStartData(value2);
					势力战系统.SendFactionWarAutoPkData(value2);
					value2.UpdatePlayerData(value2);
				}
			}
			_factionTimer1.Enabled = false;
			_factionTimer1.Close();
			_factionTimer1.Dispose();
			World.势力战进程 = 3;
			if (World.势力战类型 == 1)
			{
				NpcClass item = World.AddNpc(15450, 190f, 40f, 801, 0, 0, isOneTimeMonster: false, 10);
				_eventNpcs.Add(item);
				item = World.AddNpc(15451, 190f, 10f, 801, 0, 0, isOneTimeMonster: false, 10);
				_eventNpcs.Add(item);
				item = World.AddNpc(15452, -190f, 40f, 801, 0, 0, isOneTimeMonster: false, 10);
				_eventNpcs.Add(item);
				item = World.AddNpc(15453, -190f, 10f, 801, 0, 0, isOneTimeMonster: false, 10);
				_eventNpcs.Add(item);
			}
			else
			{
				NpcClass item2 = World.AddNpc(15491, 190f, 40f, 801, 0, 0, isOneTimeMonster: false, 10);
				_eventNpcs.Add(item2);
				item2 = World.AddNpc(15492, 190f, 10f, 801, 0, 0, isOneTimeMonster: false, 10);
				_eventNpcs.Add(item2);
				item2 = World.AddNpc(15493, -190f, 40f, 801, 0, 0, isOneTimeMonster: false, 10);
				_eventNpcs.Add(item2);
				item2 = World.AddNpc(15494, -190f, 10f, 801, 0, 0, isOneTimeMonster: false, 10);
				_eventNpcs.Add(item2);
			}
			FactionWarEndTime = DateTime.Now.AddMinutes(World.ThoiGianChienDauTheLucChien);
			_factionTimer2 = new System.Timers.Timer(10000.0);
			_factionTimer2.Elapsed += EndFactionWarTimer2;
			_factionTimer2.Enabled = true;
			_factionTimer2.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "势力战 时间结束事件1 出错：" + ex);
		}
	}

	// Xử lý chu kỳ timer 2 của hệ thống chiến tranh thế lực.
	public void EndFactionWarTimer2(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "EventClass_时间结束事件2");
		}
		try
		{
			int num = (int)FactionWarEndTime.Subtract(DateTime.Now).TotalSeconds;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 801)
				{
				势力战系统.SendFactionWarPlayersAndScore(value);
				势力战系统.SendFactionWarRecord(value);
				势力战系统.SendFactionWarRemainingTime(value, num / 60);
					势力战系统.SendFactionWarAutoPkData(value);
				}
			}
			if (num <= 0)
			{
				_factionTimer2.Enabled = false;
				_factionTimer2.Close();
				_factionTimer2.Dispose();
				_factionTimer2 = null;
				World.势力战进程 = 4;
				_factionTimer3 = new System.Timers.Timer(30000.0);
				_factionTimer3.Elapsed += EndFactionWarTimer3;
				_factionTimer3.Enabled = true;
				_factionTimer3.AutoReset = false;
				if (_eventNpcs != null)
				{
					foreach (NpcClass item in _eventNpcs)
					{
						World.xemoveEventMonstersByMapAndType(801, item.FLD_PID);
					}
					_eventNpcs.Clear();
				}
			}
			if (World.TuDongDaNguoiKhiMoTLC != 1)
			{
				return;
			}
			int num2 = (int)DateTime.Now.Subtract(_battleStartDeadline).TotalSeconds;
			int num3 = World.势力战踢人方案.Count;
			KeyValuePair<int, int> keyValuePair;
			while (true)
			{
				if (num3 > 0)
				{
					keyValuePair = World.势力战踢人方案[num3 - 1];
					if (num2 > keyValuePair.Key * 60)
					{
						break;
					}
					num3--;
					continue;
				}
				return;
			}
			势力战踢人(keyValuePair.Value);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "势力战 时间结束事件2 出错：" + ex);
		}
	}

	// Xử lý chu kỳ timer 3 của hệ thống chiến tranh thế lực.
	public void EndFactionWarTimer3(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "EventClass_时间结束事件3");
		}
		try
		{
			string empty = string.Empty;
			if (World.势力战类型 == 1 && FactionWarVictoryState != 0)
			{
				if (FactionWarVictoryState == 1)
				{
					FactionWarResultState = 1;
					empty = "势力战结束正派胜利";
				}
				else
				{
					FactionWarResultState = 2;
					empty = "势力战结束邪派胜利";
				}
			}
			else if (World.势力战正分数 > World.势力战邪分数)
			{
				FactionWarVictoryState = 1;
				empty = "势力战结束正派胜利";
			}
			else if (World.势力战正分数 == World.势力战邪分数)
			{
				FactionWarResultState = 3;
				empty = "势力战结束双方平局";
			}
			else
			{
				FactionWarVictoryState = 2;
				empty = "势力战结束邪派胜利";
			}
			if (empty != string.Empty)
			{
				World.BroadcastSystemNotice(empty, 6, "公告");
			}
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (value2.NhanVatToaDo_BanDo != 801 || !World.EventTop.TryGetValue(value2.UserName, out var value))
				{
					continue;
				}
			势力战系统.SendFactionWarEndMessage(value2, FactionWarVictoryState);
				value2.SendSystemMessage("1分钟后将传送至银币广场", 10, "提示信息");
				if (value2.Player_Zx == FactionWarResultState)
				{
					DataTable dataTable = xxjhClass.GetFactionPowerHonorData(value2.UserName, value2.ID_KhuVucNhanVat);
					if (dataTable != null)
					{
						int num = (int)dataTable.Rows[0]["FLD_xY"];
						xxjhClass.UpdateFactionPowerHonor(value2.UserName, value2.TenBangHoi, value2.Player_Zx, value2.Player_Level, value2.Player_Job, value2.Player_Job_leve, num + value.MonsterKillScore + value.PlayerKillScore, value2.ID_KhuVucNhanVat);
					}
					else
					{
						xxjhClass.CreateFactionPowerHonor(value2.UserName, value2.TenBangHoi, value2.Player_Zx, value2.Player_Level, value2.Player_Job, value2.Player_Job_leve, value.MonsterKillScore + value.PlayerKillScore, value2.ID_KhuVucNhanVat);
					}
					value2.SendSystemMessage("恭喜你获得100点势力荣誉点请再接再厉！", 50, "");
						value2.GrantEventReward(7);
				}
				else
				{
					DataTable dataTable2 = xxjhClass.GetFactionPowerHonorData(value2.UserName, value2.ID_KhuVucNhanVat);
					if (dataTable2 != null)
					{
						int num2 = (int)dataTable2.Rows[0]["FLD_xY"];
						xxjhClass.UpdateFactionPowerHonor(value2.UserName, value2.TenBangHoi, value2.Player_Zx, value2.Player_Level, value2.Player_Job, value2.Player_Job_leve, num2 + value.MonsterKillScore + value.PlayerKillScore, value2.ID_KhuVucNhanVat);
					}
					else
					{
						xxjhClass.CreateFactionPowerHonor(value2.UserName, value2.TenBangHoi, value2.Player_Zx, value2.Player_Level, value2.Player_Job, value2.Player_Job_leve, value.MonsterKillScore + value.PlayerKillScore, value2.ID_KhuVucNhanVat);
					}
						value2.GrantEventReward(8);
					value2.SendSystemMessage("恭喜你获得50点势力荣誉点请再接再厉！");
				}
			}
			World.势力战进程 = 5;
			_factionTimer3.Enabled = false;
			_factionTimer3.Close();
			_factionTimer3.Dispose();
			_factionTimer4 = new System.Timers.Timer(30000.0);
		_factionTimer4.Elapsed += EndFactionWarTimer4;
			_factionTimer4.Enabled = true;
			_factionTimer4.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "势力战 时间结束事件3 出错：" + ex);
		}
	}

	// Xử lý chu kỳ timer 4 của hệ thống chiến tranh thế lực.
	public void EndFactionWarTimer4(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "EventClass_时间结束事件4");
		}
		try
		{
			_factionTimer4.Enabled = false;
			_factionTimer4.Close();
			_factionTimer4.Dispose();
			World.势力战进程 = 6;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 801)
				{
						value.RemoveFromFactionWar();
					value.HP_NhanVat = value.NhanVatToiDa_HP;
					value.UpdateHealthManaSp();
					value.PlayerDeath = false;
				}
			}
			Dispose();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "势力战 时间结束事件4 出错：" + ex);
		}
	}

	public void Dispose()
	{
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "EventClass-Dispose");
			}
			if (World.EventTop != null)
			{
				World.EventTop.Clear();
			}
			World.势力战进程 = 0;
			World.势力战正分数 = 0;
			World.势力战邪分数 = 0;
			World.势力战正派参战人数 = 0;
			World.势力战正派申请人数 = 0;
			World.势力战邪派参战人数 = 0;
			World.势力战邪派申请人数 = 0;
			if (_factionTimer0 != null)
			{
				_factionTimer0.Enabled = false;
				_factionTimer0.Close();
				_factionTimer0.Dispose();
				_factionTimer0 = null;
			}
			if (_factionTimer1 != null)
			{
				_factionTimer1.Enabled = false;
				_factionTimer1.Close();
				_factionTimer1.Dispose();
				_factionTimer1 = null;
			}
			if (_factionTimer2 != null)
			{
				_factionTimer2.Enabled = false;
				_factionTimer2.Close();
				_factionTimer2.Dispose();
				_factionTimer2 = null;
			}
			if (_factionTimer3 != null)
			{
				_factionTimer3.Enabled = false;
				_factionTimer3.Close();
				_factionTimer3.Dispose();
				_factionTimer3 = null;
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 801)
				{
						value.RemoveFromFactionWar();
				}
			}
			World.申请势力人物列表.Clear();
			if (_eventNpcs != null)
			{
				foreach (NpcClass item in _eventNpcs)
				{
						World.xemoveEventMonstersByMapAndType(801, item.FLD_PID);
				}
				_eventNpcs.Clear();
				_eventNpcs = null;
			}
			World.eve = null;
			string text = "势力战活动已经结束";
			World.conn.SendText("全线公告|" + 1 + "|" + text + "|势力战");
			Form1.WriteLine(22, "势力战活动结束");
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "势力战结束出错:" + ex.Message);
		}
	}

	// Loại người chơi không đạt điểm tối thiểu khỏi chiến tranh thế lực.
	public void RemoveLowScoreFactionWarPlayers(int minimumScore)
	{
		try
		{
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (value2.NhanVatToaDo_BanDo == 801 && World.EventTop.TryGetValue(value2.UserName, out var value) && value.PlayerKillScore + value.MonsterKillScore < minimumScore)
				{
					if (value2.HP_NhanVat <= 0 || value2.PlayerDeath)
					{
						value2.HP_NhanVat = value2.NhanVatToiDa_HP;
						value2.UpdateHealthManaSp();
						value2.PlayerDeath = false;
						value2.MoveAfterDeath(value2.NhanVatToaDo_X, value2.NhanVatToaDo_Y, value2.NhanVatToaDo_Z, value2.NhanVatToaDo_BanDo);
					}
						value2.RemoveFromFactionWar();
				势力战系统.SendFactionWarLowParticipationKick(value2);
				势力战系统.CloseFactionWarNotice(value2);
				}
			}
		}
		catch
		{
		}
	}

	// wrapper tương thích cho timer 0 của chiến tranh thế lực.
	// wrapper tương thích cho callback timer 0 chiến tranh thế lực legacy.
	// wrapper tương thích: kết thúc timer giai đoạn 0 của chiến phe.
	public void 时间0结束事件(object timerSource, ElapsedEventArgs timerEvent) => EndFactionWarTimer0(timerSource, timerEvent);
	// wrapper tương thích cho timer 1 của chiến tranh thế lực.
	// wrapper tương thích cho callback timer 1 chiến tranh thế lực legacy.
	// wrapper tương thích: kết thúc timer giai đoạn 1 của chiến phe.
	public void 时间1结束事件(object timerSource, ElapsedEventArgs timerEvent) => EndFactionWarTimer1(timerSource, timerEvent);
	// wrapper tương thích cho timer 2 của chiến tranh thế lực.
	// wrapper tương thích cho callback timer 2 chiến tranh thế lực legacy.
	// wrapper tương thích: kết thúc timer giai đoạn 2 của chiến phe.
	public void 时间2结束事件(object timerSource, ElapsedEventArgs timerEvent) => EndFactionWarTimer2(timerSource, timerEvent);
	// wrapper tương thích cho timer 3 của chiến tranh thế lực.
	// wrapper tương thích cho callback timer 3 chiến tranh thế lực legacy.
	// wrapper tương thích: kết thúc timer giai đoạn 3 của chiến phe.
	public void 时间3结束事件(object timerSource, ElapsedEventArgs timerEvent) => EndFactionWarTimer3(timerSource, timerEvent);
	// wrapper tương thích cho timer 4 của chiến tranh thế lực.
	// wrapper tương thích cho callback timer 4 chiến tranh thế lực legacy.
	// wrapper tương thích: kết thúc timer giai đoạn 4 của chiến phe.
	public void 时间4结束事件(object timerSource, ElapsedEventArgs timerEvent) => EndFactionWarTimer4(timerSource, timerEvent);
}
