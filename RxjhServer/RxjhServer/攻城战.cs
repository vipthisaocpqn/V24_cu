using System;
using System.Threading;
using System.Timers;
using xxjhServer;
using xxjhServer.DbClss;
using xxjhServer.HelperTools;

public class 攻城战 : IDisposable
{
	private System.Timers.Timer timer_0;

	private System.Timers.Timer timer_1;

	private System.Timers.Timer timer_2;

	private System.Timers.Timer timer_3;

	// Nghiệp vụ: mốc kết thúc chuẩn bị công thành.
	private DateTime _preparationDeadline;

	// Nghiệp vụ: mốc kết thúc giai đoạn tập kết trước giao chiến.
	private DateTime _stagingDeadline;

	// Nghiệp vụ: mốc kết thúc thời gian giao chiến.
	private DateTime _battleDeadline;

	// Nghiệp vụ: thời điểm bắt đầu toàn bộ phiên công thành để giới hạn thời lượng.
	private DateTime _eventStartTime;

	// Nghiệp vụ: lưu trạng thái quyền năng Hỏa Long đang bảo vệ tượng thủ thành.
	public bool DragonPowerReleased;

	// Nghiệp vụ: lưu thời điểm kết thúc giai đoạn hiện tại của công thành chiến.
	public static DateTime CurrentPhaseEndTime;

	// Nghiệp vụ: lưu bang hội chiếm Thiên Ma Thần Cung trước khi công thành bắt đầu.
	public string PreSiegeTempleOccupier;

	// Nghiệp vụ: tham chiếu tượng thủ thành để xử lý tấn công và trạng thái NPC.
	public NpcClass DefendingStatue;

	// wrapper tương thích cho state công thành legacy.
	public bool 火龙之力释放 { get => DragonPowerReleased; set => DragonPowerReleased = value; }
	public static DateTime 当前进程结束时间 { get => CurrentPhaseEndTime; set => CurrentPhaseEndTime = value; }
	public string 攻城前天魔神宫占领者 { get => PreSiegeTempleOccupier; set => PreSiegeTempleOccupier = value; }
	public NpcClass 守城雕像 { get => DefendingStatue; set => DefendingStatue = value; }

