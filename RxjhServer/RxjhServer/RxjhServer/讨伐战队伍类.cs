using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using xxjhServer.HelperTools;

namespace xxjhServer;

public class 讨伐战队伍类
{
	// wrapper tương thích cho tạo đội từ packet.
	public static void 创建讨伐队(Players player, byte[] packetData, int packetLength) => CreateExpeditionTeamFromPacket(player, packetData, packetLength);
	// wrapper tương thích cho tạo đội thảo phạt.
	public static int 创建讨伐队(讨伐战队伍类 team) => CreateExpeditionTeam(team);
	// wrapper tương thích cho quản lý đội thảo phạt.
	public static void 讨伐队管理(Players player, byte[] packetData, int packetLength) => HandleExpeditionTeamManagement(player, packetData, packetLength);
	// wrapper tương thích cho vào lại đội thảo phạt.
	public static void 再次进入讨伐队(Players player, byte[] packetData, int packetLength) => RejoinExpeditionTeam(player, packetData, packetLength);
	// wrapper tương thích cho vào khu vực thảo phạt.
	public static void 进入讨伐(Players player, byte[] packetData, int packetLength) => EnterExpedition(player, packetData, packetLength);
	// wrapper tương thích cho tập kết quảng trường ngân phiếu.
	public static void 银币广场集合(Players player, byte[] packetData, int packetLength) => HandleSilverSquareRally(player, packetData, packetLength);
	// wrapper tương thích cho ủy nhiệm đội trưởng.
	public static void 委任讨伐队队长(Players player, byte[] packetData, int packetLength) => AssignExpeditionLeader(player, packetData, packetLength);
	// wrapper tương thích cho cưỡng chế đuổi thành viên.
	public static void 强制逐出讨伐队(Players player, byte[] packetData, int packetLength) => ForceRemoveExpeditionMember(player, packetData, packetLength);
	// wrapper tương thích cho di chuyển về làng.
	public static void 移动村庄(Players player, byte[] packetData, int packetLength) => MoveToVillageFromExpedition(player, packetData, packetLength);
	// wrapper tương thích cho đóng panel đội.
	public static void 关闭讨伐队面板(Players player, byte[] packetData, int packetLength) => CloseExpeditionTeamPanel(player, packetData, packetLength);
	// wrapper tương thích cho mở panel đội.
	public static void 打开讨伐队面板(Players player, byte[] packetData, int packetLength) => OpenExpeditionTeamPanel(player, packetData, packetLength);
	// wrapper tương thích cho rời đội thảo phạt.
	public static void 退出讨伐队(Players player, byte[] packetData, int packetLength) => LeaveExpeditionTeam(player, packetData, packetLength);
	// wrapper tương thích cho xem danh mục đội.
	public static void 查看讨伐队目录(Players player, byte[] packetData, int packetLength) => ListExpeditionTeams(player, packetData, packetLength);
	// wrapper tương thích cho xem thông tin đội.
	public static void 查看讨伐队信息(Players player, byte[] packetData, int packetLength) => ShowExpeditionTeamInfo(player, packetData, packetLength);
	// wrapper tương thích cho tham gia đội.
	public static void 加入讨伐队(Players player, byte[] packetData, int packetLength) => JoinExpeditionTeam(player, packetData, packetLength);
	// wrapper tương thích cho hủy tham gia.
	public static void 取消参加讨伐(Players player, byte[] packetData, int packetLength) => CancelExpeditionParticipation(player, packetData, packetLength);
	// wrapper tương thích cho quản lý đội của tôi.
	public static void 我的讨伐队管理(Players player, byte[] packetData, int packetLength) => ManageMyExpeditionTeam(player, packetData, packetLength);
	// wrapper tương thích cho xem sảnh lính đánh thuê.
	public static void 查看佣兵大厅(Players player, byte[] packetData, int packetLength) => ShowMercenaryHall(player, packetData, packetLength);
	// wrapper tương thích cho đăng ký sảnh lính đánh thuê.
	public static void 大厅登记(Players player, byte[] packetData, int packetLength) => RegenerateRobotisterAtMercenaryHall(player, packetData, packetLength);
	// wrapper tương thích cho hủy đăng ký sảnh.
	public static void 取消登记(Players player, byte[] packetData, int packetLength) => CancelMercenaryRegistration(player, packetData, packetLength);
	// wrapper tương thích cho cập nhật thành viên đội.
	public static void 更新讨伐队队员信息(int teamId) => UpdateExpeditionMemberInfo(teamId);
	public static int 全局讨伐队编号 = 1;

