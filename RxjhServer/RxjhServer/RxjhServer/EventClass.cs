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
	private readonly DateTime dateTime_0;

	private DateTime dateTime_1;

	public DateTime 势力战进行中结束时间;

	public int 势力战胜利状态;

	// Nghiệp vụ: thời điểm kết thúc sự kiện chiến tranh thế lực đang chạy.
	public DateTime FactionWarEndTime { get => 势力战进行中结束时间; set => 势力战进行中结束时间 = value; }
	// Nghiệp vụ: trạng thái thắng của phe trong sự kiện chiến tranh thế lực.
	public int FactionWarVictoryState { get => 势力战胜利状态; set => 势力战胜利状态 = value; }

	private System.Timers.Timer timer_0;

	private System.Timers.Timer timer_1;

	private System.Timers.Timer timer_2;

	private System.Timers.Timer timer_3;

	private System.Timers.Timer timer_4;

	private List<NpcClass> list_0;

	public EventClass()
	{
		list_0 = new List<NpcClass>();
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
			dateTime_0 = DateTime.Now.AddMinutes(World.ThoiGianChuanBiTheLucChien);
			timer_0 = new System.Timers.Timer(10000.0);
			timer_0.Elapsed += EndFactionWarTimer0;
			timer_0.Enabled = true;
			timer_0.AutoReset = true;
			势力战胜利状态 = 0;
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
			int num = (int)dateTime_0.Subtract(DateTime.Now).TotalSeconds;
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
			timer_0.Enabled = false;
			timer_0.Close();
			timer_0.Dispose();
			dateTime_1 = DateTime.Now.AddMinutes(World.ThoiGianChuanBiTheLucChien);
			timer_1 = new System.Timers.Timer(10000.0);
			timer_1.Elapsed += EndFactionWarTimer1;
			timer_1.Enabled = true;
			timer_1.AutoReset = true;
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
			int num = (int)dateTime_1.Subtract(DateTime.Now).TotalSeconds;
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
					势力战系统.发送势力战自动开PK模式数据(value2);
					value2.UpdatePlayerData(value2);
				}
			}
			timer_1.Enabled = false;
			timer_1.Close();
			timer_1.Dispose();
			World.势力战进程 = 3;
			if (World.势力战类型 == 1)
			{
				NpcClass item = World.AddNpc(15450, 190f, 40f, 801, 0, 0, isOneTimeMonster: false, 10);
				list_0.Add(item);
				item = World.AddNpc(15451, 190f, 10f, 801, 0, 0, isOneTimeMonster: false, 10);
				list_0.Add(item);
				item = World.AddNpc(15452, -190f, 40f, 801, 0, 0, isOneTimeMonster: false, 10);
				list_0.Add(item);
				item = World.AddNpc(15453, -190f, 10f, 801, 0, 0, isOneTimeMonster: false, 10);
				list_0.Add(item);
			}
			else
			{
				NpcClass item2 = World.AddNpc(15491, 190f, 40f, 801, 0, 0, isOneTimeMonster: false, 10);
				list_0.Add(item2);
				item2 = World.AddNpc(15492, 190f, 10f, 801, 0, 0, isOneTimeMonster: false, 10);
				list_0.Add(item2);
				item2 = World.AddNpc(15493, -190f, 40f, 801, 0, 0, isOneTimeMonster: false, 10);
				list_0.Add(item2);
				item2 = World.AddNpc(15494, -190f, 10f, 801, 0, 0, isOneTimeMonster: false, 10);
				list_0.Add(item2);
			}
			FactionWarEndTime = DateTime.Now.AddMinutes(World.ThoiGianChienDauTheLucChien);
			timer_2 = new System.Timers.Timer(10000.0);
			timer_2.Elapsed += EndFactionWarTimer2;
			timer_2.Enabled = true;
			timer_2.AutoReset = true;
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
					势力战系统.发送势力战自动开PK模式数据(value);
				}
			}
			if (num <= 0)
			{
				timer_2.Enabled = false;
				timer_2.Close();
				timer_2.Dispose();
				timer_2 = null;
				World.势力战进程 = 4;
				timer_3 = new System.Timers.Timer(30000.0);
				timer_3.Elapsed += EndFactionWarTimer3;
				timer_3.Enabled = true;
				timer_3.AutoReset = false;
				if (list_0 != null)
				{
					foreach (NpcClass item in list_0)
					{
						World.删除指定地图指定类型怪物(801, item.FLD_PID);
					}
					list_0.Clear();
				}
			}
			if (World.TuDongDaNguoiKhiMoTLC != 1)
			{
				return;
			}
			int num2 = (int)DateTime.Now.Subtract(dateTime_1).TotalSeconds;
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
					势力战胜利状态 = 1;
					empty = "势力战结束正派胜利";
				}
				else
				{
					势力战胜利状态 = 2;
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
				势力战胜利状态 = 3;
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
				if (value2.Player_Zx == 势力战胜利状态)
				{
					DataTable dataTable = xxjhClass.GetFactionPowerHonorData(value2.UserName, value2.ID_KhuVucNhanVat);
					if (dataTable != null)
					{
						int num = (int)dataTable.Rows[0]["FLD_xY"];
						xxjhClass.UpdateFactionPowerHonor(value2.UserName, value2.TenBangHoi, value2.Player_Zx, value2.Player_Level, value2.Player_Job, value2.Player_Job_leve, num + value.玩家杀怪分数 + value.玩家杀人分数, value2.ID_KhuVucNhanVat);
					}
					else
					{
						xxjhClass.CreateFactionPowerHonor(value2.UserName, value2.TenBangHoi, value2.Player_Zx, value2.Player_Level, value2.Player_Job, value2.Player_Job_leve, value.玩家杀怪分数 + value.玩家杀人分数, value2.ID_KhuVucNhanVat);
					}
					value2.SendSystemMessage("恭喜你获得100点势力荣誉点请再接再厉！", 50, "");
					value2.活动奖励系统(7);
				}
				else
				{
					DataTable dataTable2 = xxjhClass.GetFactionPowerHonorData(value2.UserName, value2.ID_KhuVucNhanVat);
					if (dataTable2 != null)
					{
						int num2 = (int)dataTable2.Rows[0]["FLD_xY"];
						xxjhClass.UpdateFactionPowerHonor(value2.UserName, value2.TenBangHoi, value2.Player_Zx, value2.Player_Level, value2.Player_Job, value2.Player_Job_leve, num2 + value.玩家杀怪分数 + value.玩家杀人分数, value2.ID_KhuVucNhanVat);
					}
					else
					{
						xxjhClass.CreateFactionPowerHonor(value2.UserName, value2.TenBangHoi, value2.Player_Zx, value2.Player_Level, value2.Player_Job, value2.Player_Job_leve, value.玩家杀怪分数 + value.玩家杀人分数, value2.ID_KhuVucNhanVat);
					}
					value2.活动奖励系统(8);
					value2.SendSystemMessage("恭喜你获得50点势力荣誉点请再接再厉！");
				}
			}
			World.势力战进程 = 5;
			timer_3.Enabled = false;
			timer_3.Close();
			timer_3.Dispose();
			timer_4 = new System.Timers.Timer(30000.0);
		timer_4.Elapsed += EndFactionWarTimer4;
			timer_4.Enabled = true;
			timer_4.AutoReset = true;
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
			timer_4.Enabled = false;
			timer_4.Close();
			timer_4.Dispose();
			World.势力战进程 = 6;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 801)
				{
					value.移出势力战();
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
			if (timer_0 != null)
			{
				timer_0.Enabled = false;
				timer_0.Close();
				timer_0.Dispose();
				timer_0 = null;
			}
			if (timer_1 != null)
			{
				timer_1.Enabled = false;
				timer_1.Close();
				timer_1.Dispose();
				timer_1 = null;
			}
			if (timer_2 != null)
			{
				timer_2.Enabled = false;
				timer_2.Close();
				timer_2.Dispose();
				timer_2 = null;
			}
			if (timer_3 != null)
			{
				timer_3.Enabled = false;
				timer_3.Close();
				timer_3.Dispose();
				timer_3 = null;
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 801)
				{
					value.移出势力战();
				}
			}
			World.申请势力人物列表.Clear();
			if (list_0 != null)
			{
				foreach (NpcClass item in list_0)
				{
					World.删除指定地图指定类型怪物(801, item.FLD_PID);
				}
				list_0.Clear();
				list_0 = null;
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
		int 最低分数 = minimumScore;
		try
		{
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (value2.NhanVatToaDo_BanDo == 801 && World.EventTop.TryGetValue(value2.UserName, out var value) && value.玩家杀人分数 + value.玩家杀怪分数 < 最低分数)
				{
					if (value2.HP_NhanVat <= 0 || value2.PlayerDeath)
					{
						value2.HP_NhanVat = value2.NhanVatToiDa_HP;
						value2.UpdateHealthManaSp();
						value2.PlayerDeath = false;
						value2.死亡移动(value2.NhanVatToaDo_X, value2.NhanVatToaDo_Y, value2.NhanVatToaDo_Z, value2.NhanVatToaDo_BanDo);
					}
					value2.移出势力战();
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
	public void 时间0结束事件(object sender, ElapsedEventArgs e) => EndFactionWarTimer0(sender, e);
	// wrapper tương thích cho timer 1 của chiến tranh thế lực.
	// wrapper tương thích cho callback timer 1 chiến tranh thế lực legacy.
	public void 时间1结束事件(object sender, ElapsedEventArgs e) => EndFactionWarTimer1(sender, e);
	// wrapper tương thích cho timer 2 của chiến tranh thế lực.
	// wrapper tương thích cho callback timer 2 chiến tranh thế lực legacy.
	public void 时间2结束事件(object sender, ElapsedEventArgs e) => EndFactionWarTimer2(sender, e);
	// wrapper tương thích cho timer 3 của chiến tranh thế lực.
	// wrapper tương thích cho callback timer 3 chiến tranh thế lực legacy.
	public void 时间3结束事件(object sender, ElapsedEventArgs e) => EndFactionWarTimer3(sender, e);
	// wrapper tương thích cho timer 4 của chiến tranh thế lực.
	// wrapper tương thích cho callback timer 4 chiến tranh thế lực legacy.
	public void 时间4结束事件(object sender, ElapsedEventArgs e) => EndFactionWarTimer4(sender, e);
}
