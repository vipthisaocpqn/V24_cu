using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Timers;
using xxjhServer.HelperTools;

namespace xxjhServer;

public class 组队Class : IDisposable
{
	public List<Players> tem = new List<Players>();

	// wrapper tương thích cho field danh sách thành viên party legacy.
	public ConcurrentDictionary<int, Players> 组队列表;

	// Nghiệp vụ: quản lý danh sách nhân vật thuộc cùng một nhóm để broadcast và điều phối party.
	public ConcurrentDictionary<int, Players> PartyMembers { get => 组队列表; set => 组队列表 = value; }

	private ConcurrentDictionary<string, 离线队员> offlineMemberList;
	// wrapper tương thích cho danh sách thành viên offline legacy.
	private ConcurrentDictionary<string, 离线队员> 离线队员列表 { get => offlineMemberList; set => offlineMemberList = value; }

	public string 队长;

	public int 组队id;

	public int 队伍级别;

	public int 限制职业一;

	public int 限制职业二;

	public bool 红包;

	public int 红包时间;

	public int 道具分配规则;

	public int 当前分配;

	public Players 邀请人;

	public Players 离线队长;

	public System.Timers.Timer 自动显示;

	private int validationCounter;
	// wrapper tương thích cho bộ đếm kiểm tra legacy.
	private int 计数 { get => validationCounter; set => validationCounter = value; }

	public 组队Class(Players 队长_)
	{
		自动显示 = new System.Timers.Timer(2000.0);
		自动显示.Elapsed += HandleAutomaticPartyDisplayTimer;
		自动显示.AutoReset = true;
		道具分配规则 = 0;
		当前分配 = 0;
		红包 = false;
		红包时间 = 0;
		队长 = 队长_.UserName;
		队伍级别 = 队长_.Player_Level;
		组队列表 = new ConcurrentDictionary<int, Players>();
		组队列表.TryAdd(队长_.ID_ToanServerCuaNhanVat, 队长_);
		offlineMemberList = new ConcurrentDictionary<string, 离线队员>();
		离线队长 = 队长_;
	}

