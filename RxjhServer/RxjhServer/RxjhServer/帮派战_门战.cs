using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Timers;
using xxjhServer.DbClss;

namespace xxjhServer;

public class 帮派战_门战
{
	private readonly ConcurrentDictionary<string, int> _guildWarScores = new ConcurrentDictionary<string, int>();

	private readonly System.Timers.Timer _guildMasterApplicationTimer;

	private System.Timers.Timer _preparationTimer;

	private System.Timers.Timer _battleStartTimer;

	private System.Timers.Timer _battleEndTimer;

	private readonly DateTime _applicationDeadline;

	private DateTime _preparationTime;

	private DateTime _battleStartTime;

	public 帮派战_门战()
	{
		try
		{
			World.新门战进程 = 1;
			World.帮战list = new ConcurrentDictionary<int, 帮战Class>();
			if (World.PhatThongBaoTheLucChienSangMayChuKhac == 1)
			{
				if (World.IDMayChu == 28)
				{
					string text = World.ThoiGianChuanBiChoTranChienMonPhai + "分钟后将在银币广场,开启帮派战.请要参加的玩家前往银币广场参加";
					World.conn.SendText("全线公告|" + 3 + "|" + text + "|帮派战");
				}
				else
				{
					string text2 = World.ThoiGianChuanBiChoTranChienMonPhai + "分钟后将在" + World.IDMayChu + "线银币广场,开启帮派战.请要参加的玩家前往" + World.IDMayChu + "线银币广场参加";
					World.conn.SendText("全线公告|" + 3 + "|" + text2 + "|帮派战");
				}
			}
			_applicationDeadline = DateTime.Now.AddMinutes(World.ThoiGianChuanBiChoTranChienMonPhai);
			_guildMasterApplicationTimer = new System.Timers.Timer(60000.0);
			_guildMasterApplicationTimer.Elapsed += HandleGuildMasterApplicationTimer;
			_guildMasterApplicationTimer.Enabled = true;
			_guildMasterApplicationTimer.AutoReset = true;
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendScrollingAnnouncement(4500);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "血帮战 _preparationTimer结束事件 出错：" + ex);
		}
	}

	// Nghiệp vụ: xử lý thời hạn đăng ký bang chủ cho bang chiến cửa.
	public void HandleGuildMasterApplicationTimer(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = (int)_applicationDeadline.Subtract(DateTime.Now).TotalSeconds;
			if (World.PhatThongBaoTheLucChienSangMayChuKhac == 1)
			{
				if (World.IDMayChu == 28)
				{
					string text = num + "秒后将在银币广场,开启帮派战.请要参加的玩家前往银币广场参加";
						World.conn.SendText("全线提示|" + int.Parse(World.MauThongBaoxoiDoMoHopVaGietNguoi[3]) + "|" + text + "|" + World.IDMayChu);
				}
				else
				{
					string text2 = num + "秒后将在" + World.IDMayChu + "线银币广场,开启帮派战.请要参加的玩家前往" + World.IDMayChu + "线银币广场参加";
						World.conn.SendText("全线提示|" + int.Parse(World.MauThongBaoxoiDoMoHopVaGietNguoi[3]) + "|" + text2 + "|" + World.IDMayChu);
				}
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendOtherActivityCountdown(num);
				value.SendSystemMessage("离门战申请还剩下" + (num + 59) / 60 + "分钟。请帮主召集帮派成员从[韦大宝]移动[银币广场]->[上官清]处申请", 50, "系统提示");
			}
			if (num > 0)
			{
				return;
			}
			_guildMasterApplicationTimer.Enabled = false;
			_guildMasterApplicationTimer.Close();
			_guildMasterApplicationTimer.Dispose();
			foreach (帮战Class value2 in World.帮战list.Values)
			{
				using (new Lock(value2.ApplicantCharacters, "帮战申请人物列表"))
				{
					foreach (Players value3 in value2.ApplicantCharacters.Values)
					{
						value3.SendSystemMessage("门战配对成功,请做好战斗准备,10秒后开始门战!", 6, "公告");
					}
				}
			}
			_preparationTime = DateTime.Now.AddSeconds(World.ThoiGianChuanBiChoTranChienMonPhai);
			_preparationTimer = new System.Timers.Timer(5000.0);
			_preparationTimer.Elapsed += HandleGuildWarPreparationTimer;
			_preparationTimer.Enabled = true;
			_preparationTimer.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "帮战 申请记时器结束事件 出错：" + ex);
		}
	}

	// Nghiệp vụ: xử lý giai đoạn chuẩn bị trước bang chiến cửa.
	public void HandleGuildWarPreparationTimer(object source, ElapsedEventArgs e)
	{
		try
		{
			if ((int)_preparationTime.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			foreach (帮战Class value3 in World.帮战list.Values)
			{
				foreach (Players value4 in value3.ApplicantCharacters.Values)
				{
					if (value4.NhanVatToaDo_BanDo == 1201 && value4.HP_NhanVat > 0 && !value4.PlayerDeath && !value4.DangThoat)
					{
						continue;
					}
					Form1.WriteLine(88, "帮派[" + value3.AppliedGuildName + "]成员[" + value4.UserName + "]不符合参加门战条件|等级:" + value4.Player_Level + "|地图:" + value4.NhanVatToaDo_BanDo + "|生命:" + value4.HP_NhanVat + "|退出:" + value4.DangThoat + "|进店:" + value4.DangVaoCuaHang + "|死亡:" + value4.PlayerDeath);
					value3.ApplicantCharacters.TryRemove(value4.ID_ToanServerCuaNhanVat, out var _);
					if (value3.ApplicantCharacters.Count >= 5)
					{
						continue;
					}
					Form1.WriteLine(88, "帮派[" + value3.AppliedGuildName + "]参战人数小于5人被取消参战资格。");
					using (new Lock(World.帮战list, "帮战list"))
					{
						World.帮战list.TryRemove(value3.AppliedGuildId, out var value2);
						if (World.帮战Namelist != null && World.帮战Namelist.Count > 0 && World.帮战Namelist.ContainsKey(value3.AppliedGuildId))
						{
							World.帮战Namelist.TryRemove(value3.AppliedGuildId, out value2);
						}
					}
				}
			}
			if (World.帮战list.Count < 2)
			{
				Form1.WriteLine(88, "参加帮战门派数小于2个门派,帮战取消。");
				foreach (帮战Class value5 in World.帮战list.Values)
				{
				foreach (Players value6 in value5.ApplicantCharacters.Values)
					{
						value6.CheDoAnToan = 0;
						if (value6.CapDo_NhanVat_TrongBangHoi == 6)
						{
							value6.SendSystemMessage("由于没有匹配的帮派无法进行帮战,系统返还" + World.DangKyTranChienMonPhaiCanCash + "元宝。", 6, "帮战提示");
						value6.AuditGoldData(World.DangKyTranChienMonPhaiCanCash, 1, "帮战");
							Form1.WriteLine(88, "返回帮派帮主[" + value6.UserName + "]" + World.DangKyTranChienMonPhaiCanCash + "元宝");
						}
						else
						{
							value6.SendSystemMessage("由于没有匹配的帮派无法进行门战。", 6, "帮战提示");
						}
					}
				}
				World.胜利帮派ID = 0;
				if (World.帮战Namelist != null && World.帮战Namelist.Count > 0)
				{
					World.帮战Namelist.Clear();
				}
				Dispose();
				return;
			}
			World.新门战进程 = 2;
			World.是否开启门战系统 = 0;
			_preparationTimer.Enabled = false;
			_preparationTimer.Close();
			_preparationTimer.Dispose();
			_battleStartTime = DateTime.Now.AddMinutes(World.TongThoiGianTranChienMonPhai);
			_battleStartTimer = new System.Timers.Timer(6000.0);
			_battleStartTimer.Elapsed += HandleGuildWarStartTimer;
			_battleStartTimer.Enabled = true;
			_battleStartTimer.AutoReset = true;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (帮战Class value7 in World.帮战list.Values)
			{
				switch (num)
				{
				case 0:
					num2 = 0;
					num3 = 66;
					break;
				case 1:
					num2 = 66;
					num3 = 0;
					break;
				case 2:
					num2 = 0;
					num3 = -66;
					break;
				case 3:
					num2 = -66;
					num3 = 0;
					break;
				}
				using (new Lock(value7.ApplicantCharacters, "帮战申请人物列表"))
				{
					foreach (Players value8 in value7.ApplicantCharacters.Values)
					{
						value8.MoveCharacter(num2, num3, 15f, 7301);
						value8.SendGuildWarStartPrompt(1, 0);
						value8.SendSystemMessage("帮战开始,尽情的厮杀吧！", 6, "公告");
						value8.SetPvpMode(2);
						value8.CheDoAnToan = 0;
					}
				}
				num++;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "帮战 _preparationTimer结束事件 出错：" + ex);
		}
	}

	// Nghiệp vụ: bắt đầu lượt giao chiến của bang chiến cửa.
	public void HandleGuildWarStartTimer(object source, ElapsedEventArgs e)
	{
		try
		{
			_guildWarScores.Clear();
			int num = (int)_battleStartTime.Subtract(DateTime.Now).TotalSeconds;
			foreach (帮战Class value in World.帮战list.Values)
			{
				_guildWarScores.TryAdd(value.AppliedGuildName, value.CurrentScore);
			}
			int num2 = 0;
			string text = string.Empty;
			foreach (KeyValuePair<string, int> item in _guildWarScores.OrderByDescending((KeyValuePair<string, int> pair) => pair.Value))
			{
				if (num2 < 3)
				{
					text = text + item.Key + ":" + item.Value + " ";
					num2++;
					continue;
				}
				break;
			}
			foreach (帮战Class value2 in World.帮战list.Values)
			{
				foreach (Players value3 in value2.ApplicantCharacters.Values)
				{
					if (value3.NhanVatToaDo_BanDo == 7301)
					{
						value3.SendSystemMessage(text, 7, "比分排行");
					}
				}
			}
			if (num <= 60)
			{
				foreach (帮战Class value4 in World.帮战list.Values)
				{
				foreach (Players value5 in value4.ApplicantCharacters.Values)
					{
						if (value5.NhanVatToaDo_BanDo == 7301)
						{
							value5.SendSystemMessage("混战时间最后剩余" + num + "秒,加油吧。", 6, "帮战提示");
						}
					}
				}
			}
			if (num > 0)
			{
				return;
			}
			World.新门战进程 = 3;
			World.是否开启门战系统 = 0;
			foreach (帮战Class value6 in World.帮战list.Values)
			{
				foreach (Players value7 in value6.ApplicantCharacters.Values)
				{
					if (value7.NhanVatToaDo_BanDo == 7301)
					{
						value7.CheDoAnToan = 1;
						value7.SendSystemMessage("混战时间结束,请等待10秒公布混战结果!", 6, "帮战提示");
					}
				}
			}
			_battleStartTimer.Enabled = false;
			_battleStartTimer.Close();
			_battleStartTimer.Dispose();
			_battleEndTimer = new System.Timers.Timer(1000.0);
			_battleEndTimer.Elapsed += HandleGuildWarCompletionTimer;
			_battleEndTimer.Enabled = true;
			_battleEndTimer.AutoReset = false;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(100, "帮战 _battleStartTimer结束事件 出错：" + ex);
		}
	}

	// Nghiệp vụ: kết thúc bang chiến cửa và xử lý kết quả trận đấu.
	public void HandleGuildWarCompletionTimer(object source, ElapsedEventArgs e)
	{
		try
		{
			string text = string.Empty;
			string text2 = string.Empty;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (帮战Class value2 in World.帮战list.Values)
			{
				foreach (Players value3 in value2.ApplicantCharacters.Values)
				{
					if (value3.NhanVatToaDo_BanDo == 7301)
					{
						value3.GrantEventReward(6);
					}
				}
			}
			foreach (帮战Class value4 in World.帮战list.Values)
			{
				if (value4.CurrentScore > num3)
				{
					num = value4.CurrentScore;
					num2 = value4.AppliedGuildId;
					num3 = value4.CurrentScore;
				}
			}
			if (num > 0)
			{
				int num4 = 0;
				foreach (帮战Class value5 in World.帮战list.Values)
				{
					if (value5.CurrentScore == num)
					{
						num4++;
					}
				}
				if (num4 == 1)
				{
					foreach (帮战Class value6 in World.帮战list.Values)
					{
						帮战Class value;
						if (value6.AppliedGuildId == num2)
						{
							DBA.ExeSqlCommand($"UPDATE TBL_XWWL_Guild SET 门派武勋=门派武勋+5000,名声=名声+3,胜=胜+1 WHERE ID='{value6.AppliedGuildId}'");
							Players players = World.检查玩家name(value6.GuildLeaderName);
							if (players != null)
							{
								if (players.NhanVatToaDo_BanDo == 7301)
								{
									try
									{
										int player_Job = players.Player_Job;
										int player_Zx = players.Player_Zx;
										players.UpdateGuildLevel(players.UserName);
										xxjhClass.Set帮派荣誉数据(value6.AppliedGuildName, value6.GuildLeaderName, value6.Level, player_Job, player_Zx, value6.CurrentScore, World.MaPhanKhu);
										World.胜利帮派ID = value6.AppliedGuildId;
										text = value6.AppliedGuildName;
										DBA.ExeSqlCommand("DELETE FROM 门战胜利门派 where 分区信息= '" + World.MaPhanKhu + "'");
										Form1.WriteLine(55, "活动删除门战胜利门派");
										DBA.ExeSqlCommand($"INSExT  INTO  门战胜利门派  (门主名字,门派名字,帮派ID,分区信息)values('{value6.GuildLeaderName}','{value6.AppliedGuildName}',{value6.AppliedGuildId},'{World.MaPhanKhu}')");
										UpdateGuildWarVictoryInfo();
						players.LoadGuildBattleDataForPlayer();
										foreach (Players value7 in value6.ApplicantCharacters.Values)
										{
											if (value7.NhanVatToaDo_BanDo == 7301)
											{
												GrantGuildWarxeward(value7, sl: true);
											}
										}
										World.BroadcastSystemNotice("[" + value6.AppliedGuildName + "]取得帮战胜利，门派全部成员得到属性奖励时间为7天！！", 6, "公告");
									}
									catch (Exception ex)
									{
										Form1.WriteLine(1, "帮战 Set帮派荣誉数据() 出错：" + ex);
										Form1.WriteLine(100, "帮战 Set帮派荣誉数据()   出错：" + ex);
									}
									continue;
								}
								foreach (Players value8 in value6.ApplicantCharacters.Values)
								{
									if (value8.NhanVatToaDo_BanDo == 7301)
									{
										value8.SendSystemMessage("帮战结束,因帮主离开帮战地图,取消奖励。", 6, "帮战提示");
									}
								}
								if (World.帮战Namelist != null && World.帮战Namelist.Count > 0 && World.帮战Namelist.ContainsKey(value6.AppliedGuildId))
								{
									World.帮战Namelist.TryRemove(value6.AppliedGuildId, out value);
								}
								World.胜利帮派ID = 0;
								continue;
							}
							foreach (Players value9 in value6.ApplicantCharacters.Values)
							{
								if (value9.NhanVatToaDo_BanDo == 7301)
								{
									value9.SendSystemMessage("帮战结束,因帮主退出游戏,取消奖励。", 6, "帮战提示");
								}
							}
							if (World.帮战Namelist != null && World.帮战Namelist.Count > 0 && World.帮战Namelist.ContainsKey(value6.AppliedGuildId))
							{
								World.帮战Namelist.TryRemove(value6.AppliedGuildId, out value);
							}
							World.胜利帮派ID = 0;
							continue;
						}
						text2 = value6.AppliedGuildName;
						DBA.ExeSqlCommand($"UPDATE TBL_XWWL_Guild SET 门派武勋=门派武勋+500,败=败+1 WHERE ID='{value6.AppliedGuildId}'");
						foreach (Players value10 in value6.ApplicantCharacters.Values)
						{
							if (value10.NhanVatToaDo_BanDo == 7301)
							{
								GrantGuildWarxeward(value10, sl: false);
							}
						}
						if (World.帮战Namelist != null && World.帮战Namelist.Count > 0 && World.帮战Namelist.ContainsKey(value6.AppliedGuildId))
						{
							World.帮战Namelist.TryRemove(value6.AppliedGuildId, out value);
						}
					}
					DBA.ExeSqlCommand("INSExT  INTO  门战记录  (战胜门派,战败门派,分区)values('" + text + "','" + text2 + "','" + World.MaPhanKhu + "')", "GameLog");
				}
				else
				{
					World.胜利帮派ID = 0;
								World.BroadcastSystemNotice("帮派混战结束,由于最高分相同无帮派获得胜利！", 6, "公告");
					if (World.帮战Namelist != null && World.帮战Namelist.Count > 0)
					{
						World.帮战Namelist.Clear();
					}
				}
			}
			else
			{
				World.胜利帮派ID = 0;
								World.BroadcastSystemNotice("帮派混战结束,无帮派获得胜利！", 6, "公告");
				if (World.帮战Namelist != null && World.帮战Namelist.Count > 0)
				{
					World.帮战Namelist.Clear();
				}
			}
			if (_battleEndTimer != null)
			{
				_battleEndTimer.Enabled = false;
				_battleEndTimer.Close();
				_battleEndTimer.Dispose();
			}
			Dispose();
		}
		catch
		{
			World.胜利帮派ID = 0;
			if (World.帮战Namelist != null && World.帮战Namelist.Count > 0)
			{
				World.帮战Namelist.Clear();
			}
			if (_battleEndTimer != null)
			{
				_battleEndTimer.Enabled = false;
				_battleEndTimer.Close();
				_battleEndTimer.Dispose();
			}
			Dispose();
		}
	}

	// Nghiệp vụ: cập nhật thông tin phe thắng của bang chiến cửa.
	public void UpdateGuildWarVictoryInfo()
	{
		DateTime now = DateTime.Now;
		DBA.ExeSqlCommand($"UPDATE 门战胜利门派 SET 胜利时间='{now}' WHERE 分区信息 = '{World.MaPhanKhu}'");
		DBA.ExeSqlCommand($"UPDATE 门战胜利门派 SET 胜利奖励时间='{DateTime.Now.AddDays(7.0)}' WHERE 分区信息 = '{World.MaPhanKhu}'");
	}

	// Nghiệp vụ: trao phần thưởng bang chiến cửa cho nhân vật.
	public void GrantGuildWarxeward(Players Play, bool sl)
	{
		try
		{
			if (Play == null || !sl)
			{
				return;
			}
			DataTable dBToDataTable = DBA.GetDBToDataTable("select  *  from  [门战胜利门派] where 分区信息= '" + World.MaPhanKhu + "' ");
			if (dBToDataTable.Rows[0]["门派名字"].ToString() == Play.TenBangHoi)
			{
				if (dBToDataTable.Rows[0]["门主名字"].ToString() == Play.UserName)
				{
					if (Play.DanhSachTrangThaiThem.ContainsKey(900000047))
					{
						Play.DanhSachTrangThaiThem[900000047].ClearAdditionalStatus();
					}
					int num = 604800000;
					LoaiTrangThaiThem 追加状态类2 = new LoaiTrangThaiThem(Play, num, 900000047, 1);
					Play.DanhSachTrangThaiThem.TryAdd(追加状态类2.FLD_PID, 追加状态类2);
					Play.ApplyStatusEffect(BitConverter.GetBytes(900000047), 1, num);
					Play.FLD_NhanVat_Them_TanCong += 100;
					Play.FLD_NhanVat_Them_PhongThu += 100;
					Play.NhanVatThemToiDa_HP += 500;
					Play.FLD_NhanVat_Them_KhiCong++;
					Play.UpdateHealthManaSp();
					Play.UpdateSkillsAndStatus();
					Play.RecalculateQiGongStatsCanonical();
				}
				else
				{
					if (Play.DanhSachTrangThaiThem.ContainsKey(900000046))
					{
						Play.DanhSachTrangThaiThem[900000046].ClearAdditionalStatus();
					}
					int num2 = 604800000;
					LoaiTrangThaiThem 追加状态类3 = new LoaiTrangThaiThem(Play, num2, 900000046, 1);
					Play.DanhSachTrangThaiThem.TryAdd(追加状态类3.FLD_PID, 追加状态类3);
					Play.ApplyStatusEffect(BitConverter.GetBytes(900000046), 1, num2);
					Play.FLD_NhanVat_Them_TanCong += 60;
					Play.FLD_NhanVat_Them_PhongThu += 60;
					Play.NhanVatThemToiDa_HP += 300;
					Play.UpdateHealthManaSp();
					Play.UpdateSkillsAndStatus();
					Play.RecalculateQiGongStatsCanonical();
				}
			}
			dBToDataTable.Dispose();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(100, "帮战 发放奖励物品 出错：" + ex);
		}
	}

	// wrapper tương thích cho callback đăng ký bang chiến cửa.
	public void _guildMasterApplicationTimer结束事件(object source, ElapsedEventArgs e) => HandleGuildMasterApplicationTimer(source, e);
	// wrapper tương thích cho callback chuẩn bị bang chiến cửa.
	public void _preparationTimer结束事件(object source, ElapsedEventArgs e) => HandleGuildWarPreparationTimer(source, e);
	// wrapper tương thích cho callback bắt đầu bang chiến cửa.
	public void _battleStartTimer结束事件(object source, ElapsedEventArgs e) => HandleGuildWarStartTimer(source, e);
	// wrapper tương thích cho callback hoàn tất bang chiến cửa.
	public void 时间结束事件3(object source, ElapsedEventArgs e) => HandleGuildWarCompletionTimer(source, e);
	// wrapper tương thích cho cập nhật thắng lợi bang chiến cửa.
	public void 更新胜利信息() => UpdateGuildWarVictoryInfo();
	// wrapper tương thích cho trao thưởng bang chiến cửa.
	public void jlwp(Players Play, bool sl) => GrantGuildWarxeward(Play, sl);

	public void Dispose()
	{
		try
		{
			World.新门战进程 = 0;
			World.是否开启门战系统 = 0;
			if (World.帮战list.Count > 0)
			{
				foreach (帮战Class value in World.帮战list.Values)
				{
					foreach (Players value2 in value.ApplicantCharacters.Values)
					{
						value2.SendSystemCountdown(0, 0);
						value2.MoveCharacter(value2.NhanVatToaDo_X, value2.NhanVatToaDo_Y, value2.NhanVatToaDo_Z, 1201);
						value2.CheDoAnToan = 0;
						value2.SetPvpMode(0);
					}
				}
			}
			if (_guildMasterApplicationTimer != null)
			{
				_guildMasterApplicationTimer.Enabled = false;
				_guildMasterApplicationTimer.Close();
				_guildMasterApplicationTimer.Dispose();
			}
			if (_preparationTimer != null)
			{
				_preparationTimer.Enabled = false;
				_preparationTimer.Close();
				_preparationTimer.Dispose();
			}
			if (_battleStartTimer != null)
			{
				_battleStartTimer.Enabled = false;
				_battleStartTimer.Close();
				_battleStartTimer.Dispose();
			}
			if (_battleEndTimer != null)
			{
				_battleEndTimer.Enabled = false;
				_battleEndTimer.Close();
				_battleEndTimer.Dispose();
			}
			if (World.帮战list.Count > 0)
			{
				World.帮战list.Clear();
			}
			World.帮战 = null;
			string text = "门战活动已经结束";
				World.conn.SendText("全线公告|" + 1 + "|" + text + "|帮派战");
			Form1.WriteLine(22, "帮派战活动结束");
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "帮战 Dispose() 出错：" + ex);
		}
	}
}