	public Players 队长;

	public ConcurrentDictionary<int, Players> 队员列表 = new ConcurrentDictionary<int, Players>();

	public int 队伍ID;

	public int 队伍等级;

	public int 队伍转职;

	public int 队伍副本难度;

	// Tạo đội thảo phạt mới và đăng ký vào danh sách quản lý.
	// Nghiệp vụ: tạo đội phụ bản thảo phạt và cấp định danh đội.
	public static int CreateExpeditionTeam(讨伐战队伍类 expeditionTeam)
	{
		全局讨伐队编号++;
		expeditionTeam.队伍ID = 全局讨伐队编号;
		World.讨伐队伍.TryAdd(全局讨伐队编号, expeditionTeam);
		return 全局讨伐队编号;
	}

	// Tra cứu đội thảo phạt theo ID để các luồng packet và quản lý thành viên dùng API English thống nhất.
	public static 讨伐战队伍类 GetExpeditionTeamInfo(int teamId)
	{
		if (World.讨伐队伍.TryGetValue(teamId, out var value))
		{
			return value;
		}
		return null;
	}

	// wrapper tương thích cho tra cứu đội thảo phạt legacy.
	public static 讨伐战队伍类 得到讨伐队伍信息(int 队伍编号) => GetExpeditionTeamInfo(队伍编号);

	// Điều phối các thao tác quản lý đội thảo phạt từ packet client.
	// Nghiệp vụ: xử lý packet quản lý đội phụ bản.
	public static void HandleExpeditionTeamManagement(Players player, byte[] data, int legth)
	{
		try
		{
			switch (data[12])
			{
			case 30:
				CreateExpeditionTeamFromPacket(player, data, legth);
				break;
			case 31:
				ListExpeditionTeams(player, data, legth);
				break;
			case 32:
				ShowExpeditionTeamInfo(player, data, legth);
				break;
			case 33:
				JoinExpeditionTeam(player, data, legth);
				break;
			case 34:
				CancelExpeditionParticipation(player, data, legth);
				break;
			case 35:
				LeaveExpeditionTeam(player, data, legth);
				break;
			case 36:
				ForceRemoveExpeditionMember(player, data, legth);
				break;
			case 37:
				AssignExpeditionLeader(player, data, legth);
				break;
			case 45:
				ManageMyExpeditionTeam(player, data, legth);
				break;
			case 47:
				RegenerateRobotisterAtMercenaryHall(player, data, legth);
				break;
			case 48:
				CancelMercenaryRegistration(player, data, legth);
				break;
			case 50:
				ShowMercenaryHall(player, data, legth);
				break;
			case 52:
				HandleSilverSquareRally(player, data, legth);
				break;
			case 53:
				EnterExpedition(player, data, legth);
				break;
			case 54:
				RejoinExpeditionTeam(player, data, legth);
				break;
			case 58:
				MoveToVillageFromExpedition(player, data, legth);
				break;
			case 61:
				OpenExpeditionTeamPanel(player, data, legth);
				break;
			case 62:
				CloseExpeditionTeamPanel(player, data, legth);
				break;
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 46:
			case 49:
			case 51:
			case 55:
			case 56:
			case 57:
			case 59:
			case 60:
				break;
			}
		}
		catch
		{
		}
	}

