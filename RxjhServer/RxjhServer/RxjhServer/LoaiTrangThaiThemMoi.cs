using System;
using System.Timers;

namespace xxjhServer;

public class LoaiTrangThaiThemMoi : IDisposable
{
	public System.Timers.Timer npcyd;

	public DateTime time;

	public Players player;

	private int statusOwnerIdValue;

	private int statusQuantityValue;

	private int statusQuantityValueType;

	// Nghiệp vụ: timer kết thúc trạng thái cộng thêm mới.
	public System.Timers.Timer NewAdditionalStatusTimer { get => npcyd; set => npcyd = value; }
	// Nghiệp vụ: thời điểm trạng thái cộng thêm mới hết hạn.
	public DateTime NewAdditionalStatusExpiration { get => time; set => time = value; }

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

	public int 数量
	{
		get
		{
			return statusQuantityValue;
		}
		set
		{
			statusQuantityValue = value;
		}
	}

	public int 数量类型
	{
		get
		{
			return statusQuantityValueType;
		}
		set
		{
			statusQuantityValueType = value;
		}
	}

	public int FLD_sj => getsj();

	public int getsj()
	{
		return (int)time.Subtract(DateTime.Now).TotalMilliseconds;
	}

	public void Dispose()
	{
		if (npcyd != null)
		{
			npcyd.Enabled = false;
			npcyd.Close();
			npcyd.Dispose();
			npcyd = null;
		}
		player = null;
	}

	// Nghiệp vụ: tạo hiệu ứng trạng thái mới theo vật phẩm và số lượng áp dụng.
	public LoaiTrangThaiThemMoi(Players player, int itemId, int duration, int quantity, int quantityType)
	{
		FLD_PID = itemId;
		this.数量 = quantity;
		this.数量类型 = quantityType;
		time = DateTime.Now;
		time = time.AddMilliseconds(duration);
		player = player;
		npcyd = new System.Timers.Timer(duration);
		npcyd.Elapsed += HandleNewStatusTimer2;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
	}

	// Xử lý timer của hiệu ứng trạng thái mới.
	public void HandleNewStatusTimer2(object source, ElapsedEventArgs e)
	{
		ClearNewStatus();
	}

