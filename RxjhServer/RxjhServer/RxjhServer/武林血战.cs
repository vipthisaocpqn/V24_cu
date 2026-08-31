using System;
using System.Timers;
using xxjhServer.DbClss;

namespace xxjhServer;

public class 武林血战 : IDisposable
{
	// wrapper tương thích cho timer chuẩn bị Võ Lâm Huyết Chiến.
	// Chinese wrapper tương thích cho timer chuẩn bị Blood War.
	public void 准备记时器结束事件(object source, ElapsedEventArgs e) => HandleBloodWarPreparationTimer(source, e);
	// wrapper tương thích cho timer bắt đầu hiệp 1.
	// Chinese wrapper tương thích cho timer bắt đầu round 1 Blood War.
	public void 开始对战记时器结束事件1(object source, ElapsedEventArgs e) => HandleBloodWarRoundStartTimer1(source, e);
	// wrapper tương thích cho timer nghỉ sau hiệp 1.
	// Chinese wrapper tương thích cho timer nghỉ round 1 Blood War.
	public void 对战休息记时器结束事件1(object source, ElapsedEventArgs e) => HandleBloodWarRoundBreakTimer1(source, e);
	// wrapper tương thích cho timer bắt đầu hiệp 2.
	// Chinese wrapper tương thích cho timer bắt đầu round 2 Blood War.
	public void 开始对战记时器结束事件2(object source, ElapsedEventArgs e) => HandleBloodWarRoundStartTimer2(source, e);
	// wrapper tương thích cho timer nghỉ sau hiệp 2.
	// Chinese wrapper tương thích cho timer nghỉ round 2 Blood War.
	public void 对战休息记时器结束事件2(object source, ElapsedEventArgs e) => HandleBloodWarRoundBreakTimer2(source, e);
	// wrapper tương thích cho timer bắt đầu hiệp 3.
	// Chinese wrapper tương thích cho timer bắt đầu round 3 Blood War.
	public void 开始对战记时器结束事件3(object source, ElapsedEventArgs e) => HandleBloodWarRoundStartTimer3(source, e);
	// wrapper tương thích cho timer kết thúc trận.
	// Chinese wrapper tương thích cho timer kết thúc Blood War.
	public void 结束对战记时器结束事件(object source, ElapsedEventArgs e) => HandleBloodWarEndTimer(source, e);
	// Bộ định thời giai đoạn chuẩn bị Võ Lâm Huyết Chiến.
	private readonly System.Timers.Timer _preparationTimer;

	// Bộ định thời bắt đầu hiệp 1.
	private System.Timers.Timer _roundStartTimer1;

	// Bộ định thời bắt đầu hiệp 2.
	private System.Timers.Timer _roundStartTimer2;

	// Bộ định thời bắt đầu hiệp 3.
	private System.Timers.Timer _roundStartTimer3;

	// Bộ định thời nghỉ giữa hiệp 1 và hiệp 2.
	private System.Timers.Timer _roundBreakTimer1;

	// Bộ định thời nghỉ giữa hiệp 2 và hiệp 3.
	private System.Timers.Timer _roundBreakTimer2;

	// Bộ định thời kết thúc trận Võ Lâm Huyết Chiến.
	private System.Timers.Timer _battleEndTimer;

	// Mốc thời gian kết thúc giai đoạn chuẩn bị.
	private readonly DateTime _preparationDeadline;

	// Mốc thời gian bắt đầu hiệp 1.
	private DateTime _round1StartTime;

	// Mốc thời gian kết thúc hiệp 1 và bắt đầu nghỉ.
	private DateTime _round1BreakTime;

	// Mốc thời gian bắt đầu hiệp 2.
	private DateTime _round2StartTime;

	// Mốc thời gian kết thúc hiệp 2 và bắt đầu nghỉ.
	private DateTime _round2BreakTime;

	// Mốc thời gian bắt đầu hiệp 3.
	private DateTime _round3StartTime;

	// Mốc thời gian kết thúc trận đấu.
	private DateTime _battleEndTime;