	// Xử lý người chơi vào lại đội thảo phạt đang tồn tại.
	// Nghiệp vụ: cho nhân vật tham gia lại đội phụ bản.
	public static void RejoinExpeditionTeam(Players player, byte[] data, int legth)
	{
		try
		{
			if (World.讨伐战副本 == null)
			{
				player.SendSystemMessage("讨伐副本未开启");
			}
			else
			{
				if (player.DungeonPartyId == 0 || 讨伐战系统.ExpeditionOccupier != player.DungeonPartyId || GetExpeditionTeamInfo(player.DungeonPartyId) == null || player.NhanVatToaDo_BanDo == 43001)
				{
					return;
				}
				if (player.副本复活剩余次数 != 0)
				{
					player.MoveCharacter(20f, -600f, 15f, 43001);
					player.发送副本复活剩余次数();
					ConcurrentDictionary<int, NpcClass> concurrentDictionary = MapClass.GetnpcTemplate(43001);
					if (concurrentDictionary != null)
					{
							NpcClass.BroadcastNpcReviveData(concurrentDictionary, player);
					}
					int time = (int)World.讨伐战副本.ExpeditionEndTime.Subtract(DateTime.Now).TotalSeconds;
					讨伐战系统.SendExpeditionEntryNotice(player, time);
					return;
				}
				LoaiVatPham 物品类2 = player.GetInventoryItem(1000001596);
				if (player.SoLanConLaiCuaPhoBan != 0 && 物品类2 != null)
				{
					player.副本复活剩余次数 = 10;
					player.SoLanConLaiCuaPhoBan--;
					player.MoveCharacter(20f, -600f, 15f, 43001);
					player.发送副本复活剩余次数();
					ConcurrentDictionary<int, NpcClass> concurrentDictionary2 = MapClass.GetnpcTemplate(43001);
					if (concurrentDictionary2 != null)
					{
							NpcClass.BroadcastNpcReviveData(concurrentDictionary2, player);
					}
				int time2 = (int)World.讨伐战副本.ExpeditionEndTime.Subtract(DateTime.Now).TotalSeconds;
					讨伐战系统.SendExpeditionEntryNotice(player, time2);
					player.xemoveItem(物品类2.物品位置, 1);
				}
				else
				{
					player.SendSystemMessage("讨伐副本次数用完,下周再来吧,或您背包没有讨伐队入场券(地狱火龙)无法进入");
				}
			}
		}
		catch
		{
		}
	}

	// Xử lý yêu cầu vào khu vực thảo phạt từ packet client.
	// Nghiệp vụ: đưa nhân vật vào phụ bản thảo phạt.
	public static void EnterExpedition(Players player, byte[] data, int legth)
	{
		try
		{
			bool flag = true;
			if (player.DungeonPartyId == 0)
			{
				return;
			}
			讨伐战队伍类 讨伐战队伍类2 = GetExpeditionTeamInfo(player.DungeonPartyId);
			if (讨伐战队伍类2 == null || 讨伐战队伍类2.队长 != player)
			{
				return;
			}
			if (讨伐战队伍类2.队员列表.Count < World.讨伐副本最少人数)
			{
				player.SendSystemMessage("讨伐副本最少要" + World.讨伐副本最少人数 + "人参加");
			}
			else if (讨伐战系统.ExpeditionOccupier == 0)
			{
				foreach (Players value in 讨伐战队伍类2.队员列表.Values)
				{
					LoaiVatPham 物品类2 = value.GetInventoryItem(1000001596);
					if (value.SoLanConLaiCuaPhoBan == 0)
					{
						flag = false;
					}
					if (物品类2 == null)
					{
						flag = false;
					}
				}
				if (flag)
				{
					World.讨伐队伍名 = 讨伐战队伍类2.队长.UserName;
					讨伐战系统.ExpeditionOccupier = player.DungeonPartyId;
					World.讨伐战副本 = new 讨伐战系统();
					{
						foreach (Players value2 in 讨伐战队伍类2.队员列表.Values)
						{
							value2.TongSatThuongKhiDanhBoss = 0;
							value2.副本复活剩余次数 = 10;
							LoaiVatPham 物品类3 = value2.GetInventoryItem(1000001596);
							if (value2.NhanVatToaDo_BanDo != 43001 && value2.SoLanConLaiCuaPhoBan != 0 && 物品类3 != null)
							{
							value2.MoveCharacter(20f, -600f, 15f, 43001);
								value2.SoLanConLaiCuaPhoBan--;
								value2.发送副本复活剩余次数();
								int time = (int)World.讨伐战副本.ExpeditionEndTime.Subtract(DateTime.Now).TotalSeconds;
								讨伐战系统.SendExpeditionEntryNotice(value2, time);
								value2.xemoveItem(物品类3.物品位置, 1);
							}
							else
							{
							value2.MoveCharacter(420f, 1500f, 15f, 101);
								value2.SendSystemMessage("你讨伐副本次数不够,或您背包没有讨伐队入场券(地狱火龙)无法进入.");
							}
						}
						return;
					}
				}
				player.SendSystemMessage("队员副本次数不足,或队员背包没有讨伐队入场券(地狱火龙)无法进入.");
			}
			else
			{
				player.SendSystemMessage("讨伐副本正在被使用.");
			}
		}
		catch
		{
		}
	}

