using System;
using xxjhServer.HelperTools;
using xxjhServer.Network;

namespace xxjhServer;

public class 势力战系统
{
	// wrapper tương thích cho API thời gian còn lại.
	// Nghiệp vụ: chuyển lời gọi legacy sang method gửi thời gian còn lại chiến tranh thế lực.
	public static void 发送势力战剩余时间(Players player, int remainingTime) => SendFactionWarRemainingTime(player, remainingTime);
	// wrapper tương thích cho API loại người chơi ít tham gia.
	public static void 发送势力战参与度低被踢出消息(Players player) => SendFactionWarLowParticipationKick(player);
	// wrapper tương thích cho API packet thứ hạng đăng ký.
	// Nghiệp vụ: chuyển lời gọi legacy sang method gửi thứ hạng đăng ký chiến tranh thế lực.
	public static void 发送势力战第几名申请数据包(Players player) => SendFactionWarApplicationRankPacket(player);
	// wrapper tương thích cho API số lượng đăng ký.
	public static void 发送势力战申请人数(Players player) => SendFactionWarApplicationCounts(player);
	// wrapper tương thích cho thông báo chiến tranh dạng 1.
	public static void 发送势力战消息1(Players player) => SendFactionWarMessage1(player);
	// wrapper tương thích cho thông báo chiến tranh dạng 2.
	public static void 发送势力战消息2(Players player) => SendFactionWarMessage2(player);
	// wrapper tương thích cho thông báo kết thúc.
	public static void 发送势力战结束消息新(Players player, int factionWarVictoryState) => SendFactionWarEndMessage(player, factionWarVictoryState);
	// wrapper tương thích cho packet đóng giao diện cũ.
	public static void 发送势力战关闭消息旧(Players player) => SendFactionWarCloseMessage(player);
	// wrapper tương thích cho phân tích packet Phong Vân Đại Chiến.
	public static void 势力战风云大战血战分析(Players player, byte[] data, int len) => AnalyzeFactionWarBattlePacket(player, data, len);
	// wrapper tương thích cho phân tích packet chiến tranh thế lực.
	public static void 势力战数据分析(Players player, byte[] data) => AnalyzeFactionWarPacket(player, data);
	// wrapper tương thích cho packet hệ thống chiến tranh thế lực.
	public static void 发送势力战系统封包(Players player, int invitationType, int factionWarType, int type) => SendFactionWarSystemPacket(player, invitationType, factionWarType, type);
	// wrapper tương thích cho thông báo chiến tranh sắp bắt đầu.
	public static void 发送势力战快开始消息(Players player, int value) => SendFactionWarStartingSoon(player, value);
	// wrapper tương thích cho số người và điểm chiến tranh.
	public static void 发送势力战人数及分数(Players player) => SendFactionWarPlayersAndScore(player);
	// wrapper tương thích cho thành tích chiến tranh.
	// Nghiệp vụ: chuyển lời gọi legacy sang method gửi thành tích chiến tranh thế lực.
	public static void 发送势力战战绩(Players player) => SendFactionWarRecord(player);
	// wrapper tương thích cho dữ liệu PK tự động.
	public static void 发送势力战自动开PK模式数据(Players player) => SendFactionWarAutoPkData(player);
	// wrapper tương thích cho dữ liệu bắt đầu chiến tranh.
	public static void 发送势力战开始数据(Players player) => SendFactionWarStartData(player);
	// wrapper tương thích cho đóng thông báo chiến tranh.
	public static void 关闭势力战提示(Players player) => CloseFactionWarNotice(player);
	// wrapper tương thích cho thông báo bắt đầu sau năm phút.
	public static void 发送势力战五分钟后开始数据包(Players player) => SendFactionWarFiveMinuteNotice(player);
	// Phân tích packet chiến tranh thế lực kiểu Phong Vân Đại Chiến.
	// Nghiệp vụ: phân tích packet chiến đấu Phong Vân và điều phối xử lý tương ứng.
	// Nghiệp vụ: phân tích packet chiến đấu chiến tranh thế lực.
	// Nghiệp vụ: phân tích packet trận chiến thế lực và cập nhật trạng thái người chơi.
	public static void AnalyzeFactionWarBattlePacket(Players player, byte[] data, int len)
	{
		try
		{
			player.ModifyPacket(data, len);
			byte[] array = new byte[2];
			Buffer.BlockCopy(data, 12, array, 0, 2);
			short num = BitConverter.ToInt16(array, 0);
			short num2 = num;
			if (num2 == 1)
			{
				势力战数据分析(player, data);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, " 出错 [" + player.Userid + "][" + player.UserName + "] " + ex);
		}
	}