	public 武林血战()
	{
		try
		{
			World.武林血战人数 = 0;
			if (World.PhatThongBaoTheLucChienSangMayChuKhac == 1)
			{
				if (World.IDMayChu == 28)
				{
					string text = "3分钟后将在银币广场,开启武林血战.请要参加的玩家前往银币广场找NPC雪中轩进入活动";
					World.conn.SendText("全线公告|" + 3 + "|" + text + "|武林血战");
				}
				else
				{
					string text2 = "3分钟后将在" + World.IDMayChu + "线银币广场,开启武林血战.请要参加的玩家前往" + World.IDMayChu + "线银币广场找NPC雪中轩参加";
					World.conn.SendText("全线公告|" + 3 + "|" + text2 + "|武林血战");
				}
			}
			_preparationDeadline = DateTime.Now.AddMinutes(World.ThoiGianChuanBiVoLamHuyetChien);
			_preparationTimer = new System.Timers.Timer(20000.0);
			_preparationTimer.Elapsed += HandleBloodWarPreparationTimer;
			_preparationTimer.Enabled = true;
			_preparationTimer.AutoReset = true;
			HandleBloodWarPreparationTimer(null, null);
			World.武林血战进程 = 1;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 准备记时器结束事件 出错：" + ex);
		}
	}