	// Điều phối tập kết người chơi tại quảng trường ngân phiếu.
	// Nghiệp vụ: xử lý tập hợp đội tại quảng trường Bạc.
	public static void HandleSilverSquareRally(Players player, byte[] data, int legth)
	{
		try
		{
			if (player.DungeonPartyId == 0)
			{
				return;
			}
			讨伐战队伍类 讨伐战队伍类2 = GetExpeditionTeamInfo(player.DungeonPartyId);
			if (讨伐战队伍类2 == null || 讨伐战队伍类2.队长 != player)
			{
				return;
			}
			foreach (Players value in 讨伐战队伍类2.队员列表.Values)
			{
				if (value.NhanVatToaDo_BanDo != 43001 && value.NhanVatToaDo_BanDo != 1201)
				{
					value.MoveCharacter(415f, -25f, 15f, 1201);
				}
			}
		}
		catch
		{
		}
	}

	// Xử lý ủy nhiệm đội trưởng đội thảo phạt.
	// Nghiệp vụ: chỉ định đội trưởng phụ bản.
	public static void AssignExpeditionLeader(Players player, byte[] data, int legth)
	{
		try
		{
			if (player.DungeonPartyId == 0)
			{
				return;
			}
			讨伐战队伍类 讨伐战队伍类2 = GetExpeditionTeamInfo(player.DungeonPartyId);
			if (讨伐战队伍类2 == null || 讨伐战队伍类2.队长 != player || 讨伐战队伍类2.队员列表.Count <= 1)
			{
				return;
			}
			byte[] array = new byte[15];
			Buffer.BlockCopy(data, 138, array, 0, 15);
			string text = Encoding.Default.GetString(array).Replace("\0", string.Empty).Trim();
			if (text.Length > 0)
			{
				Players players = World.FindPlayerByName(text);
				if (players != null)
				{
					讨伐战队伍类2.队长 = players;
					UpdateExpeditionMemberInfo(player.DungeonPartyId);
				}
			}
		}
		catch
		{
		}
	}