	public void Dispose()
	{
		组队Class value;
		try
		{
			if (offlineMemberList != null)
			{
				offlineMemberList.Clear();
			}
			if (World.W组队.ContainsKey(组队id))
			{
				World.W组队.TryRemove(组队id, out value);
			}
			if (组队列表 != null)
			{
			foreach (Players partyMember in 组队列表.Values)
				{
					partyMember.解散组队提示();
					partyMember.组队id = 0;
					partyMember.GiaiDoanToDoi = 0;
					partyMember.DangLapToDoiVoChong = false;
					partyMember.FLD_PhuongThienLinhThuTangTheoPhanTram = 0.0;
					partyMember.FLD_PhanTramThemToDoiCuaThaiCucThanDan = 0.0;
					partyMember.FLD_PhanTramThemBuffToDoi = 0.0;
					partyMember.UpdateSkillsAndStatus();
				}
				组队列表.Clear();
			}
			if (自动显示 != null)
			{
				自动显示.Enabled = false;
				自动显示.Close();
				自动显示.Dispose();
				自动显示 = null;
			}
			邀请人 = null;
			tem = null;
			红包 = false;
			红包时间 = 0;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "组队类 Dispose 出错!" + ex.Message);
		}
		finally
		{
			if (tem != null)
			{
				tem.Clear();
				tem = null;
			}
			if (组队列表 != null)
			{
				组队列表.Clear();
				组队列表 = null;
			}
			if (offlineMemberList != null)
			{
				offlineMemberList.Clear();
				offlineMemberList = null;
			}
			if (World.W组队.ContainsKey(组队id))
			{
				World.W组队.TryRemove(组队id, out value);
			}
			if (自动显示 != null)
			{
				自动显示.Enabled = false;
				自动显示.Close();
				自动显示.Dispose();
				自动显示 = null;
			}
			tem = null;
			组队列表 = null;
			红包 = false;
			红包时间 = 0;
		}
	}

	// Cập nhật hiển thị trạng thái tổ đội theo chu kỳ timer.
	private void HandleAutomaticPartyDisplayTimer(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "组队Class-自动显示事件");
		}
		try
		{
			if (组队列表.Count <= 1)
			{
				Dispose();
				return;
			}
			validationCounter++;
			if (validationCounter >= 10)
			{
				validationCounter = 0;
				if (offlineMemberList != null && offlineMemberList.Count > 0)
				{
					List<string> list = new List<string>();
					foreach (离线队员 offlineMember in offlineMemberList.Values)
					{
						Players players = World.检查玩家name(offlineMember.UserName);
						if (players == null)
						{
							continue;
						}
						if (offlineMember.组队id == 组队id)
						{
							if (离线队长.IsPlayerWithinRange(1000, players))
							{
								if (players.GiaiDoanToDoi == 0 && 组队列表.Count < 8 && players.组队id == 0)
								{
									byte[] array = Converter.hexStringToByte("AA5528002C0130000600010001002D010000000000000000000000000000000000000000000000000000000055AA");
									Buffer.BlockCopy(BitConverter.GetBytes(离线队长.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
									Buffer.BlockCopy(BitConverter.GetBytes(players.ID_ToanServerCuaNhanVat), 0, array, 14, 2);
									离线队长.发送组队(array, array.Length);
								}
								else if (players.GiaiDoanToDoi == 1)
								{
									byte[] array2 = Converter.hexStringToByte("AA5512002C013200040001002C01000000000000000055AA");
									Buffer.BlockCopy(BitConverter.GetBytes(离线队长.ID_ToanServerCuaNhanVat), 0, array2, 4, 2);
									Buffer.BlockCopy(BitConverter.GetBytes(离线队长.ID_ToanServerCuaNhanVat), 0, array2, 12, 2);
									离线队长.本人取消组队(array2, array2.Length);
								}
								else if (players.GiaiDoanToDoi == 2 && !list.Contains(players.Userid))
								{
									list.Add(players.Userid);
								}
							}
						}
						else if (!list.Contains(players.Userid))
						{
							list.Add(players.Userid);
						}
					}
					if (list.Count > 0)
					{
						foreach (string item in list)
						{
							if (offlineMemberList.ContainsKey(item))
							{
								offlineMemberList.TryRemove(item, out var _);
							}
						}
					}
					list.Clear();
				}
			}
			if (红包)
			{
				红包时间 -= 3000;
				if (红包时间 <= 0)
				{
					红包 = false;
					红包时间 = 0;
				}
			}
			else
			{
				红包 = false;
				红包时间 = 0;
			}
			Players connectedMember;
			if (组队列表 != null)
			{
				foreach (Players partyMember in 组队列表.Values)
				{
					if (World.allConnectedChars.TryGetValue(partyMember.ID_ToanServerCuaNhanVat, out connectedMember))
					{
						if (partyMember.组队id == 0)
						{
							退出(partyMember, 0);
						}
						partyMember.DisplayPartyMembers();
						if (红包 && 红包时间 > 0)
						{
							if (partyMember.DanhSachTrangThaiThem != null && !partyMember.GetAddState(1000000050))
							{
								LoaiTrangThaiThem partyGiftStatus = new LoaiTrangThaiThem(partyMember, 红包时间, 1000000050, 0);
								partyMember.DanhSachTrangThaiThem.TryAdd(partyGiftStatus.FLD_PID, partyGiftStatus);
								partyMember.ApplyStatusEffect(BitConverter.GetBytes(1000000050), 1, 红包时间);
							}
						}
						else if (partyMember.DanhSachTrangThaiThem != null && partyMember.GetAddState(1000000050))
						{
							partyMember.DanhSachTrangThaiThem[1000000050].ClearAdditionalStatus();
						}
					}
					else if (tem != null && !tem.Contains(partyMember))
					{
						tem.Add(partyMember);
					}
				}
			}
			if (tem != null)
			{
				foreach (Players disconnectedMember in tem)
				{
					if (组队列表 != null && 组队列表.TryGetValue(disconnectedMember.ID_ToanServerCuaNhanVat, out connectedMember))
					{
						组队列表.TryRemove(disconnectedMember.ID_ToanServerCuaNhanVat, out var _);
						disconnectedMember.组队id = 0;
						disconnectedMember.GiaiDoanToDoi = 0;
					}
				}
			}
			if (tem.Count > 0)
			{
				tem.Clear();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "组队类 自动显示事件 出错!" + ex.Message);
		}
	}

	// Xử lý lượt cập nhật hiển thị tổ đội phụ theo chu kỳ timer.
	private void HandleSecondaryPartyDisplayTimer(object sender, ElapsedEventArgs e)
	{
		try
		{
			if (组队列表.Count <= 1)
			{
				Dispose();
				return;
			}
			foreach (Players staleMember in tem)
			{
				组队列表.TryRemove(staleMember.ID_ToanServerCuaNhanVat, out var _);
			}
			if (tem.Count > 0)
			{
				tem.Clear();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "组队类 自动显示事件 出错!" + ex.Message);
		}
	}

	// Nghiệp vụ: chuyển quyền trưởng party và đồng bộ thành viên.
	public void TransferPartyLeaderCore(Players member, Players newLeader)
	{
		try
		{
			队长 = newLeader.UserName;
			离线队长 = newLeader;
			foreach (Players partyMember in 组队列表.Values)
			{
				partyMember.委任队长提示(member, newLeader);
				partyMember.DisplayPartyMembers();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "组队类 委任队长 出错!" + ex.Message);
		}
	}

	// Nghiệp vụ: gửi thông báo và cập nhật hiệu ứng khi thêm thành viên party.
	public void AddPartyMemberPromptCore(Players partyMember)
	{
		Players memberToAdd = partyMember;
		try
		{
			计算方天灵盾组队加成();
			计算太极神丹组队加成();
			计算囧组队加成();
			if (memberToAdd.FLD_DoiTuongTinhNhan != "")
			{
				foreach (Players value2 in 组队列表.Values)
				{
					if (value2.UserName == memberToAdd.FLD_DoiTuongTinhNhan)
					{
						memberToAdd.DangLapToDoiVoChong = true;
						value2.DangLapToDoiVoChong = true;
						break;
					}
				}
			}
			foreach (Players value3 in 组队列表.Values)
			{
				if (memberToAdd != value3)
				{
					value3.加入组队提示(memberToAdd);
					memberToAdd.加入组队提示(value3);
				}
				value3.DisplayPartyMembers();
			}
			if (组队列表.Count >= 2)
			{
				自动显示.Enabled = true;
			}
			if (离线队员列表.ContainsKey(memberToAdd.Userid))
			{
				离线队员列表.TryRemove(memberToAdd.Userid, out var _);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "组队类 加入队员提示 出错!" + ex.Message);
		}
	}

	// Nghiệp vụ: tính bonus party từ kỹ năng Phương Thiên Linh Thuẫn.
	public void CalculateFangtianPartyBonusCore()
	{
		foreach (Players partyMember in 组队列表.Values)
		{
			partyMember.FLD_PhuongThienLinhThuTangTheoPhanTram = 0.0;
		}
		double bonusRate = 0.0;
		foreach (Players partyCandidate in 组队列表.Values)
		{
			if (partyCandidate.ThuocTheoThoiGian != null && partyCandidate.ThuocTheoThoiGian.ContainsKey(1008000195))
			{
				bonusRate += 0.01;
			}
		}
		if (bonusRate > 0.0)
		{
			bonusRate -= 0.01;
		}
		if (bonusRate < 0.0)
		{
			bonusRate = 0.0;
		}
		if (bonusRate > 0.07)
		{
			bonusRate = 0.07;
		}
		foreach (Players eligibleMember in 组队列表.Values)
		{
			if (eligibleMember.ThuocTheoThoiGian != null && eligibleMember.ThuocTheoThoiGian.ContainsKey(1008000195))
			{
				eligibleMember.FLD_PhuongThienLinhThuTangTheoPhanTram = bonusRate;
				eligibleMember.UpdateSkillsAndStatus();
			}
		}
	}

	// Nghiệp vụ: tính bonus party từ Thái Cực Thần Đan.
	public void CalculateTaijiPartyBonusCore()
	{
		foreach (Players partyMember in 组队列表.Values)
		{
			partyMember.FLD_PhanTramThemToDoiCuaThaiCucThanDan = 0.0;
		}
		double bonusRate = 0.0;
		foreach (Players partyCandidate in 组队列表.Values)
		{
			if (partyCandidate.DanhSachTrangThaiThem != null && partyCandidate.DanhSachTrangThaiThem.ContainsKey(1008000188))
			{
				bonusRate += 0.01;
			}
		}
		if (bonusRate > 0.0)
		{
			bonusRate -= 0.01;
		}
		if (bonusRate < 0.0)
		{
			bonusRate = 0.0;
		}
		if (bonusRate > 0.07)
		{
			bonusRate = 0.07;
		}
		foreach (Players eligibleMember in 组队列表.Values)
		{
			if (eligibleMember.DanhSachTrangThaiThem != null && eligibleMember.DanhSachTrangThaiThem.ContainsKey(1008000188))
			{
				eligibleMember.FLD_PhanTramThemToDoiCuaThaiCucThanDan = bonusRate;
				eligibleMember.UpdateSkillsAndStatus();
			}
		}
	}

	// Nghiệp vụ: tính bonus party từ hiệu ứng đặc biệt của nhóm.
	public void CalculateSpecialPartyBonusCore()
	{
		foreach (Players partyMember in 组队列表.Values)
		{
			partyMember.FLD_PhanTramThemBuffToDoi = 0.0;
		}
		double bonusRate = 0.0;
		foreach (Players partyCandidate in 组队列表.Values)
		{
			if (partyCandidate.DanhSachTrangThaiThem != null && partyCandidate.DanhSachTrangThaiThem.ContainsKey(1008000243))
			{
				bonusRate += 0.01;
			}
		}
		if (bonusRate > 0.0)
		{
			bonusRate -= 0.01;
		}
		if (bonusRate < 0.0)
		{
			bonusRate = 0.0;
		}
		if (bonusRate > 0.07)
		{
			bonusRate = 0.07;
		}
		foreach (Players eligibleMember in 组队列表.Values)
		{
			if (eligibleMember.DanhSachTrangThaiThem != null && eligibleMember.DanhSachTrangThaiThem.ContainsKey(1008000243))
			{
				eligibleMember.FLD_PhanTramThemBuffToDoi = bonusRate;
				eligibleMember.UpdateSkillsAndStatus();
			}
		}
	}

	// Nghiệp vụ: xử lý thành viên rời party và dọn trạng thái liên quan.
	public void RemovePartyMemberCore(Players partyMember, int leaveId)
	{
		try
		{
			partyMember.FLD_PhuongThienLinhThuTangTheoPhanTram = 0.0;
			partyMember.FLD_PhanTramThemToDoiCuaThaiCucThanDan = 0.0;
			partyMember.FLD_PhanTramThemBuffToDoi = 0.0;
			partyMember.UpdateSkillsAndStatus();
			if (组队列表 != null && 组队列表.ContainsKey(partyMember.ID_ToanServerCuaNhanVat))
			{
				组队列表.TryRemove(partyMember.ID_ToanServerCuaNhanVat, out var _);
				if (leaveId == 1 && 组队列表.Count >= 2 && !离线队员列表.ContainsKey(partyMember.Userid))
				{
					离线队员列表.TryAdd(partyMember.Userid, new 离线队员
					{
						组队id = partyMember.组队id,
						UserName = partyMember.UserName
					});
				}
			}
			if (partyMember.GetAddState(1000000050))
			{
				partyMember.DanhSachTrangThaiThem[1000000050].ClearAdditionalStatus();
			}
			if (partyMember.FLD_DoiTuongTinhNhan != "")
			{
				partyMember.DangLapToDoiVoChong = false;
				foreach (Players value2 in 组队列表.Values)
				{
					if (value2.UserName == partyMember.FLD_DoiTuongTinhNhan)
					{
						value2.DangLapToDoiVoChong = false;
						break;
					}
				}
			}
			if (组队列表.Count >= 2)
			{
				if (队长 != partyMember.UserName)
				{
					foreach (Players value3 in 组队列表.Values)
					{
						value3.退出组队提示(partyMember);
						value3.DisplayPartyMembers();
					}
				}
				else
				{
					Players toPlaye = partyMember;
					bool flag = true;
					foreach (Players value4 in 组队列表.Values)
					{
						if (flag)
						{
							队长 = value4.UserName;
							toPlaye = value4;
							flag = false;
						}
						value4.委任队长提示(partyMember, toPlaye);
						value4.退出组队提示(partyMember);
						value4.DisplayPartyMembers();
					}
				}
				计算方天灵盾组队加成();
				计算太极神丹组队加成();
				计算囧组队加成();
			}
			else
			{
				Dispose();
			}
			partyMember.本人退出组队提示();
			partyMember.组队id = 0;
			partyMember.GiaiDoanToDoi = 0;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "组队类退出出错!" + ex.Message);
		}
		finally
		{
			partyMember.组队id = 0;
			partyMember.GiaiDoanToDoi = 0;
		}
	}

	// Nghiệp vụ: tra cứu thành viên party theo khóa định danh.
	public Players GetPartyMemberCore(int key)
	{
		try
		{
			int num = 0;
			foreach (Players value in 组队列表.Values)
			{
				if (key == num)
				{
					return value;
				}
				num++;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "获取对应队员 出错!" + ex.Message);
		}
		return null;
	}

	// Nghiệp vụ: xử lý thông báo và cập nhật hiệu ứng khi thêm thành viên vào party.
	public void AddPartyMemberPrompt(Players member) => AddPartyMemberPromptCore(member);

	// Nghiệp vụ: dọn hiệu ứng và trạng thái khi thành viên rời party.
	public void RemovePartyMember(Players member, int leaveId) => RemovePartyMemberCore(member, leaveId);

	// Nghiệp vụ: chuyển quyền trưởng party và đồng bộ hiển thị thành viên.
	public void TransferPartyLeader(Players member, Players newLeader) => TransferPartyLeaderCore(member, newLeader);

	// wrapper tương thích cho API Chinese chuyển quyền trưởng party.
	public void 委任队长(Players 本人, Players 队长类) => TransferPartyLeaderCore(本人, 队长类);
	// wrapper tương thích cho API Chinese thêm thành viên party.
	public void 加入队员提示(Players 队员) => AddPartyMemberPromptCore(队员);
	// wrapper tương thích cho API Chinese tính bonus Phương Thiên.
	public void 计算方天灵盾组队加成() => CalculateFangtianPartyBonusCore();
	// wrapper tương thích cho API Chinese tính bonus Thái Cực.
	public void 计算太极神丹组队加成() => CalculateTaijiPartyBonusCore();
	// wrapper tương thích cho API Chinese tính bonus đặc biệt party.
	public void 计算囧组队加成() => CalculateSpecialPartyBonusCore();
	// wrapper tương thích cho API Chinese thành viên rời party.
	public void 退出(Players 队员, int 退出ID) => RemovePartyMemberCore(队员, 退出ID);
	// wrapper tương thích cho API Chinese tra cứu thành viên party.
	public Players 得到对应队员(int key) => GetPartyMemberCore(key);
}
