using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using xxjhServer.HelperTools;

namespace xxjhServer.DbClss;

public class xxjhClass
{
	private static readonly ItmesIDClass ItmeId = new ItmesIDClass();

	public static string md5(string strmm)
	{
		return BitConverter.ToString(new MD5CryptoServiceProvider().ComputeHash(Encoding.ASCII.GetBytes(strmm))).Replace("-", string.Empty).ToLower();
	}

	public static long GetDBItmeId()
	{
		return ItmeId.AcquireBuffer();
	}

	public static string GetUserIpadds(string ip)
	{
		try
		{
			return new IPScaner().IPLocation(Application.StartupPath + "\\QQWry.Dat", ip);
		}
		catch
		{
			return "";
		}
	}

	public static void AddBinIp(string Binip)
	{
		DBA.ExeSqlCommand("INSERT INTO 封IP表 (FLD_BANEDIP) VALUES ('" + Binip + "')", "rxjhaccount");
	}

	// Cập nhật đồng bộ trạng thái online của tài khoản và nhân vật trong hai cơ sở dữ liệu.
	public static void SetAccountOnlineStatus(string userId, int onlineState)
	{
		DBA.ExeSqlCommand($"UPDATE  TBL_ACCOUNT  SET  账号是否在线={onlineState}  WHERE  FLD_ID='{userId}'", "rxjhaccount");
		DBA.ExeSqlCommand($"UPDATE  TBL_XWWL_Char  SET  角色是否在线={onlineState}  WHERE  FLD_ID='{userId}'", "GameServer");
	}

	// wrapper tương thích cho caller legacy cập nhật trạng thái online tài khoản.
	public static void 设置账号在线状态(string uid, int online)
	{
		SetAccountOnlineStatus(uid, online);
	}