	// Xử lý cưỡng chế đưa thành viên ra khỏi đội thảo phạt.
	// Nghiệp vụ: cưỡng chế loại thành viên khỏi đội phụ bản.
	public static void ForceRemoveExpeditionMember(Players player, byte[] data, int legth)
	{
		try
		{
			if (player.DungeonPartyId == 0)
			{
				return;
			}
			讨伐战队伍类 讨伐战队伍类2 = GetExpeditionTeamInfo(player.DungeonPartyId);
			if (讨伐战队伍类2 == null || 讨伐战队伍类2.队长 != player)
			{
				return;
			}
			byte[] array = new byte[15];
			Buffer.BlockCopy(data, 138, array, 0, 15);
			string text = Encoding.Default.GetString(array).Replace("\0", string.Empty).Trim();
			if (text.Length <= 0)
			{
				return;
			}
			Players players = World.FindPlayerByName(text);
			if (players != null)
			{
				讨伐战队伍类2.队员列表.TryRemove(players.ID_ToanServerCuaNhanVat, out var _);
				UpdateExpeditionMemberInfo(players.DungeonPartyId);
				players.DungeonPartyId = 0;
				byte[] array2 = Converter.hexStringToByte("AA55AA0011020105A400080029000000000000000000000000000000000000000000000000000000000000000000000000000A00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(players.ID_ToanServerCuaNhanVat), 0, array2, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(讨伐战队伍类2.队伍ID), 0, array2, 50, 2);
				if (players.Client != null)
				{
					players.Client.Send(array2, array2.Length);
				}
				byte[] array3 = Converter.hexStringToByte("AA55AA0075050105A40008002A000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(players.ID_ToanServerCuaNhanVat), 0, array3, 4, 2);
				if (players.Client != null)
				{
					players.Client.Send(array3, array3.Length);
				}
			}
		}
		catch
		{
		}
	}

	// Xử lý di chuyển người chơi về làng từ giao diện thảo phạt.
	// Nghiệp vụ: đưa nhân vật từ phụ bản về làng.
	public static void MoveToVillageFromExpedition(Players player, byte[] data, int legth)
	{
		try
		{
			if (player.NhanVatToaDo_BanDo == 43001 && World.讨伐战副本 != null && World.讨伐战副本.MainBossDead)
			{
					player.MoveCharacter(10f, 10f, 15f, 1201);
				World.讨伐战副本.Dispose();
			}
		}
		catch
		{
		}
	}

	// Đóng panel đội thảo phạt theo yêu cầu từ client.
	// Nghiệp vụ: đóng giao diện đội phụ bản của client.
	public static void CloseExpeditionTeamPanel(Players player, byte[] data, int legth)
	{
		try
		{
		}
		catch
		{
		}
	}

	// Mở panel đội thảo phạt và gửi dữ liệu hiện tại cho client.
	// Nghiệp vụ: mở giao diện đội phụ bản cho client.
	public static void OpenExpeditionTeamPanel(Players player, byte[] data, int legth)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA55AA0011020105A40008003D0000000100050000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000FFFFFFFF0000000000000000000000005323116100000000108F78C9311500001090000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(player.SoLanConLaiCuaPhoBan), 0, array, 18, 4);
			if (player.Client != null)
			{
				player.Client.Send(array, array.Length);
			}
			array = Converter.hexStringToByte("AA55AA0011020105A400080026000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (player.Client != null)
			{
				player.Client.Send(array, array.Length);
			}
			array = Converter.hexStringToByte("AA55AA0011020105A400080026000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (player.Client != null)
			{
				player.Client.Send(array, array.Length);
				player.SendSystemMessage("查看讨伐队目录");
			}
			array = Converter.hexStringToByte("AA55AA0011020105A40008001F000000010001000000000000008C0000000000000009000000000000000B000000000000001E000000000000001E0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			foreach (讨伐战队伍类 value in World.讨伐队伍.Values)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(value.队伍等级), 0, array, 26, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(value.队伍转职), 0, array, 34, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(value.队伍ID), 0, array, 42, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.队员列表.Count), 0, array, 50, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(30), 0, array, 58, 4);
				if (player.Client != null)
				{
					player.Client.Send(array, array.Length);
				}
			}
		}
		catch
		{
		}
	}

	// Xử lý yêu cầu rời đội thảo phạt từ packet client.
	// Nghiệp vụ: xử lý nhân vật rời đội phụ bản.
	public static void LeaveExpeditionTeam(Players player, byte[] data, int legth)
	{
		try
		{
			if (player.DungeonPartyId == 0)
			{
				return;
			}
			讨伐战队伍类 讨伐战队伍类2 = 得到讨伐队伍信息(player.DungeonPartyId);
			if (讨伐战队伍类2 == null)
			{
				return;
			}
			讨伐战队伍类2.队员列表.TryRemove(player.ID_ToanServerCuaNhanVat, out var _);
			if (讨伐战队伍类2.队长 == player && 讨伐战队伍类2.队员列表.Count > 0)
			{
				using IEnumerator<Players> enumerator = 讨伐战队伍类2.队员列表.Values.GetEnumerator();
				if (enumerator.MoveNext())
				{
					Players players = (讨伐战队伍类2.队长 = enumerator.Current);
				}
			}
			UpdateExpeditionMemberInfo(player.DungeonPartyId);
			player.DungeonPartyId = 0;
			if (讨伐战队伍类2.队员列表.Count < 1)
			{
				World.讨伐队伍.TryRemove(讨伐战队伍类2.队伍ID, out var _);
			}
			byte[] array = Converter.hexStringToByte("AA55AA0011020105A400080029000000000000000000000000000000000000000000000000000000000000000000000000000A00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(讨伐战队伍类2.队伍ID), 0, array, 50, 2);
			if (player.Client != null)
			{
				player.Client.Send(array, array.Length);
			}
			byte[] array2 = Converter.hexStringToByte("AA55AA0075050105A40008002A000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array2, 4, 2);
			if (player.Client != null)
			{
				player.Client.Send(array2, array2.Length);
			}
		}
		catch
		{
		}
	}

	// Tạo đội thảo phạt từ packet yêu cầu của client.
	// Nghiệp vụ: tạo đội phụ bản từ packet yêu cầu của client.
	public static void CreateExpeditionTeamFromPacket(Players player, byte[] data, int legth)
	{
		try
		{
			int num = data[26];
			int num2 = data[34];
			if (player.DungeonPartyId == 0 && player.SoLanConLaiCuaPhoBan != 0)
			{
				讨伐战队伍类 讨伐战队伍类2 = new 讨伐战队伍类();
				讨伐战队伍类2.队长 = player;
				讨伐战队伍类2.队员列表.TryAdd(player.ID_ToanServerCuaNhanVat, player);
				讨伐战队伍类2.队伍等级 = num;
				讨伐战队伍类2.队伍转职 = num2;
				CreateExpeditionTeam(讨伐战队伍类2);
				player.DungeonPartyId = 讨伐战队伍类2.队伍ID;
				UpdateExpeditionMemberInfo(player.DungeonPartyId);
				byte[] array = Converter.hexStringToByte("AA55AA0075050105A40008001E000100010001000000000000008C0000000000000009000000000000000B000000000000001400000000000000320000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000AA00000066B4A66DE614000000000000AA00000006F5A66DE61400001E00000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(讨伐战队伍类2.队伍等级), 0, array, 26, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(讨伐战队伍类2.队伍转职), 0, array, 34, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(讨伐战队伍类2.队伍ID), 0, array, 42, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 50, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(World.讨伐副本最多人数), 0, array, 58, 4);
				if (player.Client != null)
				{
					player.Client.Send(array, array.Length);
				}
			}
			else
			{
				player.SendSystemMessage("您讨伐次数不足,无法创建讨伐副本");
			}
		}
		catch
		{
		}
	}

	// Gửi danh mục các đội thảo phạt đang có cho client.
	// Nghiệp vụ: gửi danh sách đội phụ bản đang tuyển thành viên.
	public static void ListExpeditionTeams(Players player, byte[] data, int legth)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA55AA0011020105A400080026000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (player.Client != null)
			{
				player.Client.Send(array, array.Length);
			}
			foreach (讨伐战队伍类 value in World.讨伐队伍.Values)
			{
				array = Converter.hexStringToByte("AA55AA0011020105A40008001F000000010001000000000000008C0000000000000009000000000000000B000000000000001E000000000000001E0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(value.队伍等级), 0, array, 26, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(value.队伍转职), 0, array, 34, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(value.队伍ID), 0, array, 42, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.队员列表.Count), 0, array, 50, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(World.讨伐副本最多人数), 0, array, 58, 4);
				if (player.Client != null)
				{
					player.Client.Send(array, array.Length);
				}
			}
		}
		catch
		{
		}
	}

	// Gửi thông tin chi tiết của một đội thảo phạt cho client.
	// Nghiệp vụ: gửi thông tin chi tiết một đội phụ bản.
	public static void ShowExpeditionTeamInfo(Players player, byte[] data, int legth)
	{
		try
		{
			int 队伍编号 = data[42];
			讨伐战队伍类 讨伐战队伍类2 = GetExpeditionTeamInfo(队伍编号);
			if (讨伐战队伍类2 == null)
			{
				return;
			}
			byte[] array = Converter.hexStringToByte("AA55AA0011020105A400080029000000000000000000000000000000000000000000000000000000000000000000000000000A00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(讨伐战队伍类2.队伍ID), 0, array, 50, 2);
			if (player.Client != null)
			{
				player.Client.Send(array, array.Length);
			}
			Players players = 讨伐战队伍类2.队长;
			array = Converter.hexStringToByte("AA55AA0075050105A4000800200001000100650000000000000004000000000000009600000000000000020000000000000005000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000C1000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (player == 讨伐战队伍类2.队长)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 14, 2);
			}
			else
			{
				Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 14, 2);
			}
			Buffer.BlockCopy(BitConverter.GetBytes(players.SoLanConLaiCuaPhoBan), 0, array, 18, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(players.Player_Job), 0, array, 26, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(players.Player_Level), 0, array, 34, 2);
			if (players == 讨伐战队伍类2.队长)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 42, 2);
			}
			else
			{
				Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 42, 2);
			}
			Buffer.BlockCopy(BitConverter.GetBytes(讨伐战队伍类2.队伍ID), 0, array, 50, 2);
			byte[] bytes = Encoding.Default.GetBytes(players.UserName);
			Buffer.BlockCopy(bytes, 0, array, 138, bytes.Length);
			if (player.Client != null)
			{
				player.Client.Send(array, array.Length);
			}
			foreach (Players value in 讨伐战队伍类2.队员列表.Values)
			{
				if (value != 讨伐战队伍类2.队长)
				{
					array = Converter.hexStringToByte("AA55AA0075050105A4000800200001000100650000000000000004000000000000009600000000000000020000000000000005000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000C1000000000000000000000000000000000000000000000000000000000000000000000055AA");
					Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
					if (player == 讨伐战队伍类2.队长)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 14, 2);
					}
					else
					{
						Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 14, 2);
					}
					Buffer.BlockCopy(BitConverter.GetBytes(value.SoLanConLaiCuaPhoBan), 0, array, 18, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(value.Player_Job), 0, array, 26, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(value.Player_Level), 0, array, 34, 2);
					if (value == 讨伐战队伍类2.队长)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 42, 2);
					}
					else
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 42, 2);
					}
					Buffer.BlockCopy(BitConverter.GetBytes(讨伐战队伍类2.队伍ID), 0, array, 50, 2);
					byte[] bytes2 = Encoding.Default.GetBytes(value.UserName);
					Buffer.BlockCopy(bytes2, 0, array, 138, bytes2.Length);
					if (player.Client != null)
					{
						player.Client.Send(array, array.Length);
					}
				}
			}
		}
		catch
		{
		}
	}

	// Xử lý yêu cầu tham gia đội thảo phạt.
	// Nghiệp vụ: xử lý yêu cầu gia nhập đội phụ bản.
	public static void JoinExpeditionTeam(Players player, byte[] data, int legth)
	{
		try
		{
			int num = data[42];
			if (player.DungeonPartyId == 0)
			{
				讨伐战队伍类 讨伐战队伍类2 = GetExpeditionTeamInfo(num);
				if (讨伐战队伍类2 != null)
				{
					player.DungeonPartyId = num;
					讨伐战队伍类2.队员列表.TryAdd(player.ID_ToanServerCuaNhanVat, player);
					UpdateExpeditionMemberInfo(num);
				}
			}
		}
		catch
		{
		}
	}

	// Hủy đăng ký tham gia hoạt động thảo phạt của người chơi.
	// Nghiệp vụ: hủy đăng ký tham gia phụ bản.
	public static void CancelExpeditionParticipation(Players player, byte[] data, int legth)
	{
		try
		{
			if (player.DungeonPartyId == 0)
			{
				return;
			}
			讨伐战队伍类 讨伐战队伍类2 = GetExpeditionTeamInfo(player.DungeonPartyId);
			if (讨伐战队伍类2 != null)
			{
				讨伐战队伍类2.队员列表.TryRemove(player.ID_ToanServerCuaNhanVat, out var _);
				UpdateExpeditionMemberInfo(player.DungeonPartyId);
				player.DungeonPartyId = 0;
				if (讨伐战队伍类2.队员列表.Count < 1)
				{
					World.讨伐队伍.TryRemove(讨伐战队伍类2.队伍ID, out var _);
				}
				byte[] array = Converter.hexStringToByte("AA55AA0011020105A400080029000000000000000000000000000000000000000000000000000000000000000000000000000A00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(讨伐战队伍类2.队伍ID), 0, array, 50, 2);
				if (player.Client != null)
				{
					player.Client.Send(array, array.Length);
				}
				byte[] array2 = Converter.hexStringToByte("AA55AA0075050105A40008002A000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array2, 4, 2);
				if (player.Client != null)
				{
					player.Client.Send(array2, array2.Length);
				}
			}
		}
		catch
		{
		}
	}

	// Điều phối các thao tác quản lý đội của chính người chơi.
	// Nghiệp vụ: quản lý đội phụ bản do nhân vật sở hữu.
	public static void ManageMyExpeditionTeam(Players player, byte[] data, int legth)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA55AA0011020105A40008002D000000222800000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (player.Client != null)
			{
				player.Client.Send(array, array.Length);
			}
		}
		catch
		{
		}
	}

	// Gửi dữ liệu sảnh lính đánh thuê thảo phạt cho client.
	// Nghiệp vụ: mở sảnh lính đánh thuê cho nhân vật.
	public static void ShowMercenaryHall(Players player, byte[] data, int legth)
	{
		try
		{
		}
		catch
		{
		}
	}

	// Đăng ký người chơi vào sảnh lính đánh thuê.
	// Nghiệp vụ: tái tạo robot tại sảnh lính đánh thuê.
	public static void RegenerateRobotisterAtMercenaryHall(Players player, byte[] data, int legth)
	{
		try
		{
		}
		catch
		{
		}
	}

	// Nghiệp vụ: hủy đăng ký mercenary tại sảnh thảo phạt.
	// Nghiệp vụ: hủy đăng ký lính đánh thuê của nhân vật.
	public static void CancelMercenaryRegistration(Players player, byte[] data, int legth)
	{
		try
		{
		}
		catch
		{
		}
	}

	// Làm mới thông tin thành viên của đội thảo phạt.
	public static void UpdateExpeditionMemberInfo(int expeditionTeamId)
	{
		try
		{
			讨伐战队伍类 讨伐战队伍类2 = GetExpeditionTeamInfo(expeditionTeamId);
			if (讨伐战队伍类2 == null)
			{
				return;
			}
			foreach (Players value in 讨伐战队伍类2.队员列表.Values)
			{
				byte[] array = Converter.hexStringToByte("AA55AA0011020105A400080029000000000000000000000000000000000000000000000000000000000000000000000000000A00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(value.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(讨伐战队伍类2.队伍ID), 0, array, 50, 2);
				if (value.Client != null)
				{
					value.Client.Send(array, array.Length);
				}
				foreach (Players value2 in 讨伐战队伍类2.队员列表.Values)
				{
					array = Converter.hexStringToByte("AA55AA0011020105A4000800200000000100030000000000000005000000000000009600000000000000010000000000000002000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000D2000000000000000000000000000000000000000000000000000000000000000000000055AA");
					Buffer.BlockCopy(BitConverter.GetBytes(value.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(value2.SoLanConLaiCuaPhoBan), 0, array, 18, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(value2.Player_Job), 0, array, 26, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(value2.Player_Level), 0, array, 34, 2);
					if (value2 == 讨伐战队伍类2.队长)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 42, 2);
					}
					else
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 42, 2);
					}
					Buffer.BlockCopy(BitConverter.GetBytes(讨伐战队伍类2.队伍ID), 0, array, 50, 2);
					byte[] bytes = Encoding.Default.GetBytes(value2.UserName);
					Buffer.BlockCopy(bytes, 0, array, 138, bytes.Length);
					if (value.Client != null)
					{
						value.Client.Send(array, array.Length);
					}
				}
			}
		}
		catch
		{
		}
	}
}
