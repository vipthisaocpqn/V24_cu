using System;
using System.Data;
using System.Timers;
using xxjhServer.DbClss;

namespace xxjhServer;

public class 仙魔大战Class : IDisposable
{
	private string jlsqlzj = string.Empty;

	private System.Timers.Timer _immortalDemonTimer1;

	private System.Timers.Timer _immortalDemonTimer2;

	private System.Timers.Timer _immortalDemonTimer3;

	private System.Timers.Timer _immortalDemonTimer4;

	private System.Timers.Timer _immortalDemonTimer5;

	private readonly DateTime kssj;

	private DateTime _battleStartTime;

	private int _countdownSeconds;

	private int _eventTime;

	public 仙魔大战Class()
	{
		try
		{
			World.仙魔Top.Clear();
			if (World.PhatThongBaoTheLucChienSangMayChuKhac == 1)
			{
				if (World.IDMayChu == 28)
				{
					string text = World.ThoiGianChuanBiTranChienTienMa + "分钟后将在银币广场,开启仙魔大战.请要参加的玩家前往银币广场参加";
					World.conn.SendText("全线公告|" + 3 + "|" + text + "|仙魔大战");
				}
				else
				{
					string text2 = World.ThoiGianChuanBiTranChienTienMa + "分钟后将在" + World.IDMayChu + "线,开启仙魔大战.请要参加的玩家前往" + World.IDMayChu + "线参加";
					World.conn.SendText("全线公告|" + 3 + "|" + text2 + "|仙魔大战");
				}
			}
			kssj = DateTime.Now.AddMinutes(World.ThoiGianChuanBiTranChienTienMa);
			World.仙魔大战进程 = 1;
			World.仙魔大战正分数 = 0;
			World.仙魔大战邪分数 = 0;
			_immortalDemonTimer1 = new System.Timers.Timer(20000.0);
			_immortalDemonTimer1.Elapsed += HandleImmortalDemonTimer1;
			_immortalDemonTimer1.Enabled = true;
			_immortalDemonTimer1.AutoReset = true;
			HandleImmortalDemonTimer1(null, null);
			World.conn.SendText("仙魔大战进程|" + World.仙魔大战进程);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "仙魔大战 EventClass 出错：" + ex);
		}
	}

	// Nghiệp vụ: đếm ngược và khởi động chiến trường tiên ma.
	public void HandleImmortalDemonTimer1(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = (int)kssj.Subtract(DateTime.Now).TotalSeconds;
			if (num <= 0)
			{
				World.仙魔大战进程 = 2;
				World.仙魔大战正分数 = 0;
				World.仙魔大战邪分数 = 0;
				World.conn.SendText("仙魔大战进程|" + World.仙魔大战进程);
				num = 0;
			}
			_countdownSeconds = num;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (World.PhatThongBaoTheLucChienSangMayChuKhac == 1)
				{
					if (World.IDMayChu == 28)
					{
						string text = num + "秒后将在银币广场,开启仙魔大战.请要参加的玩家前往银币广场参加";
						World.conn.SendText("全线提示|" + int.Parse(World.MauThongBaoxoiDoMoHopVaGietNguoi[3]) + "|" + text + "|" + World.IDMayChu);
					}
					else
					{
						string text2 = num + "秒后将在" + World.IDMayChu + "线,开启仙魔大战.请要参加的玩家前往" + World.IDMayChu + "线参加";
						World.conn.SendText("全线提示|" + int.Parse(World.MauThongBaoxoiDoMoHopVaGietNguoi[3]) + "|" + text2 + "|" + World.IDMayChu);
					}
				}
				if (value.NhanVatToaDo_BanDo == 41001)
				{
					value.SendImmortalDemonWarStartCountdown(_countdownSeconds);
				}
				if (!World.申请仙魔大战人物列表.ContainsKey(value.UserName))
				{
					if (value.Player_Job_leve >= 2 && value.NhanVatToaDo_BanDo != 41001 && value.CoTuThamGiaDaiChienTienMaHayKhong != 1)
					{
						value.SendImmortalDemonWarInvitation();
						if (_countdownSeconds / 60 != 0)
						{
							value.SendSystemMessage("离仙魔大战开始及参加申请还剩下" + _countdownSeconds + "秒。请点此报名", 50, "系统提示");
						}
						else
						{
							value.SendSystemMessage("仙魔大战离开始不足" + _countdownSeconds + "秒。请尽快报名", 50, "系统提示");
						}
					}
				}
				else if (_countdownSeconds / 60 != 0)
				{
					value.SendSystemMessage("离仙魔大战开始及参加还剩下" + _countdownSeconds + "秒。你已经报名不要下线", 50, "系统提示");
				}
				else
				{
					value.SendSystemMessage("仙魔大战离开始不足" + _countdownSeconds + "秒。你已经报名不要下线", 50, "系统提示");
				}
			}
			if (_countdownSeconds > 0)
			{
				return;
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			bool flag = true;
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				switch (num2)
				{
				case 0:
					num3 = -100;
					num4 = 150;
					break;
				case 1:
					num3 = -100;
					num4 = -250;
					break;
				case 2:
					num3 = 100;
					num4 = -50;
					break;
				case 3:
					num3 = -250;
					num4 = -50;
					break;
				}
				if (value2.NhanVatToaDo_BanDo == 41001)
				{
						value2.MoveCharacter(num3, num4, 15f, 41001);
						value2.SetPvpMode(1);
					flag = false;
				}
				num2++;
				if (num2 >= 4)
				{
					num2 = 0;
				}
			}
			if (flag)
			{
				Dispose();
				return;
			}
			_immortalDemonTimer1.Enabled = false;
			_immortalDemonTimer1.Close();
			_immortalDemonTimer1.Dispose();
			World.仙魔大战进程 = 3;
			World.conn.SendText("仙魔大战进程|" + World.仙魔大战进程);
			_battleStartTime = DateTime.Now.AddMinutes(World.ThoiLuongTranChienTienMa);
			_immortalDemonTimer2 = new System.Timers.Timer(10000.0);
			_immortalDemonTimer2.Elapsed += HandleImmortalDemonTimer2;
			_immortalDemonTimer2.Enabled = true;
			_immortalDemonTimer2.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "仙魔大战 时间结束事件1 出错：" + ex);
		}
	}

	// Nghiệp vụ: xử lý thời lượng giao chiến tiên ma.
	public void HandleImmortalDemonTimer2(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = (World.仙魔大战时间 = (int)_battleStartTime.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 41001)
				{
					value.发送仙魔大战消息2();
					value.SendCountdownPrompt(num);
				}
			}
			if (num <= 0)
			{
				_immortalDemonTimer2.Enabled = false;
				_immortalDemonTimer2.Close();
				_immortalDemonTimer2.Dispose();
				World.仙魔大战进程 = 4;
				World.conn.SendText("仙魔大战进程|" + World.仙魔大战进程);
				_immortalDemonTimer3 = new System.Timers.Timer(30000.0);
				_immortalDemonTimer3.Elapsed += HandleImmortalDemonTimer3;
				_immortalDemonTimer3.Enabled = true;
				_immortalDemonTimer3.AutoReset = false;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "仙魔大战 时间结束事件2 出错：" + ex);
		}
	}

	// Nghiệp vụ: tổng kết điểm và chuẩn bị phần thưởng tiên ma.
	public void HandleImmortalDemonTimer3(object source, ElapsedEventArgs e)
	{
		try
		{
			foreach (仙魔大战top value in World.仙魔Top.Values)
			{
				try
				{
					DBA.ExeSqlCommand($"INSExT INTO 荣誉仙魔排行 (人物名,帮派,势力,等级,杀人数,死亡数,分区信息)values('{value.人物名}','{value.帮派}','{value.势力}',{value.等级},{value.杀人数},{value.死亡数},'{World.MaPhanKhu}')");
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "仙魔大战 Set个人荣誉数据() 出错：" + ex);
				}
			}
			World.仙魔Top.Clear();
			if (World.仙魔大战正分数 > World.仙魔大战邪分数)
			{
				_eventTime = 1;
				jlsqlzj = "仙族";
				World.BroadcastSystemNotice("仙魔大战结束仙族胜利", 6, "公告");
			}
			else if (World.仙魔大战正分数 == World.仙魔大战邪分数)
			{
				_eventTime = 3;
				jlsqlzj = string.Empty;
				World.BroadcastSystemNotice("仙魔大战结束双方平局", 6, "公告");
			}
			else
			{
				_eventTime = 2;
				jlsqlzj = "魔族";
				World.BroadcastSystemNotice("仙魔大战结束魔族胜利", 6, "公告");
			}
			try
			{
				foreach (Players value2 in World.allConnectedChars.Values)
				{
					if (value2.NhanVatToaDo_BanDo != 41001)
					{
						continue;
					}
					value2.SendImmortalDemonWarEndMessage(_eventTime);
					if (jlsqlzj != string.Empty)
					{
						if (value2.PheTrongDaiChienChinhTa == jlsqlzj)
						{
							value2.GrantEventReward(1);
							int num = value2.GetInventoryEmptySlot(value2);
							if (num != -1)
							{
								value2.AddItem(BitConverter.GetBytes(xxjhClass.GetDBItmeId()), BitConverter.GetBytes(1008000388), num, BitConverter.GetBytes(1), new byte[60]);
								value2.SendSystemMessage("获得[胜利的庆祝]道具[30分钟经验300%]。");
							}
							else
							{
								value2.SendSystemMessage("背包没空位了。");
							}
						}
						else
						{
							value2.GrantEventReward(2);
							int num2 = value2.GetInventoryEmptySlot(value2);
							if (num2 != -1)
							{
								value2.AddItem(BitConverter.GetBytes(xxjhClass.GetDBItmeId()), BitConverter.GetBytes(1008000389), num2, BitConverter.GetBytes(1), new byte[60]);
								value2.SendSystemMessage("获得[崛起的斗志]道具[30分钟经验150%]。");
							}
							else
							{
								value2.SendSystemMessage("背包没空位了。");
							}
						}
					}
					else
					{
						value2.GrantEventReward(5);
					}
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "仙魔大战 奖励随机盒子 出错：" + ex2);
			}
			try
			{
				奖励前三名();
			}
			catch (Exception ex3)
			{
				Form1.WriteLine(1, "仙魔大战 奖励前三名() 出错：" + ex3);
			}
			World.仙魔大战进程 = 5;
			foreach (Players value3 in World.allConnectedChars.Values)
			{
				if (value3.NhanVatToaDo_BanDo == 41001 && jlsqlzj != string.Empty)
				{
					value3.SendSystemMessage("请胜方[" + jlsqlzj + "]等待30秒，准备好击杀超级BOSS,五分钟内没击杀死自动传送出去。");
				}
			}
			World.conn.SendText("仙魔大战进程|" + World.仙魔大战进程);
			_battleStartTime = DateTime.Now.AddSeconds(330.0);
			_immortalDemonTimer3.Enabled = false;
			_immortalDemonTimer3.Close();
			_immortalDemonTimer3.Dispose();
			_immortalDemonTimer4 = new System.Timers.Timer(15000.0);
			_immortalDemonTimer4.Elapsed += HandleImmortalDemonTimer4;
			_immortalDemonTimer4.Enabled = true;
			_immortalDemonTimer4.AutoReset = true;
			_immortalDemonTimer5 = new System.Timers.Timer(15000.0);
			_immortalDemonTimer5.Elapsed += HandleImmortalDemonTimer5;
			_immortalDemonTimer5.Enabled = true;
			_immortalDemonTimer5.AutoReset = true;
		}
		catch (Exception ex4)
		{
			Form1.WriteLine(1, "仙魔大战 时间结束事件3 出错：" + ex4);
		}
	}

	public void 奖励前三名()
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("Select TOP 1 * from 荣誉仙魔排行 where 分区信息='" + World.MaPhanKhu + "'Order By 杀人数 Desc");
		if (dBToDataTable == null)
		{
			return;
		}
		if (dBToDataTable.Rows.Count > 0)
		{
			for (int i = 0; i < dBToDataTable.Rows.Count; i++)
			{
				Players players = World.检查玩家name(dBToDataTable.Rows[i]["人物名"].ToString());
				if (players != null && i == 0)
				{
					int num = players.GetInventoryEmptySlot(players);
					if (num != -1)
					{
						players.AddItem(BitConverter.GetBytes(xxjhClass.GetDBItmeId()), BitConverter.GetBytes(World.GoiPhanThuongHangNhat), num, BitConverter.GetBytes(1), new byte[60]);
						players.SendSystemMessage("仙魔大战第一名奖励礼包。");
					}
					else
					{
						players.SendSystemMessage("背包没空位了。");
					}
				}
			}
		}
		dBToDataTable.Dispose();
	}

	// Nghiệp vụ: xử lý thời gian giữ chiến trường sau khi phân thắng bại.
	public void HandleImmortalDemonTimer4(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = (World.仙魔大战时间 = (int)_battleStartTime.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 41001 && value.PheTrongDaiChienChinhTa != jlsqlzj)
				{
					value.PheTrongDaiChienChinhTa = string.Empty;
					value.SoNguoiBiGietTrongDaiChien_ChinhTa = 0;
					value.SoNguoiChetTrongDaiChien_ChinhTa = 0;
					value.MoveCharacter(-5f, -8f, 15f, 1201);
					value.SetPvpMode(0);
				}
			}
			if (num > 0)
			{
				foreach (Players value2 in World.allConnectedChars.Values)
				{
					if (value2.NhanVatToaDo_BanDo == 41001)
					{
						value2.SendSystemMessage("仙魔大战[获胜方]还剩[" + num + "]秒传出.请速度击杀BOSS获得极品奖励....", 3, "系统提示");
					}
				}
				return;
			}
			_immortalDemonTimer4.Enabled = false;
			_immortalDemonTimer4.Close();
			_immortalDemonTimer4.Dispose();
			World.仙魔大战进程 = 6;
			World.conn.SendText("仙魔大战进程|" + World.仙魔大战进程);
			foreach (Players value3 in World.allConnectedChars.Values)
			{
				if (value3.NhanVatToaDo_BanDo == 41001)
				{
					value3.PheTrongDaiChienChinhTa = string.Empty;
					value3.SoNguoiBiGietTrongDaiChien_ChinhTa = 0;
					value3.SoNguoiChetTrongDaiChien_ChinhTa = 0;
					value3.MoveCharacter(-5f, -8f, 15f, 1201);
					value3.SetPvpMode(0);
				}
			}
			Dispose();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "仙魔大战 时间结束事件4 出错：" + ex);
		}
	}

	// Nghiệp vụ: triệu hồi BOSS thưởng của chiến trường tiên ma.
	public void HandleImmortalDemonTimer5(object source, ElapsedEventArgs e)
	{
		try
		{
			_immortalDemonTimer5.Enabled = false;
			_immortalDemonTimer5.Close();
			_immortalDemonTimer5.Dispose();
			World.AddNpc(16763, -100f, -50f, 41001);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "仙魔大战时间结束事件5 出错：" + ex);
		}
	}

	// wrapper tương thích cho các callback timer tiên ma legacy.
	// wrapper tương thích: xử lý timer chiến Tiên Ma số 1.
	public void 时间结束事件1(object timerSource, ElapsedEventArgs timerEvent) => HandleImmortalDemonTimer1(timerSource, timerEvent);
	// wrapper tương thích: xử lý timer chiến Tiên Ma số 2.
	public void 时间结束事件2(object timerSource, ElapsedEventArgs timerEvent) => HandleImmortalDemonTimer2(timerSource, timerEvent);
	// wrapper tương thích: xử lý timer chiến Tiên Ma số 3.
	public void 时间结束事件3(object timerSource, ElapsedEventArgs timerEvent) => HandleImmortalDemonTimer3(timerSource, timerEvent);
	// wrapper tương thích: xử lý timer chiến Tiên Ma số 4.
	public void 时间结束事件4(object timerSource, ElapsedEventArgs timerEvent) => HandleImmortalDemonTimer4(timerSource, timerEvent);
	// wrapper tương thích: xử lý timer chiến Tiên Ma số 5.
	public void 时间结束事件5(object timerSource, ElapsedEventArgs timerEvent) => HandleImmortalDemonTimer5(timerSource, timerEvent);

	public void Dispose()
	{
		try
		{
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 41001)
				{
					value.PheTrongDaiChienChinhTa = string.Empty;
					value.SoNguoiBiGietTrongDaiChien_ChinhTa = 0;
					value.SoNguoiChetTrongDaiChien_ChinhTa = 0;
					value.MoveCharacter(-5f, -50f, 15f, 1201);
					value.SetPvpMode(0);
				}
			}
			World.仙魔大战进程 = 0;
			World.仙魔大战时间 = 0;
			World.仙魔大战正分数 = 0;
			World.仙魔大战邪分数 = 0;
			World.仙魔大战正人数 = 0;
			World.仙魔大战邪人数 = 0;
			World.conn.SendText("仙魔大战进程|" + World.仙魔大战进程);
			World.conn.SendText("仙魔大战人数|" + World.仙魔大战正人数 + "|" + World.仙魔大战邪人数);
			if (World.仙魔大战掉线玩家.Count > 0)
			{
				World.仙魔大战掉线玩家.Clear();
			}
			if (_immortalDemonTimer1 != null)
			{
				_immortalDemonTimer1.Enabled = false;
				_immortalDemonTimer1.Close();
				_immortalDemonTimer1.Dispose();
				_immortalDemonTimer1 = null;
			}
			if (_immortalDemonTimer2 != null)
			{
				_immortalDemonTimer2.Enabled = false;
				_immortalDemonTimer2.Close();
				_immortalDemonTimer2.Dispose();
				_immortalDemonTimer2 = null;
			}
			if (_immortalDemonTimer3 != null)
			{
				_immortalDemonTimer3.Enabled = false;
				_immortalDemonTimer3.Close();
				_immortalDemonTimer3.Dispose();
				_immortalDemonTimer3 = null;
			}
			if (_immortalDemonTimer4 != null)
			{
				_immortalDemonTimer4.Enabled = false;
				_immortalDemonTimer4.Close();
				_immortalDemonTimer4.Dispose();
				_immortalDemonTimer4 = null;
			}
			if (_immortalDemonTimer5 != null)
			{
				_immortalDemonTimer5.Enabled = false;
				_immortalDemonTimer5.Close();
				_immortalDemonTimer5.Dispose();
				_immortalDemonTimer5 = null;
			}
			World.申请仙魔大战人物列表.Clear();
			if (World.仙魔大战 != null)
			{
				World.delBoss(41001, 16763);
				World.仙魔大战 = null;
				string text = "仙魔大战活动已经结束";
				World.conn.SendText("全线公告|" + 1 + "|" + text + "|仙魔大战");
				DBA.ExeSqlCommand("DELETE  FROM  仙魔记录", "GameLog");
				Form1.WriteLine(55, "活动删除仙魔大战");
			}
		}
		catch
		{
			Form1.WriteLine(1, "仙魔大战时间结束事件6 出错：");
		}
	}
}
