using System;
using System.Timers;

namespace xxjhServer;

public class LoaiTrangThaiThem : IDisposable
{
	public System.Timers.Timer npcyd;

	public DateTime time;

	public Players Play;

	private double _vale;

	private int _FLD_PID;

	private int _FLD_xESIDE1;

	// Nghiệp vụ: timer kết thúc trạng thái cộng thêm.
	public System.Timers.Timer AdditionalStatusTimer { get => npcyd; set => npcyd = value; }
	// Nghiệp vụ: thời điểm trạng thái cộng thêm hết hạn.
	public DateTime AdditionalStatusExpiration { get => time; set => time = value; }
	// Nghiệp vụ: nhân vật nhận trạng thái cộng thêm.
	public Players TargetPlayer { get => Play; set => Play = value; }
	// Nghiệp vụ: giá trị số thực của trạng thái cộng thêm.
	public double AdditionalStatusValue { get => vale; set => vale = value; }
	// Nghiệp vụ: mã vật phẩm hoặc hiệu ứng tạo trạng thái.
	public int AdditionalStatusId { get => FLD_PID; set => FLD_PID = value; }
	// Nghiệp vụ: vị trí trang bị liên quan tới trạng thái.
	public int EquipmentSlot { get => FLD_xESIDE1; set => FLD_xESIDE1 = value; }

	private double vale
	{
		get
		{
			return _vale;
		}
		set
		{
			_vale = value;
		}
	}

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

	public int FLD_xESIDE1
	{
		get
		{
			return _FLD_xESIDE1;
		}
		set
		{
			_FLD_xESIDE1 = value;
		}
	}

	public int FLD_sj => getsj();

	public void Dispose()
	{
		if (npcyd != null)
		{
			npcyd.Enabled = false;
			npcyd.Close();
			npcyd.Dispose();
			npcyd = null;
		}
		if (Play != null)
		{
			Play = null;
		}
	}

	// Nghiệp vụ: tạo hiệu ứng cộng thêm từ vật phẩm trang bị.
	public LoaiTrangThaiThem(Players player, int duration, int itemId, int equipmentSlot)
	{
		FLD_PID = itemId;
		FLD_xESIDE1 = equipmentSlot;
		time = DateTime.Now;
		time = time.AddMilliseconds(duration);
		Play = player;
		if (duration < int.MaxValue)
		{
			npcyd = new System.Timers.Timer(duration);
			npcyd.Elapsed += HandleAdditionalStatusTimer2;
			npcyd.Enabled = true;
			npcyd.AutoReset = false;
		}
	}

	// Nghiệp vụ: tạo hiệu ứng cộng thêm từ dữ liệu số thực legacy.
	public LoaiTrangThaiThem(Players player, double duration, double itemId, double equipmentSlot)
	{
		FLD_PID = (int)itemId;
		FLD_xESIDE1 = (int)equipmentSlot;
		time = DateTime.Now;
		time = time.AddMilliseconds(duration);
		Play = player;
		if (duration < 2147483647.0)
		{
			npcyd = new System.Timers.Timer(duration);
			npcyd.Elapsed += HandleAdditionalStatusTimer3;
			npcyd.Enabled = true;
			npcyd.AutoReset = false;
		}
	}

	public LoaiTrangThaiThem(Players player, int duration, int itemId, int equipmentSlot, double value)
	{
		FLD_PID = itemId;
		this.FLD_xESIDE1 = equipmentSlot;
		vale = value;
		time = DateTime.Now;
		time = time.AddMilliseconds(duration);
		Play = player;
		if (duration < int.MaxValue)
		{
			npcyd = new System.Timers.Timer(duration);
			npcyd.Elapsed += HandleAdditionalStatusTimer3;
			npcyd.Enabled = true;
			npcyd.AutoReset = false;
		}
	}

	// Xử lý timer 2 của hiệu ứng trạng thái bổ sung.
	public void HandleAdditionalStatusTimer2(object source, ElapsedEventArgs e)
	{
		ClearAdditionalStatus();
	}

	// Xử lý timer 3 của hiệu ứng trạng thái bổ sung.
	public void HandleAdditionalStatusTimer3(object source, ElapsedEventArgs e)
	{
		ClearAdditionalStatus();
	}

