using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Timers;
using xxjhServer.HelperTools;

namespace xxjhServer;

public class 讨伐战系统
{
	// wrapper tương thích cho timer phụ bản 1.
	public void 时间结束事件1(object sender, ElapsedEventArgs e) => HandleExpeditionTimer1(sender, e);
	// wrapper tương thích cho timer phụ bản 2.
	public void 时间结束事件2(object sender, ElapsedEventArgs e) => HandleExpeditionTimer2(sender, e);
	// Chạy timer chuẩn bị và cập nhật trạng thái phụ bản.
	// Nghiệp vụ: chạy timer chuẩn bị phụ bản thảo phạt.
	public void RunExpeditionPreparationTimer(object sender, ElapsedEventArgs e) => HandleExpeditionTimer1(sender, e);
	// Chạy timer kết thúc và phát kết quả phụ bản.
	// Nghiệp vụ: chạy timer kết thúc phụ bản thảo phạt.
	public void RunExpeditionCompletionTimer(object sender, ElapsedEventArgs e) => HandleExpeditionTimer2(sender, e);
	// wrapper tương thích cho buff phần thưởng thảo phạt.
	// wrapper tương thích cho buff phần thưởng thảo phạt.
	public void 讨伐奖励buff() => ApplyExpeditionRewardBuff();
	// wrapper tương thích cho trạng thái Hỏa Long.
	// wrapper tương thích cho trạng thái giải phóng Hỏa Long.
	public static void 地狱火龙释放状态() => ReleaseHellfireDragonStatus();
	// Áp dụng buff phần thưởng sau khi hoàn thành phụ bản.
	// Nghiệp vụ: áp dụng trạng thái phần thưởng phụ bản.
	public void ApplyExpeditionRewardState() => ApplyExpeditionRewardBuff();
	// Giải phóng trạng thái boss Hỏa Long khi phụ bản kết thúc.
	// Nghiệp vụ: giải phóng trạng thái boss phụ bản sau khi kết thúc.
	public void ReleaseExpeditionBossState() => ReleaseHellfireDragonStatus();
	// wrapper tương thích cho thông báo vào phụ bản.
	public static void 进入副本提示(Players player, int time) => SendExpeditionEntryNotice(player, time);
	// wrapper tương thích cho thông báo kết quả phụ bản.
	public static void 讨伐副本结束提示(bool 讨伐结果) => SendExpeditionxesultNotice(讨伐结果);
	public static int 讨伐副本进程;

	public static int 讨伐副本占领者;

	public static int 火龙释放的状态ID;

	public DateTime 讨伐副本进行中结束时间;

	private System.Timers.Timer timer_0;

	private System.Timers.Timer timer_1;

	public static ConcurrentDictionary<int, NpcClass> 讨伐战副本怪物数据列表;

	public bool 主怪死亡状态;

	// Trạng thái tiến trình hiện tại của phụ bản thảo phạt dùng cho điều phối timer.
	public static int ExpeditionProgress { get => 讨伐副本进程; set => 讨伐副本进程 = value; }
	// ID đội đang chiếm quyền phụ bản để kiểm tra quyền vào và kết quả.
	public static int ExpeditionOccupier { get => 讨伐副本占领者; set => 讨伐副本占领者 = value; }
	// ID trạng thái Hỏa Long cần giải phóng khi phụ bản kết thúc.
	public static int HellfirexeleaseStatusId { get => 火龙释放的状态ID; set => 火龙释放的状态ID = value; }
	// Thời điểm kết thúc phụ bản dùng để tính thời gian còn lại.
	public DateTime ExpeditionEndTime { get => 讨伐副本进行中结束时间; set => 讨伐副本进行中结束时间 = value; }
	// Danh sách NPC của phụ bản được dùng khi khởi tạo và dọn quái.
	public static ConcurrentDictionary<int, NpcClass> ExpeditionNpcData { get => 讨伐战副本怪物数据列表; set => 讨伐战副本怪物数据列表 = value; }
	// Cờ xác định quái chủ đã chết để điều khiển trạng thái kết thúc phụ bản.
	public bool MainBossDead { get => 主怪死亡状态; set => 主怪死亡状态 = value; }