	public 攻城战()
	{
		DefendingStatue = null;
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "新攻城战开始");
			}
			World.天魔神宫大门是否死亡 = 0;
			World.天魔神宫东门是否死亡 = 0;
			_eventStartTime = DateTime.Now;
			_preparationDeadline = DateTime.Now.AddMinutes(1.0);
			CurrentPhaseEndTime = _preparationDeadline;
			World.攻城战进程 = 1;
			timer_0 = new System.Timers.Timer(10000.0);
		timer_0.Elapsed += HandleSiegeTimer1;
			timer_0.Enabled = true;
			timer_0.AutoReset = true;
			NpcClass npcClass = World.AddNpc(16430, -430f, -393f, 42001, 0, 0, isOneTimeMonster: true, 600);
			if (npcClass != null)
			{
				npcClass.Max_xxjh_HP += World.城门强化等级 * 250000;
				npcClass.xxjh_HP = npcClass.Max_xxjh_HP;
				npcClass.FLD_DF += World.城门强化等级 * 50;
			}
			NpcClass npcClass2 = World.AddNpc(16431, 50f, 468f, 42001, 1, 0, isOneTimeMonster: true, 600);
			if (npcClass2 != null)
			{
				npcClass2.Max_xxjh_HP += World.城门强化等级 * 250000;
				npcClass2.xxjh_HP = npcClass2.Max_xxjh_HP;
				npcClass2.FLD_DF += World.城门强化等级 * 50;
			}
			DefendingStatue = World.AddNpc(16435, -436f, 530f, 42001, 0, 0, isOneTimeMonster: true, 600);
			PreSiegeTempleOccupier = World.天魔神宫占领者;
			if (World.PhatThongBaoTheLucChienSangMayChuKhac == 1)
			{
				if (World.IDMayChu == 28)
				{
					string text = World.ThoiGianChuanBiCongThanhChien + "分钟后将在银币广场,开启攻城战.请要参加的玩家前往银币广场参加";
					World.conn.SendText("全线公告|" + 3 + "|" + text + "|攻城战");
				}
				else
				{
					string text2 = World.ThoiGianChuanBiCongThanhChien + "分钟后将在" + World.IDMayChu + "线,开启攻城战.请要参加的玩家前往" + World.IDMayChu + "线参加";
					World.conn.SendText("全线公告|" + 3 + "|" + text2 + "|攻城战");
				}
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.CongBoTanCongThanh == 1 && value.TenBangHoi != "")
				{
					天魔神宫.发出攻城战准备开始第一次通知(value);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "攻城战开始 出错：" + ex.StackTrace);
		}
	}

	// Hoàn tất giai đoạn chuẩn bị của sự kiện công thành theo timer.
	public void HandleSiegeTimer1(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "攻城战_时间结束事件1");
		}
		try
		{
			int num = (int)_preparationDeadline.Subtract(DateTime.Now).TotalSeconds;
			if (num > 0)
			{
				return;
			}
			World.攻城战进程 = 2;
			num = 0;
			timer_0.Enabled = false;
			timer_0.Close();
			timer_0.Dispose();
			_stagingDeadline = DateTime.Now.AddMinutes(World.ThoiGianChuanBiCongThanhChien);
			CurrentPhaseEndTime = _stagingDeadline;
			timer_1 = new System.Timers.Timer(10000.0);
			timer_1.Elapsed += HandleSiegeTimer2;
			timer_1.Enabled = true;
			timer_1.AutoReset = true;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 42001)
				{
					value.SendSiegeRemainingTime(180);
				}
				else if (value.CongBoTanCongThanh == 1 && value.TenBangHoi != "")
				{
					天魔神宫.发出攻城战准备开始第二次通知(value);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "攻城战 时间结束事件1 出错：" + ex.StackTrace);
		}
	}

	// Chuyển sự kiện công thành từ chuẩn bị sang trạng thái chiến đấu.
	public void HandleSiegeTimer2(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "攻城战_时间结束事件2");
		}
		try
		{
			int num = (int)_stagingDeadline.Subtract(DateTime.Now).TotalSeconds;
			if (World.攻城战进程 == 3)
			{
				num = 0;
			}
			if (num > 0)
			{
				return;
			}
			World.攻城战进程 = 3;
			num = 0;
			timer_1.Enabled = false;
			timer_1.Close();
			timer_1.Dispose();
			_battleDeadline = DateTime.Now.AddMinutes(World.ThoiLuongCongThanhChien);
			CurrentPhaseEndTime = _battleDeadline;
			timer_2 = new System.Timers.Timer(10000.0);
			timer_2.Elapsed += HandleSiegeTimer3;
			timer_2.Enabled = true;
			timer_2.AutoReset = true;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 42001)
				{
					value.SetPvpMode(2);
					value.SendSiegeRemainingTime(World.ThoiLuongCongThanhChien * 60);
					if (value.BangChuLienMinhMonPhai == World.天魔神宫占领者)
					{
						value.MoveCharacter(-437f, 89f, 15f, 42001);
					}
					else
					{
						value.MoveCharacter(-430f, -660f, 15f, 42001);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "攻城战 时间结束事件2 出错：" + ex.StackTrace);
		}
	}

	// Xử lý tick timer trong giai đoạn chiến đấu của công thành.
	public void HandleSiegeTimer3(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "攻城战_时间结束事件3");
		}
		try
		{
			int num = (int)_battleDeadline.Subtract(DateTime.Now).TotalSeconds;
			if (World.攻城战进程 == 2)
			{
				num = 0;
			}
			if (DateTime.Now.Subtract(_eventStartTime).TotalSeconds > 3600.0)
			{
				num = 0;
				World.发送特殊公告("天魔神宫攻城战时间超过1小时，强制结束攻城战。", 6, "公告");
			}
			if (num > 0)
			{
				return;
			}
			num = 0;
			timer_2.Enabled = false;
			timer_2.Close();
			timer_2.Dispose();
			if (World.攻城战进程 == 3)
			{
				if (World.天魔神宫占领者 != "")
				{
					if (World.天魔神宫占领者 == PreSiegeTempleOccupier)
					{
						xxjhClass.UpdateSiegeTempleOccupation(World.天魔神宫占领者, World.初始占领日期.ToString(), 0, World.MaPhanKhu);
						foreach (Players value in World.allConnectedChars.Values)
						{
							if (value.NhanVatToaDo_BanDo == 42001)
							{
								value.发送守城成功消息(9, World.天魔神宫占领者);
							}
						}
					}
					else
					{
						World.初始占领日期 = int.Parse(Converter.DateTimeToString(DateTime.Now));
						xxjhClass.UpdateSiegeTempleOccupation(World.天魔神宫占领者, Converter.DateTimeToString(DateTime.Now), 0, World.MaPhanKhu);
						foreach (Players value2 in World.allConnectedChars.Values)
						{
							if (value2.NhanVatToaDo_BanDo == 42001)
							{
								value2.发送守城成功消息(11, World.天魔神宫占领者);
								if (value2.BangChuLienMinhMonPhai == PreSiegeTempleOccupier)
								{
									天魔神宫.发送攻城相关BUFF(value2, 是否消失: false);
								}
								else if (value2.BangChuLienMinhMonPhai == World.天魔神宫占领者)
								{
									天魔神宫.发送攻城相关BUFF(value2, 是否消失: false);
								}
							}
						}
					}
				}
				foreach (Players value3 in World.allConnectedChars.Values)
				{
					if (value3.NhanVatToaDo_BanDo != 42001)
					{
						continue;
					}
					if (value3.NhanVatToaDo_BanDo == 42001)
					{
						if (value3.BangChuLienMinhMonPhai == World.天魔神宫占领者)
						{
							Thread.Sleep(100);
							value3.GrantEventReward(3);
						}
						else
						{
							Thread.Sleep(100);
							value3.GrantEventReward(4);
						}
					}
					value3.系统提示("1分钟后将传送出去", 10, "系统提示");
				}
				World.攻城战进程 = 4;
				timer_3 = new System.Timers.Timer(60000.0);
				timer_3.Elapsed += HandleSiegeTimer4;
				timer_3.Enabled = true;
				timer_3.AutoReset = true;
			}
			else
			{
				if (World.攻城战进程 != 2)
				{
					return;
				}
				World.AddNpc(16430, -430f, -393f, 42001, 0, 0, isOneTimeMonster: true, 600);
				World.AddNpc(16431, 50f, 468f, 42001, 1, 0, isOneTimeMonster: true, 600);
				DefendingStatue = World.AddNpc(16435, -436f, 530f, 42001, 0, 0, isOneTimeMonster: true, 600);
				World.攻城战进程 = 3;
				World.天魔神宫大门是否死亡 = 0;
				World.天魔神宫东门是否死亡 = 0;
				_battleDeadline = DateTime.Now.AddMinutes(10.0);
				CurrentPhaseEndTime = _battleDeadline;
				timer_2 = new System.Timers.Timer(10000.0);
				timer_2.Elapsed += HandleSiegeTimer3;
				timer_2.Enabled = true;
				timer_2.AutoReset = true;
				{
					foreach (Players value4 in World.allConnectedChars.Values)
					{
						if (value4.NhanVatToaDo_BanDo == 42001)
						{
							if (value4.CheDoPKCuaNhanVat != 2)
							{
								value4.SetPvpMode(2);
							}
							value4.SendSiegeRemainingTime(600);
							if (value4.BangChuLienMinhMonPhai == World.天魔神宫占领者)
							{
								value4.MoveAfterDeath(-437f, 89f, 15f, 42001);
							}
							else
							{
								value4.MoveAfterDeath(-430f, -660f, 15f, 42001);
							}
						}
					}
					return;
				}
			}
		}
		catch (Exception ex)
		{
			World.攻城.Dispose();
			Form1.WriteLine(1, "攻城战 时间结束事件3 出错：" + ex.StackTrace);
		}
	}

	// Kết thúc vòng đời sự kiện công thành và dọn timer liên quan.
	public void HandleSiegeTimer4(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "攻城战_时间结束事件4");
		}
		try
		{
			timer_3.Enabled = false;
			timer_3.Close();
			timer_3.Dispose();
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 42001)
				{
					value.MoveCharacter(10f, 10f, 15f, 1201);
				}
			}
			Dispose();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "攻城战 时间结束事件4 出错：" + ex.StackTrace);
		}
	}

	public void Dispose()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "攻城战-Dispose");
		}
		World.攻城战进程 = 0;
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
		if (timer_3 != null)
		{
			timer_3.Enabled = false;
			timer_3.Close();
			timer_3.Dispose();
		}
		string text = "攻城战已经结束";
		World.conn.SendText("全线公告|" + 1 + "|" + text + "|攻城战");
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.NhanVatToaDo_BanDo == 42001)
			{
				value.SetPvpMode(0);
				value.MoveCharacter(10f, 10f, 15f, 1201);
			}
		}
		World.攻城 = null;
		World.delNpc(42001, 16430);
		World.delNpc(42001, 16431);
		World.delNpc(42001, 16435);
	}

	// wrapper tương thích cho callback timer công thành legacy.
	public void 时间结束事件1(object sender, ElapsedEventArgs e) => HandleSiegeTimer1(sender, e);
	// wrapper tương thích cho callback timer công thành legacy.
	public void 时间结束事件2(object sender, ElapsedEventArgs e) => HandleSiegeTimer2(sender, e);
	// wrapper tương thích cho callback timer công thành legacy.
	public void 时间结束事件3(object sender, ElapsedEventArgs e) => HandleSiegeTimer3(sender, e);
	// wrapper tương thích cho callback timer công thành legacy.
	public void 时间结束事件4(object sender, ElapsedEventArgs e) => HandleSiegeTimer4(sender, e);
}
