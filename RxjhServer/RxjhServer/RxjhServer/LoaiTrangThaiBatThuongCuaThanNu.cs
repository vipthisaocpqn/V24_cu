using System;
using System.Timers;
using xxjhServer.HelperTools;

namespace xxjhServer;

public class LoaiTrangThaiBatThuongCuaThanNu : IDisposable
{
	public System.Timers.Timer npcyd;

	public System.Timers.Timer yczt;

	public DateTime time;

	public Players player;

	public NpcClass Npc;

	private int _FLD_PID;

	private double _FLD_NUM;

	private double _damage;

	// Nghiệp vụ: timer kết thúc hiệu ứng bất thường của Thần Nữ.
	public System.Timers.Timer DeityStatusTimer { get => npcyd; set => npcyd = value; }
	// Nghiệp vụ: timer xử lý nhịp hiệu ứng của Thần Nữ.
	public System.Timers.Timer DeityPeriodicTimer { get => yczt; set => yczt = value; }
	// Nghiệp vụ: thời điểm hiệu ứng Thần Nữ hết hạn.
	public DateTime DeityStatusExpiration { get => time; set => time = value; }
	// Nghiệp vụ: nhân vật chịu hiệu ứng Thần Nữ.
	public Players DeityAffectedPlayer { get => player; set => player = value; }

	public int FLD_PID
	{
		get
		{
			return _FLD_PID;
		}
		set
		{
			_FLD_PID = value;
		}
	}

	public double FLD_NUM
	{
		get
		{
			return _FLD_NUM;
		}
		set
		{
			_FLD_NUM = value;
		}
	}

	private double 伤害
	{
		get
		{
			return _damage;
		}
		set
		{
			_damage = value;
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

	// Nghiệp vụ: tạo hiệu ứng trạng thái đặc biệt của thần nữ trên người chơi.
	public LoaiTrangThaiBatThuongCuaThanNu(Players player, int duration, int statusId, double statusAmount, double damage)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-NEW");
		}
		FLD_PID = statusId;
		FLD_NUM = statusAmount;
		this.伤害 = damage;
		time = DateTime.Now;
		time = time.AddMilliseconds(duration);
		player = player;
		npcyd = new System.Timers.Timer(duration);
		npcyd.Elapsed += HandleGoddessStatusExpiration;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
		状态效果(FLD_PID, 1, (int)statusAmount, duration / 1000);
	}

	// Kết thúc timer hiệu ứng trạng thái của Thần Nữ.
	public void HandleGoddessStatusExpiration(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "时间结束事件1");
		}
		ClearGoddessStatus();
	}

	// Dọn tài nguyên khi trạng thái Thần Nữ kết thúc.
	public void ClearGoddessStatus()
	{
		if (npcyd != null)
		{
			npcyd.Enabled = false;
			npcyd.Close();
			npcyd.Dispose();
			npcyd = null;
		}
		if (player == null || player.Client.IsOfflineTraining)
		{
			Dispose();
			return;
		}
		if (!player.DangThoat && player.Client.xunning)
		{
			try
			{
				switch (FLD_PID)
				{
				case 52:
					player.FLD_ThanNu_Them_TanCong = 0;
					player.FLD_ThanNu_Them_PhongThu = 0;
					player.UpdateSkillsAndStatus();
					break;
				case 34:
					player.FLD_ThanNu_Giam_TanCong = 0;
					player.FLD_ThanNu_Giam_PhongThu = 0;
					player.UpdateSkillsAndStatus();
					break;
				case 35:
					player.FLD_ThanNu_Giam_TanCong = 0;
					player.FLD_ThanNu_Giam_PhongThu = 0;
					player.UpdateSkillsAndStatus();
					break;
				case 42:
					player.属性封印 = 0.0;
					player.UpdateSkillsAndStatus();
					break;
				case 44:
					player.触发人物阎王爆();
					break;
				case 882:
					player.FLD_SoAmVoHuanGiamSatThuong = 0.0;
					player.UpdateHealthManaSp();
					break;
				case 242:
					player.FLD_NhanVat_Them_TanCong -= 15;
					if (player.FLD_NhanVat_Them_TanCong < 0)
					{
						player.FLD_NhanVat_Them_TanCong = 0;
					}
					player.FLD_NhanVat_Them_PhongThu -= 15;
					if (player.FLD_NhanVat_Them_PhongThu < 0)
					{
						player.FLD_NhanVat_Them_PhongThu = 0;
					}
					player.NhanVatThemToiDa_HP -= 300;
					player.NhanVatThemToiDa_MP -= 300;
					player.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.2;
					player.FLD_QuaCuoi_Them_DaThuocTinh = 0;
					player.UpdateSkillsAndStatus();
					player.UpdateHealthManaSp();
					break;
				}
				player.TrangThaiBatThuongCuaThanNu.TryRemove(FLD_PID, out var _);
				神女状态效果(FLD_PID);
				Dispose();
				return;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "神女异常状态类 时间结束事件出错：[" + FLD_PID + "]" + ex);
				return;
			}
			finally
			{
				Dispose();
			}
		}
		if (player.TrangThaiBatThuongCuaThanNu != null)
		{
			player.TrangThaiBatThuongCuaThanNu.Clear();
		}
		Dispose();
	}

	// Gửi hiệu ứng trạng thái Thần Nữ tới nhân vật và người chơi lân cận.
	public void ApplyGoddessStatusEffect(int statusId)
	{
		int statusIdentifier = statusId;
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-状态效果");
		}
		byte[] array = Converter.hexStringToByte("AA553E00250040153800000000002500000034000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(statusIdentifier), 0, array, 18, 4);
		if (player != null)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 14, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (player.Client != null)
			{
				player.Client.Send(array, array.Length);
			}
			player.BroadcastDataToNearbyPlayers(array, array.Length);
		}
	}

	// Gửi trạng thái Thần Nữ có thời lượng và số lượng tới client.
	public void ApplyGoddessTimedStatus(int statusId, int enabled, int statusAmount, int duration)
	{
		int statusIdentifier = statusId; int enabledFlag = enabled; int statusAmountValue = statusAmount; int durationValue = duration;
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "异常状态类-状态效果");
		}
		byte[] array = Converter.hexStringToByte("AA5546003527401538008C0300002C0100000900000001000000000000006016A2496016A2492600000014000000000000008C030000E80300000900000001000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(statusIdentifier), 0, array, 18, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(statusIdentifier), 0, array, 58, 4);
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

	// wrapper tương thích cho timer hết hạn trạng thái Thần Nữ.
	// wrapper tương thích: xử lý timer hết hạn trạng thái thần nữ.
	public void 神女时间结束事件(object timerSource, ElapsedEventArgs timerEvent) => HandleGoddessStatusExpiration(timerSource, timerEvent);
	// wrapper tương thích cho dọn trạng thái Thần Nữ.
	public void 时间结束事件() => ClearGoddessStatus();
	// wrapper tương thích cho hiệu ứng trạng thái Thần Nữ.
	public void 神女状态效果(int statusId) => ApplyGoddessStatusEffect(statusId);
	// wrapper tương thích cho trạng thái Thần Nữ có thời lượng.
	public void 状态效果(int statusId, int enabled, int statusAmount, int duration) => ApplyGoddessTimedStatus(statusId, enabled, statusAmount, duration);
}