	public 讨伐战系统()
	{
		ExpeditionProgress = 1;
		ExpeditionNpcData = new ConcurrentDictionary<int, NpcClass>();
		ExpeditionEndTime = DateTime.Now.AddMinutes(World.讨伐副本时长);
		timer_0 = new System.Timers.Timer(60000.0);
		timer_0.Elapsed += HandleExpeditionTimer1;
		timer_0.Enabled = true;
		timer_0.AutoReset = true;
		NpcClass npcClass = World.AddNpc2(16555, -65f, 49f, 43001, isOneTimeMonster: false, 10);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16556, -3f, -106f, 43001, isOneTimeMonster: true, 10);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16557, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16557, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16557, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16557, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16600, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16602, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16602, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16604, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16604, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16604, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16604, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16607, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16607, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16607, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		npcClass = World.AddNpc2(16607, 0f, 0f, 43001, isOneTimeMonster: false, 25);
		ExpeditionNpcData.TryAdd(npcClass.FLD_INDEX, npcClass);
		MainBossDead = false;
	}

	// Xử lý timer đầu tiên của phụ bản thảo phạt.
	// Nghiệp vụ: xử lý lõi timer chuẩn bị phụ bản.
	public void HandleExpeditionTimer1(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "讨伐副本_时间结束事件1");
		}
		try
		{
			int num = (int)ExpeditionEndTime.Subtract(DateTime.Now).TotalSeconds;
			if (ExpeditionProgress == 2)
			{
				num = 0;
			}
			if (num > 0)
			{
				ReleaseExpeditionBossState();
				return;
			}
			if (ExpeditionProgress == 2)
			{
				SendExpeditionxesultNotice(expeditionResult: true);
			}
			else
			{
				SendExpeditionxesultNotice(expeditionResult: false);
			}
			foreach (NpcClass value in ExpeditionNpcData.Values)
			{
					value.SendDeathData(0);
				MapClass.delnpc(43001, value.FLD_INDEX);
			}
			ExpeditionProgress = 2;
			timer_0.Enabled = false;
			timer_0.Close();
			timer_0.Dispose();
			timer_1 = new System.Timers.Timer(30000.0);
			timer_1.Elapsed += HandleExpeditionTimer2;
			timer_1.Enabled = true;
			timer_1.AutoReset = true;
		}
		catch
		{
			Form1.WriteLine(0, "讨伐副本_时间结束出错1");
		}
	}

	// Xử lý timer thứ hai của phụ bản thảo phạt.
	// Nghiệp vụ: xử lý lõi timer hoàn tất phụ bản.
	public void HandleExpeditionTimer2(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "讨伐副本_时间结束事件2");
		}
		try
		{
			timer_1.Enabled = false;
			timer_1.Close();
			timer_1.Dispose();
			Dispose();
		}
		catch
		{
			Form1.WriteLine(0, "讨伐副本_时间结束出错2");
		}
	}

	// Nghiệp vụ: giải phóng tài nguyên hệ thống phụ bản.
	public void Dispose()
	{
		try
		{
			ExpeditionProgress = 0;
			ExpeditionOccupier = 0;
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
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 43001)
				{
					value.副本复活剩余次数 = 0;
					value.发送副本复活剩余次数();
					value.TongSatThuongKhiDanhBoss = 0;
				value.MoveCharacter(406f, -95f, 15f, 1201);
				}
			}
			if (ExpeditionNpcData != null)
			{
				foreach (NpcClass value2 in ExpeditionNpcData.Values)
				{
					value2.Dispose();
				}
				ExpeditionNpcData.Clear();
				ExpeditionNpcData = null;
			}
			World.讨伐战副本 = null;
			World.讨伐队伍名 = string.Empty;
		}
		catch
		{
			Form1.WriteLine(0, "讨伐副本_结束出错");
		}
	}

	// Áp dụng buff phần thưởng cho người tham gia thảo phạt.
	// Nghiệp vụ: áp dụng buff phần thưởng cho người tham gia phụ bản.
	public void ApplyExpeditionRewardBuff()
	{
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.NhanVatToaDo_BanDo == 43001)
			{
				if (value.DanhSachTrangThaiThem.ContainsKey(1008002150))
				{
					value.DanhSachTrangThaiThem[1008002150].ClearAdditionalStatus();
				}
				LoaiTrangThaiThem 追加状态类2 = new LoaiTrangThaiThem(value, 7200000, 1008002150, 1);
				value.DanhSachTrangThaiThem.TryAdd(追加状态类2.FLD_PID, 追加状态类2);
				value.ApplyStatusEffect(BitConverter.GetBytes(1008002150), 1, 7200000);
				value.TruySatThemQuaiVatTanCong += 100;
				value.ThaoPhatThemPhongThu += 100;
				int num = value.GetInventoryEmptySlotPosition();
				if (num >= 0)
				{
					value.AddItemWithAttributes(1000001595, num, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				value.UpdateSkillsAndStatus();
				value.BroadcastPlayerData();
			}
		}
	}

	// Phát trạng thái Hỏa Long Địa Ngục cho phụ bản thảo phạt.
	// Nghiệp vụ: dọn trạng thái hiệu ứng boss Hỏa Long.
	public static void ReleaseHellfireDragonStatus()
	{
		Random random = new Random(DateTime.Now.Millisecond);
		HellfirexeleaseStatusId = random.Next(0, 5);
		byte[] array = Converter.hexStringToByte("AA55AA0000000105A40008003B000000000002000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(HellfirexeleaseStatusId), 0, array, 18, 4);
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.Client != null)
			{
				value.Client.Send(array, array.Length);
			}
		}
		switch (HellfirexeleaseStatusId)
		{
		case 0:
		{
			ConcurrentDictionary<int, NpcClass> concurrentDictionary5 = MapClass.GetnpcPID(43001, 16600);
			{
				foreach (NpcClass value2 in concurrentDictionary5.Values)
				{
					value2.ApplyHellfireDragonDungeonEffect();
					Thread.Sleep(1);
				}
				break;
			}
		}
		case 1:
		{
			ConcurrentDictionary<int, NpcClass> concurrentDictionary4 = MapClass.GetnpcPID(43001, 16602);
			{
				foreach (NpcClass value3 in concurrentDictionary4.Values)
				{
					value3.ApplyHellfireDragonDungeonEffect();
					Thread.Sleep(1);
				}
				break;
			}
		}
		case 2:
		{
			ConcurrentDictionary<int, NpcClass> concurrentDictionary3 = MapClass.GetnpcPID(43001, 16604);
			{
				foreach (NpcClass value4 in concurrentDictionary3.Values)
				{
					value4.ApplyHellfireDragonDungeonEffect();
					Thread.Sleep(1);
				}
				break;
			}
		}
		case 3:
		{
			ConcurrentDictionary<int, NpcClass> concurrentDictionary2 = MapClass.GetnpcPID(43001, 16607);
			{
				foreach (NpcClass value5 in concurrentDictionary2.Values)
				{
					value5.ApplyHellfireDragonDungeonEffect();
					Thread.Sleep(1);
				}
				break;
			}
		}
		case 4:
		{
			ConcurrentDictionary<int, NpcClass> concurrentDictionary = MapClass.GetnpcPID(43001, 16557);
			{
				foreach (NpcClass value6 in concurrentDictionary.Values)
				{
					value6.ApplyHellfireDragonDungeonEffect();
					Thread.Sleep(1);
				}
				break;
			}
		}
		}
	}

	// Gửi thông báo thời gian vào phụ bản thảo phạt cho người chơi.
	// Nghiệp vụ: gửi thông báo thời gian vào phụ bản.
	public static void SendExpeditionEntryNotice(Players player, int time)
	{
		byte[] array = Converter.hexStringToByte("AA55AA0075050105A40008000A00000001000100000000000000100E000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		if (player.Client != null)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(time), 0, array, 26, 4);
			player.Client.Send(array, array.Length);
		}
	}

	// Gửi thông báo kết quả kết thúc phụ bản thảo phạt.
	// Nghiệp vụ: gửi thông báo kết quả phụ bản cho người chơi.
	public static void SendExpeditionxesultNotice(bool expeditionResult)
	{
		byte[] array = Converter.hexStringToByte("AA55AA0075050105A400080006000000010078000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		if (expeditionResult)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 16, 1);
		}
		else
		{
			Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 16, 1);
		}
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.NhanVatToaDo_BanDo == 43001 && value.Client != null)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(value.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
				value.Client.Send(array, array.Length);
			}
		}
	}
}
