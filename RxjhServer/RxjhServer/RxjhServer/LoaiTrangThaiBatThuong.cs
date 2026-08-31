using System;
using System.Timers;
using xxjhServer.HelperTools;

namespace xxjhServer;

public class LoaiTrangThaiBatThuong : IDisposable
{
	public System.Timers.Timer npcyd;

	public System.Timers.Timer yczt;

	public double ycztsl;

	public DateTime time;

	public Players player;

	public Players playerS;

	public NpcClass Npc;

	public int NpcplayerId;

	// Nghiệp vụ: timer kết thúc hiệu ứng bất thường trên nhân vật.
	public System.Timers.Timer StatusExpirationTimer { get => npcyd; set => npcyd = value; }
	// Nghiệp vụ: timer xử lý nhịp hiệu ứng chảy máu hoặc giảm mana.
	public System.Timers.Timer PeriodicEffectTimer { get => yczt; set => yczt = value; }
	// Nghiệp vụ: lượng sát thương định kỳ của hiệu ứng.
	public double PeriodicEffectAmount { get => ycztsl; set => ycztsl = value; }
	// Nghiệp vụ: thời điểm hiệu ứng hết hạn.
	public DateTime ExpirationTime { get => time; set => time = value; }
	// Nghiệp vụ: nhân vật đang chịu hiệu ứng.
	public Players AffectedPlayer { get => player; set => player = value; }
	// Nghiệp vụ: nhân vật phụ dùng cho hiệu ứng diện rộng.
	public Players SecondaryAffectedPlayer { get => playerS; set => playerS = value; }
	// Nghiệp vụ: quái vật hoặc chủ thể liên quan tới hiệu ứng.
	public NpcClass AffectedNpc { get => Npc; set => Npc = value; }
	// Nghiệp vụ: mã nhân vật gây hiệu ứng độc.
	public int EffectSourcePlayerId { get => 下毒人物; set => 下毒人物 = value; }

	private int statusOwnerIdValue;

	private double statusAmountValue;

	public int 下毒人物;

	public int FLD_PID
	{
		get
		{
			return statusOwnerIdValue;
		}
		set
		{
			statusOwnerIdValue = value;
		}
	}

	public double FLD_NUM
	{
		get
		{
			return statusAmountValue;
		}
		set
		{
			statusAmountValue = value;
		}
	}