	// Xử lý timer đếm ngược giai đoạn chuẩn bị Võ Lâm Huyết Chiến.
	// Nghiệp vụ: xử lý hết thời gian chuẩn bị của trận huyết chiến.
	public void HandleBloodWarPreparationTimer(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "准备记时器结束事件");
		}
		try
		{
			int num = (int)_preparationDeadline.Subtract(DateTime.Now).TotalSeconds;
			if (World.PhatThongBaoTheLucChienSangMayChuKhac == 1)
			{
				if (World.IDMayChu == 28)
				{
					string text = num + "秒后将在银币广场,开启武林血战.请要参加的玩家前往银币广场找NPC雪中轩进入活动";
						World.conn.SendText("全线提示|" + int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[3]) + "|" + text + "|" + World.IDMayChu);
				}
				else
				{
					string text2 = num + "秒后将在" + World.IDMayChu + "线银币广场,开启武林血战.请要参加的玩家前往" + World.IDMayChu + "线银币广场找NPC雪中轩参加";
						World.conn.SendText("全线提示|" + int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[3]) + "|" + text2 + "|" + World.IDMayChu);
				}
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					value.SoNguoiBiGietTrongVoLam = 0;
					value.SendOtherActivityCountdown(num);
				}
				else if (value.Player_Job_leve >= 3)
				{
					value.SoNguoiBiGietTrongVoLam = 0;
				}
			}
			if (num > 0)
			{
				return;
			}
			_preparationTimer.Enabled = false;
			_preparationTimer.Close();
			_preparationTimer.Dispose();
			int num2 = 0;
			string[] array = World.PhanThuongThamGiaVoLamHuyetChien.Split(',');
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (value2.NhanVatToaDo_BanDo != 8001)
				{
					continue;
				}
				num2++;
				if (array.Length >= 2)
				{
					if (int.Parse(array[0]) > 0)
					{
						value2.SendSystemMessage("您参与武林血战系统奖励" + array[0] + "点的元宝", 10, "奖励提示");
					}
					if (int.Parse(array[1]) > 0)
					{
						value2.SendSystemMessage("您参与武林血战系统奖励" + array[1] + "点的武勋", 10, "奖励提示");
					}
					value2.增加属性(int.Parse(array[0]), int.Parse(array[1]));
					value2.UpdateSkillsAndStatus();
				}
			}
			if (num2 >= World.NhanVatVong1VoLamHuyetChien)
			{
				foreach (Players value3 in World.allConnectedChars.Values)
				{
					if (value3.NhanVatToaDo_BanDo == 8001)
					{
						value3.SendSystemMessage("第一回合开始", 22, "武林血战");
						value3.SetPvpMode(2);
					}
				}
				World.武林血战进程 = 2;
				World.武林血战人数 = num2;
				_round1StartTime = DateTime.Now.AddMinutes(World.ThoiGianVong1VoLamHuyetChien);
				_roundStartTimer1 = new System.Timers.Timer(1000.0);
				_roundStartTimer1.Elapsed += HandleBloodWarRoundStartTimer1;
				_roundStartTimer1.Enabled = true;
				_roundStartTimer1.AutoReset = true;
			}
			else
			{
				World.BroadcastGlobalNotice("武林提示", 10, "武林血战参加人数少于" + World.NhanVatVong1VoLamHuyetChien + "人，自动结束活动。传送至银币广场");
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 准备记时器结束事件 出错：" + ex);
		}
	}

	// Xử lý timer bắt đầu hiệp chiến đấu thứ nhất của Võ Lâm Huyết Chiến.
	// Nghiệp vụ: bắt đầu hiệp thi đấu thứ nhất của trận huyết chiến.
	public void HandleBloodWarRoundStartTimer1(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "开始对战记时器结束事件");
		}
		try
		{
			int num = (int)_round1StartTime.Subtract(DateTime.Now).TotalSeconds;
			int num2 = 0;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					num2++;
				}
			}
			if (num2 < World.NhanVatVong1VoLamHuyetChien)
			{
				World.武林血战进程 = 3;
				_roundStartTimer1.Enabled = false;
				_roundStartTimer1.Close();
				_roundStartTimer1.Dispose();
				_round1BreakTime = DateTime.Now.AddMinutes(1.0);
				_roundBreakTimer1 = new System.Timers.Timer(1000.0);
			_roundBreakTimer1.Elapsed += HandleBloodWarRoundBreakTimer1;
				_roundBreakTimer1.Enabled = true;
				_roundBreakTimer1.AutoReset = true;
				string[] array = World.PhanThuongVong1VoLamHuyetChien.Split(',');
				{
					foreach (Players value2 in World.allConnectedChars.Values)
					{
						if (value2.NhanVatToaDo_BanDo != 8001)
						{
							continue;
						}
						value2.HP_NhanVat = value2.NhanVatToiDa_HP;
						value2.NhanVat_MP = value2.NhanVatToiDa_MP;
						value2.UpdateHealthManaSp();
						value2.MoveCharacter(value2.NhanVatToaDo_X, value2.NhanVatToaDo_Y, value2.NhanVatToaDo_Z, 8001);
						value2.SendSystemMessage("第一回合结束,中间休息1分钟,一分钟后开始第二回合", 22, "武林血战");
						if (array.Length >= 2)
						{
							if (int.Parse(array[0]) > 0)
							{
								value2.SendSystemMessage("第一回合胜出系统奖励您" + array[0] + "点的元宝", 10, "奖励提示");
							}
							if (int.Parse(array[1]) > 0)
							{
								value2.SendSystemMessage("第一回合胜出系统奖励您" + array[1] + "点的武勋", 10, "奖励提示");
							}
							value2.增加属性(int.Parse(array[0]), int.Parse(array[1]));
							value2.UpdateSkillsAndStatus();
						}
					}
					return;
				}
			}
			if (num <= 0)
			{
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 开始对战记时器结束事件 出错：" + ex);
		}
	}

	// Xử lý timer nghỉ giữa các hiệp sau hiệp chiến đấu thứ nhất.
	// Nghiệp vụ: xử lý thời gian nghỉ sau hiệp thứ nhất.
	public void HandleBloodWarRoundBreakTimer1(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "开始对战记时器结束事件");
		}
		try
		{
			if ((int)_round1BreakTime.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			World.武林血战进程 = 2;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					value.SendSystemMessage("第二回合开始", 22, "武林血战");
					value.SetPvpMode(2);
				}
			}
			_roundBreakTimer1.Enabled = false;
			_roundBreakTimer1.Close();
			_roundBreakTimer1.Dispose();
			_round2StartTime = DateTime.Now.AddMinutes(World.ThoiGianVong2VoLamHuyetChien);
			_roundStartTimer2 = new System.Timers.Timer(1000.0);
			_roundStartTimer2.Elapsed += HandleBloodWarRoundStartTimer2;
			_roundStartTimer2.Enabled = true;
			_roundStartTimer2.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 开始对战记时器结束事件 出错：" + ex);
		}
	}

	// Xử lý timer bắt đầu hiệp chiến đấu thứ hai của Võ Lâm Huyết Chiến.
	// Nghiệp vụ: bắt đầu hiệp thi đấu thứ hai của trận huyết chiến.
	public void HandleBloodWarRoundStartTimer2(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "开始对战记时器结束事件");
		}
		try
		{
			int num = (int)_round2StartTime.Subtract(DateTime.Now).TotalSeconds;
			int num2 = 0;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					num2++;
				}
			}
			if (num2 < World.NhanVatVong2VoLamHuyetChien)
			{
				World.武林血战进程 = 3;
				_roundStartTimer2.Enabled = false;
				_roundStartTimer2.Close();
				_roundStartTimer2.Dispose();
				_round2BreakTime = DateTime.Now.AddMinutes(1.0);
				_roundBreakTimer2 = new System.Timers.Timer(1000.0);
			_roundBreakTimer2.Elapsed += HandleBloodWarRoundBreakTimer2;
				_roundBreakTimer2.Enabled = true;
				_roundBreakTimer2.AutoReset = true;
				string[] array = World.PhanThuongVong2VoLamHuyetChien.Split(',');
				{
					foreach (Players value2 in World.allConnectedChars.Values)
					{
						if (value2.NhanVatToaDo_BanDo != 8001)
						{
							continue;
						}
						value2.HP_NhanVat = value2.NhanVatToiDa_HP;
						value2.NhanVat_MP = value2.NhanVatToiDa_MP;
						value2.UpdateHealthManaSp();
						value2.MoveCharacter(value2.NhanVatToaDo_X, value2.NhanVatToaDo_Y, value2.NhanVatToaDo_Z, 8001);
						value2.SendSystemMessage("第二回合结束,中间休息1分钟,一分钟后开始第三回合", 22, "武林血战");
						if (array.Length >= 2)
						{
							if (int.Parse(array[0]) > 0)
							{
								value2.SendSystemMessage("第二回合胜出系统奖励您" + array[0] + "点的元宝", 10, "奖励提示");
							}
							if (int.Parse(array[1]) > 0)
							{
								value2.SendSystemMessage("第二回合胜出系统奖励您" + array[1] + "点的武勋", 10, "奖励提示");
							}
							value2.增加属性(int.Parse(array[0]), int.Parse(array[1]));
							value2.UpdateSkillsAndStatus();
						}
					}
					return;
				}
			}
			if (num <= 0)
			{
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 开始对战记时器结束事件 出错：" + ex);
		}
	}

	// Xử lý timer nghỉ giữa các hiệp sau hiệp chiến đấu thứ hai.
	// Nghiệp vụ: xử lý thời gian nghỉ sau hiệp thứ hai.
	public void HandleBloodWarRoundBreakTimer2(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "开始对战记时器结束事件");
		}
		try
		{
			if ((int)_round2BreakTime.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			World.武林血战进程 = 2;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					value.SendSystemMessage("第三回合开始", 22, "武林血战");
				}
			}
			_roundBreakTimer2.Enabled = false;
			_roundBreakTimer2.Close();
			_roundBreakTimer2.Dispose();
			_round3StartTime = DateTime.Now.AddMinutes(World.ThoiGianVong3VoLamHuyetChien);
			_roundStartTimer3 = new System.Timers.Timer(1000.0);
			_roundStartTimer3.Elapsed += HandleBloodWarRoundStartTimer3;
			_roundStartTimer3.Enabled = true;
			_roundStartTimer3.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 开始对战记时器结束事件 出错：" + ex);
		}
	}

	// Xử lý timer bắt đầu hiệp chiến đấu thứ ba của Võ Lâm Huyết Chiến.
	// Nghiệp vụ: bắt đầu hiệp thi đấu thứ ba của trận huyết chiến.
	public void HandleBloodWarRoundStartTimer3(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "开始对战记时器结束事件");
		}
		try
		{
			if ((int)_round3StartTime.Subtract(DateTime.Now).TotalSeconds <= 0)
			{
				Dispose();
			}
			int num = 0;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					num++;
				}
			}
			if (num != World.NhanVatVong3VoLamHuyetChien)
			{
				return;
			}
			World.武林血战进程 = 2;
			_roundStartTimer3.Enabled = false;
			_roundStartTimer3.Close();
			_roundStartTimer3.Dispose();
			_battleEndTime = DateTime.Now.AddMinutes(World.ThoiGianVong3VoLamHuyetChien);
			_battleEndTimer = new System.Timers.Timer(1000.0);
			_battleEndTimer.Elapsed += HandleBloodWarEndTimer;
			_battleEndTimer.Enabled = true;
			_battleEndTimer.AutoReset = true;
			string[] array = World.PhanThuongVong3VoLamHuyetChien.Split(',');
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (value2.NhanVatToaDo_BanDo != 8001)
				{
					continue;
				}
				value2.NhanVat_MP = value2.NhanVatToiDa_MP;
				value2.HP_NhanVat = value2.NhanVatToiDa_HP;
				value2.UpdateHealthManaSp();
				value2.MoveCharacter(value2.NhanVatToaDo_X, value2.NhanVatToaDo_Y, value2.NhanVatToaDo_Z, 8001);
				if (array.Length >= 2)
				{
					if (int.Parse(array[0]) > 0)
					{
						value2.SendSystemMessage("第三回合胜出系统奖励您" + array[0] + "点的元宝", 10, "奖励提示");
					}
					if (int.Parse(array[1]) > 0)
					{
						value2.SendSystemMessage("第三回合胜出系统奖励您" + array[1] + "点的武勋", 10, "奖励提示");
					}
					value2.增加属性(int.Parse(array[0]), int.Parse(array[1]));
					value2.UpdateSkillsAndStatus();
				}
				int num2 = value2.GetInventoryEmptySlot(value2);
				if (num2 != -1)
				{
					value2.AddItem(BitConverter.GetBytes(xxjhClass.GetDBItmeId()), BitConverter.GetBytes(World.GoiPhanThuongVoLamHuyetChien), num2, BitConverter.GetBytes(1), new byte[60]);
					value2.SendSystemMessage("武林血战第一名奖励礼包。");
				}
				else
				{
					value2.SendSystemMessage("背包没空位了。");
				}
				value2.SendSystemMessage("全部回合结束", 22, "武林血战");
				if (value2.NhanVat_TangTrongChienDau_HP > 0)
				{
					value2.NhanVat_TangTrongChienDau_HP = 0;
				}
				value2.HP_NhanVat = value2.NhanVatToiDa_HP;
				if (value2.NhanVat_TangTrongChienDau_MP > 0)
				{
					value2.NhanVat_TangTrongChienDau_MP = 0;
				}
				value2.NhanVat_MP = value2.NhanVatToiDa_MP;
				value2.UpdateHealthManaSp();
				value2.MoveCharacter(-75f, 15f, 15f, 1201);
				World.BroadcastGlobalNotice("武林血战", 10, "恭喜玩家[" + value2.UserName + "]取得武林血战的最后胜利");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 开始对战记时器结束事件 出错：" + ex);
		}
	}

	// Xử lý timer kết thúc toàn bộ trận Võ Lâm Huyết Chiến.
	// Nghiệp vụ: kết thúc trận huyết chiến và chốt trạng thái thi đấu.
	public void HandleBloodWarEndTimer(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "结束对战记时器结束事件");
		}
		try
		{
			if ((int)_battleEndTime.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					value.SendSystemMessage("全部回合结束", 22, "武林血战");
					if (value.NhanVat_TangTrongChienDau_HP > 0)
					{
						value.NhanVat_TangTrongChienDau_HP = 0;
					}
					value.HP_NhanVat = value.NhanVatToiDa_HP;
					if (value.NhanVat_TangTrongChienDau_MP > 0)
					{
						value.NhanVat_TangTrongChienDau_MP = 0;
					}
					value.HP_NhanVat = value.NhanVatToiDa_MP;
					value.UpdateHealthManaSp();
					value.MoveCharacter(-75f, 15f, 15f, 1201);
					value.SetPvpMode(0);
				}
			}
			_battleEndTimer.Enabled = false;
			_battleEndTimer.Close();
			_battleEndTimer.Dispose();
			Dispose();
		}
		catch (Exception ex)
		{
			Dispose();
			Form1.WriteLine(1, "武林血战 结束对战记时器结束事件 出错：" + ex);
		}
	}

	public void Dispose()
	{
		try
		{
			World.武林血战进程 = 0;
			if (_preparationTimer != null)
			{
				_preparationTimer.Enabled = false;
				_preparationTimer.Close();
				_preparationTimer.Dispose();
			}
			if (_roundStartTimer1 != null)
			{
				_roundStartTimer1.Enabled = false;
				_roundStartTimer1.Close();
				_roundStartTimer1.Dispose();
			}
			if (_roundStartTimer2 != null)
			{
				_roundStartTimer2.Enabled = false;
				_roundStartTimer2.Close();
				_roundStartTimer2.Dispose();
			}
			if (_roundStartTimer3 != null)
			{
				_roundStartTimer3.Enabled = false;
				_roundStartTimer3.Close();
				_roundStartTimer3.Dispose();
			}
			if (_battleEndTimer != null)
			{
				_battleEndTimer.Enabled = false;
				_battleEndTimer.Close();
				_battleEndTimer.Dispose();
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					if (value.NhanVat_TangTrongChienDau_HP > 0)
					{
						value.NhanVat_TangTrongChienDau_HP = 0;
					}
					value.HP_NhanVat = value.NhanVatToiDa_HP;
					if (value.NhanVat_TangTrongChienDau_MP > 0)
					{
						value.NhanVat_TangTrongChienDau_MP = 0;
					}
					value.HP_NhanVat = value.NhanVatToiDa_MP;
					value.UpdateHealthManaSp();
					value.MoveCharacter(-75f, 15f, 15f, 1201);
					value.SoNguoiBiGietTrongVoLam = 0;
					value.SetPvpMode(0);
				}
			}
			World.个人血战 = null;
			Form1.WriteLine(22, "武林血战活动结束");
			string text = "武林血战活动已经结束";
				World.conn.SendText("全线公告|" + 1 + "|" + text + "|武林血战");
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 Dispose() 出错：" + ex);
		}
	}
}