	public static int GetUserName1(string name)
	{
		string sqlCommand = "SELECT FLD_NAME FROM TBL_XWWL_Char WHERE FLD_NAME=@name";
		SqlParameter[] prams = new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name) };
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, prams);
		if (dBToDataTable == null)
		{
			return -1;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			dBToDataTable.Dispose();
			return 1;
		}
		dBToDataTable.Dispose();
		return -1;
	}

	// Lấy tên nhân vật đầu tiên thuộc tài khoản để hoàn tất luồng đăng nhập.
	public static string GetFirstCharacterNameForAccount(string userId)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_Char  WHERE  FLD_ID  =  @name", new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 500, userId) });
		if (dBToDataTable == null)
		{
			return "";
		}
		if (dBToDataTable.Rows.Count != 0)
		{
			return dBToDataTable.Rows[0]["FLD_NAME"].ToString();
		}
		return "";
	}

	// Xóa trạng thái thư đã đọc khi người chơi đăng nhập lại.
	// wrapper tương thích cho API Chinese lấy tên nhân vật đầu tiên.
	public static string 得到账号下第一个人物名字(string userId) => GetFirstCharacterNameForAccount(userId);

	// Xóa trạng thái thư đã đọc khi người chơi đăng nhập lại.
	public static void ClearReadMailOnLogin(string receiverName, int isRead)
	{
		DBA.ExeSqlCommand("DELETE  传书记录  WHERE  接收人物名=@sname and 阅读标识=@rd", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@rd", SqlDbType.Int, 0, isRead),
			SqlDBA.MakeInParam("@sname", SqlDbType.VarChar, 30, receiverName)
		}, "GameLog");
	}

	// Cập nhật kiểu và màu huy hiệu môn phái trong dữ liệu bang hội.
	// wrapper tương thích cho API Chinese xóa thư đã đọc khi đăng nhập.
	public static void 上线删除传书已读(string receiverName, int isRead) => ClearReadMailOnLogin(receiverName, isRead);

	// Cập nhật kiểu và màu huy hiệu môn phái trong dữ liệu bang hội.
	public static void UpdateGuildEmblem(int guildId, int guildEmblemStyle, int guildEmblemColor)
	{
		DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  门服字={1},门服颜色={2}  WHERE  ID='{0}'", guildId, guildEmblemStyle, guildEmblemColor));
	}

	// Nghiệp vụ: đọc thông tin bang đang chiếm giữ Thiên Ma Thần Cung.
	// Đọc thông tin bang hội đang chiếm giữ Thiên Ma Thần Cung.
	// wrapper tương thích cho API Chinese cập nhật huy hiệu môn phái.
	public static void 变更门服(int guildId, int guildEmblemStyle, int guildEmblemColor) => UpdateGuildEmblem(guildId, guildEmblemStyle, guildEmblemColor);

	// Đọc thông tin bang hội đang chiếm giữ Thiên Ma Thần Cung.
	public static DataTable GetSiegeTempleOccupation()
	{
		string sqlCommand = "SELECT * FROM 天魔神宫信息  where 分区= '" + World.MaPhanKhu + "' ";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand);
		if (dBToDataTable == null)
		{
			return null;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			return null;
		}
		return dBToDataTable;
	}

	// Cập nhật hoặc tạo thông tin chiếm giữ Thiên Ma Thần Cung sau công thành.
	// wrapper tương thích cho API Chinese đọc thông tin chiếm giữ công thành.
	public static DataTable 得到天魔神宫占领信息() => GetSiegeTempleOccupation();

	// Cập nhật hoặc tạo thông tin chiếm giữ Thiên Ma Thần Cung sau công thành.
	public static int UpdateSiegeTempleOccupation(string occupyingGuild, string occupationDate, int gateStrengthLevel, string regionId)
	{
		DataTable dataTable = GetSiegeTempleOccupation();
		if (dataTable != null)
		{
			return DBA.ExeSqlCommand($"UPDATE 天魔神宫信息 SET 占领者='{occupyingGuild}',占领日期='{occupationDate}',城门强化等级={gateStrengthLevel},更新时间='{DateTime.Now.AddHours(World.ThoiGianChiemGiuThangLoiTrongCongThanhChien)}' WHERE 分区='{regionId}'");
		}
		return DBA.ExeSqlCommand($"INSERT INTO 天魔神宫信息 (占领日期,占领者,城门强化等级,更新时间,分区) VALUES ({occupationDate},'{occupyingGuild}',{gateStrengthLevel},'{DateTime.Now.AddHours(World.ThoiGianChiemGiuThangLoiTrongCongThanhChien)}','{regionId}')");
	}

	// wrapper tương thích cho API Chinese cập nhật thông tin chiếm giữ công thành.
	public static int 更新天魔神宫信息(string occupyingGuild, string occupationDate, int gateStrengthLevel, string regionId) => UpdateSiegeTempleOccupation(occupyingGuild, occupationDate, gateStrengthLevel, regionId);

	// Nghiệp vụ: cập nhật IP đăng nhập của tài khoản và nhân vật trong hệ thống xác thực.
	public static void UpdateLoginIp(string userId, string ip, string characterName)
	{
		SqlDBA.xunProc(new SqlConnection(DBA.getstrConnection("rxjhaccount")), "XWWL_UPDATE_ACCOUNT_ZOGINIP", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 30, userId),
			SqlDBA.MakeInParam("@ip", SqlDbType.VarChar, 30, ip)
		}, characterName);
	}

	// wrapper tương thích cho API Chinese cập nhật IP đăng nhập.
	public static void 更新登陆IP(string userId, string ip, string characterName) => UpdateLoginIp(userId, ip, characterName);

	public static int GetUserIP(string ip)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 封IP表 WHERE FLD_BANEDIP='" + ip + "'", "rxjhaccount");
		if (dBToDataTable != null && dBToDataTable.Rows.Count != 0)
		{
			return -1;
		}
		return 0;
	}

	// Ghi nhận số lượng rơi hiện tại của vật phẩm vào hàng đợi cập nhật DB.
	public static void SaveNormalDropRate(DropClass drop)
	{
		SqlParameter[] prams = new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@id", SqlDbType.Int, 30, drop.ID),
			SqlDBA.MakeInParam("@dqsl", SqlDbType.Int, 30, drop.当前数量)
		};
		DbPoolClass obj = new DbPoolClass
		{
			Conn = DBA.getstrConnection("PublicDb"),
			Prams = prams,
			Sql = "XWWL_UPDATE_drop"
		};
		World.SqlPool.Enqueue(obj);
	}

	// Ghi log vật phẩm bị rơi để phục vụ lịch sử và kiểm tra vật phẩm.
	// wrapper tương thích cho API Chinese lưu tỷ lệ rơi vật phẩm.
	public static void 保存普通暴率(DropClass drop) => SaveNormalDropRate(drop);

	// Ghi log vật phẩm bị rơi để phục vụ lịch sử và kiểm tra vật phẩm.
	public static void RecordDrop(string userId, string userName, long globalId, int itemId, string itemName, int magic0, int magic1, int magic2, int magic3, int magic4, int mapId, int x, int y, string type, string regionId)
	{
		string dropUserId = userId, dropUserName = userName, dropItemName = itemName, regionCode = regionId;
		long dropGlobalId = globalId;
		int dropItemId = itemId, magicValue0 = magic0, magicValue1 = magic1, magicValue2 = magic2, magicValue3 = magic3, magicValue4 = magic4, dropMapId = mapId;
		if (World.LichSuxoiDo == 1)
		{
			string sql = "INSERT  INTO  掉落记录  (FLD_ID,FLD_NAME,FLD_QJID,FLD_PID,FLD_INAME,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_MAP,FLD_X,FLD_Y,FLD_TYPE, 分区) VALUES (@UserId,@UserName,@qjid,@pid,@iname,@magic0,@magic1,@magic2,@magic3,@magic4,@map,@x,@y,@type, @fq)";
			SqlParameter[] prams = new SqlParameter[15]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, dropUserId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, dropUserName),
				SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, dropGlobalId),
				SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, dropItemId),
				SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, (dropItemName == string.Empty) ? dropItemName : "自己扔出去"),
				SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, magicValue0),
				SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, magicValue1),
				SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, magicValue2),
				SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, magicValue3),
				SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, magicValue4),
				SqlDBA.MakeInParam("@map", SqlDbType.Int, 4, dropMapId),
				SqlDBA.MakeInParam("@x", SqlDbType.Int, 4, x),
				SqlDBA.MakeInParam("@y", SqlDbType.Int, 4, y),
				SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, type),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionCode)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// Đọc bản ghi vật phẩm đầu tiên bị tiêu diệt theo khu vực và thuộc tính.
	// wrapper tương thích cho API Chinese ghi log vật phẩm rơi.
	public static void 掉落记录(string userId, string userName, long globalId, int itemId, string itemName, int magic0, int magic1, int magic2, int magic3, int magic4, int mapId, int x, int y, string type, string regionId) => RecordDrop(userId, userName, globalId, itemId, itemName, magic0, magic1, magic2, magic3, magic4, mapId, x, y, type, regionId);

	// Đọc bản ghi vật phẩm đầu tiên bị tiêu diệt theo khu vực và thuộc tính.
	public static DataTable GetFirstDropRecord(int recordId, string regionId, int attribute)
	{
		string 分区 = regionId;
		int ID = recordId, SX = attribute;
		DataTable dBToDataTable = DBA.GetDBToDataTable("select * from 首爆记录 WHERE 分区=@fq and FLD_PID=@id and FLD_MAGIC0=@sx", new SqlParameter[3]
		{
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, 分区),
			SqlDBA.MakeInParam("@id", SqlDbType.Int, 0, ID),
			SqlDBA.MakeInParam("@sx", SqlDbType.Int, 0, SX)
		}, "GameLog");
		if (dBToDataTable == null)
		{
			return null;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			return null;
		}
		return dBToDataTable;
	}

	// Ghi nhận vật phẩm đầu tiên rơi ra để trao thưởng và chống ghi trùng.
	// wrapper tương thích cho API Chinese đọc bản ghi đầu tiên rơi.
	public static DataTable 读取首爆记录表(int recordId, string regionId, int attribute) => GetFirstDropRecord(recordId, regionId, attribute);

	// Ghi nhận vật phẩm đầu tiên rơi ra để trao thưởng và chống ghi trùng.
	public static void RecordFirstDrop(string userId, string userName, long globalId, int itemId, string itemName, int magic0, int magic1, int magic2, int magic3, int magic4, int mapId, int x, int y, string type, string regionId)
	{
		string dropUserId = userId, dropUserName = userName, dropItemName = itemName, regionCode = regionId;
		long dropGlobalId = globalId;
		int dropItemId = itemId, magicValue0 = magic0, magicValue1 = magic1, magicValue2 = magic2, magicValue3 = magic3, magicValue4 = magic4, dropMapId = mapId;
		if (World.LanDauTieuDiet == 1)
		{
			string sql = "INSERT  INTO  首爆记录  (FLD_ID,FLD_NAME,FLD_QJID,FLD_PID,FLD_INAME,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_MAP,FLD_X,FLD_Y,FLD_TYPE, 分区) VALUES (@UserId,@UserName,@qjid,@pid,@iname,@magic0,@magic1,@magic2,@magic3,@magic4,@map,@x,@y,@type, @fq)";
			SqlParameter[] prams = new SqlParameter[15]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, dropUserId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, dropUserName),
				SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, dropGlobalId),
				SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, dropItemId),
				SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, dropItemName),
				SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, magicValue0),
				SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, magicValue1),
				SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, magicValue2),
				SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, magicValue3),
				SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, magicValue4),
				SqlDBA.MakeInParam("@map", SqlDbType.Int, 4, dropMapId),
				SqlDBA.MakeInParam("@x", SqlDbType.Int, 4, x),
				SqlDBA.MakeInParam("@y", SqlDbType.Int, 4, y),
				SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, type),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionCode)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// Ghi log vật phẩm nhận được từ thao tác mở hộp hoặc vật phẩm tương tự.
	// wrapper tương thích cho API Chinese ghi nhận first-drop.
	public static void 首爆记录(string userId, string userName, long globalId, int itemId, string itemName, int magic0, int magic1, int magic2, int magic3, int magic4, int mapId, int x, int y, string type, string regionId) => RecordFirstDrop(userId, userName, globalId, itemId, itemName, magic0, magic1, magic2, magic3, magic4, mapId, x, y, type, regionId);

	// Ghi log vật phẩm nhận được từ thao tác mở hộp hoặc vật phẩm tương tự.
	public static void RecordBoxOpening(string userId, string userName, long globalId, int itemId, string itemName, int magic0, int magic1, int magic2, int magic3, int magic4, int mapId, int x, int y, string type, string regionId)
	{
		string dropUserId = userId, dropUserName = userName, dropItemName = itemName, regionCode = regionId;
		long dropGlobalId = globalId;
		int dropItemId = itemId, magicValue0 = magic0, magicValue1 = magic1, magicValue2 = magic2, magicValue3 = magic3, magicValue4 = magic4, dropMapId = mapId;
		if (World.LichSuMoHop == 1)
		{
			string sql = "INSERT  INTO  开盒记录  (FLD_ID,FLD_NAME,FLD_QJID,FLD_PID,FLD_INAME,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_MAP,FLD_X,FLD_Y,FLD_TYPE,分区) VALUES (@UserId,@UserName,@qjid,@pid,@iname,@magic0,@magic1,@magic2,@magic3,@magic4,@map,@x,@y,@type,@fq)";
			SqlParameter[] prams = new SqlParameter[15]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, dropUserId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, dropUserName),
				SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, dropGlobalId),
				SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, dropItemId),
				SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, dropItemName),
				SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, magicValue0),
				SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, magicValue1),
				SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, magicValue2),
				SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, magicValue3),
				SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, magicValue4),
				SqlDBA.MakeInParam("@map", SqlDbType.Int, 4, dropMapId),
				SqlDBA.MakeInParam("@x", SqlDbType.Int, 4, x),
				SqlDBA.MakeInParam("@y", SqlDbType.Int, 4, y),
				SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, type),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionCode)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// wrapper tương thích cho API Chinese ghi log mở hộp.
	public static void 开盒记录(string userId, string userName, long globalId, int itemId, string itemName, int magic0, int magic1, int magic2, int magic3, int magic4, int mapId, int x, int y, string type, string regionId) => RecordBoxOpening(userId, userName, globalId, itemId, itemName, magic0, magic1, magic2, magic3, magic4, mapId, x, y, type, regionId);

	// Lưu mã an toàn tài khoản để phục vụ xác thực và bảo vệ nhân vật.
	public static void SaveAccountSecurityCode(string id, string nip)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "PlayersBes_保存密码数据()");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("UPDATE [TBL_ACCOUNT] SET FLD_SAFEWOxD = '{1}' WHERE FLD_ID = '{0}'", id, nip);
		if (DBA.ExeSqlCommand(stringBuilder.ToString(), "rxjhaccount") == -1)
		{
			Form1.WriteLine(1, "保存密码数据 数据出错[" + id + "]");
		}
	}

	// Cập nhật số dư tiền tệ và cấp độ giới thiệu của tài khoản.
	// wrapper tương thích cho API Chinese lưu mã an toàn tài khoản.
	public static void 保存安全码数据(string id, string nip) => SaveAccountSecurityCode(id, nip);

	// Cập nhật số dư tiền tệ và cấp độ giới thiệu của tài khoản.
	public static void SaveAccountCurrencyData(string userId, int currencyAmount, int currencyBonus, int referralScore, int spreaderLevel, string accountName)
	{
		SqlDBA.xunProc(new SqlConnection(DBA.getstrConnection("rxjhaccount")), "XWWL_UPDATE_xXPIONTX", new SqlParameter[5]
		{
			SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, userId),
			SqlDBA.MakeInParam("@rxpiont", SqlDbType.Int, 4, currencyAmount),
			SqlDBA.MakeInParam("@rxpiontx", SqlDbType.Int, 4, currencyBonus),
			SqlDBA.MakeInParam("@zjf", SqlDbType.Int, 4, referralScore),
			SqlDBA.MakeInParam("@spreaderlv", SqlDbType.Int, 4, spreaderLevel)
		}, accountName);
	}

	// Lấy danh sách tài khoản offline thuộc mã giới thiệu được chỉ định.
	// wrapper tương thích cho API Chinese lưu dữ liệu tiền tệ tài khoản.
	public static void 保存元宝数据(string userId, int currencyAmount, int bonusAmount, int referralScore, int spreaderLevel, string accountName) => SaveAccountCurrencyData(userId, currencyAmount, bonusAmount, referralScore, spreaderLevel, accountName);

	// Lấy danh sách tài khoản offline thuộc mã giới thiệu được chỉ định.
	public static DataTable GetOfflineAccounts(string strSpId)
	{
		DataTable dataTable = SqlDBA.xunProcc(new SqlConnection(DBA.getstrConnection("rxjhaccount")), "XWWL_WEB_LOAD_ACCOUNT_SPxEADExID", new SqlParameter[1] { SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 30, strSpId) });
		if (dataTable != null)
		{
			if (dataTable.Rows.Count > 0)
			{
				return dataTable;
			}
			dataTable.Dispose();
		}
		return null;
	}

	// Lấy danh sách tài khoản online thuộc mã giới thiệu được chỉ định.
	// wrapper tương thích cho API Chinese lấy danh sách tài khoản offline.
	public static DataTable 得到下线账号(string strSpId) => GetOfflineAccounts(strSpId);

	// Lấy danh sách tài khoản online thuộc mã giới thiệu được chỉ định.
	public static DataTable GetOnlineAccounts(string strSpId)
	{
		DataTable dataTable = SqlDBA.xunProcc(new SqlConnection(DBA.getstrConnection("rxjhaccount")), "XWWL_WEB_LOAD_ACCOUNT_USExID", new SqlParameter[1] { SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 30, strSpId) });
		if (dataTable != null)
		{
			if (dataTable.Rows.Count > 0)
			{
				return dataTable;
			}
			dataTable.Dispose();
		}
		return null;
	}

	// Tải dữ liệu các nhân vật thuộc tài khoản để xử lý nghiệp vụ game.
	// wrapper tương thích cho API Chinese lấy danh sách tài khoản online.
	public static DataTable 得到上线账号(string strSpId) => GetOnlineAccounts(strSpId);

	// Tải dữ liệu các nhân vật thuộc tài khoản để xử lý nghiệp vụ game.
	public static DataTable GetCharacterDataByAccountId(string Userid)
	{
		DataTable dataTable = SqlDBA.xunProcc(new SqlConnection(DBA.getstrConnection(null)), "XWWL_LOAD_CHAxS", new SqlParameter[1] { SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 30, Userid) });
		if (dataTable != null)
		{
			if (dataTable.Rows.Count > 0)
			{
				return dataTable;
			}
			dataTable.Dispose();
		}
		return null;
	}

	// wrapper tương thích cho API Chinese tải dữ liệu nhân vật theo tài khoản.
	public static DataTable 得到人物数据ID(string Userid) => GetCharacterDataByAccountId(Userid);

	// Ghi lịch sử giao dịch cửa hàng của nhân vật vào GameLog.
	public static void RecordStoreTransaction(string userId, string userName, int itemId, string itemName, string transactionType, int quantity, long unitPrice, int magic0, int magic1, int magic2, int magic3, int magic4, long globalItemId, string regionId)
	{
		if (World.LichSuCuaHang == 1)
		{
			string sql = "INSERT  INTO  商店记录  (FLD_ID,FLD_NAME,FLD_PID,FLD_INAME,FLD_TYPE,FLD_NUM,FLD_PRICE,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_QJID,分区)      VALUES      (@UserId,@UserName,@pid,@iname,@type,@number,@price,@magic0,@magic1,@magic2,@magic3,@magic4,@qjid,@fq)";
			SqlParameter[] prams = new SqlParameter[14]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, userId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, userName),
				SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, itemId),
				SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, itemName),
				SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, transactionType),
				SqlDBA.MakeInParam("@number", SqlDbType.Int, 4, quantity),
				SqlDBA.MakeInParam("@price", SqlDbType.VarChar, 50, unitPrice.ToString()),
				SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, magic0),
				SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, magic1),
				SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, magic2),
				SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, magic3),
				SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, magic4),
				SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, globalItemId),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// wrapper tương thích cho API Chinese ghi lịch sử cửa hàng.
	public static void 商店记录(string userId, string userName, int itemId, string itemName, string transactionType, int quantity, long unitPrice, int magic0, int magic1, int magic2, int magic3, int magic4, long globalItemId, string regionId) => RecordStoreTransaction(userId, userName, itemId, itemName, transactionType, quantity, unitPrice, magic0, magic1, magic2, magic3, magic4, globalItemId, regionId);

	// Ghi lịch sử thay đổi vật phẩm trong kho của nhân vật vào GameLog.
	public static void RecordWarehouseTransaction(string userId, string userName, int itemId, string itemName, string transactionType, int quantity, long unitPrice, int magic0, int magic1, int magic2, int magic3, int magic4, long globalItemId, string regionId)
	{
		if (World.LichSuKho == 1)
		{
			string sql = "INSERT  INTO  仓库记录  (FLD_ID,FLD_NAME,FLD_PID,FLD_INAME,FLD_TYPE,FLD_NUM,FLD_PRICE,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_QJID,分区)      VALUES      (@UserId,@UserName,@pid,@iname,@type,@number,@price,@magic0,@magic1,@magic2,@magic3,@magic4,@qjid,@fq)";
			SqlParameter[] prams = new SqlParameter[14]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, userId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, userName),
				SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, itemId),
				SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, itemName),
				SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, transactionType),
				SqlDBA.MakeInParam("@number", SqlDbType.Int, 4, quantity),
				SqlDBA.MakeInParam("@price", SqlDbType.VarChar, 50, unitPrice.ToString()),
				SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, magic0),
				SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, magic1),
				SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, magic2),
				SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, magic3),
				SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, magic4),
				SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, globalItemId),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// wrapper tương thích cho API Chinese ghi lịch sử kho.
	public static void 仓库记录(string userId, string userName, int itemId, string itemName, string transactionType, int quantity, long unitPrice, int magic0, int magic1, int magic2, int magic3, int magic4, long globalItemId, string regionId) => RecordWarehouseTransaction(userId, userName, itemId, itemName, transactionType, quantity, unitPrice, magic0, magic1, magic2, magic3, magic4, globalItemId, regionId);

	// Ghi nhận lịch sử sử dụng thuốc/vật phẩm tiêu hao của nhân vật vào GameLog.
	public static void RecordMedicineUsage(string userId, string userName, int itemId, string itemName, int quantity, string regionId)
	{
		if (World.LichSuDungThuoc == 1)
		{
			string sql = "INSERT  INTO  药品记录  (FLD_ID,FLD_NAME,FLD_PID,FLD_INAME,FLD_NUM,分区)  VALUES  (@UserId,@UserName,@pid,@iname,@number,@fq)";
			SqlParameter[] prams = new SqlParameter[6]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, userId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, userName),
				SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, itemId),
				SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, itemName),
				SqlDBA.MakeInParam("@number", SqlDbType.Int, 4, quantity),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// wrapper tương thích cho caller legacy ghi lịch sử sử dụng thuốc.
	public static void 药品记录(string userId, string userName, int itemId, string itemName, int quantity, string regionId)
	{
		RecordMedicineUsage(userId, userName, itemId, itemName, quantity, regionId);
	}

	// Ghi nhận kết quả hợp thành/cường hóa vật phẩm và các thuộc tính liên quan vào GameLog.
	public static void RecordItemSynthesis(string userId, string userName, string itemName, int operationId, string operationType, string result, LoaiVatPham item, string regionId)
	{
		if (World.LichSuHopThanh == 1)
		{
			string sql = "INSERT  INTO  合成记录  (FLD_ID,FLD_NAME,FLD_QJID,FLD_PID,FLD_INAME,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_TYPE,FLD_CZID,FLD_SUCCESS,FLD_QHJD,分区)      VALUES      (@UserId,@UserName,@qjid,@pid,@iname,@magic0,@magic1,@magic2,@magic3,@magic4,@type,@czid,@success,@qhjd,@fq)";
			SqlParameter[] prams = new SqlParameter[15]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, userId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, userName),
				SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, (int)item.Get物品全局ID),
				SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, (int)item.Get物品ID),
				SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, item.GetItemName()),
				SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, item.FLD_MAGIC0),
				SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, item.FLD_MAGIC1),
				SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, item.FLD_MAGIC2),
				SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, item.FLD_MAGIC3),
				SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, item.FLD_MAGIC4),
				SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, operationType),
				SqlDBA.MakeInParam("@czid", SqlDbType.Int, 4, operationId),
				SqlDBA.MakeInParam("@success", SqlDbType.VarChar, 30, result),
				SqlDBA.MakeInParam("@qhjd", SqlDbType.Int, 4, item.FLD_强化数量),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// Ghi nhận lịch sử tiến hóa vật phẩm và các chỉ số liên quan vào GameLog.
	public static void RecordItemEvolution(string userId, string userName, int itemId, string itemName, int quantity, int globalId, string displayName, string regionId)
	{
		if (World.LichSuTienHoa == 1)
		{
			string sql = "INSERT  INTO  进化记录  (FLD_ID,FLD_NAME,FLD_PID,FLD_ML,FLD_HCPID,FLD_QJID,物品名称,分区)  VALUES  (@UserId,@UserName,@pid,@iname,@number,@qjid,@wpmc,@fq)";
			SqlParameter[] prams = new SqlParameter[8]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, userId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, userName),
				SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, itemId),
				SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, itemName),
				SqlDBA.MakeInParam("@number", SqlDbType.Int, 4, quantity),
				SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, globalId),
				SqlDBA.MakeInParam("@wpmc", SqlDbType.VarChar, 30, displayName),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// Ghi nhận lịch sử sao chép vật phẩm và thuộc tính của vật phẩm vào GameLog.
	public static void RecordItemDuplication(string userId, string userName, int itemId, string itemName, int quantity, int globalId, string displayName, string itemAttributes, string regionId)
	{
		string sql = "INSERT  INTO  复制记录  (FLD_ID,FLD_NAME,FLD_PID,FLD_ML,FLD_HCPID,FLD_QJID,物品名称,物品属性,分区)  VALUES  (@UserId,@UserName,@pid,@iname,@number,@qjid,@wpmc,@wpsx,@fq)";
		SqlParameter[] prams = new SqlParameter[9]
		{
			SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, userId),
			SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, userName),
			SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, itemId),
			SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, itemName),
			SqlDBA.MakeInParam("@number", SqlDbType.Int, 4, quantity),
			SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, globalId),
			SqlDBA.MakeInParam("@wpmc", SqlDbType.VarChar, 30, displayName),
			SqlDBA.MakeInParam("@wpsx", SqlDbType.VarChar, 100, itemAttributes),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
		};
		World.SqlPool.Enqueue(new DbPoolClass
		{
			Conn = DBA.getstrConnection("GameLog"),
			Prams = prams,
			Sql = sql,
			Type = 1
		});
	}

	// Ghi nhận sự kiện xử lý tài khoản hoặc nhân vật bị kẹt vào GameLog.
	public static void RecordStuckAccountEvent(string userId, string userName, string itemName, int playerJob, string regionId)
	{
		if (World.LichSuThe == 1)
		{
			string sql = "INSERT  INTO  卡号记录  (FLD_ID,FLD_NAME,FLD_ML,FLD_职业,分区)  VALUES  (@UserId,@UserName,@iname,@number,@fq)";
			SqlParameter[] prams = new SqlParameter[5]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, userId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, userName),
				SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, itemName),
				SqlDBA.MakeInParam("@number", SqlDbType.Int, 4, playerJob),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// Ghi nhận giao dịch vật phẩm và nguyên bảo phát sinh từ hệ thống Bách Bảo Các.
	public static void RecordTreasureShopTransaction(string userId, string userName, double itemId, string transactionType, int itemQuantity, int goldAmount, string regionId)
	{
		if (World.LichSuBachBaoCac == 1)
		{
			DBA.ExeSqlCommand($"INSERT  INTO  百宝记录  (UserId,UserName,物品ID,类型,物品数量,元宝数,分区)  VALUES  ('{userId}','{userName}','{itemId}','{transactionType}',{itemQuantity},{goldAmount},'{regionId}')", "GameLog");
		}
	}

	// wrapper tương thích cho caller legacy ghi sự kiện tài khoản bị kẹt.
	public static void 卡号记录(string userId, string userName, string itemName, int playerJob, string regionId)
	{
		RecordStuckAccountEvent(userId, userName, itemName, playerJob, regionId);
	}

	// wrapper tương thích cho caller legacy ghi lịch sử sao chép vật phẩm.
	public static void 复制记录(string userId, string userName, int itemId, string itemName, int quantity, int globalId, string displayName, string itemAttributes, string regionId)
	{
		RecordItemDuplication(userId, userName, itemId, itemName, quantity, globalId, displayName, itemAttributes, regionId);
	}

	// wrapper tương thích cho caller legacy ghi lịch sử tiến hóa vật phẩm.
	public static void 进化记录(string userId, string userName, int itemId, string itemName, int quantity, int globalId, string displayName, string regionId)
	{
		RecordItemEvolution(userId, userName, itemId, itemName, quantity, globalId, displayName, regionId);
	}

	// wrapper tương thích cho caller legacy ghi lịch sử hợp thành vật phẩm.
	public static void 合成记录(string userId, string userName, string itemName, int operationId, string operationType, string result, LoaiVatPham item, string regionId)
	{
		RecordItemSynthesis(userId, userName, itemName, operationId, operationType, result, item, regionId);
	}

	// wrapper tương thích cho caller legacy ghi giao dịch Bách Bảo Các.
	public static void 百宝记录(string userId, string userName, double itemId, string transactionType, int itemQuantity, int goldAmount, string regionId)
	{
		RecordTreasureShopTransaction(userId, userName, itemId, transactionType, itemQuantity, goldAmount, regionId);
	}

	// Ghi lịch sử thay đổi tiền tệ của tài khoản vào GameLog.
	public static void RecordCurrencyChange(string accountId, string characterName, string transactionType, string source, string currencyType, int amount, string regionId)
	{
		if (World.LichSuCash == 1)
		{
			DBA.ExeSqlCommand($"INSERT  INTO  元宝记录  (账号,名字,类型,来源,币种,数量,分区)  VALUES  ('{accountId}','{characterName}','{transactionType}','{source}','{currencyType}',{amount},'{regionId}')", "GameLog");
		}
	}

	// Ghi lịch sử thay đổi võ huân của tài khoản vào GameLog.
	public static void RecordHonorChange(string accountId, string characterName, string transactionType, string source, string currencyType, int amount, string regionId)
	{
		if (World.LichSuVoCong == 1)
		{
			DBA.ExeSqlCommand($"INSERT  INTO  武勋记录  (账号,名字,类型,来源,币种,数量,分区)  VALUES  ('{accountId}','{characterName}','{transactionType}','{source}','{currencyType}',{amount},'{regionId}')", "GameLog");
		}
	}

	// wrapper tương thích cho API Chinese ghi lịch sử tiền tệ.
	public static void 元宝记录(string accountId, string accountName, string changeType, string source, string currency, int amount, string regionId) => RecordCurrencyChange(accountId, accountName, changeType, source, currency, amount, regionId);
	// wrapper tương thích cho API Chinese ghi lịch sử võ huân.
	public static void 武勋记录(string accountId, string accountName, string changeType, string source, string currency, int amount, string regionId) => RecordHonorChange(accountId, accountName, changeType, source, currency, amount, regionId);

	// Ghi vị trí xếp hạng nạp và phần thưởng vị trí vào dữ liệu GameLog.
	public static void WriteRechargeRanking(int id, string accountId, string characterName, string ranking, int mapId, int coordinateX, int coordinateY, int amount, string regionId)
	{
		DBA.ExeSqlCommand($"INSERT  INTO  充值排名  (全局id,账号,排名,名称,地图,坐标X,坐标Y,额度,分区信息)  VALUES  ({id},'{accountId}','{ranking}','{characterName}',{mapId},{coordinateX},{coordinateY},{amount},'{regionId}')");
	}

	// Cập nhật người chơi và số điểm nạp trong vị trí xếp hạng hiện có.
	public static void UpdateRechargeRanking(int id, string accountId, string characterName, int amount, string regionId)
	{
		DBA.ExeSqlCommand(string.Format("UPDATE [充值排名] SET 账号 = '{1}',名称 = '{2}',额度 = {3} ,分区信息 = '{4}' WHERE 全局id = {0}", id, accountId, characterName, amount, regionId));
	}

	// wrapper tương thích cho API Chinese ghi xếp hạng nạp mới.
	public static void 写入充值排名(int rankingId, string accountId, string characterName, string rank, int mapId, int coordinateX, int coordinateY, int amount, string regionId) => WriteRechargeRanking(rankingId, accountId, characterName, rank, mapId, coordinateX, coordinateY, amount, regionId);
	// wrapper tương thích cho API Chinese cập nhật xếp hạng nạp.
	public static void 修改充值排名(int id, string accountId, string characterName, int amount, string regionId) => UpdateRechargeRanking(id, accountId, characterName, amount, regionId);

	// Ghi lịch sử đăng nhập của tài khoản và địa chỉ IP vào GameLog.
	public static void RecordLoginHistory(string userId, string userName, string userIp, string loginType, string regionId)
	{
		if (World.LichSuDangNhap == 1)
		{
			string sql = "INSERT  INTO  登陆记录  (UserId,UserName,UserIp,类型,分区)  VALUES  (@UserId,@UserName,@UserIp,@类型,@分区)";
			SqlParameter[] prams = new SqlParameter[5]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, userId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, userName),
				SqlDBA.MakeInParam("@UserIp", SqlDbType.VarChar, 30, userIp),
				SqlDBA.MakeInParam("@类型", SqlDbType.VarChar, 30, loginType),
				SqlDBA.MakeInParam("@分区", SqlDbType.VarChar, 30, regionId)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// wrapper tương thích cho API Chinese ghi lịch sử đăng nhập.
	public static void 登陆记录(string userId, string userName, string userIp, string recordType, string regionId) => RecordLoginHistory(userId, userName, userIp, recordType, regionId);

	// Ghi lịch sử chuyển vật phẩm hoặc tiền giữa các nhân vật vào GameLog.
	public static void RecordItemTransaction(string userId, string userName, string targetUserId, string targetUserName, double globalItemId, int itemId, string itemName, int itemQuantity, string itemAttributes, double moneyAmount, string transactionType, string regionId)
	{
		if (World.LichSuVatPham == 1)
		{
			string sql = "INSERT  INTO  物品记录  (UserId,UserName,ToUserId,ToUserName,全局ID,物品ID,物品名,物品数量,物品属性,钱数,类型,分区)      VALUES      (@UserId,@UserName,@ToUserId,@ToUserName,@全局ID,@物品ID,@物品名,@物品数量,@物品属性,@钱数,@类型,@fq)";
			SqlParameter[] prams = new SqlParameter[12]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, userId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, userName),
				SqlDBA.MakeInParam("@ToUserId", SqlDbType.VarChar, 30, targetUserId),
				SqlDBA.MakeInParam("@ToUserName", SqlDbType.VarChar, 30, targetUserName),
				SqlDBA.MakeInParam("@全局ID", SqlDbType.VarChar, 30, globalItemId),
				SqlDBA.MakeInParam("@物品ID", SqlDbType.VarChar, 30, itemId),
				SqlDBA.MakeInParam("@物品名", SqlDbType.VarChar, 30, itemName),
				SqlDBA.MakeInParam("@物品数量", SqlDbType.Int, 4, itemQuantity),
				SqlDBA.MakeInParam("@物品属性", SqlDbType.VarChar, 100, itemAttributes),
				SqlDBA.MakeInParam("@钱数", SqlDbType.VarChar, 30, moneyAmount),
				SqlDBA.MakeInParam("@类型", SqlDbType.VarChar, 10, transactionType),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// wrapper tương thích cho API Chinese ghi lịch sử giao dịch vật phẩm.
	public static void 物品记录(string userId, string userName, string toUserId, string toUserName, double globalId, int itemId, string itemName, int itemQuantity, string itemAttributes, double moneyAmount, string recordType, string regionId) => RecordItemTransaction(userId, userName, toUserId, toUserName, globalId, itemId, itemName, itemQuantity, itemAttributes, moneyAmount, recordType, regionId);

	// Ghi trạng thái khóa vật phẩm trong giao dịch để chống sử dụng đồng thời.
	public static void RecordItemLock(string userId, string userName, string targetUserId, string targetUserName, double globalItemId, int itemId, string itemName, int itemQuantity, string itemAttributes, double lockKey, string transactionType, string regionId)
	{
		if (World.LichSuKhoa == 1)
		{
			string sql = "INSERT  INTO  锁定记录  (UserId,UserName,ToUserId,ToUserName,全局ID,物品ID,物品名,物品数量,物品属性,秘钥,类型,分区)      VALUES      (@UserId,@UserName,@ToUserId,@ToUserName,@全局ID,@物品ID,@物品名,@物品数量,@物品属性,@秘钥,@类型,@fq)";
			SqlParameter[] prams = new SqlParameter[12]
			{
				SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, userId),
				SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, userName),
				SqlDBA.MakeInParam("@ToUserId", SqlDbType.VarChar, 30, targetUserId),
				SqlDBA.MakeInParam("@ToUserName", SqlDbType.VarChar, 30, targetUserName),
				SqlDBA.MakeInParam("@全局ID", SqlDbType.VarChar, 30, globalItemId),
				SqlDBA.MakeInParam("@物品ID", SqlDbType.VarChar, 30, itemId),
				SqlDBA.MakeInParam("@物品名", SqlDbType.VarChar, 30, itemName),
				SqlDBA.MakeInParam("@物品数量", SqlDbType.Int, 4, itemQuantity),
				SqlDBA.MakeInParam("@物品属性", SqlDbType.VarChar, 100, itemAttributes),
				SqlDBA.MakeInParam("@秘钥", SqlDbType.VarChar, 30, lockKey),
				SqlDBA.MakeInParam("@类型", SqlDbType.VarChar, 10, transactionType),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				Conn = DBA.getstrConnection("GameLog"),
				Prams = prams,
				Sql = sql,
				Type = 1
			});
		}
	}

	// wrapper tương thích cho API Chinese ghi khóa vật phẩm.
	public static void 锁定记录(string userId, string userName, string toUserId, string toUserName, double globalId, int itemId, string itemName, int itemQuantity, string itemAttributes, double lockKey, string recordType, string regionId) => RecordItemLock(userId, userName, toUserId, toUserName, globalId, itemId, itemName, itemQuantity, itemAttributes, lockKey, recordType, regionId);

	// Ghi nhận khoản đặt cược của bang hội trong trận bang chiến.
	public static void RecordGuildWarBet(string userId, string userName, int guildId, int currencyAmount, string regionId)
	{
		DBA.ExeSqlCommand($"INSERT  INTO  帮战记录  (UserId,UserName,帮派ID,元宝数,分区)  VALUES  ('{userId}','{userName}',{guildId},{currencyAmount},'{regionId}')", "GameLog");
	}

	// wrapper tương thích cho API Chinese ghi đặt cược bang chiến.
	public static void 帮战赌注(string userId, string userName, int guildId, int goldAmount, string regionId) => RecordGuildWarBet(userId, userName, guildId, goldAmount, regionId);

	// Cập nhật hoặc hủy khoản đặt cược bang chiến theo thay đổi trận đấu.
	public static void UpdateGuildWarBet(string userId, string userName, int guildId, int resultState)
	{
		DBA.ExeSqlCommand($"DELETE  FROM  帮战记录  WHERE  UserId  =  '{userId}'  and  UserName='{userName}'  and  UserName='{guildId}'", "GameLog");
		switch (resultState)
		{
		case -1:
			DBA.ExeSqlCommand($"UPDATE  TBL_XWWL_Guild  SET  败=败+1  WHERE  ID='{guildId}'");
			RecordTreasureShopTransaction(userId, userName, 0.0, "帮战失败输掉", 1, 50, World.MaPhanKhu);
			break;
		case 0:
			DBA.ExeSqlCommand($"UPDATE  TBL_XWWL_Guild  SET  平=平+1  WHERE  ID='{guildId}'");
			break;
		case 1:
			DBA.ExeSqlCommand($"UPDATE  TBL_XWWL_Guild  SET  胜=胜+1  WHERE  ID='{guildId}'");
			RecordTreasureShopTransaction(userId, userName, 0.0, "帮战胜利得到", 1, 50, World.MaPhanKhu);
			break;
		}
	}

	// wrapper tương thích cho API Chinese cập nhật/hủy cược bang chiến.
	public static void 帮战赌注删除(string userId, string userName, int guildId, int settlementAmount) => UpdateGuildWarBet(userId, userName, guildId, settlementAmount);

	// Lưu huy hiệu bang hội mới được đăng ký vào dữ liệu bang.
	public static void ApplyGuildEmblem(int guildId, byte[] emblemData)
	{
		DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  门徽={1}  WHERE  ID='{0}'", guildId, Converter.ToString1(emblemData)));
	}

	// wrapper tương thích cho API Chinese đăng ký huy hiệu bang hội.
	public static void 申请门徽(int guildId, byte[] guildEmblem) => ApplyGuildEmblem(guildId, guildEmblem);

	// Đọc danh sách huy hiệu bang hội theo mã bang.
	public static byte[] GetGuildEmblem(int id)
	{
		try
		{
			DataTable dBToDataTable = DBA.GetDBToDataTable($"SELECT  *  FROM  TBL_XWWL_Guild  WHERE  ID  =  {id}");
			if (dBToDataTable == null)
			{
				return null;
			}
			if (dBToDataTable.Rows.Count == 0)
			{
				dBToDataTable.Dispose();
				return null;
			}
			if (dBToDataTable.Rows[0]["门徽"].GetType().ToString() == "System.DBNull")
			{
				dBToDataTable.Dispose();
				return null;
			}
			byte[] array = (byte[])dBToDataTable.Rows[0]["门徽"];
			if (array != null)
			{
				dBToDataTable.Dispose();
				return array;
			}
			dBToDataTable.Dispose();
			return null;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "得到门徽出错      " + ex.Message);
			return null;
		}
	}

	// wrapper tương thích cho API Chinese đọc huy hiệu bang hội.
	public static byte[] 得到门徽(int guildId) => GetGuildEmblem(guildId);

	// Gán cấp bậc thành viên trong bang hội cho người chơi.
	public static void AssignGuildRole(int roleLevel, string playerName)
	{
		DBA.ExeSqlCommand("UPDATE  TBL_XWWL_GuildMember  SET  Leve=@zw  WHERE  FLD_NAME=@Username", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@zw", SqlDbType.Int, 0, roleLevel),
			SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, playerName)
		});
	}

	// wrapper tương thích cho API Chinese gán cấp bậc thành viên.
	public static void 帮派赋予职位(int roleLevel, string playerName) => AssignGuildRole(roleLevel, playerName);

	// Nghiệp vụ: chuyển quyền bang chủ và cập nhật thành viên lãnh đạo mới.
	public static void AssignGuildMasterRole(string newMasterName, string oldMasterName, string guildName)
	{
		string sqlCommand = "UPDATE  TBL_XWWL_GuildMember  SET  Leve=@zw  WHERE  FLD_NAME=@Username";
		SqlParameter[] prams = new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@zw", SqlDbType.Int, 0, 5),
			SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, oldMasterName)
		};
		string sqlCommand2 = "UPDATE  TBL_XWWL_Guild  SET  G_Master=@Uname  WHERE  G_Name=@Gname";
		SqlParameter[] prams2 = new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@Uname", SqlDbType.VarChar, 30, newMasterName),
			SqlDBA.MakeInParam("@Gname", SqlDbType.VarChar, 30, guildName)
		};
		DBA.ExeSqlCommand(sqlCommand, prams);
		DBA.ExeSqlCommand(sqlCommand2, prams2);
	}

	// wrapper tương thích cho API Chinese chuyển quyền bang chủ.
	public static void 赋予帮主职位(string newMasterName, string oldMasterName, string guildName) => AssignGuildMasterRole(newMasterName, oldMasterName, guildName);

	// Kiểm tra tên guild có thể tạo mới trước khi ghi dữ liệu bang hội.
	public static int ValidateGuildCreation(string guildName)
	{
		return (int)DBA.GetDBValue_3("EXEC  XWWL_SELECT_Guild_DATA  @bpnamea", new SqlParameter[1] { SqlDBA.MakeInParam("@bpnamea", SqlDbType.VarChar, 30, guildName) });
	}

	// wrapper tương thích cho API Chinese xác nhận tạo guild.
	public static int 创建帮派确认(string requestedGuildName) => ValidateGuildCreation(requestedGuildName);

	// Tạo guild mới và đăng ký người chơi đầu tiên làm thành viên.
	public static int CreateGuild(string playerName, string guildName, int level, string regionId, int playerJob)
	{
		return (int)DBA.GetDBValue_3("EXEC  XWWL_INT_Guild_DATA_New  @name,@bpname,@leve,@sfzx,@fq,@job", new SqlParameter[6]
		{
			SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, playerName),
			SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, guildName),
			SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, level),
			SqlDBA.MakeInParam("@sfzx", SqlDbType.Int, 0, 1),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId),
			SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, playerJob)
		});
	}

	// wrapper tương thích cho API Chinese tạo guild.
	public static int 创建帮派(string playerName, string requestedGuildName, int guildLevel, string regionId, int playerJob) => CreateGuild(playerName, requestedGuildName, guildLevel, regionId, playerJob);

	// Thêm người chơi vào guild hiện có sau khi kiểm tra điều kiện gia nhập.
	public static int JoinGuild(string playerName, string guildName, int level, string regionId, int playerJob)
	{
		return (int)DBA.GetDBValue_3(string.Format("EXEC  XWWL_Jx_Guild_DATA_New  @name,@bpname,@leve,@sfzx,@fq,@job", playerName, guildName, level, playerJob), new SqlParameter[6]
		{
			SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, playerName),
			SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, guildName),
			SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, level),
			SqlDBA.MakeInParam("@sfzx", SqlDbType.Int, 0, 1),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId),
			SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, playerJob)
		});
	}

	// wrapper tương thích cho API Chinese gia nhập guild.
	public static int 加入帮派(string playerName, string guildName, int level, string regionId, int playerJob) => JoinGuild(playerName, guildName, level, regionId, playerJob);

	// Xóa người chơi khỏi guild khi người chơi chủ động rời bang.
	public static int LeaveGuild(string playerName)
	{
		return (int)DBA.GetDBValue_3("EXEC  XWWL_Out_Guild_DATA  @name", new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, playerName) });
	}

	// wrapper tương thích cho API Chinese rời guild.
	public static int 退出门派(string playerName) => LeaveGuild(playerName);

	// Xóa thành viên khỏi guild theo yêu cầu của quản lý bang hội.
	public static int RemoveGuildMember(string playerName, string guildName)
	{
		return (int)DBA.GetDBValue_3("EXEC  XWWL_OutBz_Guild_DATA  @name,  @bpname", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, playerName),
			SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, guildName)
		});
	}

	// wrapper tương thích cho API Chinese đuổi thành viên khỏi guild.
	public static int 逐出门派(string playerName, string guildName) => RemoveGuildMember(playerName, guildName);

	public static int GetUserName(string name)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  FLD_NAME  FROM  TBL_XWWL_Char  WHERE  FLD_NAME=@name", new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name) });
		if (dBToDataTable == null)
		{
			return -1;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			dBToDataTable.Dispose();
			return 1;
		}
		dBToDataTable.Dispose();
		return -1;
	}

	// Nghiệp vụ: truy vấn danh sách thành viên của guild theo tên guild.
	public static DataTable GetGuildMembers(string name)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_GuildMember  WHERE  G_Name  =@name", new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name) });
		if (dBToDataTable == null)
		{
			return null;
		}
		return (dBToDataTable.Rows.Count != 0) ? dBToDataTable : null;
	}

	// wrapper tương thích cho API Chinese truy vấn thành viên guild.
	public static DataTable 得到帮派人数(string guildName) => GetGuildMembers(guildName);

	// Nghiệp vụ: truy vấn dữ liệu thành viên online của guild theo tên guild.
	public static DataTable GetOnlineGuildMembers(string name)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM TBL_XWWL_GuildMember WHERE FLD_NAME =@name", new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name) });
		if (dBToDataTable == null)
		{
			return null;
		}
		return (dBToDataTable.Rows.Count != 0) ? dBToDataTable : null;
	}

	// wrapper tương thích cho API Chinese truy vấn thành viên online guild.
	public static DataTable 得到帮派在线人数(string guildName) => GetOnlineGuildMembers(guildName);

	// Nghiệp vụ: truy vấn bản ghi thông tin guild theo tên guild.
	public static DataTable GetGuildData(string name)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_Guild WHERE  G_Name  =  @name", new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name) });
		if (dBToDataTable == null)
		{
			return null;
		}
		return (dBToDataTable.Rows.Count == 0) ? null : dBToDataTable;
	}

	// wrapper tương thích cho API Chinese truy vấn dữ liệu guild.
	public static DataTable 得到帮派数据(string guildName) => GetGuildData(guildName);

	public static DataTable GetUserNameBp(string name)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("EXEC  XWWL_LOAD_Guild  @name", new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name) });
		if (dBToDataTable == null)
		{
			return null;
		}
		return (dBToDataTable.Rows.Count != 0) ? dBToDataTable : null;
	}

	public static DataTable GetUserCWarehouse(string userId, string userName, string regionId)
	{
		string string_0 = userId, string_1 = userName, regionCode = regionId;
		string sqlCommand = "select * from [TBL_XWWL_CWarehouse] where FLD_NAME =@Username";
		SqlParameter[] prams = new SqlParameter[1] { SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 50, string_1) };
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, prams);
		if (dBToDataTable == null)
		{
			return null;
		}
		if (dBToDataTable.Rows.Count != 0)
		{
			return dBToDataTable;
		}
		string sqlCommand2 = "EXEC XWWL_CW_USEx_BANK @Userid,@Username,@zb,@fq";
		SqlParameter[] prams2 = new SqlParameter[4]
		{
			SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 50, string_0),
			SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 50, string_1),
			SqlDBA.MakeInParam("@zb", SqlDbType.VarBinary, World.数据库单个物品大小 * 20, new byte[World.数据库单个物品大小 * 20]),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, regionCode)
		};
		DBA.ExeSqlCommand(sqlCommand2, prams2);
		string sqlCommand3 = "select * from [TBL_XWWL_CWarehouse] where  FLD_NAME =@Username";
		SqlParameter[] prams3 = new SqlParameter[1] { SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_1) };
		DataTable dBToDataTable2 = DBA.GetDBToDataTable(sqlCommand3, prams3);
		if (dBToDataTable2 == null)
		{
			return null;
		}
		if (dBToDataTable2.Rows.Count == 0)
		{
			return null;
		}
		return dBToDataTable2;
	}

	public static DataTable GetUserLSarehouse(string userId, string userName, string regionId)
	{
		string string_0 = userId, string_1 = userName, regionCode = regionId;
		string sqlCommand = "select * from [TBL_XWWL_LWarehouse] where FLD_NAME =@Username";
		SqlParameter[] prams = new SqlParameter[1] { SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 50, string_1) };
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, prams);
		if (dBToDataTable == null)
		{
			return null;
		}
		if (dBToDataTable.Rows.Count != 0)
		{
			return dBToDataTable;
		}
		string sqlCommand2 = "EXEC XWWL_LW_USEx_BANK @Userid,@Username,@zb,@fq";
		SqlParameter[] prams2 = new SqlParameter[4]
		{
			SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 50, string_0),
			SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 50, string_1),
			SqlDBA.MakeInParam("@zb", SqlDbType.VarBinary, World.数据库单个物品大小 * 3, new byte[World.数据库单个物品大小 * 3]),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, regionCode)
		};
		DBA.ExeSqlCommand(sqlCommand2, prams2);
		string sqlCommand3 = "select * from [TBL_XWWL_LWarehouse] where  FLD_NAME =@Username";
		SqlParameter[] prams3 = new SqlParameter[1] { SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_1) };
		DataTable dBToDataTable2 = DBA.GetDBToDataTable(sqlCommand3, prams3);
		if (dBToDataTable2 == null)
		{
			return null;
		}
		if (dBToDataTable2.Rows.Count == 0)
		{
			return null;
		}
		return dBToDataTable2;
	}

	public static DataTable GetUserWarehouse(string userId, string userName, string regionId)
	{
		string Userid = userId, Username = userName, regionCode = regionId;
		DataTable dBToDataTable = DBA.GetDBToDataTable("select  *  from    [TBL_XWWL_Warehouse]    where  FLD_ID=@Userid  and  FLD_NAME  =@Username", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, Userid),
			SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, Username)
		});
		if (dBToDataTable == null)
		{
			return null;
		}
		if (dBToDataTable.Rows.Count != 0)
		{
			return dBToDataTable;
		}
		DBA.ExeSqlCommand("EXEC  XWWL_CxEATE_USEx_BANK  @Userid,@Username,@aa,@zb,@fq", new SqlParameter[5]
		{
			SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, Userid),
			SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, Username),
			SqlDBA.MakeInParam("@aa", SqlDbType.Int, 0, 0),
			SqlDBA.MakeInParam("@zb", SqlDbType.VarBinary, 4620, new byte[4620]),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionCode)
		});
		DataTable dBToDataTable2 = DBA.GetDBToDataTable("select  *  from  [TBL_XWWL_Warehouse]  where  FLD_ID=@Userid  and  FLD_NAME  =@Username", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, Userid),
			SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, Username)
		});
		if (dBToDataTable2 == null)
		{
			return null;
		}
		return (dBToDataTable2.Rows.Count != 0) ? dBToDataTable2 : null;
	}

	public static DataTable GetUserPublicWarehouse(string userId, string regionId)
	{
		string Userid = userId, regionCode = regionId;
		DataTable dBToDataTable = DBA.GetDBToDataTable("select  *  from  [TBL_XWWL_PublicWarehouse]  where  FLD_ID=@Userid", new SqlParameter[1] { SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, Userid) });
		if (dBToDataTable == null)
		{
			return null;
		}
		if (dBToDataTable.Rows.Count != 0)
		{
			return dBToDataTable;
		}
		Converter.ToString1(new byte[4620]);
		Converter.ToString1(new byte[60]);
		DBA.ExeSqlCommand("EXEC  XWWL_CxEATE_ID_BANK      @Userid,@aaa,@ck,@ck1,@fq", new SqlParameter[5]
		{
			SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, Userid),
			SqlDBA.MakeInParam("@aaa", SqlDbType.Int, 0, 0),
			SqlDBA.MakeInParam("@ck", SqlDbType.VarBinary, 4620, new byte[4620]),
			SqlDBA.MakeInParam("@ck1", SqlDbType.VarBinary, 50, new byte[50]),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionCode)
		});
		DataTable dBToDataTable2 = DBA.GetDBToDataTable("select  *  from  [TBL_XWWL_PublicWarehouse]  where  FLD_ID='" + Userid + "'", new SqlParameter[1] { SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, Userid) });
		if (dBToDataTable2 == null)
		{
			return null;
		}
		return (dBToDataTable2.Rows.Count != 0) ? dBToDataTable2 : null;
	}

	// Nghiệp vụ: tải tiến độ nhiệm vụ ngày của nhân vật hoặc tài khoản.
	public static DataTable GetPlayerDailyTask(string userId, string userName, int taskId, bool isAccountDaily)
	{
		string sqlCommand = $"SELECT * FROM [每日任务] where FLD_Userid='{userId}' and FLD_UserName='{userName}' and FLD_TaskID={taskId}";
		if (isAccountDaily)
		{
			sqlCommand = $"SELECT * FROM [每日任务] where FLD_Userid='{userId}' and FLD_TaskID={taskId}";
		}
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand);
		if (dBToDataTable == null)
		{
			return null;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			dBToDataTable.Dispose();
			return null;
		}
		return dBToDataTable;
	}

	// wrapper tương thích cho API Chinese truy vấn nhiệm vụ ngày.
	public static DataTable 得到玩家每日任务(string userId, string userName, int taskId, bool isAccountDaily) => GetPlayerDailyTask(userId, userName, taskId, isAccountDaily);

	// Nghiệp vụ: ghi nhận nhân vật hoàn thành một nhiệm vụ ngày.
	public static int AddPlayerDailyTaskCompletion(string userId, string userName, int taskId, string regionId)
	{
		return DBA.ExeSqlCommand($"INSERT INTO [每日任务]([FLD_Userid],[FLD_UserName],[FLD_TaskID],[FLD_LastTime],[分区])VALUES('{userId}','{userName}',{taskId},'{DateTime.Now}','{regionId}')");
	}

	// wrapper tương thích cho API Chinese ghi nhận hoàn thành nhiệm vụ ngày.
	public static int 添加玩家每日任务完成(string userId, string userName, int taskId, string regionId) => AddPlayerDailyTaskCompletion(userId, userName, taskId, regionId);

	// Nghiệp vụ: cập nhật thời gian và tên nhân vật của bản ghi nhiệm vụ ngày.
	public static int UpdatePlayerDailyTaskCompletion(int id, string userName)
	{
		return DBA.ExeSqlCommand($"UPDATE [每日任务] SET FLD_UserName = '{userName}', FLD_LastTime = '{DateTime.Now}' WHERE ID = {id}");
	}

	// wrapper tương thích cho API Chinese cập nhật hoàn thành nhiệm vụ ngày.
	public static int 更新玩家每日任务完成(int taskRecordId, string userName) => UpdatePlayerDailyTaskCompletion(taskRecordId, userName);

	// Nghiệp vụ: tải các giai đoạn của nhiệm vụ tùy chỉnh theo mã nhiệm vụ.
	public static DataTable GetCustomTaskStages(int taskId)
	{
		string sqlCommand = $"SELECT * FROM [TBL_XWWL_MISSION_STAGE] where 任务ID='{taskId}' order by 任务阶段ID";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "PublicDb");
		if (dBToDataTable == null)
		{
			return null;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			dBToDataTable.Dispose();
			return null;
		}
		return dBToDataTable;
	}

	public static int SetUserName(string id, string name, int zy, byte[] coue)
	{
		byte[] array = new byte[World.数据库单个物品大小];
		byte[] array2 = new byte[1155];
		byte[] array3 = new byte[2772];
		byte[] bytes = BitConverter.GetBytes(GetDBItmeId());
		byte[] src = new byte[4];
		byte[] bytes2 = BitConverter.GetBytes(1);
		switch (zy)
		{
		case 1:
			src = BitConverter.GetBytes(100200002);
			break;
		case 2:
			src = BitConverter.GetBytes(200200002);
			break;
		case 3:
			src = BitConverter.GetBytes(300200002);
			break;
		case 4:
			src = BitConverter.GetBytes(400200002);
			break;
		case 5:
			src = BitConverter.GetBytes(500200002);
			break;
		case 6:
			src = BitConverter.GetBytes(700200002);
			break;
		case 7:
			src = BitConverter.GetBytes(800200001);
			break;
		case 8:
			src = BitConverter.GetBytes(100204001);
			break;
		case 9:
			src = BitConverter.GetBytes(200204001);
			break;
		case 10:
			src = BitConverter.GetBytes(900200001);
			break;
		case 11:
			src = BitConverter.GetBytes(400204001);
			break;
		case 12:
			src = BitConverter.GetBytes(300204001);
			break;
		case 13:
			src = BitConverter.GetBytes(500204001);
			break;
		}
		Buffer.BlockCopy(bytes, 0, array, 0, 4);
		Buffer.BlockCopy(src, 0, array, 8, 4);
		Buffer.BlockCopy(bytes2, 0, array, 12, 4);
		Buffer.BlockCopy(array, 0, array3, 0, 77);
		if (World.CoBatGoiQuaKhiDangNhapHayKhong == 1 && World.GoiTrangBiTangKhiDangNhap > 0)
		{
			byte[] array4 = LoaiVatPham.CreatNewItem(World.GoiTrangBiTangKhiDangNhap, GetDBItmeId(), 1);
			Buffer.BlockCopy(array4, 0, array3, 77, array4.Length);
		}
		if (zy == 4 || zy == 11)
		{
			byte[] array5 = LoaiVatPham.CreatNewItem(1000000148, GetDBItmeId(), 100);
			Buffer.BlockCopy(array5, 0, array3, 154, array5.Length);
		}
		byte[] array6 = new byte[231];
		byte[] array7 = LoaiVatPham.CreatNewItem(1008002684, GetDBItmeId(), 1);
		Buffer.BlockCopy(array7, 0, array6, 0, array7.Length);
		int num = 0;
		DataTable dBToDataTable = DBA.GetDBToDataTable("Select FLD_INDEX FROM TBL_XWWL_Char Where FLD_ID=@FLD_ID", new SqlParameter[1] { SqlDBA.MakeInParam("@FLD_ID", SqlDbType.VarChar, 30, id) });
		if (dBToDataTable.Rows.Count >= 4)
		{
			dBToDataTable.Dispose();
			return -1;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			num = 0;
		}
		else
		{
			List<int> list = new List<int>();
			for (int i = 0; i < dBToDataTable.Rows.Count; i++)
			{
				int item = (int)dBToDataTable.Rows[i]["FLD_INDEX"];
				list.Add(item);
			}
			for (int j = 0; j < 4; j++)
			{
				if (!list.Contains(j))
				{
					num = j;
					break;
				}
			}
		}
		dBToDataTable.Dispose();
		int num2 = 0;
		int num3 = 0;
		switch (zy)
		{
		case 4:
			num2 = 124;
			num3 = 116;
			break;
		case 6:
			num2 = 130;
			num3 = 114;
			break;
		case 7:
			num2 = 124;
			num3 = 136;
			break;
		case 1:
		case 8:
			num2 = 145;
			num3 = 116;
			break;
		case 10:
			num2 = 145;
			num3 = 116;
			break;
		case 11:
			num2 = 124;
			num3 = 116;
			break;
		case 2:
		case 3:
		case 5:
		case 9:
		case 12:
			num2 = 133;
			num3 = 118;
			break;
		case 13:
			num2 = 118;
			num3 = 136;
			break;
		}
		return (DBA.ExeSqlCommand("EXEC XWWL_INT_USEx_DATA @FLD_ID,@name,@rwid,@zy,@hp,@mp,@coue,@xrwhex,@xrwhex2,@xrwhex3", new SqlParameter[10]
		{
			SqlDBA.MakeInParam("@FLD_ID", SqlDbType.VarChar, 30, id),
			SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name),
			SqlDBA.MakeInParam("@rwid", SqlDbType.Int, 0, num),
			SqlDBA.MakeInParam("@zy", SqlDbType.Int, 0, zy),
			SqlDBA.MakeInParam("@hp", SqlDbType.Int, 0, num2),
			SqlDBA.MakeInParam("@mp", SqlDbType.Int, 0, num3),
			SqlDBA.MakeInParam("@coue", SqlDbType.VarBinary, 10, coue),
			SqlDBA.MakeInParam("@xrwhex", SqlDbType.VarBinary, array2.Length, array2),
			SqlDBA.MakeInParam("@xrwhex2", SqlDbType.VarBinary, array3.Length, array3),
			SqlDBA.MakeInParam("@xrwhex3", SqlDbType.VarBinary, array6.Length, array6)
		}) != -1) ? 1 : (-1);
	}

	public static int GetCwUserName(string name, string zrname, int type, long id, string regionId)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT  Name  FROM  TBL_XWWL_Cw  WHERE  Name=@name", name), new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name) });
		if (dBToDataTable == null)
		{
			return -1;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			dBToDataTable.Dispose();
			return (DBA.ExeSqlCommand(string.Format("EXEC  XWWL_INT_Cw_DATA  @zrname,@name,@id,@type,@zb1,@zb2,@fq", zrname, name, id, type, Converter.ToString(new byte[292]), Converter.ToString(new byte[1168]), regionId), new SqlParameter[7]
			{
				SqlDBA.MakeInParam("@zrname", SqlDbType.VarChar, 30, zrname),
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name),
				SqlDBA.MakeInParam("@id", SqlDbType.Int, 0, id),
				SqlDBA.MakeInParam("@type", SqlDbType.Int, 0, type),
				SqlDBA.MakeInParam("@zb1", SqlDbType.VarBinary, 5 * World.数据库单个物品大小, new byte[5 * World.数据库单个物品大小]),
				SqlDBA.MakeInParam("@zb2", SqlDbType.VarBinary, 16 * World.数据库单个物品大小, new byte[16 * World.数据库单个物品大小]),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
			}) != -1) ? 1 : (-1);
		}
		dBToDataTable.Dispose();
		return -1;
	}

	// Nghiệp vụ: cập nhật điểm danh dự môn phái của nhân vật.
	public static void UpdateFactionHonor(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId)
	{
		string characterDisplayName = characterName, guildDisplayName = guildName, regionCode = regionId;
		int factionId = faction, characterLevel = level, jobId = job, promotionLevel = jobLevel, honorPoints = honor;
		try
		{
			SqlParameter[] prams = new SqlParameter[8]
			{
				SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, characterDisplayName),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, guildDisplayName),
				SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, factionId),
				SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, characterLevel),
				SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, jobId),
				SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, promotionLevel),
				SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, honorPoints),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, regionCode)
			};
			DbPoolClass obj = new DbPoolClass
			{
				名字 = characterDisplayName,
				Conn = DBA.getstrConnection(null),
				Prams = prams,
				Sql = "UPDATE_menpai_DATA_New"
			};
			World.SqlPool.Enqueue(obj);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存门派排行数据出错" + ex.Message);
		}
	}

	// Nghiệp vụ: cập nhật điểm danh dự võ lâm của nhân vật.
	public static void UpdateMartialHonor(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId)
	{
		string string_0 = characterName, string_1 = guildName, string_2 = regionId;
		int int_0 = faction, int_1 = level, int_2 = job, int_3 = jobLevel, int_4 = honor;
		try
		{
			SqlParameter[] prams = new SqlParameter[8]
			{
				SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, string_0),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, string_1),
				SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_1),
				SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_2),
				SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, int_3),
				SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, int_4),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, string_2)
			};
			DbPoolClass obj = new DbPoolClass
			{
				名字 = string_0,
				Conn = DBA.getstrConnection(null),
				Prams = prams,
				Sql = "UPDATE_wulin_DATA_New"
			};
			World.SqlPool.Enqueue(obj);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存武林排行数据出错" + ex.Message);
		}
	}

	// Nghiệp vụ: cập nhật điểm danh dự thế lực của nhân vật.
	public static void UpdateFactionPowerHonor(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId)
	{
		string string_0 = characterName, string_1 = guildName, string_2 = regionId;
		int int_0 = faction, int_1 = level, int_2 = job, int_3 = jobLevel, int_4 = honor;
		try
		{
			SqlParameter[] prams = new SqlParameter[8]
			{
				SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, string_0),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, string_1),
				SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_1),
				SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_2),
				SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, int_3),
				SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, int_4),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, string_2)
			};
			DbPoolClass obj = new DbPoolClass
			{
				名字 = string_0,
				Conn = DBA.getstrConnection(null),
				Prams = prams,
				Sql = "UPDATE_shili_DATA_New"
			};
			World.SqlPool.Enqueue(obj);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存势力排行数据出错" + ex.Message);
		}
	}

	// Nghiệp vụ: cập nhật điểm danh dự truy nã của nhân vật.
	public static void UpdateSubjugationHonor(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId)
	{
		string string_0 = characterName, string_1 = guildName, string_2 = regionId;
		int int_0 = faction, int_1 = level, int_2 = job, int_3 = jobLevel, int_4 = honor;
		try
		{
			SqlParameter[] prams = new SqlParameter[8]
			{
				SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, string_0),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, string_1),
				SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_1),
				SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_2),
				SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, int_3),
				SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, int_4),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, string_2)
			};
			DbPoolClass obj = new DbPoolClass
			{
				名字 = string_0,
				Conn = DBA.getstrConnection(null),
				Prams = prams,
				Sql = "UPDATE_taofa_DATA_New"
			};
			World.SqlPool.Enqueue(obj);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存武林排行数据出错" + ex.Message);
		}
	}

	// Nghiệp vụ: tạo hoặc cộng dồn điểm danh dự cá nhân theo loại bảng xếp hạng.
	public static int SetPlayerHonorData(int honorType, string characterName, int job, int level, int faction, string guildName, string guildMasterName, int score, string regionId)
	{
		int honorTypeId = honorType, jobId = job, characterLevel = level, factionId = faction, honorScore = score;
		string characterDisplayName = characterName, guildDisplayName = guildName, guildMasterDisplayName = guildMasterName, regionCode = regionId;
		DataTable dataTable = GetGuildData(guildDisplayName);
		if (dataTable != null)
		{
			if (dataTable.Rows.Count > 0)
			{
				guildMasterDisplayName = dataTable.Rows[0]["G_Master"].ToString();
			}
			dataTable.Dispose();
		}
		DataTable dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT FLD_人物名 FROM 荣誉系统排行 WHERE FLD_人物名=@name  and  FLD_类型=@lx", characterDisplayName, honorTypeId), new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, characterDisplayName),
			SqlDBA.MakeInParam("@lx", SqlDbType.Int, 0, honorTypeId)
		});
		if (dBToDataTable == null)
		{
			return -1;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			dBToDataTable.Dispose();
			return (DBA.ExeSqlCommand(string.Format("EXEC  XWWL_INT_xY_DATA @lx,@name,@job,@level,@zx,@bpname,@mzname,@jf,@fq", honorTypeId, characterDisplayName, jobId, characterLevel, factionId, guildDisplayName, guildMasterDisplayName, honorScore, regionCode), new SqlParameter[9]
			{
				SqlDBA.MakeInParam("@lx", SqlDbType.Int, 0, honorTypeId),
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, characterDisplayName),
				SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, jobId),
				SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, characterLevel),
				SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, factionId),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, guildDisplayName),
				SqlDBA.MakeInParam("@mzname", SqlDbType.VarChar, 30, guildMasterDisplayName),
				SqlDBA.MakeInParam("@jf", SqlDbType.Int, 0, honorScore),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionCode)
			}) != -1) ? 1 : (-1);
		}
		dBToDataTable.Dispose();
		return (DBA.ExeSqlCommand($"UPDATE 荣誉系统排行 SET FLD_分数=FLD_分数+{honorScore},FLD_帮派='{guildDisplayName}',FLD_等级={characterLevel},FLD_帮派门主='{guildMasterDisplayName}' WHERE FLD_人物名='{characterDisplayName}' and FLD_类型={honorTypeId} ", "GameServer") != -1) ? 1 : (-1);
	}

	// wrapper tương thích cho API Chinese cập nhật danh dự cá nhân.
	public static int Set个人荣誉数据(int honorType, string characterName, int job, int level, int faction, string guildName, string guildMasterName, int score, string regionId) => SetPlayerHonorData(honorType, characterName, job, level, faction, guildName, guildMasterName, score, regionId);

	// Nghiệp vụ: tạo hoặc cộng dồn điểm danh dự của guild trong bảng xếp hạng.
	public static int SetGuildHonorData(string guildName, string guildMasterName, int level, int job, int faction, int score, string regionId)
	{
		string guildDisplayName = guildName, guildMasterDisplayName = guildMasterName, regionCode = regionId;
		int characterLevel = level, jobId = job, factionId = faction, honorScore = score;
		DataTable dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  荣誉系统排行  WHERE  FLD_类型  =  3  and  FLD_帮派=@mpname", guildDisplayName), new SqlParameter[1] { SqlDBA.MakeInParam("@mpname", SqlDbType.VarChar, 30, guildDisplayName) });
		if (dBToDataTable == null)
		{
			return -1;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			dBToDataTable.Dispose();
			int num = 3;
			string empty = string.Empty;
			return (DBA.ExeSqlCommand(string.Format("EXEC  XWWL_INT_xY_DATA  @lx,@name,@job,@level,@zx,@bpname,@mzname,@jf,@fq", num, empty, jobId, characterLevel, factionId, guildDisplayName, guildMasterDisplayName, honorScore, regionCode), new SqlParameter[9]
			{
				SqlDBA.MakeInParam("@lx", SqlDbType.Int, 0, num),
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, empty),
				SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, jobId),
				SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, characterLevel),
				SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, factionId),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, guildDisplayName),
				SqlDBA.MakeInParam("@mzname", SqlDbType.VarChar, 30, guildMasterDisplayName),
				SqlDBA.MakeInParam("@jf", SqlDbType.Int, 0, honorScore),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionCode)
			}) != -1) ? 1 : (-1);
		}
		dBToDataTable.Dispose();
		return (DBA.ExeSqlCommand("UPDATE  荣誉系统排行  SET  FLD_分数  =FLD_分数+1  WHERE  FLD_帮派='" + guildDisplayName + "'  and  FLD_类型=      3", "GameServer") != -1) ? 1 : (-1);
	}

	// wrapper tương thích cho API Chinese cập nhật danh dự guild.
	public static int Set帮派荣誉数据(string guildName, string guildMasterName, int level, int job, int faction, int score, string regionId) => SetGuildHonorData(guildName, guildMasterName, level, job, faction, score, regionId);

	// Nghiệp vụ: tải danh sách thư trong hộp thư nhân vật.
	public static DataTable GetMailList(string name)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  传书记录  WHERE  接收人物名  =@name", new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name) }, "GameLog");
		if (dBToDataTable == null)
		{
			return null;
		}
		if (dBToDataTable.Rows.Count != 0)
		{
			return dBToDataTable;
		}
		dBToDataTable.Dispose();
		return null;
	}

	// Nghiệp vụ: đánh dấu một thư đã được đọc trong hệ thống thư.
	public static void MarkMailAsRead(int id, int isRead)
	{
		DBA.ExeSqlCommand("UPDATE  传书记录  SET  阅读标识=@rd  WHERE  ID=@id", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@rd", SqlDbType.Int, 0, isRead),
			SqlDBA.MakeInParam("@id", SqlDbType.Int, 30, id)
		}, "GameLog");
	}

	// Nghiệp vụ: cập nhật trạng thái hôn nhân của nhân vật.
	public static void UpdateMaritalStatus(string playerName, int maritalStatus)
	{
		DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Char  SET  FLD_MAxITAL_STATUS={1}  WHERE  FLD_NAME='{0}'", playerName, maritalStatus));
	}

	// Nghiệp vụ: hủy liên kết quan hệ đôi lứa của nhân vật.
	public static void RemoveCoupleRelation(string playerName)
	{
		DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Char  SET  FLD_QlNAME='{1}',FLD_QlDu={2},FLD_LOVE_WOxD='{3}',FLD_MAxITAL_STATUS={4},FLD_MAxxIED={5}  WHERE  FLD_NAME='{0}'", playerName, string.Empty, 0, string.Empty, 0, 0));
	}

	// Nghiệp vụ: tạo thư mới gửi từ một nhân vật đến nhân vật khác.
	public static void CreateMail(string fromName, string toName, int npcId, string message, int messageType, string regionId)
	{
		DBA.ExeSqlCommand("EXEC  INT_CS_DATA_New  @fname,  @sname,  @msg,  @npcid, @type, @fq", new SqlParameter[6]
		{
			SqlDBA.MakeInParam("@fname", SqlDbType.VarChar, 30, fromName),
			SqlDBA.MakeInParam("@sname", SqlDbType.VarChar, 30, toName),
			SqlDBA.MakeInParam("@msg", SqlDbType.VarChar, 2000, message),
			SqlDBA.MakeInParam("@npcid", SqlDbType.Int, 0, npcId),
			SqlDBA.MakeInParam("@type", SqlDbType.Int, 0, messageType),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
		}, "GameLog");
	}

	// Nghiệp vụ: truy vấn dữ liệu tên nhân vật theo mã định danh.
	public static DataTable GetCharacterNames(string playerName)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM  TBL_XWWL_Char  WHERE  FLD_NAME  =  @name", new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, playerName) });
		if (dBToDataTable == null)
		{
			return null;
		}
		return (dBToDataTable.Rows.Count == 0) ? null : dBToDataTable;
	}

	// Tra cứu tên nhân vật theo khóa thời gian của vật phẩm trong dữ liệu tài khoản.
	public static string GetCharacterNameByItemTimeKey(int itemTimeKey)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM  TBL_XWWL_Char  WHERE  道具时间 =  @djsj", new SqlParameter[1] { SqlDBA.MakeInParam("@djsj", SqlDbType.Int, 0, itemTimeKey) });
		if (dBToDataTable != null)
		{
			return (string)dBToDataTable.Rows[0]["FLD_NAME"];
		}
		return string.Empty;
	}

	// wrapper tương thích cho caller legacy tra cứu tên nhân vật theo thời gian vật phẩm.
	public static string 取得到人物名字(int itemTimeKey)
	{
		return GetCharacterNameByItemTimeKey(itemTimeKey);
	}

	// Tra thời điểm giao dịch gần nhất của vật phẩm theo mã toàn cục.
	public static DateTime GetItemLastTradeTime(long itemGlobalId)
	{
		DateTime result = new DateTime(1970, 1, 1, 8, 0, 0);
		DataTable dBToDataTable = DBA.GetDBToDataTable($"SELECT top 1 * FROM 物品记录 where 全局ID = {itemGlobalId} order by 时间 desc", "GameLog");
		if (dBToDataTable != null && dBToDataTable.Rows.Count > 0)
		{
			result = DateTime.Parse(dBToDataTable.Rows[0]["时间"].ToString());
		}
		dBToDataTable.Dispose();
		return result;
	}

	// Nghiệp vụ: tạo bản ghi danh dự môn phái cho nhân vật.
	public static void CreateFactionHonor(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId)
	{
		DBA.ExeSqlCommand("EXEC INT_menpai_DATA_New @rwname,@bpname,@zx,@leve,@job,@jobleve,@rongyu,@fq", new SqlParameter[8]
		{
			SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, characterName),
			SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, guildName),
			SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, faction),
			SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, level),
			SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, job),
			SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, jobLevel),
			SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, honor),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, regionId)
		});
	}

	// Nghiệp vụ: tạo bản ghi danh dự võ lâm cho nhân vật.
	public static void CreateMartialHonor(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId)
	{
		string string_0 = characterName, string_1 = guildName, string_2 = regionId;
		int int_0 = faction, int_1 = level, int_2 = job, int_3 = jobLevel, int_4 = honor;
		string sqlCommand = "EXEC INT_wulin_DATA_New @rwname, @bpname,@zx, @leve,@job,@jobleve,@rongyu,@fq";
		SqlParameter[] prams = new SqlParameter[8]
		{
			SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, string_0),
			SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, string_1),
			SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_0),
			SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_1),
			SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_2),
			SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, int_3),
			SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, int_4),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, string_2)
		};
		DBA.ExeSqlCommand(sqlCommand, prams);
	}

	// Nghiệp vụ: tạo bản ghi danh dự truy nã cho nhân vật.
	public static void CreateSubjugationHonor(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId)
	{
		string string_0 = characterName, string_1 = guildName, string_2 = regionId;
		int int_0 = faction, int_1 = level, int_2 = job, int_3 = jobLevel, int_4 = honor;
		string sqlCommand = "EXEC INT_taofa_DATA_New @rwname, @bpname,@zx, @leve,@job,@jobleve,@rongyu,@fq";
		SqlParameter[] prams = new SqlParameter[8]
		{
			SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, string_0),
			SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, string_1),
			SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_0),
			SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_1),
			SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_2),
			SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, int_3),
			SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, int_4),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, string_2)
		};
		DBA.ExeSqlCommand(sqlCommand, prams);
	}

	// Nghiệp vụ: tạo bản ghi danh dự thế lực cho nhân vật.
	public static void CreateFactionPowerHonor(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId)
	{
		string string_0 = characterName, string_1 = guildName, string_2 = regionId;
		int int_0 = faction, int_1 = level, int_2 = job, int_3 = jobLevel, int_4 = honor;
		string sqlCommand = "EXEC INT_shili_DATA_New @rwname, @bpname,@zx, @leve,@job,@jobleve,@rongyu,@fq";
		SqlParameter[] prams = new SqlParameter[8]
		{
			SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, string_0),
			SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, string_1),
			SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_0),
			SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_1),
			SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_2),
			SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, int_3),
			SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, int_4),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, string_2)
		};
		DBA.ExeSqlCommand(sqlCommand, prams);
	}

	// Nghiệp vụ: tải dữ liệu xếp hạng danh dự môn phái của guild.
	public static DataTable GetFactionHonorData(string guildName, string regionId)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  荣誉门派排行  WHERE  FLD_BP  =  @name  and  FLD_FQ=@fq", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, guildName),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
		});
		if (dBToDataTable == null)
		{
			return null;
		}
		return (dBToDataTable.Rows.Count == 0) ? null : dBToDataTable;
	}

	// Nghiệp vụ: tải dữ liệu xếp hạng danh dự võ lâm của nhân vật.
	public static DataTable GetMartialHonorData(string characterName, string regionId)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  荣誉武林排行  WHERE  FLD_NAME = @name  and  FLD_FQ=@fq", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, characterName),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
		});
		if (dBToDataTable == null)
		{
			return null;
		}
		return (dBToDataTable.Rows.Count == 0) ? null : dBToDataTable;
	}

	// Nghiệp vụ: tải dữ liệu xếp hạng danh dự truy nã của nhân vật.
	public static DataTable GetSubjugationHonorData(string characterName, string regionId)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  荣誉讨伐排行  WHERE  FLD_NAME = @name  and  FLD_FQ=@fq", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, characterName),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
		});
		if (dBToDataTable == null)
		{
			return null;
		}
		return (dBToDataTable.Rows.Count == 0) ? null : dBToDataTable;
	}

	// Nghiệp vụ: tải dữ liệu xếp hạng danh dự thế lực của nhân vật.
	public static DataTable GetFactionPowerHonorData(string characterName, string regionId)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  荣誉势力排行  WHERE  FLD_NAME = @name  and  FLD_FQ=@fq", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, characterName),
			SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
		});
		if (dBToDataTable == null)
		{
			return null;
		}
		return (dBToDataTable.Rows.Count == 0) ? null : dBToDataTable;
	}

	// Nghiệp vụ: truy vấn dữ liệu sư phụ của nhân vật.
	public static DataTable GetMasterData(string name)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_师徒数据  WHERE  FLD_TNAME  =@name", new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name) });
		if (dBToDataTable == null)
		{
			return null;
		}
		return (dBToDataTable.Rows.Count == 0) ? null : dBToDataTable;
	}

	// Nghiệp vụ: truy vấn danh sách đệ tử của nhân vật.
	public static DataTable GetApprenticeData(string name)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_师徒数据  WHERE  FLD_SNAME  =@name", new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, name) });
		if (dBToDataTable == null)
		{
			return null;
		}
		return (dBToDataTable.Rows.Count == 0) ? null : dBToDataTable;
	}

	// Nghiệp vụ: tạo quan hệ sư đồ mới sau khi kiểm tra nhân vật chưa có quan hệ.
	public static int CreateMasterApprenticeRelation(string apprenticeName, string masterName, int transferLevel, int relationIndex, string regionId)
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT  FLD_TNAME  FROM  TBL_师徒数据  WHERE  FLD_TNAME=@name", apprenticeName), new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, apprenticeName) });
		if (dBToDataTable == null)
		{
			return -1;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			dBToDataTable.Dispose();
			return (DBA.ExeSqlCommand(string.Format("EXEC  INT_St_DATA  @sname,@tname,@tlevel,@index,@fq", masterName, apprenticeName, transferLevel, relationIndex, regionId), new SqlParameter[5]
			{
				SqlDBA.MakeInParam("@sname", SqlDbType.VarChar, 30, masterName),
				SqlDBA.MakeInParam("@tname", SqlDbType.VarChar, 30, apprenticeName),
				SqlDBA.MakeInParam("@tlevel", SqlDbType.Int, 0, transferLevel),
				SqlDBA.MakeInParam("@index", SqlDbType.Int, 0, relationIndex),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, regionId)
			}) != -1) ? 1 : (-1);
		}
		dBToDataTable.Dispose();
		return -1;
	}

	// Nghiệp vụ: xóa quan hệ sư đồ giữa nhân vật và sư phụ.
	public static int RemoveMasterApprenticeRelation(string apprenticeName, string masterName)
	{
		return (DBA.ExeSqlCommand("delete  [TBL_师徒数据]  WHERE  FLD_TNAME  ='" + apprenticeName + "'  and  FLD_SNAME='" + masterName + "'", "GameServer") != -1) ? 1 : (-1);
	}

	// Nghiệp vụ: lấy tên bang chủ liên minh của một môn phái.
	public static string GetGuildAllianceLeader(string guildName)
	{
		string sqlCommand = "select * from TBL_XWWL_Guild where G_Name=@name";
		SqlParameter[] prams = new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, guildName) };
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, prams);
		if (dBToDataTable == null)
		{
			return "";
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			dBToDataTable.Dispose();
			return "";
		}
		string result = dBToDataTable.Rows[0]["联盟盟主"].ToString();
		dBToDataTable.Dispose();
		return result;
	}

	// wrapper tương thích cho caller legacy tra thời điểm giao dịch vật phẩm.
	public static DateTime 得到物品最近一次交易时间(long 物品全局ID)
	{
		return GetItemLastTradeTime(物品全局ID);
	}

	// Nghiệp vụ: lấy danh sách các môn phái thuộc cùng một liên minh.
	public static DataTable GetGuildAllianceList(string guildName)
	{
		if (guildName == "")
		{
			return null;
		}
		string sqlCommand = "SELECT * FROM TBL_XWWL_Guild WHERE 联盟盟主 = @name";
		SqlParameter[] prams = new SqlParameter[1] { SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, guildName) };
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, prams);
		if (dBToDataTable == null)
		{
			return null;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			return null;
		}
		return dBToDataTable;
	}

	// wrapper tương thích cho API Chinese truy vấn giai đoạn nhiệm vụ.
	public static DataTable 得到自定义任务阶段(int taskId) => GetCustomTaskStages(taskId);

	// Nghiệp vụ: cập nhật trạng thái tuyên chiến công thành của liên minh.
	public static int UpdateGuildAllianceSiegeDeclaration(string allianceLeaderGuildName, int siegeDeclarationState)
	{
		string sqlCommand = $"UPDATE TBL_XWWL_Guild SET 宣告攻城={siegeDeclarationState} WHERE 联盟盟主='{allianceLeaderGuildName}'";
		return DBA.ExeSqlCommand(sqlCommand);
	}

	// Nghiệp vụ: cập nhật bang chủ liên minh và trạng thái công thành của môn phái đăng ký.
	public static int UpdateGuildAllianceLeader(string applicantGuildName, string allianceLeaderGuildName, int siegeDeclarationState)
	{
		string sqlCommand = $"UPDATE TBL_XWWL_Guild SET 联盟盟主='{allianceLeaderGuildName}',宣告攻城={siegeDeclarationState} WHERE G_Name='{applicantGuildName}'";
		return DBA.ExeSqlCommand(sqlCommand);
	}

	// Nghiệp vụ: lấy danh sách các môn phái đã đăng ký công thành.
	public static DataTable GetGuildsAppliedForSiege()
	{
		string sqlCommand = "select * from TBL_XWWL_Guild where 联盟盟主 !='' and 联盟盟主=G_Name";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand);
		if (dBToDataTable == null)
		{
			return null;
		}
		if (dBToDataTable.Rows.Count == 0)
		{
			dBToDataTable.Dispose();
			return null;
		}
		return dBToDataTable;
	}

	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static string 取得门派联盟盟主(string guildName) => GetGuildAllianceLeader(guildName);
	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static DataTable 取得门派联盟列表(string guildName) => GetGuildAllianceList(guildName);
	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static int 更新联盟宣告攻城状态(string allianceLeaderGuildName, int siegeDeclarationState) => UpdateGuildAllianceSiegeDeclaration(allianceLeaderGuildName, siegeDeclarationState);
	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static int 更新门派联盟盟主(string applicantGuildName, string allianceLeaderGuildName, int siegeDeclarationState) => UpdateGuildAllianceLeader(applicantGuildName, allianceLeaderGuildName, siegeDeclarationState);
	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static DataTable 得到已申请攻城的门派列表() => GetGuildsAppliedForSiege();

	// Nghiệp vụ: cộng số dư kim cương cho tài khoản sau giao dịch ký gửi.
	public static int ConsignDiamonds(string userId, int diamondAmount)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("UPDATE [TBL_ACCOUNT] SET FLD_RXPIONTX = FLD_RXPIONTX + {1} WHERE FLD_ID = '{0}'", userId, diamondAmount);
		return DBA.ExeSqlCommand(stringBuilder.ToString(), "rxjhaccount");
	}

	// Nghiệp vụ: ghi một vật phẩm vào kho ký gửi để người chơi khác có thể mua.
	public static int ConsignItem(寄存物品类 item)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("INSERT INTO PLAYITEM (FLD_PID,FLD_NAME,FLD_PRICE,FLD_DESC,FLD_TYPE,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,初级附魂,中级附魂,进化,FLD_绑定,FLD_PlayID,FLD_PlayName,ID,FLD_FQ) VALUES ({0},'{1}',{2},'{3}',{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},'{14}','{15}',{16},'{17}')", item.PID, item.NAME, item.PRICE, item.DESC, item.TYPE, item.MAGIC0, item.MAGIC1, item.MAGIC2, item.MAGIC3, item.MAGIC4, item.初级附魂, item.中级附魂, item.进化, item.绑定, item.PlayID, item.PlayName, item.ID, item.分区);
		return DBA.ExeSqlCommand(stringBuilder.ToString(), "BBG");
	}

	// Nghiệp vụ: xóa vật phẩm khỏi danh sách ký gửi khi giao dịch bị hủy.
	public static int CancelConsignment(long consignmentId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("DELETE PLAYITEM WHERE ID = {0}", consignmentId);
		return DBA.ExeSqlCommand(stringBuilder.ToString(), "BBG");
	}

	// Nghiệp vụ: cập nhật loại/trạng thái của vật phẩm ký gửi.
	public static int UpdateConsignmentType(int consignmentId, int consignmentType)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("UPDATE PLAYITEM SET FLD_TYPE = {1} WHERE ID = {0}", consignmentId, consignmentType);
		return DBA.ExeSqlCommand(stringBuilder.ToString(), "BBG");
	}

	// Nghiệp vụ: gia hạn thời điểm giao dịch của vật phẩm ký gửi.
	public static int UpdateConsignmentTime(int consignmentId)
	{
		return DBA.ExeSqlCommand("UPDATE PLAYITEM SET FLD_TIME = @time WHERE ID = @id", new SqlParameter[2]
		{
			SqlDBA.MakeInParam("@id", SqlDbType.BigInt, 30, consignmentId),
			SqlDBA.MakeInParam("@time", SqlDbType.DateTime, 30, DateTime.Now)
		}, "BBG");
	}

	// Nghiệp vụ: đếm số vật phẩm ký gửi đang thuộc về người chơi.
	public static int GetConsignmentCount(string playerId)
	{
		return DBA.GetDBToDataTable("Select * from [PLAYITEM] where FLD_TYPE = 1 AND FLD_PLAYID = '" + playerId + "' ", "BBG")?.Rows.Count ?? 0;
	}

	// Nghiệp vụ: tải đầy đủ dữ liệu vật phẩm ký gửi theo mã toàn cục.
	public static 寄存物品类 GetConsignedItem(int globalItemId)
	{
		try
		{
			DataTable dBToDataTable = DBA.GetDBToDataTable($"Select * from [PLAYITEM] where FLD_TYPE = 1 AND ID = {globalItemId}", "BBG");
			if (dBToDataTable != null)
			{
				if (dBToDataTable.Rows.Count == 0)
				{
					dBToDataTable.Dispose();
				}
				else
				{
					if (dBToDataTable.Rows.Count <= 1)
					{
						寄存物品类 result = new 寄存物品类
						{
							ID = (long)dBToDataTable.Rows[0]["ID"],
							PID = (int)dBToDataTable.Rows[0]["FLD_PID"],
							NAME = dBToDataTable.Rows[0]["FLD_NAME"].ToString(),
							PRICE = (int)dBToDataTable.Rows[0]["FLD_PRICE"],
							DESC = dBToDataTable.Rows[0]["FLD_DESC"].ToString(),
							TYPE = (int)dBToDataTable.Rows[0]["FLD_TYPE"],
							MAGIC0 = (int)dBToDataTable.Rows[0]["FLD_MAGIC0"],
							MAGIC1 = (int)dBToDataTable.Rows[0]["FLD_MAGIC1"],
							MAGIC2 = (int)dBToDataTable.Rows[0]["FLD_MAGIC2"],
							MAGIC3 = (int)dBToDataTable.Rows[0]["FLD_MAGIC3"],
							MAGIC4 = (int)dBToDataTable.Rows[0]["FLD_MAGIC4"],
							初级附魂 = (int)dBToDataTable.Rows[0]["初级附魂"],
							中级附魂 = (int)dBToDataTable.Rows[0]["中级附魂"],
							进化 = (int)dBToDataTable.Rows[0]["进化"],
							绑定 = (int)dBToDataTable.Rows[0]["FLD_绑定"],
							PlayID = dBToDataTable.Rows[0]["FLD_PlayID"].ToString(),
							PlayName = dBToDataTable.Rows[0]["FLD_PlayName"].ToString(),
							时间 = DateTime.Parse(dBToDataTable.Rows[0]["FLD_TIME"].ToString()),
							分区 = dBToDataTable.Rows[0]["FLD_FQ"].ToString()
						};
						dBToDataTable.Dispose();
						return result;
					}
					logo.寄售记录("得到寄售物品()出错 存在重复全局ID - " + (int)dBToDataTable.Rows[0]["ID"]);
					dBToDataTable.Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			string message = ex.Message;
		}
		return null;
	}

	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static int 寄售钻石(string userId, int diamondAmount) => ConsignDiamonds(userId, diamondAmount);
	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static int 寄售物品(寄存物品类 item) => ConsignItem(item);
	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static int 取消寄售(long consignmentId) => CancelConsignment(consignmentId);
	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static int 变更寄售类型(int consignmentId, int consignmentType) => UpdateConsignmentType(consignmentId, consignmentType);
	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static int 变更寄售时间(int consignmentId) => UpdateConsignmentTime(consignmentId);
	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static int 得到寄售数量(string playerId) => GetConsignmentCount(playerId);
	// wrapper tương thích: giữ API Chinese cũ cho caller chưa chuyển đổi.
	public static 寄存物品类 得到寄售物品(int globalItemId) => GetConsignedItem(globalItemId);

	// Nghiệp vụ: cập nhật điểm danh dự môn phái của nhân vật.
	// wrapper tương thích cho API Chinese cập nhật danh dự môn phái.
	public static void 更新门派荣誉(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId) => UpdateFactionHonor(characterName, guildName, faction, level, job, jobLevel, honor, regionId);
	// Nghiệp vụ: cập nhật danh dự võ lâm của nhân vật.
	// wrapper tương thích cho API Chinese cập nhật danh dự võ lâm.
	public static void 更新武林荣誉(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId) => UpdateMartialHonor(characterName, guildName, faction, level, job, jobLevel, honor, regionId);
	// Nghiệp vụ: cập nhật danh dự thế lực của nhân vật.
	// wrapper tương thích cho API Chinese cập nhật danh dự thế lực.
	public static void 更新势力荣誉(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId) => UpdateFactionPowerHonor(characterName, guildName, faction, level, job, jobLevel, honor, regionId);
	// Nghiệp vụ: cập nhật danh dự truy nã của nhân vật.
	// wrapper tương thích cho API Chinese cập nhật danh dự truy nã.
	public static void 更新讨伐荣誉(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId) => UpdateSubjugationHonor(characterName, guildName, faction, level, job, jobLevel, honor, regionId);
	// Nghiệp vụ: tải danh sách thư trong hộp thư nhân vật.
	// wrapper tương thích cho API Chinese đọc danh sách thư.
	public static DataTable 得到传书列表(string playerName) => GetMailList(playerName);
	// Nghiệp vụ: đánh dấu một thư đã được đọc.
	// wrapper tương thích cho API Chinese đánh dấu thư đã đọc.
	public static void 设置传书已读(int id, int isRead) => MarkMailAsRead(id, isRead);
	// Nghiệp vụ: cập nhật trạng thái hôn nhân của nhân vật.
	// wrapper tương thích cho API Chinese cập nhật hôn nhân.
	public static void 变更婚姻状态(string playerName, int maritalStatus) => UpdateMaritalStatus(playerName, maritalStatus);
	// Nghiệp vụ: hủy liên kết quan hệ đôi lứa của nhân vật.
	// wrapper tương thích cho API Chinese hủy quan hệ đôi lứa.
	public static void 解除情侣关系(string playerName) => RemoveCoupleRelation(playerName);
	// Nghiệp vụ: tạo thư mới gửi từ một nhân vật đến nhân vật khác.
	// wrapper tương thích cho API Chinese tạo thư.
	public static void 创建传书(string fromName, string toName, int npcId, string message, int messageType, string regionId) => CreateMail(fromName, toName, npcId, message, messageType, regionId);
	// Nghiệp vụ: truy vấn tên nhân vật theo tên định danh.
	// wrapper tương thích cho API Chinese truy vấn tên nhân vật.
	public static DataTable 得到人物名字(string playerName) => GetCharacterNames(playerName);
	// Nghiệp vụ: tạo bản ghi danh dự môn phái cho nhân vật.
	// wrapper tương thích cho API Chinese tạo danh dự môn phái.
	public static void 创建门派荣誉(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId) => CreateFactionHonor(characterName, guildName, faction, level, job, jobLevel, honor, regionId);
	// Nghiệp vụ: tạo bản ghi danh dự võ lâm cho nhân vật.
	// wrapper tương thích cho API Chinese tạo danh dự võ lâm.
	public static void 创建武林荣誉(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId) => CreateMartialHonor(characterName, guildName, faction, level, job, jobLevel, honor, regionId);
	// Nghiệp vụ: tạo bản ghi danh dự truy nã cho nhân vật.
	// wrapper tương thích cho API Chinese tạo danh dự truy nã.
	public static void 创建讨伐荣誉(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId) => CreateSubjugationHonor(characterName, guildName, faction, level, job, jobLevel, honor, regionId);
	// Nghiệp vụ: tạo bản ghi danh dự thế lực cho nhân vật.
	// wrapper tương thích cho API Chinese tạo danh dự thế lực.
	public static void 创建势力荣誉(string characterName, string guildName, int faction, int level, int job, int jobLevel, int honor, string regionId) => CreateFactionPowerHonor(characterName, guildName, faction, level, job, jobLevel, honor, regionId);
	// Nghiệp vụ: tải dữ liệu danh dự môn phái của guild.
	// wrapper tương thích cho API Chinese đọc dữ liệu danh dự môn phái.
	public static DataTable 得到门派荣誉数据(string guildName, string regionId) => GetFactionHonorData(guildName, regionId);
	// Nghiệp vụ: tải dữ liệu danh dự võ lâm của nhân vật.
	// wrapper tương thích cho API Chinese đọc dữ liệu danh dự võ lâm.
	public static DataTable 得到武林荣誉数据(string characterName, string regionId) => GetMartialHonorData(characterName, regionId);
	// Nghiệp vụ: tải dữ liệu danh dự truy nã của nhân vật.
	// wrapper tương thích cho API Chinese đọc dữ liệu danh dự truy nã.
	public static DataTable 得到讨伐荣誉数据(string characterName, string regionId) => GetSubjugationHonorData(characterName, regionId);
	// Nghiệp vụ: tải dữ liệu danh dự thế lực của nhân vật.
	// wrapper tương thích cho API Chinese đọc dữ liệu danh dự thế lực.
	public static DataTable 得到势力荣誉数据(string characterName, string regionId) => GetFactionPowerHonorData(characterName, regionId);

	// wrapper tương thích cho API Chinese truy vấn dữ liệu sư phụ.
	public static DataTable 得到师傅数据(string masterName) => GetMasterData(masterName);
	// wrapper tương thích cho API Chinese truy vấn dữ liệu đệ tử.
	public static DataTable 得到徒弟数据(string apprenticeName) => GetApprenticeData(apprenticeName);
	// wrapper tương thích cho API Chinese tạo quan hệ sư đồ.
	public static int 创建师徒关系(string apprenticeName, string masterName, int transferLevel, int relationIndex, string regionId) => CreateMasterApprenticeRelation(apprenticeName, masterName, transferLevel, relationIndex, regionId);
	// wrapper tương thích cho API Chinese xóa quan hệ sư đồ.
	public static int 解除师徒关系(string apprenticeName, string masterName) => RemoveMasterApprenticeRelation(apprenticeName, masterName);

	public static void BachBaoCacxecord(string string_0, string string_1, double double_0, string string_2, int int_0, int int_1)
    {
        DBA.ExeSqlCommand(string.Format("INSERT  INTO  BachBaoCacxecord (UserId,UserName,VatPham_ID,VatPhamTen,VatPhamSoLuong, NguyenBaoSoLuong)  VALUES  ('{0}','{1}','{2}','{3}',{4},{5})", string_0, string_1, double_0, string_2, int_0, int_1));
    }
}