	// Phân tích packet trạng thái và thao tác chiến tranh thế lực.
	// Nghiệp vụ: phân tích packet thao tác và trạng thái chiến tranh thế lực.
	// Nghiệp vụ: phân tích packet điều khiển chiến tranh thế lực.
	// Nghiệp vụ: phân tích packet điều khiển chung của hệ thống chiến tranh thế lực.
	public static void AnalyzeFactionWarPacket(Players player, byte[] packetData)
	{
		player.ModifyPacket(packetData, packetData.Length);
		if (player.NhanVatToaDo_BanDo != 9001 && player.NhanVatToaDo_BanDo != 9101 && player.NhanVatToaDo_BanDo != 9201 && (!player.PlayerDeath || player.NhanVatToaDo_BanDo == 801) && !player.GiaoDich.DangGiaoDich && !player.DangThoat)
		{
			if (player.打开仓库中)
			{
				return;
			}
		}
		else if (true)
		{
			return;
		}
		Buffer.BlockCopy(BitConverter.GetBytes(0), 0, packetData, 3, 1);
		Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, packetData, 4, 2);
		byte[] array = new byte[2];
		byte[] array2 = new byte[2];
		Buffer.BlockCopy(packetData, 10, array, 0, 2);
		Buffer.BlockCopy(packetData, 18, array2, 0, 2);
		int num = BitConverter.ToInt16(array2, 0);
		EventTopClass value;
		switch (BitConverter.ToInt16(array, 0))
		{
		case 1:
			if (player.HP_NhanVat > 0)
			{
				if (player.PlayerDeath)
				{
					return;
				}
			}
			else if (true)
			{
				return;
			}
			switch (num)
			{
			case 0:
				player.CoTuChoiTLCHayKhong = 1;
				player.SendSystemMessage("你已经拒绝参加势力战，将无法参加。", 50, "");
				return;
			case 1:
				{
					if (World.eve == null)
					{
						break;
					}
					if (World.势力战进程 < 3 && World.势力战进程 > 0 && player.Player_Job_leve >= World.势力战参加最低转职)
					{
						if (player.Player_Job_leve <= World.势力战参加最高转职)
						{
							goto IL_01b8;
						}
					}
					else if (false)
					{
						goto IL_01b8;
					}
					player.SendSystemMessage("势力战已经开始或者没有开放暂时无法参加。", 50, "");
					break;
				}
				IL_01b8:
				if (World.申请势力人物列表.ContainsKey(player.UserName))
				{
					break;
				}
				World.申请势力人物列表.TryAdd(player.UserName, player);
				player.SendSystemMessage("已经申请参加势力战请等待时间开放自动传送期间不要下线", 50, "");
				if (player.Player_Zx == 1)
				{
					World.势力战正派申请人数++;
				}
				else
				{
					World.势力战邪派申请人数++;
				}
				SendFactionWarApplicationRankPacket(player);
				foreach (Players value3 in World.申请势力人物列表.Values)
				{
					SendFactionWarApplicationCounts(value3);
				}
				break;
			}
			break;
		case 2:
			if (player.HP_NhanVat > 0)
			{
				if (player.PlayerDeath)
				{
					return;
				}
			}
			else if (true)
			{
				return;
			}
			if (num == 1)
			{
				if (World.eve == null)
				{
					player.SendSystemMessage("势力战没有开放暂时无法参加。");
					return;
				}
				if (World.势力战进程 < 3)
				{
					if (World.势力战进程 > 0)
					{
						goto IL_02fe;
					}
				}
				else if (false)
				{
					goto IL_02fe;
				}
				player.SendSystemMessage("势力战已经开始暂时无法参加。");
			}
			else
			{
				player.CoTuChoiTLCHayKhong = 1;
				player.SendSystemMessage("你已经拒绝参加势力战，将无法参加。", 50, "");
			}
			break;
		case 3:
			if (player.HP_NhanVat > 0)
			{
				if (player.PlayerDeath)
				{
					return;
				}
			}
			else if (true)
			{
				return;
			}
			if (BitConverter.ToInt16(array2, 0) != 1)
			{
				break;
			}
			if (player.NhanVatToaDo_BanDo == 801)
			{
				return;
			}
			if (player.Player_Job_leve >= 2 && player.NhanVatToaDo_BanDo != 801 && player.CoTuChoiTLCHayKhong == 0)
			{
				player.CoTuChoiTLCHayKhong = 1;
				Buffer.BlockCopy(BitConverter.GetBytes(2), 0, packetData, 10, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(2), 0, packetData, 14, 2);
				switch (player.Player_Zx)
				{
				case 1:
					World.势力战正派参战人数++;
					if (World.CoMoThiTruongTienBacDungChungKhong == 1)
					{
						player.MoveDuringServerSwitch(520f, 0f, 15f, 801);
					}
					else
					{
						player.MoveCharacter(520f, 0f, 15f, 801);
					}
					break;
				case 2:
					World.势力战邪派参战人数++;
					if (World.CoMoThiTruongTienBacDungChungKhong == 1)
					{
						player.MoveDuringServerSwitch(-565f, 0f, 15f, 801);
					}
					else
					{
						player.MoveCharacter(-565f, 0f, 15f, 801);
					}
					break;
				}
			}
			else
			{
				Buffer.BlockCopy(array, 0, packetData, 10, 2);
				Buffer.BlockCopy(array, 0, packetData, 14, 2);
			}
			break;
		case 4:
			if (player.NhanVatToaDo_BanDo != 801)
			{
				return;
			}
			if (player.HP_NhanVat > 0 && !player.PlayerDeath)
			{
				break;
			}
			switch (BitConverter.ToInt16(array2, 0))
			{
			case 1:
				if (player.Player_Zx == 1)
				{
					player.MoveAfterDeath(545f, 0f, 15f, 801);
				}
				else
				{
					player.MoveAfterDeath(-565f, 0f, 15f, 801);
				}
				break;
			case 2:
				if (player.Player_Zx == 1)
				{
					player.MoveAfterDeath(158f, 0f, 15f, 801);
				}
				else
				{
					player.MoveAfterDeath(-158f, 0f, 15f, 801);
				}
				break;
			}
			player.HP_NhanVat = player.NhanVatToiDa_HP;
			player.UpdateHealthManaSp();
			player.PlayerDeath = false;
			break;
		case 9:
				SendFactionWarRecord(player);
			break;
		case 11:
			if (player.NhanVatToaDo_BanDo != 801)
			{
				break;
			}
			if (World.CoMoThiTruongTienBacDungChungKhong == 1 && World.HienTaiCoPhaiKenhTienTeKhong == 0)
			{
				player.MoveCharacter(10f, 10f, 15f, 1201);
			}
			else
			{
				player.MoveCharacter(499f, 2215f, 15f, 101);
			}
			if (!player.PlayerDeath)
			{
				if (player.HP_NhanVat <= 0)
				{
					goto IL_083f;
				}
			}
			else if (true)
			{
				goto IL_083f;
			}
			goto IL_085d;
		default:
			{
				Buffer.BlockCopy(array, 0, packetData, 10, 2);
				Buffer.BlockCopy(array, 0, packetData, 14, 2);
				break;
			}
			IL_02fe:
			if (player.Player_Job_leve >= World.势力战参加最低转职)
			{
				if (player.Player_Job_leve <= World.势力战参加最高转职)
				{
					goto IL_0329;
				}
			}
			else if (false)
			{
				goto IL_0329;
			}
			player.SendSystemMessage("不符合势力战的转职要求，请等待相应转职的势力战开启。");
			break;
			IL_0329:
			if (!World.申请势力人物列表.ContainsKey(player.UserName))
			{
				World.申请势力人物列表.TryAdd(player.UserName, player);
				player.SendSystemMessage("已经申请参加势力战请等待时间开放自动传送期间不要下线", 50, "");
				if (player.Player_Zx == 1)
				{
					World.势力战正派申请人数++;
				}
				else
				{
					World.势力战邪派申请人数++;
				}
				SendFactionWarApplicationRankPacket(player);
				foreach (Players value4 in World.申请势力人物列表.Values)
				{
					SendFactionWarApplicationCounts(value4);
				}
			}
			if (player.Player_Zx == 1)
			{
				World.势力战正派参战人数++;
			player.MoveCharacter(545f, 0f, 15f, 801);
			}
			else
			{
				World.势力战邪派参战人数++;
			player.MoveCharacter(-565f, 0f, 15f, 801);
			}
			if (!World.EventTop.TryGetValue(player.UserName, out value))
			{
				EventTopClass value2 = new EventTopClass
				{
					人物名 = player.UserName,
					等级 = player.Player_Level,
					势力 = player.Player_Zx,
					帮派 = player.TenBangHoi,
					全服ID = player.ID_ToanServerCuaNhanVat
				};
				World.EventTop.TryAdd(player.UserName, value2);
			}
			break;
			IL_083f:
			player.HP_NhanVat = player.NhanVatToiDa_HP;
			player.UpdateHealthManaSp();
			player.PlayerDeath = false;
			goto IL_085d;
			IL_085d:
			player.RefreshNearbyPlayers();
			player.RefreshNearbyNpcs();
			player.RefreshNearbyGroundItems();
			break;
		}
		Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, packetData, 4, 2);
		if (player.Client != null)
		{
			player.Client.Send(packetData, packetData.Length);
		}
	}

	// Gửi packet điều khiển giao diện hệ thống chiến tranh thế lực.
	// Nghiệp vụ: gửi packet hệ thống chiến tranh thế lực theo loại thao tác.
	// Nghiệp vụ: gửi packet hệ thống chiến tranh thế lực.
	// Nghiệp vụ: gửi packet hệ thống chiến tranh thế lực theo loại lời mời và thông báo.
	public static void SendFactionWarSystemPacket(Players player, int invitationType, int factionWarType, int messageType)
	{
		using 发包类 发包类 = new 发包类();
		发包类.Write4(factionWarType);
		发包类.Write2(1);
		if (invitationType == 14)
		{
			发包类.Write2(70);
		}
		else if (invitationType == 3 && messageType == 11)
		{
			发包类.Write2(messageType);
		}
		else
		{
			发包类.Write2(70);
		}
		发包类.Write4(0);
		if (invitationType == 1 && messageType == 2)
		{
			发包类.Write4(2);
		}
		else if (invitationType == 1 && messageType != 2)
		{
			发包类.Write4(1);
		}
		else
		{
			发包类.Write4(invitationType);
		}
		if (invitationType == 3 && messageType == 11)
		{
			发包类.Write4(World.势力战正分数);
			发包类.Write4(World.势力战邪分数);
			发包类.Write4(World.势力战正派参战人数);
			发包类.Write4(World.势力战邪派参战人数);
		}
		else if (invitationType == 1 && messageType == 2)
		{
			发包类.Write4(8);
			发包类.Write4(8);
			发包类.Write4(3636);
			发包类.Write4(0);
		}
		else if (invitationType == 1 && messageType != 2)
		{
			发包类.Write4(8);
			发包类.Write4(8);
			发包类.Write4(3635);
			发包类.Write4(0);
		}
		else
		{
			发包类.Write4(messageType);
			发包类.Write4(0);
			发包类.Write4(0);
			发包类.Write4(0);
		}
		发包类.Write4(0);
		发包类.Write2(0);
		if (player.Client != null)
		{
			player.Client.SendPacket(发包类, 4898, player.ID_ToanServerCuaNhanVat);
		}
		byte[] array = 发包类.ToArray2(4898, player.ID_ToanServerCuaNhanVat);
		string value = Converter.ToString(array);
		Console.WriteLine(value);
	}

	// Nghiệp vụ: gửi thông báo đếm ngược trước khi chiến tranh thế lực bắt đầu.
	// Nghiệp vụ: thông báo chiến tranh thế lực sắp bắt đầu.
	// Nghiệp vụ: thông báo thời gian còn lại trước khi chiến tranh thế lực bắt đầu.
	public static void SendFactionWarStartingSoon(Players player, int remainingSeconds)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA5536000F2713223000090001001D000000010000000C0000009E0000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(remainingSeconds), 0, array, 26, 2);
			if (player.Client != null)
			{
				player.Client.Send(array, array.Length);
			}
		}
		catch
		{
		}
	}

	// Gửi số người và điểm hiện tại của chiến tranh thế lực.
	// Nghiệp vụ: gửi số người tham gia và điểm hai phe chiến tranh thế lực.
	// Nghiệp vụ: gửi danh sách người chơi và tỷ số chiến tranh thế lực.
	// Nghiệp vụ: gửi số người tham gia và điểm hiện tại của chiến tranh thế lực.
	public static void SendFactionWarPlayersAndScore(Players player)
	{
		byte[] array = Converter.hexStringToByte("AA552E000F2713222000010001000B00000001000000030000000500000005000000620F000000000000000000000000BD8455AA");
		Buffer.BlockCopy(BitConverter.GetBytes(World.势力战正派参战人数), 0, array, 26, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(World.势力战邪派参战人数), 0, array, 30, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(World.势力战正分数), 0, array, 34, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(World.势力战邪分数), 0, array, 38, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(3), 0, array, 22, 1);
		if (player.Client != null)
		{
			player.Client.Send(array, array.Length);
		}
	}

	// Gửi thành tích chiến tranh thế lực của người chơi.
	// Nghiệp vụ: chuẩn hóa dữ liệu chiến tranh thế lực trước khi gửi tới client.
	// Nghiệp vụ: gửi hồ sơ tham gia chiến tranh thế lực.
	// Nghiệp vụ: gửi thành tích chiến tranh thế lực của người chơi.
	public static void SendFactionWarRecord(Players player)
	{
		try
		{
			using 发包类 发包类 = new 发包类();
			发包类.Write2(World.EventTop.Count);
			发包类.Write2(0);
			发包类.Write2(0);
			发包类.Write2(0);
			foreach (EventTopClass value in World.EventTop.Values)
			{
				if (value.势力 == 1)
				{
					发包类.Write1(1);
				}
				else if (value.势力 == 2)
				{
					发包类.Write1(2);
				}
				发包类.WriteString(value.人物名, 15);
				发包类.Write2(value.等级);
				发包类.Write2(value.杀人数);
				发包类.Write2(value.死亡数);
				发包类.Write2(value.玩家杀怪分数);
				发包类.Write2(value.玩家杀人分数 + value.玩家杀怪分数);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write2(0);
			}
			if (player.Client != null)
			{
				player.Client.SendPacket(发包类, 5410, player.ID_ToanServerCuaNhanVat);
			}
		}
		catch
		{
		}
	}

	// Gửi dữ liệu bật chế độ PK tự động cho chiến tranh thế lực.
	// Nghiệp vụ: gửi trạng thái tự động bật PK trong chiến tranh thế lực.
	// Nghiệp vụ: đồng bộ dữ liệu PK tự động trong chiến tranh thế lực.
	// Nghiệp vụ: gửi cấu hình tự động bật chế độ PK trong chiến tranh thế lực.
	public static void SendFactionWarAutoPkData(Players player)
	{
		player.CheDoPKCuaNhanVat = 1;
		string hex = "AA5536000F2713223000030001001D0000000100000000000000000000000000000000000000000000000000000000000000000000000000000055AA";
		byte[] array = Converter.hexStringToByte(hex);
		if (player.Client != null)
		{
			player.Client.Send(array, array.Length);
		}
	}

	// Gửi dữ liệu bắt đầu chiến tranh thế lực tới người chơi.
	// Nghiệp vụ: gửi dữ liệu khởi động chiến tranh thế lực cho người chơi.
	// Nghiệp vụ: gửi dữ liệu bắt đầu chiến tranh thế lực.
	// Nghiệp vụ: gửi dữ liệu khởi động chiến tranh thế lực cho người chơi.
	public static void SendFactionWarStartData(Players player)
	{
		string hex = "AA5536000F27132230000A000100160000000100000008000000010000000000000000000000000000000000000000000000000000000000000055AA";
		byte[] array = Converter.hexStringToByte(hex);
		if (player.Client != null)
		{
			player.Client.Send(array, array.Length);
		}
	}

	// Đóng thông báo chiến tranh thế lực trên client.
	// Nghiệp vụ: đóng thông báo giao diện chiến tranh thế lực.
	// Nghiệp vụ: đóng thông báo chiến tranh thế lực cho nhân vật.
	// Nghiệp vụ: đóng thông báo chiến tranh thế lực trên client người chơi.
	public static void CloseFactionWarNotice(Players player)
	{
		string hex = "AA5536000F2713223000040001000A000000010000000E000000010000000100000000000000000000000000000000000000000000000000000055AA";
		byte[] array = Converter.hexStringToByte(hex);
		if (player.Client != null)
		{
			player.Client.Send(array, array.Length);
		}
	}

	// Gửi packet báo chiến tranh thế lực sẽ bắt đầu sau năm phút.
	// Nghiệp vụ: gửi thông báo chiến tranh thế lực sẽ bắt đầu sau năm phút.
	// Nghiệp vụ: gửi thông báo còn năm phút trong chiến tranh thế lực.
	// Nghiệp vụ: gửi thông báo chiến tranh thế lực sắp bắt đầu sau năm phút.
	public static void SendFactionWarFiveMinuteNotice(Players player)
	{
		string hex = "AA5536000F2713223000010001001D0000000100000002000000030000000A000000340E0000F00000000000000000000000000000000000000055AA";
		byte[] array = Converter.hexStringToByte(hex);
		if (player.Client != null)
		{
			player.Client.Send(array, array.Length);
		}
	}

	// Gửi thời gian còn lại của chiến tranh thế lực cho client.
	// Nghiệp vụ: chuẩn hóa thời gian chiến tranh thế lực trước khi đóng gói gửi tới client.
	// Nghiệp vụ: cập nhật thời gian còn lại của chiến tranh thế lực.
	// Nghiệp vụ: gửi thời gian còn lại của chiến tranh thế lực đang diễn ra.
	public static void SendFactionWarRemainingTime(Players player, int remainingSeconds)
	{
		string hex = "AA5536000F2713223000080001001600000001000000430E000001000000010000000D000000000000000000000000000000000000000000000055AA";
		byte[] array = Converter.hexStringToByte(hex);
		Buffer.BlockCopy(BitConverter.GetBytes(remainingSeconds), 0, array, 34, 4);
		if (player.Client != null)
		{
			player.Client.Send(array, array.Length);
		}
	}

	// Gửi thông báo loại người chơi có mức tham gia chiến tranh thế lực quá thấp.
	// Nghiệp vụ: thông báo và xử lý người chơi có mức tham gia chiến tranh thấp.
	// Nghiệp vụ: thông báo và xử lý loại người chơi ít tham gia.
	// Nghiệp vụ: thông báo và xử lý người chơi bị loại do tham gia chiến tranh thế lực thấp.
	public static void SendFactionWarLowParticipationKick(Players player)
	{
		string hex = "AA5536000F2713223000020001000A000000010000000E000000010000000100000000000000000000000000000000000000000000000000000055AA";
		byte[] array = Converter.hexStringToByte(hex);
		if (player.Client != null)
		{
			player.Client.Send(array, array.Length);
		}
	}

	// Gửi số lượng người đã đăng ký chiến tranh thế lực hiện tại.
	// Nghiệp vụ: chuẩn hóa số lượng đăng ký chiến tranh thế lực trước khi gửi packet.
	// Nghiệp vụ: gửi bảng xếp hạng đăng ký chiến tranh thế lực.
	// Nghiệp vụ: gửi thứ hạng đăng ký tham gia chiến tranh thế lực.
	public static void SendFactionWarApplicationRankPacket(Players player)
	{
		string hex = "AA5536000F2713223000080001000100000001000000320E0000000000000100000009000000000000000000000000000000000000000000000055AA";
		byte[] array = Converter.hexStringToByte(hex);
		Buffer.BlockCopy(BitConverter.GetBytes(World.申请势力人物列表.Count), 0, array, 34, 4);
		if (player.Client != null)
		{
			player.Client.Send(array, array.Length);
		}
	}

	// Gửi số người đăng ký của hai phe cho client.
	// Nghiệp vụ: gửi số lượng đăng ký tham gia chiến tranh thế lực.
	// Nghiệp vụ: gửi số lượng đăng ký chiến tranh thế lực.
	// Nghiệp vụ: gửi số lượng đăng ký của các phe trong chiến tranh thế lực.
	public static void SendFactionWarApplicationCounts(Players player)
	{
		string hex = "AA5536000F2713223000080001000100000001000000440E0000000000000200000010000000150000000000000000000000000000000000000055AA";
		byte[] array = Converter.hexStringToByte(hex);
		Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(World.势力战正派申请人数), 0, array, 34, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(World.势力战邪派申请人数), 0, array, 38, 4);
		if (player.Client != null)
		{
			player.Client.Send(array, array.Length);
		}
	}

	// Gửi thông báo trạng thái chiến tranh thế lực dạng thứ nhất.
	// Nghiệp vụ: gửi thông báo trạng thái chiến tranh thế lực loại một.
	// Nghiệp vụ: gửi thông điệp trạng thái chiến tranh thế lực loại một.
	// Nghiệp vụ: gửi thông báo trạng thái thứ nhất của chiến tranh thế lực.
	public static void SendFactionWarMessage1(Players player)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA551D005400B7000F000212270300000064000000640002000000000000008E1B55AA");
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

	// Gửi thông báo thời gian và điểm số chiến tranh thế lực dạng thứ hai.
	// Nghiệp vụ: gửi thông báo trạng thái chiến tranh thế lực loại hai.
	// Nghiệp vụ: gửi thông điệp trạng thái chiến tranh thế lực loại hai.
	// Nghiệp vụ: gửi thông báo trạng thái thứ hai của chiến tranh thế lực.
	public static void SendFactionWarMessage2(Players player)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA551B00A205BA000D000303271806FFFF0000FFFF000000000000000059DF55AA");
			Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 10, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(World.ThoiGianChienDauTheLucChien), 0, array, 13, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(World.势力战正分数), 0, array, 15, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(World.势力战邪分数), 0, array, 19, 4);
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

	// Gửi kết quả kết thúc chiến tranh thế lực và điểm số cuối trận.
	// Nghiệp vụ: gửi kết quả kết thúc chiến tranh thế lực theo trạng thái thắng.
	// Nghiệp vụ: gửi kết quả kết thúc chiến tranh thế lực.
	// Nghiệp vụ: gửi kết quả kết thúc chiến tranh thế lực theo trạng thái thắng thua.
	public static void SendFactionWarEndMessage(Players player, int victoryState)
	{
		try
		{
			string hex = "AA5536000F2713223000040001000F00000001000000010000000500000005000000330E0000000000000000000000000000000000000000000055AA";
			byte[] array = Converter.hexStringToByte(hex);
			switch (victoryState)
			{
			case 1:
				if (player.Player_Zx == 1)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 22, 1);
				}
				else
				{
					Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 22, 1);
				}
				break;
			case 2:
				if (player.Player_Zx == 1)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 22, 1);
				}
				else
				{
					Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 22, 1);
				}
				break;
			case 3:
				Buffer.BlockCopy(BitConverter.GetBytes(3), 0, array, 22, 1);
				break;
			}
			Buffer.BlockCopy(BitConverter.GetBytes(player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(World.势力战进程), 0, array, 10, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(World.势力战正分数), 0, array, 34, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(World.势力战邪分数), 0, array, 38, 4);
			if (player.Client != null)
			{
				player.Client.Send(array, array.Length);
			}
		}
		catch
		{
		}
	}

	// Gửi packet đóng giao diện chiến tranh thế lực cũ cho client.
	// Nghiệp vụ: gửi packet đóng chiến tranh thế lực cho người chơi.
	// Nghiệp vụ: gửi thông báo đóng giao diện chiến tranh thế lực.
	// Nghiệp vụ: gửi thông báo đóng chiến tranh thế lực cho người chơi.
	public static void SendFactionWarCloseMessage(Players player)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA551B00A205BA000D0006132700000000000000000000000000000000AC4155AA");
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
}