	// Dọn tài nguyên khi hiệu ứng trạng thái mới kết thúc.
	public void ClearNewStatus()
	{
		if (npcyd != null)
		{
			npcyd.Enabled = false;
			npcyd.Close();
			npcyd.Dispose();
			npcyd = null;
		}
		if (player == null)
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
				case 1:
					if (数量类型 == 2)
					{
						player.delFLD_追加百分比_攻击(0.01 * (double)数量);
						if (player.FLD_ThemPhanTram_TanCong < 0.0)
						{
							player.FLD_ThemPhanTram_TanCong = 0.0;
						}
					}
					else if (数量类型 == 1)
					{
						player.FLD_NhanVat_Them_TanCong -= 数量;
						if (player.FLD_NhanVat_Them_TanCong < 0)
						{
							player.FLD_NhanVat_Them_TanCong = 0;
						}
					}
					player.UpdateSkillsAndStatus();
					break;
				case 2:
					if (数量类型 == 2)
					{
						player.delFLD_追加百分比_防御(0.01 * (double)数量);
						if (player.FLD_ThemPhanTram_PhongThu < 0.0)
						{
							player.FLD_ThemPhanTram_PhongThu = 0.0;
						}
					}
					else if (数量类型 == 1)
					{
						player.FLD_NhanVat_Them_PhongThu -= 数量;
						if (player.FLD_NhanVat_Them_PhongThu < 0)
						{
							player.FLD_NhanVat_Them_PhongThu = 0;
						}
					}
					player.UpdateSkillsAndStatus();
					break;
				case 3:
					if (数量类型 == 2)
					{
						player.FLD_ThemPhanTram_HP_Max -= 0.01 * (double)数量;
						if (player.FLD_ThemPhanTram_HP_Max < 0.0)
						{
							player.FLD_ThemPhanTram_HP_Max = 0.0;
						}
					}
					else if (数量类型 == 1)
					{
						player.NhanVatThemToiDa_HP -= 数量;
						if (player.NhanVatThemToiDa_HP < 0)
						{
							player.NhanVatThemToiDa_HP = 0;
						}
					}
					if (player.HP_NhanVat > player.NhanVatToiDa_HP)
					{
						player.HP_NhanVat = player.NhanVatToiDa_HP;
					}
					player.UpdateHealthManaSp();
					break;
				case 4:
					if (数量类型 == 2)
					{
						player.FLD_ThemPhanTram_MP_Max -= 0.01 * (double)数量;
						if (player.FLD_ThemPhanTram_MP_Max < 0.0)
						{
							player.FLD_ThemPhanTram_MP_Max = 0.0;
						}
					}
					else if (数量类型 == 1)
					{
						player.NhanVatThemToiDa_MP -= 数量;
						if (player.NhanVatThemToiDa_MP < 0)
						{
							player.NhanVatThemToiDa_MP = 0;
						}
					}
					if (player.NhanVat_MP > player.NhanVatToiDa_MP)
					{
						player.NhanVat_MP = player.NhanVatToiDa_MP;
					}
					player.UpdateHealthManaSp();
					break;
				case 5:
					if (数量类型 == 2)
					{
						player.FLD_ThemPhanTram_ChinhXac -= 0.01 * (double)数量;
						if (player.FLD_ThemPhanTram_ChinhXac < 0.0)
						{
							player.FLD_ThemPhanTram_ChinhXac = 0.0;
						}
						player.UpdateSkillsAndStatus();
					}
					else if (数量类型 == 1)
					{
						player.FLD_NhanVat_Them_ChinhXac -= 数量;
						if (player.FLD_NhanVat_Them_ChinhXac < 0)
						{
							player.FLD_NhanVat_Them_ChinhXac = 0;
						}
						player.UpdateSkillsAndStatus();
					}
					break;
				case 6:
					if (数量类型 == 2)
					{
						player.FLD_NhanVat_ThemPhanTram_NeTranh -= 0.01 * (double)数量;
						if (player.FLD_NhanVat_ThemPhanTram_NeTranh < 0.0)
						{
							player.FLD_NhanVat_ThemPhanTram_NeTranh = 0.0;
						}
						player.UpdateSkillsAndStatus();
					}
					else if (数量类型 == 1)
					{
						player.FLD_NhanVat_Them_NeTranh -= 数量;
						if (player.FLD_NhanVat_Them_NeTranh < 0)
						{
							player.FLD_NhanVat_Them_NeTranh = 0;
						}
						player.UpdateSkillsAndStatus();
					}
					break;
				case 7:
					if (数量类型 == 2)
					{
						player.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.01 * (double)数量;
						if (player.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							player.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
					}
					player.UpdateSkillsAndStatus();
					break;
				case 8:
					if (数量类型 == 2)
					{
						player.FLD_NhanVat_PhanTramPhongThuVoCong -= 0.01 * (double)数量;
						if (player.FLD_NhanVat_PhanTramPhongThuVoCong < 0.0)
						{
							player.FLD_NhanVat_PhanTramPhongThuVoCong = 0.0;
						}
					}
					else if (数量类型 == 1)
					{
						player.FLD_NhanVat_Them_NeTranh -= 数量;
						if (player.FLD_NhanVat_Them_NeTranh < 0)
						{
							player.FLD_NhanVat_Them_NeTranh = 0;
						}
						player.UpdateSkillsAndStatus();
					}
					player.UpdateSkillsAndStatus();
					break;
				case 9:
					if (数量类型 == 2)
					{
						player.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.01 * (double)数量;
						if (player.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							player.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
					}
					break;
				case 10:
					if (数量类型 == 2)
					{
						player.FLD_NhanVat_Them_PhanTramTyLeHopThanh -= 0.01 * (double)数量;
					}
					break;
				case 12:
					if (数量类型 == 2)
					{
						player.FLD_NhanVat_Them_GoldTheoPhanTram -= 0.01 * (double)数量;
					}
					break;
				case 13:
					if (数量类型 == 2)
					{
						player.FLD_NhanVat_Them_PhanTramXacSuatxoiVatPham -= 0.01 * (double)数量;
					}
					break;
				case 14:
					player.FLD_NhanVat_Them_KhiCong -= 数量;
					player.RecalculateQiGongStats();
					player.UpdateSkillsAndStatus();
					break;
				case 15:
					if (数量类型 == 2)
					{
						player.FLD_NhanVat_Them_KyNangTheoPhanTram -= 0.01 * (double)数量;
						if (player.FLD_NhanVat_Them_KyNangTheoPhanTram < 0.0)
						{
							player.FLD_NhanVat_Them_KyNangTheoPhanTram = 0.0;
						}
					}
					break;
				}
				if (player.DanhSachTrangThaiThemMoi != null)
				{
					player.DanhSachTrangThaiThemMoi.TryRemove(FLD_PID, out var _);
				}
				player.ApplyNewStatusEffect(FLD_PID, 0, FLD_sj, 数量, 数量类型);
				Dispose();
				return;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "追加状态New类 时间结束事件 出错：[" + FLD_PID + "]" + ex);
				return;
			}
			finally
			{
				Dispose();
			}
		}
		if (player.DanhSachTrangThaiThemMoi != null)
		{
			player.DanhSachTrangThaiThemMoi.Clear();
		}
		Dispose();
	}

	// wrapper tương thích cho timer trạng thái mới.
	public void 时间结束事件2(object source, ElapsedEventArgs e) => HandleNewStatusTimer2(source, e);
	// wrapper tương thích cho dọn trạng thái mới.
	public void 时间结束事件() => ClearNewStatus();
}