	public void Dispose()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-Dispose");
		}
		if (npcyd != null)
		{
			npcyd.Enabled = false;
			npcyd.Close();
			npcyd.Dispose();
			npcyd = null;
		}
		if (yczt != null)
		{
			yczt.Enabled = false;
			yczt.Close();
			yczt.Dispose();
			yczt = null;
		}
		player = null;
		Npc = null;
	}

	// Nghiệp vụ: tạo hiệu ứng bất thường cơ bản trên người chơi.
	public LoaiTrangThaiBatThuong(Players player, int duration, int statusId, double statusAmount)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-NEW");
		}
		FLD_PID = statusId;
		FLD_NUM = statusAmount;
		time = DateTime.Now;
		time = time.AddMilliseconds(duration);
		player = player;
		npcyd = new System.Timers.Timer(duration);
		npcyd.Elapsed += HandleStatusExpiration;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
			ApplyStatusEffect(FLD_PID, 1, (int)statusAmount, duration / 1000);
	}

	// Nghiệp vụ: tạo hiệu ứng bất thường theo chu kỳ và chủ thể gây độc.
	public LoaiTrangThaiBatThuong(Players player, int duration, int statusId, double statusAmount, int tickInterval, int poisonOwnerId)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-NEW");
		}
		FLD_PID = statusId;
		FLD_NUM = statusAmount;
		time = DateTime.Now;
		time = time.AddMilliseconds(duration);
		player = player;
		下毒人物 = poisonOwnerId;
		npcyd = new System.Timers.Timer(duration);
		npcyd.Elapsed += HandleStatusExpiration;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
			ApplyStatusEffect(FLD_PID, 1, (int)statusAmount, duration / 1000, tickInterval);
	}

	// Khởi tạo hiệu ứng chảy máu áp dụng lên nhân vật.
	public void StartBleedingPlayerEffect(double effectAmount)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-异常状态类出血人物");
		}
		ycztsl = effectAmount;
		yczt = new System.Timers.Timer(1000.0);
		yczt.Elapsed += yczt_Elapsed;
		yczt.Enabled = true;
		yczt.AutoReset = true;
	}

	// Khởi tạo hiệu ứng chảy máu áp dụng lên quái vật.
	public void StartBleedingMonsterEffect(Players player, double effectAmount)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-异常状态类出血怪物");
		}
		playerS = player;
		ycztsl = effectAmount;
		yczt = new System.Timers.Timer(1000.0);
		yczt.Elapsed += yczt_Elapsed;
		yczt.Enabled = true;
		yczt.AutoReset = true;
	}

	// Khởi tạo hiệu ứng chảy máu diện rộng từ Hồng Triều Tán.
	public void StartBleedingRedTideEffect(double effectAmount)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-异常状态类出血红潮散");
		}
		ycztsl = effectAmount;
		yczt = new System.Timers.Timer(3000.0);
		yczt.Elapsed += yczt_Elapsed;
		yczt.Enabled = true;
		yczt.AutoReset = true;
	}

	// Khởi tạo hiệu ứng giảm MP định kỳ trên nhân vật.
	public void StartManaDrainEffect(double effectAmount)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-异常状态类出血");
		}
		ycztsl = effectAmount;
		yczt = new System.Timers.Timer(3000.0);
		yczt.Elapsed += HandleManaDrainTick;
		yczt.Enabled = true;
		yczt.AutoReset = true;
	}

	// Áp dụng một nhịp giảm MP định kỳ cho nhân vật đang bị hiệu ứng.
	public void HandleManaDrainTick(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "yczt_Elapsed");
		}
		if (player != null && !player.PlayerDeath && !player.DangThoat && !player.GiaoDich.DangGiaoDich && !player.IsWarehouseOpen && !player.DangVaoCuaHang)
		{
			player.NhanVat_MP -= (int)ycztsl;
			if (player.NhanVat_MP <= 0)
			{
				player.NhanVat_MP = 0;
			}
			player.UpdateHealthManaSp();
		}
	}

	public void yczt_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "yczt_Elapsed");
		}
		if (player != null)
		{
			if (player.PlayerDeath || player.DangThoat || player.GiaoDich.DangGiaoDich || player.IsWarehouseOpen || player.DangVaoCuaHang)
			{
				return;
			}
			player.HP_NhanVat -= (int)ycztsl;
			if (player.HP_NhanVat <= 0)
			{
				player.HandleCharacterDeath(下毒人物);
				if (yczt != null)
				{
					yczt.Enabled = false;
					yczt.Close();
					yczt.Dispose();
					yczt = null;
				}
			}
			player.UpdateHealthManaSp();
		}
		else
		{
			if (Npc == null)
			{
				return;
			}
			Npc.xxjh_HP -= (int)ycztsl;
			Npc.Play_Add(playerS, (int)ycztsl);
			if (Npc.xxjh_HP <= 0)
			{
				Npc.SendDeathData(NpcplayerId);
				if (yczt != null)
				{
					yczt.Enabled = false;
					yczt.Close();
					yczt.Dispose();
					yczt = null;
				}
			}
		}
	}

	// Nghiệp vụ: tạo hiệu ứng bất thường lên NPC và liên kết người chơi liên quan.
	public LoaiTrangThaiBatThuong(NpcClass npc, int npcPlayerId, int duration, int statusId, double statusAmount)
	{
		NpcplayerId = npcPlayerId;
		FLD_PID = statusId;
		time = DateTime.Now;
		time = time.AddMilliseconds(duration);
		Npc = npc;
		npcyd = new System.Timers.Timer(duration);
		npcyd.Elapsed += HandleStatusExpiration;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
		FLD_NUM = statusAmount;
			ApplyStatusEffect(FLD_PID, 1, (int)statusAmount, duration / 1000);
	}

	// Nghiệp vụ: tạo hiệu ứng bất thường có cả người chơi và NPC tham gia.
	public LoaiTrangThaiBatThuong(Players player, NpcClass npc, int npcPlayerId, int duration, int statusId, double statusAmount)
	{
		playerS = player;
		NpcplayerId = npcPlayerId;
		FLD_PID = statusId;
		time = DateTime.Now;
		time = time.AddMilliseconds(duration);
		Npc = npc;
		npcyd = new System.Timers.Timer(duration);
		npcyd.Elapsed += HandleStatusExpiration;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
		FLD_NUM = statusAmount;
			ApplyStatusEffect(FLD_PID, 1, (int)statusAmount, duration / 1000);
	}

	// Nghiệp vụ: tạo hiệu ứng bất thường định kỳ trên NPC.
	public LoaiTrangThaiBatThuong(NpcClass npc, int npcPlayerId, int duration, int statusId, double statusAmount, int tickInterval)
	{
		NpcplayerId = npcPlayerId;
		FLD_PID = statusId;
		time = DateTime.Now;
		time = time.AddMilliseconds(duration);
		Npc = npc;
		npcyd = new System.Timers.Timer(duration);
		npcyd.Elapsed += HandleStatusExpiration;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
		FLD_NUM = statusAmount;
			ApplyStatusEffect(FLD_PID, 1, (int)statusAmount, duration / 1000, tickInterval);
	}

	// Kết thúc thời hạn hiệu ứng và giải phóng timer trạng thái.
	public void HandleStatusExpiration(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "时间结束事件1");
		}
		ClearExpiredStatus();
	}

	// Dọn trạng thái khi hiệu ứng bất thường kết thúc hoàn toàn.
	public void ClearExpiredStatus()
	{
		int num = 0;
		try
		{
			if (npcyd != null)
			{
				num = 1;
				npcyd.Enabled = false;
				num = 2;
				npcyd.Close();
				num = 3;
				npcyd.Dispose();
				num = 4;
				npcyd = null;
			}
			num = 5;
			LoaiTrangThaiBatThuong value;
			if (Npc != null)
			{
				num = 6;
				if (Npc.异常状态 != null)
				{
					num = 7;
					Npc.异常状态.TryRemove(FLD_PID, out value);
				}
				num = 8;
				switch (FLD_PID)
				{
				case 9:
				case 22:
					Npc.FLD_JSDF = 0.0;
					break;
				case 25:
					Npc.FLD_JSAT = 0.0;
					break;
				case 44:
					if (World.CoBatVuNoDienRongCuaYamaHayKhong == 1)
					{
						Npc.TriggerYanwangBurst(playerS, NpcplayerId);
					}
					break;
				}
				num = 9;
				ApplyStatusEffect(FLD_PID, 0, 0, 0);
				num = 10;
				Dispose();
			}
			else if (player != null)
			{
				num = 11;
				switch (FLD_PID)
				{
				case 1:
					player.NguCoMeHonHuong_GiamTanCong = 0.0;
					player.UpdateSkillsAndStatus();
					break;
				case 13:
					player.ThapHuongNhuyenCanTan_GiamTanCong = 0.0;
					player.UpdateSkillsAndStatus();
					break;
				case 22:
					player.CamSu_DuongMinhXuanHieu_GiamTanCong = 0.0;
					player.UpdateSkillsAndStatus();
					break;
				case 14:
					player.TieuGapTan_GiamPhongThu = 0.0;
					player.UpdateSkillsAndStatus();
					break;
				case 25:
					player.CamSu_TieuHuongVuDa_GiamPhongThu = 0.0;
					player.UpdateSkillsAndStatus();
					break;
				case 3:
					player.TrungDoc = false;
					break;
				case 4:
					player.KhoaNhanVat = false;
					break;
				case 12:
					player.ThienThuy_GiamSinhMenh = 0.0;
					player.UpdateHealthManaSp();
					break;
				case 15:
					player.MeHonTan_GiamNoiCong = 0.0;
					player.UpdateHealthManaSp();
					break;
				case 8:
					player.KhoaNhanVat = false;
					break;
				case 9:
					player.addFLD_追加百分比_防御(0.07);
					player.UpdateSkillsAndStatus();
					break;
				case 17:
					player.KhoaNhanVat = false;
					break;
				case 26:
					player.KhoaNhanVat = false;
					break;
				case 54:
					player.KhoaNhanVat = false;
					break;
				case 28:
					player.CheDoAnToan = 1;
					player.KhoaNhanVat = false;
					break;
				}
				num = 22;
				if (player.TrangThaiBatThuong != null)
				{
					num = 23;
					player.TrangThaiBatThuong.TryRemove(FLD_PID, out value);
				}
				num = 24;
				ApplyStatusEffect(FLD_PID, 0, 0, 0);
				num = 25;
				Dispose();
			}
		}
		catch (Exception ex)
		{
			playerS.SoLanBaoLoi++;
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(100, num + "|异常状态类时间结束事件出错[" + FLD_PID + "]" + ex);
			}
		}
		finally
		{
			Dispose();
		}
	}

	// Gửi hiệu ứng trạng thái có nhịp thực thi định kỳ tới client.
	public void ApplyStatusEffect(int statusId, int enabled, int statusAmount, int duration, int tickInterval)
	{
		int statusIdentifier = statusId; int enabledFlag = enabled; int statusAmountValue = statusAmount; int durationValue = duration; int tickIntervalValue = tickInterval;
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-状态效果");
		}
		byte[] array = Converter.hexStringToByte("AA5546003527401538008C0300002C0100000900000001000000000000006016A2496016A2492600000014000000000000008C030000E80300000900000001000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(statusIdentifier), 0, array, 18, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(statusIdentifier), 0, array, 58, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(enabledFlag), 0, array, 22, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(enabledFlag), 0, array, 62, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(durationValue), 0, array, 38, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(tickIntervalValue), 0, array, 54, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(statusAmountValue), 0, array, 42, 4);
		if (player != null)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 14, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (player.Client != null)
			{
				player.Client.SendMultiPacket(array, array.Length);
			}
			player.BroadcastMultiplePacketsToNearbyPlayers(array, array.Length);
		}
		else if (Npc != null)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(Npc.FLD_INDEX), 0, array, 14, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(Npc.FLD_INDEX), 0, array, 4, 2);
			Npc.BroadcastData(array, array.Length);
		}
	}

	// Gửi hiệu ứng trạng thái không có tham số nhịp thực thi mở rộng.
	public void ApplyStatusEffect(int statusId, int enabled, int statusAmount, int duration)
	{
		int statusIdentifier = statusId; int enabledFlag = enabled; int statusAmountValue = statusAmount; int durationValue = duration;
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-状态效果");
		}
		byte[] array = Converter.hexStringToByte("AA5546003527401538008C0300002C0100000900000001000000000000006016A2496016A2492600000014000000000000008C030000E80300000900000001000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(statusIdentifier), 0, array, 18, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(statusIdentifier), 0, array, 58, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(enabledFlag), 0, array, 22, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(enabledFlag), 0, array, 62, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(durationValue), 0, array, 38, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(statusAmountValue), 0, array, 42, 4);
		if (player != null)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 14, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (player.Client != null)
			{
				player.Client.SendMultiPacket(array, array.Length);
			}
			player.BroadcastMultiplePacketsToNearbyPlayers(array, array.Length);
		}
		else if (Npc != null)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(Npc.FLD_INDEX), 0, array, 14, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(Npc.FLD_INDEX), 0, array, 4, 2);
			Npc.BroadcastData(array, array.Length);
		}
	}

	// wrapper tương thích cho callback hết hạn hiệu ứng.
	// wrapper tương thích: xử lý timer hết hạn trạng thái bất thường.
	public void 时间结束事件1(object timerSource, ElapsedEventArgs timerEvent) => HandleStatusExpiration(timerSource, timerEvent);
	// wrapper tương thích cho dọn trạng thái đã hết hạn.
	public void 时间结束事件() => ClearExpiredStatus();
	// wrapper tương thích cho nhịp giảm MP định kỳ.
	// wrapper tương thích: xử lý tick trừ nội lực theo timer trạng thái.
	public void yczt_Elapsed蓝(object timerSource, ElapsedEventArgs timerEvent) => HandleManaDrainTick(timerSource, timerEvent);
	// wrapper tương thích cho áp dụng status có chu kỳ.
	public void 状态效果(int statusId, int enabled, int statusAmount, int duration, int tickInterval) => ApplyStatusEffect(statusId, enabled, statusAmount, duration, tickInterval);
	// wrapper tương thích cho áp dụng status cơ bản.
	public void 状态效果(int statusId, int enabled, int statusAmount, int duration) => ApplyStatusEffect(statusId, enabled, statusAmount, duration);

	// wrapper tương thích cho hiệu ứng chảy máu nhân vật.
	public void 异常状态类出血人物(double effectAmount) => StartBleedingPlayerEffect(effectAmount);
	// wrapper tương thích cho hiệu ứng chảy máu quái vật.
	public void 异常状态类出血怪物(Players player, double effectAmount) => StartBleedingMonsterEffect(player, effectAmount);
	// wrapper tương thích cho hiệu ứng chảy máu diện rộng.
	public void 异常状态类出血红潮散(double effectAmount) => StartBleedingRedTideEffect(effectAmount);
	// wrapper tương thích cho hiệu ứng giảm MP định kỳ.
	public void 异常状态类掉蓝(double effectAmount) => StartManaDrainEffect(effectAmount);
}