	// Dọn tài nguyên khi hiệu ứng trạng thái bổ sung kết thúc.
	public void ClearAdditionalStatus()
	{
		if (npcyd != null)
		{
			npcyd.Enabled = false;
			if (npcyd != null)
			{
				npcyd.Close();
				npcyd.Dispose();
			}
			npcyd = null;
		}
		int num = 0;
		if (Play != null)
		{
			if (!Play.DangThoat && Play.Client.xunning)
			{
				try
				{
					LoaiTrangThaiThem value;
					switch (FLD_PID)
					{
					case 301201:
						Play.delFLD_追加百分比_攻击(0.1);
						Play.FLD_ThemPhanTram_HP_Max -= 0.05;
						if (Play.FLD_ThemPhanTram_HP_Max < 0.0)
						{
							Play.FLD_ThemPhanTram_HP_Max = 0.0;
						}
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 201201:
						Play.delFLD_追加百分比_攻击(0.05);
						Play.UpdateSkillsAndStatus();
						break;
					case 201:
						Play.NhanVatThemToiDa_HP -= 250;
						Play.NhanVatThemToiDa_MP -= 150;
						Play.FLD_NhanVat_Them_TanCong -= 10;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 10;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 401301:
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.1;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 401302:
						Play.FLD_NhanVat_PhanTramPhongThuVoCong -= 0.1;
						if (Play.FLD_NhanVat_PhanTramPhongThuVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramPhongThuVoCong = 0.0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 401303:
						switch (Play.Player_Job)
						{
						case 1:
							Play.真武绝击 -= 10.0;
							if (Play.真武绝击 < 0.0)
							{
								Play.真武绝击 = 0.0;
							}
							break;
						case 2:
							Play.剑_怒海狂澜 -= 10.0;
							if (Play.剑_怒海狂澜 < 0.0)
							{
								Play.剑_怒海狂澜 = 0.0;
							}
							break;
						case 3:
							Play.枪_怒意之吼 -= 10.0;
							if (Play.枪_怒意之吼 < 0.0)
							{
								Play.枪_怒意之吼 = 0.0;
							}
							break;
						case 4:
							Play.弓_致命绝杀 -= 10.0;
							if (Play.弓_致命绝杀 < 0.0)
							{
								Play.弓_致命绝杀 = 0.0;
							}
							break;
						case 5:
							Play.真武绝击 -= 10.0;
							if (Play.真武绝击 < 0.0)
							{
								Play.真武绝击 = 0.0;
							}
							break;
						case 6:
							Play.刺_心神凝聚 -= 10.0;
							if (Play.刺_心神凝聚 < 0.0)
							{
								Play.刺_心神凝聚 = 0.0;
							}
							break;
						case 7:
							Play.琴师_升天二气功_三潭映月 -= 10.0;
							if (Play.琴师_升天二气功_三潭映月 < 0.0)
							{
								Play.琴师_升天二气功_三潭映月 = 0.0;
							}
							break;
						case 8:
							Play.真武绝击 -= 10.0;
							if (Play.真武绝击 < 0.0)
							{
								Play.真武绝击 = 0.0;
							}
							break;
						case 9:
							Play.谭_怒海狂澜 -= 10.0;
							if (Play.谭_怒海狂澜 < 0.0)
							{
								Play.谭_怒海狂澜 = 0.0;
							}
							break;
						case 12:
							Play.真武绝击 -= 10.0;
							if (Play.真武绝击 < 0.0)
							{
								Play.真武绝击 = 0.0;
							}
							break;
						}
						break;
					case 401203:
						Play.FLD_NhanVat_Them_ChinhXac += 20;
						Play.FLD_NhanVat_Them_NeTranh -= 40;
						Play.UpdateSkillsAndStatus();
						break;
					case 401202:
						Play.FLD_NhanVat_Them_NeTranh += 20;
						Play.FLD_NhanVat_Them_ChinhXac -= 40;
						Play.UpdateSkillsAndStatus();
						break;
					case 501401:
						Play.FLD_ThemPhanTram_ChinhXac -= vale;
						if (Play.FLD_ThemPhanTram_ChinhXac < 0.0)
						{
							Play.FLD_ThemPhanTram_ChinhXac = 0.0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 501402:
						Play.FLD_NhanVat_ThemPhanTram_NeTranh -= vale;
						if (Play.FLD_NhanVat_ThemPhanTram_NeTranh < 0.0)
						{
							Play.FLD_NhanVat_ThemPhanTram_NeTranh = 0.0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 501403:
						Play.FLD_ThemPhanTram_HP_Max -= vale;
						if (Play.FLD_ThemPhanTram_HP_Max < 0.0)
						{
							Play.FLD_ThemPhanTram_HP_Max = 0.0;
						}
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 501301:
						Play.delFLD_追加百分比_攻击(vale);
						Play.UpdateSkillsAndStatus();
						break;
					case 501302:
						Play.delFLD_追加百分比_防御(vale);
						Play.UpdateSkillsAndStatus();
						break;
					case 501303:
						Play.delFLD_追加百分比_防御(vale);
						Play.UpdateSkillsAndStatus();
						break;
					case 401401:
						Play.FLD_ThemPhanTram_ChinhXac -= 0.4;
						Play.FLD_ThemPhanTram_HP_Max -= 0.02;
						if (Play.FLD_ThemPhanTram_HP_Max < 0.0)
						{
							Play.FLD_ThemPhanTram_HP_Max = 0.0;
						}
						if (Play.FLD_ThemPhanTram_ChinhXac < 0.0)
						{
							Play.FLD_ThemPhanTram_ChinhXac = 0.0;
						}
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 501601:
						Play.FLD_ThemPhanTram_HP_Max -= vale;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 501602:
						Play.FLD_ThemPhanTram_ChinhXac -= vale;
						Play.UpdateSkillsAndStatus();
						break;
					case 501603:
						Play.FLD_NhanVat_ThemPhanTram_NeTranh -= vale;
						Play.UpdateSkillsAndStatus();
						break;
					case 501502:
						Play.delFLD_追加百分比_防御(vale);
						Play.UpdateSkillsAndStatus();
						break;
					case 501501:
						Play.delFLD_追加百分比_攻击(vale);
						Play.UpdateSkillsAndStatus();
						break;
					case 601202:
						Play.FLD_HoTroVoChong_Them_VuKhi_ThuocTinh = 0;
						Play.CalculateCharacterEquipmentData();
						Play.UpdateSkillsAndStatus();
						break;
					case 601201:
						Play.FLD_HoTroVoChong_Them_Giap_ThuocTinh = 0;
						Play.CalculateCharacterEquipmentData();
						Play.UpdateSkillsAndStatus();
						break;
					case 601101:
						Play.UpdateCharacterMovementState(BitConverter.GetBytes(FLD_PID), 1);
						Play.MovementStateId = 1;
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.ApplyStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 0);
						Play.UpdateMovementSpeed();
						break;
					case 601102:
						Play.UpdateCharacterMovementState(BitConverter.GetBytes(FLD_PID), 1);
						Play.MovementStateId = 1;
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.ApplyStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 0);
							Play.UpdateMovementSpeed();
						break;
					case 601103:
						Play.UpdateCharacterMovementState(BitConverter.GetBytes(FLD_PID), 1);
						Play.MovementStateId = 1;
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.ApplyStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 0);
					Play.UpdateMovementSpeed();
						break;
					case 700014:
						Play.ConThinhNo = false;
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.ApplyStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 0);
						if (Play.HasRedMoonStormStatus())
						{
							Play.HongNguyetCuongPhong_Them_TanCong = 0;
							Play.HongNguyetCuongPhong_Them_PhongThu = 0;
						}
						if (Play.Player_Job == 3)
						{
							Play.delFLD_追加百分比_攻击(vale);
							Play.delFLD_追加百分比_防御(vale);
						}
						else if (Play.Player_Job == 5)
						{
							Play.delFLD_追加百分比_攻击(0.15);
							Play.delFLD_追加百分比_防御(0.2);
						}
						else if (Play.Player_Job == 10)
						{
							Play.delFLD_追加百分比_攻击(vale);
							Play.delFLD_追加百分比_防御(vale);
							Play.拳师_会心一击威力 = Play.GetQiGongBonus(10, 10, 2);
						}
						else if (Play.Player_Job == 11)
						{
							Play.delFLD_追加百分比_攻击(0.2);
							Play.NhanVatCoBanToiDa_KhangLuc = (int)((double)Play.NhanVatCoBanToiDa_KhangLuc / 1.2 + 0.5);
							Play.梅_障力运用 -= vale;
							Play.UpdateHealthManaSp();
						}
						else
						{
							Play.delFLD_追加百分比_防御(0.25);
							Play.delFLD_追加百分比_攻击(0.25);
						}
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Dispose();
						return;
					case 1008002013:
						Play.ConThinhNoCuaThanNu = false;
						break;
					case 700401:
						Play.UpdatePetMovementState(BitConverter.GetBytes(FLD_PID), 1);
						Play.ApplyPetStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 300000);
						break;
					case 700402:
						Play.UpdatePetMovementState(BitConverter.GetBytes(FLD_PID), 1);
						Play.ApplyPetStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 300000);
						break;
					case 700403:
						Play.UpdatePetMovementState(BitConverter.GetBytes(FLD_PID), 1);
						Play.ApplyPetStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 300000);
						break;
					case 700350:
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.delFLD_追加百分比_防御(Play.TangThemHoThe);
						Play.UpdateSkillsAndStatus();
						Play.TangThemHoThe = 0.0;
						Dispose();
						return;
					case 700310:
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.delFLD_追加百分比_防御(0.1);
						Play.FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong -= 0.3;
						if (Play.FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.UpdateSkillsAndStatus();
						Dispose();
						return;
					case 801302:
						Play.delFLD_追加百分比_防御(0.2);
						Play.FLD_NhanVat_ThemPhanTram_NeTranh -= 1.0;
						if (Play.FLD_NhanVat_ThemPhanTram_NeTranh < 0.0)
						{
							Play.FLD_NhanVat_ThemPhanTram_NeTranh = 0.0;
						}
						Play.UpdateSkillsAndStatus();
					Play.UpdateAttackSpeed();
						break;
					case 801201:
						Play.FLD_TocDoTanCong = 100;
						Play.UpdateSkillsAndStatus();
					Play.UpdateAttackSpeed();
						break;
					case 1001101:
						Play.UpdateCharacterMovementState(BitConverter.GetBytes(FLD_PID), 1);
						Play.MovementStateId = 1;
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.ApplyStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 0);
						Play.UpdateMovementSpeed();
						Dispose();
						return;
					case 900401:
						Play.TrangThaiCuaNhacSu = 0;
						Play.DanhSachTrangThaiThem.TryRemove(900401, out value);
						Play.UpdatePlayerData(Play);
						Play.ApplyStatusEffect(BitConverter.GetBytes(900401), 0, 0);
						Dispose();
						return;
					case 900402:
						Play.TrangThaiCuaNhacSu = 0;
						Play.DanhSachTrangThaiThem.TryRemove(900402, out value);
						Play.UpdatePlayerData(Play);
						Play.ApplyStatusEffect(BitConverter.GetBytes(900402), 0, 0);
						Dispose();
						return;
					case 900403:
						Play.TrangThaiCuaNhacSu = 0;
						Play.DanhSachTrangThaiThem.TryRemove(900403, out value);
						Play.UpdatePlayerData(Play);
						Play.ApplyStatusEffect(BitConverter.GetBytes(900403), 0, 0);
						Dispose();
						return;
					case 1001202:
						if (Play.GetAddState(1001101))
						{
							Play.MovementStateId = 6;
							Play.UpdateCharacterMovementState(BitConverter.GetBytes(1001101), 6);
							Play.最大移动速度 = 78f;
						}
						else if (Play.GetAddState(1001102))
						{
							Play.MovementStateId = 7;
							Play.UpdateCharacterMovementState(BitConverter.GetBytes(1001102), 7);
							Play.最大移动速度 = 90f;
						}
						else
						{
							Play.MovementStateId = 1;
							Play.UpdateCharacterMovementState(BitConverter.GetBytes(1001101), 1);
							Play.最大移动速度 = 50f;
						}
						Play.ApplyStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 0);
						break;
					case 1001201:
						if (Play.GetAddState(1001101))
						{
							Play.MovementStateId = 6;
							Play.UpdateCharacterMovementState(BitConverter.GetBytes(1001101), 6);
							Play.最大移动速度 = 78f;
						}
						else if (Play.GetAddState(1001102))
						{
							Play.MovementStateId = 7;
							Play.UpdateCharacterMovementState(BitConverter.GetBytes(1001102), 7);
							Play.最大移动速度 = 90f;
						}
						else
						{
							Play.MovementStateId = 1;
							Play.UpdateCharacterMovementState(BitConverter.GetBytes(1001101), 1);
							Play.最大移动速度 = 50f;
							Play.UpdateMovementSpeed();
						}
						Play.ApplyStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 0);
						break;
					case 1001102:
						Play.UpdateCharacterMovementState(BitConverter.GetBytes(FLD_PID), 1);
						Play.MovementStateId = 1;
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.ApplyStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 0);
							Play.UpdateMovementSpeed();
						Dispose();
						return;
					case 2001301:
						Play.delFLD_追加百分比_攻击(0.03);
						Play.UpdateSkillsAndStatus();
						break;
					case 1001301:
						Play.KichHoatThucTinhHoaLong = 0;
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.05;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 1001302:
						Play.KichHoatThucTinhHoaLong = 0;
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.1;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 1001303:
						Play.KichHoatThucTinhHoaLong = 0;
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.15;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 9000088:
					case 9000104:
					case 9000105:
					case 9000144:
					case 9000145:
					case 9000168:
					case 9001214:
					case 9009077:
					case 9009092:
					case 9009151:
					case 9009788:
					case 9009789:
					case 9009790:
					case 9009820:
					case 9009964:
						Play.FLD_NhanVat_Them_KyNangTheoPhanTram -= 0.5;
						break;
					case 9000085:
					case 9000120:
					case 9000121:
					case 9000165:
					case 9000166:
					case 9000317:
					case 9001207:
					case 9001211:
					case 9001215:
					case 9009076:
					case 9009150:
					case 9009217:
					case 9009309:
					case 9009839:
					case 9009941:
					case 9009943:
					case 9009965:
					case 9009966:
					case 9009970:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.2;
						break;
					case 900000047:
						Play.FLD_NhanVat_Them_TanCong -= 100;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 100;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.NhanVatThemToiDa_HP -= 500;
						Play.FLD_NhanVat_Them_KhiCong--;
						break;
					case 900000046:
						Play.FLD_NhanVat_Them_TanCong -= 60;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 60;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.NhanVatThemToiDa_HP -= 300;
						break;
					case 1008001156:
					case 1008001157:
					case 1008001158:
					case 1008001159:
					{
						Players play2 = Play;
						Players players = play2;
						players.Thuoc_Them_TrangSuc_CuongHoa -= FLD_PID - 1008001155;
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.CalculateCharacterEquipmentData();
						Play.UpdateSkillsAndStatus();
						break;
					}
					case 900000619:
						Play.CheDoAnToan = 0;
						break;
					case 1000000408:
						Play.delFLD_追加百分比_攻击(0.1);
						Play.UpdateSkillsAndStatus();
						break;
					case 1000000409:
						Play.NhanVatThemToiDa_HP -= 500;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1000000410:
						Play.NhanVatThemToiDa_MP -= 500;
						if (Play.NhanVat_MP > Play.NhanVatToiDa_MP)
						{
							Play.NhanVat_MP = Play.NhanVatToiDa_MP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1000000411:
						Play.delFLD_追加百分比_防御(0.1);
						Play.UpdateSkillsAndStatus();
						break;
					case 1000000412:
						Play.delFLD_追加百分比_攻击(0.05);
						Play.UpdateSkillsAndStatus();
						break;
					case 1000000413:
						Play.delFLD_追加百分比_防御(0.05);
						Play.UpdateSkillsAndStatus();
						break;
					case 1000000414:
						Play.FLD_NhanVat_ThemPhanTram_NeTranh -= 0.05;
						Play.UpdateSkillsAndStatus();
						break;
					case 1008001198:
						Play.FLD_NhanVat_ThemPhanTram_NeTranh -= 0.1;
						Play.UpdateSkillsAndStatus();
						break;
					case 901501:
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.delFLD_追加百分比_防御(0.1);
						Play.UpdateSkillsAndStatus();
						Dispose();
						return;
					case 501701:
					case 6001201:
						Play.NhanVatThemToiDa_HP -= 1000;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1000000167:
					case 1000000168:
					case 1000000170:
					case 1000000171:
					case 1000000173:
					case 1000000174:
					case 1000000176:
					case 1000000177:
						if (Play.人物灵兽 != null)
						{
							if (FLD_PID == 1000000167 || FLD_PID == 1000000170 || FLD_PID == 1000000173 || FLD_PID == 1000000176)
							{
								Play.人物灵兽.FLD_物品_追加_HP -= 100;
								Play.人物灵兽.FLD_物品_追加_MP -= 90;
								if (Play.人物灵兽.FLD_HP > Play.人物灵兽.灵兽基本最大_HP)
								{
									Play.人物灵兽.FLD_HP = Play.人物灵兽.灵兽基本最大_HP;
								}
								if (Play.人物灵兽.FLD_MP > Play.人物灵兽.灵兽基本最大_MP)
								{
									Play.人物灵兽.FLD_MP = Play.人物灵兽.灵兽基本最大_MP;
								}
							}
							else
							{
								Play.人物灵兽.FLD_物品_追加_HP -= 200;
								Play.人物灵兽.FLD_物品_追加_MP -= 100;
								if (Play.人物灵兽.FLD_HP > Play.人物灵兽.灵兽基本最大_HP)
								{
									Play.人物灵兽.FLD_HP = Play.人物灵兽.灵兽基本最大_HP;
								}
								if (Play.人物灵兽.FLD_MP > Play.人物灵兽.灵兽基本最大_MP)
								{
									Play.人物灵兽.FLD_MP = Play.人物灵兽.灵兽基本最大_MP;
								}
							}
							Play.ApplyPetStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 0);
							Play.UpdatePetHealthManaSp();
							if (Play.DanhSachTrangThaiThem != null)
							{
								Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
							}
							Dispose();
						}
						return;
					case 1000000030:
						Play.FLD_NhanVat_Them_KyNangTheoPhanTram -= 1.0;
						if (Play.FLD_NhanVat_Them_KyNangTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KyNangTheoPhanTram = 0.0;
						}
						break;
					case 1000000815:
					case 1000000816:
						return;
					case 1000000776:
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.05;
						Play.FLD_NhanVat_PhanTramPhongThuVoCong -= 0.1;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						if (Play.FLD_NhanVat_PhanTramPhongThuVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramPhongThuVoCong = 0.0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 1000000775:
						Play.FLD_NhanVat_Them_PhongThu -= 20;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 1000000861:
						Play.FLD_ThemPhanTram_HP_Max -= 0.05;
						Play.UpdateSkillsAndStatus();
						Play.UpdateHealthManaSp();
						break;
					case 1000000830:
						Play.NhanVatThemToiDa_HP -= 100;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1000000831:
						Play.NhanVatThemToiDa_HP -= 50;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1000000832:
						Play.NhanVatThemToiDa_HP -= 100;
						Play.NhanVatThemToiDa_HP -= 100;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						if (Play.NhanVat_MP > Play.NhanVatToiDa_MP)
						{
							Play.NhanVat_MP = Play.NhanVatToiDa_MP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1000000835:
						Play.FLD_ThemPhanTram_MP_Max -= 0.05;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1000000836:
						Play.FLD_ThemPhanTram_HP_Max -= 0.05;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1008000016:
						Play.delFLD_追加百分比_攻击(0.1);
						Play.UpdateSkillsAndStatus();
						break;
					case 1008000017:
						Play.delFLD_追加百分比_防御(0.1);
						Play.UpdateSkillsAndStatus();
						break;
					case 1000001670:
						Play.FLD_ThemPhanTram_HP_Max -= 0.08;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1000001673:
						Play.delFLD_追加百分比_攻击(0.08);
						Play.UpdateSkillsAndStatus();
						break;
					case 1000001676:
						Play.delFLD_追加百分比_防御(0.08);
						Play.UpdateSkillsAndStatus();
						break;
					case 1008000018:
						Play.delFLD_装备_追加_武器_强化(2);
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						num = 1;
						Play.CalculateCharacterEquipmentData();
						num = 2;
						Play.UpdateSkillsAndStatus();
						num = 3;
						break;
					case 1008000019:
						num = 4;
						Play.delFLD_装备_追加_防具_强化(1);
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						num = 5;
						Play.CalculateCharacterEquipmentData();
						num = 6;
						Play.UpdateSkillsAndStatus();
						num = 7;
						break;
					case 1007000005:
						Play.NhanVatThemToiDa_HP -= 300;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1007000006:
						Play.NhanVatThemToiDa_HP -= 500;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1007000007:
						Play.NhanVatThemToiDa_HP -= 700;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1008000054:
						Play.FLD_NhanVat_PhanTramPhongThuVoCong -= 0.1;
						if (Play.FLD_NhanVat_PhanTramPhongThuVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramPhongThuVoCong = 0.0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 1008000053:
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.1;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.UpdateSkillsAndStatus();
						break;
					case 1008000095:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.2;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008002150:
					{
						Players play = Play;
						Players players = play;
						players.TruySatThemQuaiVatTanCong -= 100;
						play = Play;
						players = play;
						players.ThaoPhatThemPhongThu -= 100;
						Play.UpdateSkillsAndStatus();
						break;
					}
					case 1008000096:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.3;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008000097:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.4;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008000188:
						Play.DanhSachTrangThaiThem.TryRemove(1008000188, out value);
						Play.delFLD_追加百分比_攻击(0.15);
						Play.delFLD_追加百分比_防御(0.15);
						Play.NhanVatThemToiDa_HP -= 300;
						if (Play.NhanVatThemToiDa_HP < 0)
						{
							Play.NhanVatThemToiDa_HP = 0;
						}
						Play.NhanVatThemToiDa_MP -= 300;
						if (Play.NhanVatThemToiDa_MP < 0)
						{
							Play.NhanVatThemToiDa_MP = 0;
						}
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.1;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						Dispose();
						return;
					case 1008000232:
						Play.DanhSachTrangThaiThem.TryRemove(1008000232, out value);
						Play.NhanVatThemToiDa_HP -= 300;
						if (Play.NhanVatThemToiDa_HP < 0)
						{
							Play.NhanVatThemToiDa_HP = 0;
						}
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.1;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_GoldTheoPhanTram -= 0.4;
						if (Play.FLD_NhanVat_Them_GoldTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_GoldTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_PhanTramXacSuatxoiVatPham -= 0.2;
						if (Play.FLD_NhanVat_Them_PhanTramXacSuatxoiVatPham < 0.0)
						{
							Play.FLD_NhanVat_Them_PhanTramXacSuatxoiVatPham = 0.0;
						}
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						Dispose();
						return;
					case 1008000239:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 1.0;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008000240:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.05;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 30;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.03;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008000241:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.05;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 30;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.03;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008000242:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.05;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 30;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.03;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008000243:
						Play.delFLD_追加百分比_攻击(0.2);
						Play.delFLD_追加百分比_防御(0.2);
						Play.NhanVatThemToiDa_HP -= 200;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.15;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.05;
						break;
					case 1008000245:
						Play.DanhSachTrangThaiThem.TryRemove(1008000245, out value);
						Play.NhanVatThemToiDa_HP -= 300;
						if (Play.NhanVatThemToiDa_HP < 0)
						{
							Play.NhanVatThemToiDa_HP = 0;
						}
						Play.FLD_NhanVat_Them_NeTranh -= (int)((double)Play.FLD_NeTranh * 0.05);
						if (Play.FLD_NhanVat_Them_NeTranh < 0)
						{
							Play.FLD_NhanVat_Them_NeTranh = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.1;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.FLD_NhanVat_Them_KhiCong -= 2;
						if (Play.FLD_NhanVat_Them_KhiCong < 0)
						{
							Play.FLD_NhanVat_Them_KhiCong = 0;
						}
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.RecalculateQiGongStats();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.UpdateHealthManaSp();
						Dispose();
						return;
					case 1008000185:
						Play.NhanVatThemToiDa_HP -= 700;
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.4;
						Play.FLD_NhanVat_Them_KyNangTheoPhanTram -= 2.0;
						Play.delFLD_追加百分比_防御(0.1);
						Play.CalculateCharacterEquipmentData();
						Play.UpdateSkillsAndStatus();
						Play.UpdateHealthManaSp();
						break;
					case 1008000194:
						Play.NhanVatThemToiDa_HP -= 1000;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.delFLD_追加百分比_攻击(0.15);
						Play.delFLD_追加百分比_防御(0.15);
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.4;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.1;
						Play.FLD_NhanVat_PhanTramPhongThuVoCong -= 0.1;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						break;
					case 1008000195:
						Play.DanhSachTrangThaiThem.TryRemove(1008000195, out value);
						Play.NhanVatThemToiDa_HP -= 300;
						if (Play.NhanVatThemToiDa_HP < 0)
						{
							Play.NhanVatThemToiDa_HP = 0;
						}
						Play.delFLD_追加百分比_防御(0.05);
						Play.FLD_NhanVat_Them_KhiCong--;
						if (Play.FLD_NhanVat_Them_KhiCong < 0)
						{
							Play.FLD_NhanVat_Them_KhiCong = 0;
						}
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.RecalculateQiGongStats();
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Dispose();
						return;
					case 1008000197:
						Play.NhanVatThemToiDa_HP -= 700;
						Play.delFLD_追加百分比_防御(0.1);
						Play.delFLD_追加百分比_攻击(0.1);
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.05;
						Play.FLD_NhanVat_PhanTramPhongThuVoCong -= 0.1;
						Play.ThuocGiamSatThuongDoiPhuong -= 30;
						Play.UpdateHealthManaSp();
						Play.CalculateCharacterEquipmentData();
						Play.UpdateSkillsAndStatus();
						break;
					case 1008000248:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 1.0;
						Play.FLD_NhanVat_Them_GoldTheoPhanTram -= 1.0;
						Play.FLD_NhanVat_Them_PhanTramXacSuatxoiVatPham -= 1.0;
						Play.FLD_NhanVat_Them_KyNangTheoPhanTram -= 1.0;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008000250:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.05;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 30;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.03;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.FLD_NhanVat_Them_KhiCong--;
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008000251:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.05;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 30;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.03;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.FLD_NhanVat_Them_KhiCong--;
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008000252:
						Play.DanhSachTrangThaiThem.TryRemove(1008000252, out value);
						Play.FLD_NhanVat_Them_PhongThu -= 30;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.NhanVatThemToiDa_HP -= 300;
						if (Play.NhanVatThemToiDa_HP < 0)
						{
							Play.NhanVatThemToiDa_HP = 0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 25;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_PhanTramPhongThuVoCong -= 0.01;
						if (Play.FLD_NhanVat_PhanTramPhongThuVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramPhongThuVoCong = 0.0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.2;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						Dispose();
						return;
					case 1008000362:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 1.5;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008000321:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.4;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008000322:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.4;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008000323:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 1.0;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008000324:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 1.0;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008000325:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.1;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 40;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 40;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.NhanVatThemToiDa_HP -= 300;
						if (Play.NhanVatThemToiDa_HP < 0)
						{
							Play.NhanVatThemToiDa_HP = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.05;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008000326:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.1;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 40;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 40;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.NhanVatThemToiDa_HP -= 300;
						if (Play.NhanVatThemToiDa_HP < 0)
						{
							Play.NhanVatThemToiDa_HP = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.05;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008000304:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.05;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 30;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 30;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.03;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008000305:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.05;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 30;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 30;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.03;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008000306:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.1;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 40;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 40;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.05;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008000307:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.1;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_TanCong -= 40;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 40;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.05;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008000389:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 1.5;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008000388:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 3.0;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008000363:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 1.5;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						break;
					case 1008001111:
						Play.NhanVatThemToiDa_HP -= 500;
						Play.NhanVatThemToiDa_MP -= 500;
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.04;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						else
						{
							Play.FLD_NhanVat_Them_TanCong -= 50;
							if (Play.FLD_NhanVat_Them_TanCong < 0)
							{
								Play.FLD_NhanVat_Them_TanCong = 0;
							}
							Play.FLD_NhanVat_Them_PhongThu -= 100;
							if (Play.FLD_NhanVat_Them_PhongThu < 0)
							{
								Play.FLD_NhanVat_Them_PhongThu = 0;
							}
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.1;
							Play.YeuHoaVaCoXanh = false;
							Play.UpdateHealthManaSp();
							Play.UpdateSkillsAndStatus();
							Play.UpdatePlayerData(Play);
							Play.BroadcastPlayerData();
							Play.RecalculateEquipmentEffects();
						}
						break;
					case 1008001022:
					case 1008001023:
					case 1008001024:
					case 1008001025:
					case 1008001026:
					case 1008001027:
					case 1008001028:
					case 1008001029:
					case 1008001030:
					case 1008001134:
					case 1008001135:
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.CalculateCharacterEquipmentData();
						break;
					case 1008000569:
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 2.0;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						else
						{
							Play.BroadcastPlayerData();
							Play.UpdatePlayerData(Play);
							Play.RecalculateEquipmentEffects();
						}
						break;
					case 1008001169:
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Dispose();
						return;
					case 1008001170:
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Dispose();
						return;
					case 1008001171:
						Play.ConThinhNo = false;
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.TrangTron_ThemPhanTram_TanCong = 0.0;
						Play.TrangTron_TangTheoPhanTram_PhongThu = 0.0;
						Play.ApplyStatusEffect(BitConverter.GetBytes(700014), 0, 0);
							Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.UpdateSkillsAndStatus();
						Dispose();
						return;
					case 1008001694:
						Play.ConThinhNo = false;
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.ThangHienTai_ThemPhanTram_TanCong = 0.0;
						Play.ThangHienTai_TangTheoPhanTram_PhongThu = 0.0;
						Play.ApplyStatusEffect(BitConverter.GetBytes(700014), 0, 0);
							Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.UpdateSkillsAndStatus();
						Dispose();
						return;
					case 1008001172:
						Play.HongNguyetCuongPhong_Them_TanCong = 0;
						Play.HongNguyetCuongPhong_Them_PhongThu = 0;
						Play.UpdateSkillsAndStatus();
						break;
					case 1008001173:
						Play.TruongHongQuanThien_Them_TanCong = 0;
						Play.TruongHongQuanThien_Them_PhongThu = 0;
						Play.NhanVatThemToiDa_HP -= 1000;
						Play.NhanVatThemToiDa_MP -= 1000;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						break;
					case 1008001174:
						Play.NhanVatThemToiDa_HP -= 1000;
						if (Play.NhanVatThemToiDa_HP < 0)
						{
							Play.NhanVatThemToiDa_HP = 0;
						}
						Play.UpdateHealthManaSp();
						break;
					case 1008001175:
						Play.delFLD_追加百分比_防御(0.1);
						Play.UpdateSkillsAndStatus();
						break;
					case 1008001176:
						Play.FLD_Them_AiHongPhienDan_HP_Max += 0.15;
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
							Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.UpdateHealthManaSp();
						Dispose();
						return;
					case 1008001112:
						Play.NhanVatThemToiDa_HP -= 800;
						Play.FLD_NhanVat_Them_NeTranh -= 10;
						Play.FLD_NhanVat_Them_PhongThuVoCong -= 100.0;
						Play.FLD_NhanVat_Them_TanCong -= 100;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 50;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.1;
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.BroadcastPlayerData();
							Play.UpdatePlayerData(Play);
						break;
					case 1008002012:
						Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						Play.UpdatePlayerData(Play);
							Play.BroadcastPlayerData();
						Dispose();
						return;
					case 1008001814:
						Play.delFLD_追加百分比_攻击(0.28);
						Play.FLD_NhanVat_Them_TanCong -= 80;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.delFLD_追加百分比_防御(0.3);
						Play.FLD_NhanVat_Them_PhongThu -= 80;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.NhanVatThemToiDa_HP -= 3000;
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.35;
						Play.FLD_NhanVat_PhanTramPhongThuVoCong -= 0.23;
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 2.1;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.FLD_NhanVat_Them_XacSuatHutHon -= 10.0;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
							Play.BroadcastPlayerData();
						break;
					case 1000000891:
					case 1000000892:
					case 1000000893:
					case 1008001382:
					case 1008001383:
					case 1008001384:
					case 1008001385:
						switch (Play.FLD_CapDoTinhYeu)
						{
						case 1:
							Play.NhanVatThemToiDa_HP -= 150;
							Play.FLD_NhanVat_Them_TanCong -= 15;
							Play.FLD_NhanVat_Them_PhongThu -= 15;
							Play.FLD_NhanVat_Them_KhiCong--;
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.05;
							Play.RecalculateQiGongStats();
							break;
						case 2:
							Play.NhanVatThemToiDa_HP -= 150;
							Play.FLD_NhanVat_Them_TanCong -= 15;
							Play.FLD_NhanVat_Them_PhongThu -= 15;
							Play.FLD_NhanVat_Them_KhiCong--;
							Play.RecalculateQiGongStats();
							break;
						case 3:
							Play.NhanVatThemToiDa_HP -= 150;
							Play.FLD_NhanVat_Them_TanCong -= 15;
							Play.FLD_NhanVat_Them_PhongThu -= 15;
							break;
						case 4:
							Play.NhanVatThemToiDa_HP -= 150;
							Play.FLD_NhanVat_Them_TanCong -= 10;
							Play.FLD_NhanVat_Them_PhongThu -= 10;
							break;
						case 5:
							Play.NhanVatThemToiDa_HP -= 150;
							Play.FLD_NhanVat_Them_TanCong -= 10;
							Play.FLD_NhanVat_Them_PhongThu -= 5;
							break;
						case 6:
							Play.NhanVatThemToiDa_HP -= 150;
							Play.FLD_NhanVat_Them_TanCong -= 5;
							Play.FLD_NhanVat_Them_PhongThu -= 5;
							break;
						case 7:
							Play.NhanVatThemToiDa_HP -= 150;
							Play.FLD_NhanVat_Them_TanCong -= 5;
							break;
						case 8:
							Play.NhanVatThemToiDa_HP -= 150;
							break;
						case 9:
							Play.NhanVatThemToiDa_HP -= 100;
							break;
						case 10:
							Play.NhanVatThemToiDa_HP -= 50;
							break;
						}
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.UpdateSkillsAndStatus();
						Play.UpdateHealthManaSp();
						break;
					case 1008002169:
						Play.UpdateSkillsAndStatus();
						break;
					case 1008002064:
						Play.NhanVatThemToiDa_HP -= 1000;
						if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
						{
							Play.HP_NhanVat = Play.NhanVatToiDa_HP;
						}
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 1.0;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						else
						{
							Play.FLD_NhanVat_Them_TanCong -= 200;
							if (Play.FLD_NhanVat_Them_TanCong < 0)
							{
								Play.FLD_NhanVat_Them_TanCong = 0;
							}
							Play.FLD_NhanVat_Them_PhongThu -= 200;
							if (Play.FLD_NhanVat_Them_PhongThu < 0)
							{
								Play.FLD_NhanVat_Them_PhongThu = 0;
							}
							Play.UpdateSkillsAndStatus();
							Play.UpdateHealthManaSp();
						}
						break;
					case 1008002386:
						Play.FLD_NhanVat_Them_TanCong -= 100;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 100;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.NhanVatThemToiDa_HP -= 800;
						if (Play.NhanVatThemToiDa_HP < 0)
						{
							Play.NhanVatThemToiDa_HP = 0;
						}
						Play.NhanVatThemToiDa_MP -= 800;
						if (Play.NhanVatThemToiDa_MP < 0)
						{
							Play.NhanVatThemToiDa_MP = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.1;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.FLD_NhanVat_Them_NeTranh -= (int)((double)Play.FLD_NeTranh * 0.05);
						if (Play.FLD_NhanVat_Them_NeTranh < 0)
						{
							Play.FLD_NhanVat_Them_NeTranh = 0;
						}
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.4;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					case 1008002385:
						Play.FLD_NhanVat_Them_TanCong -= 100;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
						Play.FLD_NhanVat_Them_PhongThu -= 100;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
						Play.NhanVatThemToiDa_HP -= 800;
						if (Play.NhanVatThemToiDa_HP < 0)
						{
							Play.NhanVatThemToiDa_HP = 0;
						}
						Play.NhanVatThemToiDa_MP -= 800;
						if (Play.NhanVatThemToiDa_MP < 0)
						{
							Play.NhanVatThemToiDa_MP = 0;
						}
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.1;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
						Play.FLD_NhanVat_Them_NeTranh -= (int)((double)Play.FLD_NeTranh * 0.05);
						if (Play.FLD_NhanVat_Them_NeTranh < 0)
						{
							Play.FLD_NhanVat_Them_NeTranh = 0;
						}
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.4;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
						Play.YeuHoaVaCoXanh = false;
						Play.UpdateHealthManaSp();
						Play.UpdateSkillsAndStatus();
						Play.UpdatePlayerData(Play);
						Play.BroadcastPlayerData();
						Play.RecalculateEquipmentEffects();
						break;
					}
					num = 9;
					if (Play != null && Play.DanhSachTrangThaiThem != null)
					{
						if (Play.GetAddState(FLD_PID))
						{
							Play.DanhSachTrangThaiThem.TryRemove(FLD_PID, out value);
						}
						num = 10;
						Play.ApplyStatusEffect(BitConverter.GetBytes(FLD_PID), 0, 0);
						num = 11;
						Dispose();
					}
					return;
				}
				catch (Exception ex)
				{
					if (Play.CheDoOfflineAutoDanhQuai == 0)
					{
						Form1.WriteLine(1, "追加状态类时间结束事件出错：" + num + "[" + FLD_PID + "]" + ex);
					}
					return;
				}
				finally
				{
					Dispose();
				}
			}
			if (Play.DanhSachTrangThaiThem != null)
			{
				Play.DanhSachTrangThaiThem.Clear();
			}
			Dispose();
		}
		else
		{
			Dispose();
		}
	}

	public int getsj()
	{
		return (int)time.Subtract(DateTime.Now).TotalMilliseconds;
	}

	// wrapper tương thích cho timer 2 của trạng thái bổ sung.
	// wrapper tương thích: xử lý timer trạng thái cộng thêm số 2.
	public void 时间结束事件2(object timerSource, ElapsedEventArgs timerEvent) => HandleAdditionalStatusTimer2(timerSource, timerEvent);
	// wrapper tương thích cho timer 3 của trạng thái bổ sung.
	// wrapper tương thích: xử lý timer trạng thái cộng thêm số 3.
	public void 时间结束事件3(object timerSource, ElapsedEventArgs timerEvent) => HandleAdditionalStatusTimer3(timerSource, timerEvent);
	// wrapper tương thích cho dọn trạng thái bổ sung.
	public void 时间结束事件() => ClearAdditionalStatus();
}
