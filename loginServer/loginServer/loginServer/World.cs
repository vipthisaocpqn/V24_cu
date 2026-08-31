using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Security.Cryptography;
using System.Windows.Forms;
using loginServer.DbClss;

namespace loginServer
{
	public class World
	{
		public static ThreadSafeDictionary<int, NetState> ConnectLst = new ThreadSafeDictionary<int, NetState>();

		public static ThreadSafeDictionary<IntPtr, SockClient> ServerLst = new ThreadSafeDictionary<IntPtr, SockClient>();

		public static Dictionary<string, playerS> Players = new Dictionary<string, playerS>();

		public static Dictionary<string, playerS> PlayersTemp = new Dictionary<string, playerS>();

		public static Queue m_Disposed = Queue.Synchronized(new Queue());

		public static Queue Connect = Queue.Synchronized(new Queue());

		// Nghiệp vụ: lưu hàng đợi thông báo shout cần phát qua LoginServer.
		private static Queue LionRoarQueueValue = Queue.Synchronized(new Queue());

		// Nghiệp vụ: sinh mã tuần tự cho thông báo shout.
		private static int LionRoarIdValue = 0;

		// Nghiệp vụ: giới hạn số thông báo shout được xử lý trong hàng đợi.
		private static int LionRoarMaxCountValue = 100;

		public static Dictionary<string, DbClass> Db = new Dictionary<string, DbClass>();

		public static List<ServerClass> ServerList = new List<ServerClass>();

		public static List<IPAddress> BipList = new List<IPAddress>();

		public static int ServerCount = 0;

		public static int ServerIDStart = 1;

		public static string SocketState = "Stoped";

		public static Dictionary<string, int> PVPList = new Dictionary<string, int>();

		public static Dictionary<string, KillClass> KillList = new Dictionary<string, KillClass>();

		public static Dictionary<string, RunMoreClass> RunMoreClass = new Dictionary<string, RunMoreClass>();

		// Nghiệp vụ: lưu cổng gateway tiếp nhận kết nối điều phối.
		private static int GatewayPortValue = 50200;

		// Nghiệp vụ: lưu cổng xác thực tài khoản của LoginServer.
		private static int AccountValidationPortValue = 55970;

		public static int AtPort = 55980;

		// Nghiệp vụ: lưu cổng LoginServer chính nhận kết nối game client.
		private static int GameLoginPortValue = 1300;

		// Nghiệp vụ: lưu cổng LoginServer phụ dùng khi chuyển tuyến kết nối.
		private static int SecondaryGameLoginPortValue = 1300;

		// Nghiệp vụ: giới hạn số kết nối đồng thời tới cổng đăng nhập.
		private static int GameLoginMaxConnectionsValue = 100;

		// Nghiệp vụ: thời gian tối đa giữ kết nối đăng nhập.
		private static int GameLoginMaxConnectionTimeValue = 1000;

		// Nghiệp vụ: lưu mã khu vực dùng để định tuyến danh sách server.
		private static string RegionIdValue = "";

		// Nghiệp vụ: lưu trạng thái bật tắt chặn IP của LoginServer.
		private static int IpBlockModeValue = 0;

		public static int ver = 1;

		// Nghiệp vụ: bật cơ chế chuyển line thực tế cho phiên người chơi.
		private static int RealLineSwitchEnabledValue = 0;

		// Nghiệp vụ: lưu danh sách khu vực bị hạn chế đăng nhập.
		private static string BannedRegionValue = "";

		// Nghiệp vụ: lưu các dải IP bị hạn chế đăng nhập.
		private static string BannedIpRangeValue = "";

		// Nghiệp vụ: địa chỉ website đăng ký tài khoản hiển thị cho người chơi.
		private static string RegistrationWebsiteValue = "http://rxjh.xwwl.net";

		// Nghiệp vụ: lưu trạng thái hoạt động của từng line theo khu vực.
		private static int[] RegionLineStatesValue = new int[20];

		// Nghiệp vụ: lưu danh sách khu vực được miễn hạn chế.
		private static string UnblockedRegionValue = "";

		// Nghiệp vụ: khoảng thời gian tự động thử lại kết nối tới GS.
		private static int ConnectionRetryMillisecondsValue = 10000;

		// Nghiệp vụ: trạng thái listener socket chính của LoginServer.
		private static bool PrimarySocketEnabledValue = false;

		// Nghiệp vụ: chính sách ngắt phiên khi kết nối không hợp lệ.
		private static bool DisconnectOnInvalidSessionValue = true;

		// Nghiệp vụ: xác định có thêm kết nối vào danh sách lọc hay không.
		private static bool AddToFilterListValue = true;

		// Nghiệp vụ: xác định có đóng socket khi phát hiện lỗi hay không.
		private static bool CloseSocketOnErrorValue = true;

		// Nghiệp vụ: bật kiểm tra nhiều phiên đăng nhập cùng tài khoản.
		private static int AutoMultiLoginCheckValue = 0;

		// Nghiệp vụ: chọn cách xử lý khi phát hiện multi-login.
		private static int MultiLoginActionValue = 0;

		// Nghiệp vụ: giới hạn số phiên được phép đăng nhập đồng thời.
		private static int MultiLoginLimitValue = 0;

		// Nghiệp vụ: bật kiểm tra lại các phiên multi-login.
		private static int recheckMultiLoginEnabledValue = 0;

		// Nghiệp vụ: chọn cách xử lý khi recheck phát hiện multi-login.
		private static int recheckMultiLoginActionValue = 0;

		// Nghiệp vụ: giới hạn số phiên xử lý trong một lần recheck.
		private static int recheckMultiLoginLimitValue = 0;

		// Nghiệp vụ: bật hoặc tắt node server phục vụ định tuyến.
		private static int nodeEnabledValue = 0;

		// Nghiệp vụ: bật hoặc tắt hiển thị chữ đỏ cho vé trong LoginServer.
		private static int ticketRedTextEnabledValue = 0;
		// Nghiệp vụ: cung cấp trạng thái hiển thị chữ đỏ cho logic runtime.
		public static int TicketRedTextEnabled { get => ticketRedTextEnabledValue; set => ticketRedTextEnabledValue = value; }
		// wrapper tương thích cho cờ chữ đỏ legacy.
		public static int 是否开启票红字 { get => TicketRedTextEnabled; set => TicketRedTextEnabled = value; }

		public static Dictionary<int, string> NodeServer = new Dictionary<int, string>();

		public static byte[] bNodeServer = null;

		// Nghiệp vụ: lưu địa chỉ IP mặc định của GS để LoginServer kết nối.
		private static string gameServerIpValue = "127.0.0.1";

		// Nghiệp vụ: hệ số cấp phát bộ đệm nhận dữ liệu mạng.
		private static int bufferMultiplierValue = 1000;

		public static int aaaaaa = 1;

		// Nghiệp vụ: bật mã hóa dữ liệu giữa LoginServer và dịch vụ AT.
		private static int encryptionEnabledValue = 1;

		// Nghiệp vụ: lưu tên hiển thị của cụm LoginServer.
		private static string serverNameValue;

		// wrapper tương thích cho cổng gateway legacy.
		public static int 转发器网关服务端口 { get => GatewayPort; set => GatewayPort = value; }
		// wrapper tương thích cho cổng xác thực tài khoản legacy.
		public static int 帐号验证服务器端口 { get => AccountValidationPort; set => AccountValidationPort = value; }
		// wrapper tương thích cho giới hạn kết nối đăng nhập legacy.
		public static int 游戏登陆端口最大连接数 { get => GameLoginMaxConnections; set => GameLoginMaxConnections = value; }
		// wrapper tương thích cho timeout kết nối đăng nhập legacy.
		public static int 游戏登陆端口最大连接时间数 { get => GameLoginMaxConnectionTime; set => GameLoginMaxConnectionTime = value; }
		// wrapper tương thích cho website đăng ký legacy.
		public static string 注册网站地址 { get => RegistrationWebsite; set => RegistrationWebsite = value; }
		// wrapper tương thích cho hệ số bộ đệm legacy.
		public static int 缓冲区倍数 { get => ReceiveBufferMultiplier; set => ReceiveBufferMultiplier = value; }
		// wrapper tương thích cho cờ mã hóa legacy.
		public static int 是否加密 { get => EncryptionEnabled; set => EncryptionEnabled = value; }

		// wrapper tương thích cho mã khu vực legacy.
		public static string 分区号 { get => RegionId; set => RegionId = value; }
		// wrapper tương thích cho trạng thái chuyển line thực tế legacy.
		public static int 真实线路切换 { get => RealLineSwitchEnabled; set => RealLineSwitchEnabled = value; }
		// wrapper tương thích cho trạng thái line theo khu vực legacy.
		public static int[] 分区线路状态 { get => RegionLineStates; set => RegionLineStates = value; }
		// wrapper tương thích cho trạng thái node server legacy.
		public static int 开启节点 { get => NodeEnabled; set => NodeEnabled = value; }
		// wrapper tương thích cho địa chỉ GS legacy.
		public static string 游戏服务器IP { get => GameServerIp; set => GameServerIp = value; }
		// wrapper tương thích cho tên server legacy.
		public static string 服务器名 { get => ServerName; set => ServerName = value; }

		// wrapper tương thích cho bật kiểm tra multi-login legacy.
		public static int 自动查询多开 { get => MultiLoginCheckEnabled; set => MultiLoginCheckEnabled = value; }
		// wrapper tương thích cho hành động xử lý multi-login legacy.
		public static int 多开查询操作 { get => MultiLoginOperation; set => MultiLoginOperation = value; }
		// wrapper tương thích cho giới hạn multi-login legacy.
		public static int 允许多开数量 { get => MultiLoginLimit; set => MultiLoginLimit = value; }
		// wrapper tương thích cho bật recheck multi-login legacy.
		public static int 复查查询多开 { get => RecheckMultiLoginEnabled; set => RecheckMultiLoginEnabled = value; }
		// wrapper tương thích cho hành động recheck legacy.
		public static int 复查查询操作 { get => RecheckMultiLoginAction; set => RecheckMultiLoginAction = value; }
		// wrapper tương thích cho giới hạn recheck legacy.
		public static int 复查多开数量 { get => RecheckMultiLoginCount; set => RecheckMultiLoginCount = value; }

		// wrapper tương thích cho trạng thái chặn IP legacy.
		public static int 封IP { get => IpBlockMode; set => IpBlockMode = value; }
		// wrapper tương thích cho danh sách vùng bị cấm legacy.
		public static string 封地区 { get => BannedRegion; set => BannedRegion = value; }
		// wrapper tương thích cho dải IP bị cấm legacy.
		public static string 封IP段 { get => BannedIpRange; set => BannedIpRange = value; }
		// wrapper tương thích cho danh sách vùng được mở lại legacy.
		public static string 解地区 { get => UnbannedRegion; set => UnbannedRegion = value; }
		// wrapper tương thích cho chính sách thêm vào filter legacy.
		public static bool 加入过滤列表 { get => FilterListEnabled; set => FilterListEnabled = value; }
		// wrapper tương thích cho chính sách đóng socket legacy.
		public static bool 关闭连接 { get => CloseConnectionEnabled; set => CloseConnectionEnabled = value; }

		// wrapper tương thích cho cổng LoginServer chính legacy.
		public static int 游戏登陆服务器端口 { get => GameLoginPort; set => GameLoginPort = value; }
		// wrapper tương thích cho cổng LoginServer phụ legacy.
		public static int 游戏登陆服务器端口1 { get => SecondaryGameLoginPort; set => SecondaryGameLoginPort = value; }
		// wrapper tương thích cho chu kỳ retry kết nối legacy.
		public static int 自动连接时间 { get => ConnectionInterval; set => ConnectionInterval = value; }
		// wrapper tương thích cho trạng thái socket chính legacy.
		public static bool 主Socket { get => MainSocketEnabled; set => MainSocketEnabled = value; }
		// wrapper tương thích cho chính sách ngắt kết nối legacy.
		public static bool 断开连接 { get => DisconnectEnabled; set => DisconnectEnabled = value; }

		// wrapper tương thích cho hàng đợi shout legacy.
		public static Queue 狮子吼List { get => LionRoarQueue; set => LionRoarQueue = value; }
		// wrapper tương thích cho mã shout legacy.
		public static int 狮子吼ID { get => LionRoarId; set => LionRoarId = value; }
		// wrapper tương thích cho giới hạn shout legacy.
		public static int 狮子吼最大数 { get => LionRoarMaxCount; set => LionRoarMaxCount = value; }

		// Nghiệp vụ: hàng đợi và mã định danh thông báo server shout.
		public static Queue LionRoarQueue { get => LionRoarQueueValue; set => LionRoarQueueValue = value; }
		public static int LionRoarId { get => LionRoarIdValue; set => LionRoarIdValue = value; }
		// Nghiệp vụ: số lượng shout tối đa được phép trong phiên.
		public static int LionRoarMaxCount { get => LionRoarMaxCountValue; set => LionRoarMaxCountValue = value; }
		// Nghiệp vụ: trạng thái và thông tin tuyến LoginServer.
		public static string RegionLineId { get => RegionIdValue; set => RegionIdValue = value; }
		public static int IpBlockMode { get => IpBlockModeValue; set => IpBlockModeValue = value; }
		public static string RegionBlockList { get => BannedRegionValue; set => BannedRegionValue = value; }
		public static string IpBlockRange { get => BannedIpRangeValue; set => BannedIpRangeValue = value; }
		public static string UnblockedRegionList { get => UnblockedRegionValue; set => UnblockedRegionValue = value; }
		public static int[] RegionLineStates { get => RegionLineStatesValue; set => RegionLineStatesValue = value; }
		public static int ConnectionRetryMilliseconds { get => ConnectionRetryMillisecondsValue; set => ConnectionRetryMillisecondsValue = value; }
		// Nghiệp vụ: bật tắt các kênh socket và chính sách ngắt kết nối.
		public static bool PrimarySocketEnabled { get => PrimarySocketEnabledValue; set => PrimarySocketEnabledValue = value; }
		public static bool DisconnectOnInvalidSession { get => DisconnectOnInvalidSessionValue; set => DisconnectOnInvalidSessionValue = value; }
		public static bool AddToFilterList { get => AddToFilterListValue; set => AddToFilterListValue = value; }
		public static bool CloseSocketOnError { get => CloseSocketOnErrorValue; set => CloseSocketOnErrorValue = value; }
		// Nghiệp vụ: cấu hình kiểm tra và xử lý multi-login.
		public static int AutoMultiLoginCheck { get => AutoMultiLoginCheckValue; set => AutoMultiLoginCheckValue = value; }
		public static int MultiLoginOperation { get => MultiLoginActionValue; set => MultiLoginActionValue = value; }
		public static int MultiLoginLimit { get => MultiLoginLimitValue; set => MultiLoginLimitValue = value; }
		public static int RecheckMultiLoginOperation { get => recheckMultiLoginActionValue; set => recheckMultiLoginActionValue = value; }
		public static int RecheckMultiLoginLimit { get => recheckMultiLoginLimitValue; set => recheckMultiLoginLimitValue = value; }

		// Nghiệp vụ: cổng gateway tiếp nhận kết nối điều phối.
		public static int GatewayPort { get => GatewayPortValue; set => GatewayPortValue = value; }
		// Nghiệp vụ: cổng xác thực tài khoản của LoginServer.
		public static int AccountValidationPort { get => AccountValidationPortValue; set => AccountValidationPortValue = value; }
		// Nghiệp vụ: cổng kết nối máy chủ AT.
		public static int AtServerPort { get => AtPort; set => AtPort = value; }
		// Nghiệp vụ: cổng đăng nhập game server chính.
		public static int GameLoginPort { get => GameLoginPortValue; set => GameLoginPortValue = value; }
		// Nghiệp vụ: cổng đăng nhập game server phụ.
		public static int SecondaryGameLoginPort { get => SecondaryGameLoginPortValue; set => SecondaryGameLoginPortValue = value; }
		// Nghiệp vụ: giới hạn số thông báo kiểu hét được phát trong hệ thống.
		public static int LionRoarLimit { get => LionRoarMaxCountValue; set => LionRoarMaxCountValue = value; }
		// Nghiệp vụ: phiên bản cấu hình/protocol của LoginServer.
		public static int ConfigurationVersion { get => ver; set => ver = value; }
		// Nghiệp vụ: giới hạn số kết nối đồng thời tới cổng đăng nhập.
		public static int GameLoginMaxConnections { get => GameLoginMaxConnectionsValue; set => GameLoginMaxConnectionsValue = value; }
		// Nghiệp vụ: thời gian tối đa duy trì kết nối đăng nhập.
		public static int GameLoginMaxConnectionTime { get => GameLoginMaxConnectionTimeValue; set => GameLoginMaxConnectionTimeValue = value; }
		// Nghiệp vụ: mã khu vực dùng để chọn danh sách server.
		public static string RegionId { get => RegionIdValue; set => RegionIdValue = value; }
		// Nghiệp vụ: bật hoặc tắt kiểm tra IP bị cấm.
		public static int IpBanEnabled { get => IpBlockModeValue; set => IpBlockModeValue = value; }
		// Nghiệp vụ: bật hoặc tắt chuyển line thực tế.
		public static int RealLineSwitchEnabled { get => RealLineSwitchEnabledValue; set => RealLineSwitchEnabledValue = value; }
		// Nghiệp vụ: bật hoặc tắt node server trong LoginServer.
		public static int NodeEnabled { get => nodeEnabledValue; set => nodeEnabledValue = value; }
		// Nghiệp vụ: thao tác xử lý khi phát hiện đăng nhập nhiều tài khoản.
		public static int MultiLoginAction { get => MultiLoginActionValue; set => MultiLoginActionValue = value; }
		// Nghiệp vụ: danh sách khu vực bị hạn chế đăng nhập.
		public static string BannedRegion { get => BannedRegionValue; set => BannedRegionValue = value; }
		// Nghiệp vụ: danh sách dải IP bị hạn chế đăng nhập.
		public static string BannedIpRange { get => BannedIpRangeValue; set => BannedIpRangeValue = value; }
		// Nghiệp vụ: địa chỉ website đăng ký tài khoản.
		public static string RegistrationWebsite { get => RegistrationWebsiteValue; set => RegistrationWebsiteValue = value; }
		// Nghiệp vụ: địa chỉ IP mặc định của game server.
		public static string GameServerIp { get => gameServerIpValue; set => gameServerIpValue = value; }
		// Nghiệp vụ: khoảng thời gian tự động kết nối lại server.
		public static int ConnectionInterval { get => ConnectionRetryMillisecondsValue; set => ConnectionRetryMillisecondsValue = value; }
		// Nghiệp vụ: trạng thái socket chính của LoginServer.
		public static bool MainSocketEnabled { get => PrimarySocketEnabledValue; set => PrimarySocketEnabledValue = value; }
		// Nghiệp vụ: cho phép đóng kết nối khi phiên không hợp lệ.
		public static bool DisconnectEnabled { get => DisconnectOnInvalidSessionValue; set => DisconnectOnInvalidSessionValue = value; }
		// Nghiệp vụ: cho phép thêm người chơi vào danh sách lọc.
		public static bool FilterListEnabled { get => AddToFilterListValue; set => AddToFilterListValue = value; }
		// Nghiệp vụ: cho phép đóng socket khi xử lý lỗi kết nối.
		public static bool CloseConnectionEnabled { get => CloseSocketOnErrorValue; set => CloseSocketOnErrorValue = value; }
		// Nghiệp vụ: bật kiểm tra đăng nhập nhiều tài khoản tự động.
		public static int MultiLoginCheckEnabled { get => AutoMultiLoginCheckValue; set => AutoMultiLoginCheckValue = value; }
		// Nghiệp vụ: giới hạn số tài khoản được phép đăng nhập đồng thời.
		public static int AllowedMultiLoginCount { get => MultiLoginLimitValue; set => MultiLoginLimitValue = value; }
		// Nghiệp vụ: tên hiển thị của cụm LoginServer.
		public static string ServerName { get => serverNameValue; set => serverNameValue = value; }
		// Nghiệp vụ: bật kiểm tra lại các phiên đăng nhập nhiều tài khoản.
		public static int RecheckMultiLoginEnabled { get => recheckMultiLoginEnabledValue; set => recheckMultiLoginEnabledValue = value; }
		// Nghiệp vụ: giới hạn số phiên trong lần kiểm tra lại multi-login.
		public static int RecheckMultiLoginCount { get => recheckMultiLoginLimitValue; set => recheckMultiLoginLimitValue = value; }
		// Nghiệp vụ: thao tác xử lý khi phát hiện multi-login trong lần kiểm tra lại.
		public static int RecheckMultiLoginAction { get => recheckMultiLoginActionValue; set => recheckMultiLoginActionValue = value; }
		// Nghiệp vụ: kiểm tra và xử lý các tài khoản đang bị cấm.
		// Nghiệp vụ: kiểm tra và làm mới danh sách tài khoản bị cấm.
		public static void QueryBannedAccounts() => RefreshBannedAccounts();
		// Nghiệp vụ: hệ số cấp phát bộ đệm nhận dữ liệu mạng.
		public static int ReceiveBufferMultiplier { get => bufferMultiplierValue; set => bufferMultiplierValue = value; }
		// Nghiệp vụ: bật mã hóa dữ liệu giữa LoginServer và máy chủ AT.
		public static int EncryptionEnabled { get => encryptionEnabledValue; set => encryptionEnabledValue = value; }
		// Nghiệp vụ: danh sách khu vực được phép ngoại lệ khỏi lệnh cấm.
		public static string UnbannedRegion { get => UnblockedRegionValue; set => UnblockedRegionValue = value; }
		// Nghiệp vụ: trạng thái line của từng khu vực server.
		public static int[] RegionLineStatus { get => RegionLineStatesValue; set => RegionLineStatesValue = value; }

		// Nạp cấu hình chính của LoginServer từ nguồn cấu hình hiện tại.
		public void SetConfig()
		{
			AccountValidationPort = ((Config.IniReadValue("LoginServer", "帐号验证服务器端口") == "") ? 55970 : int.Parse(Config.IniReadValue("LoginServer", "帐号验证服务器端口")));
			GatewayPort = ((Config.IniReadValue("LoginServer", "转发器网关服务端口") == "") ? 50200 : int.Parse(Config.IniReadValue("LoginServer", "转发器网关服务端口")));
			GameLoginPort = ((Config.IniReadValue("LoginServer", "游戏登陆服务器端口") == "") ? 1300 : int.Parse(Config.IniReadValue("LoginServer", "游戏登陆服务器端口")));
			GameLoginMaxConnections = ((Config.IniReadValue("LoginServer", "游戏登陆端口最大连接数") == "") ? 10 : int.Parse(Config.IniReadValue("LoginServer", "游戏登陆端口最大连接数")));
			GameLoginMaxConnectionTime = ((Config.IniReadValue("LoginServer", "游戏登陆端口最大连接时间数") == "") ? 1000 : int.Parse(Config.IniReadValue("LoginServer", "游戏登陆端口最大连接时间数")));
			ConfigurationVersion = ((Config.IniReadValue("LoginServer", "ver") == "") ? ConfigurationVersion : int.Parse(Config.IniReadValue("LoginServer", "ver")));
			ConnectionInterval = ((Config.IniReadValue("LoginServer", "自动连接时间") == "") ? ConnectionInterval : int.Parse(Config.IniReadValue("LoginServer", "自动连接时间")));
			ServerName = Config.IniReadValue("LoginServer", "服务器名").Trim();
			AtServerPort = ((Config.IniReadValue("LoginServer", "AtPort") == "") ? 55980 : int.Parse(Config.IniReadValue("LoginServer", "AtPort")));
			ReceiveBufferMultiplier = ((Config.IniReadValue("LoginServer", "缓冲区倍数") == "") ? 1000 : int.Parse(Config.IniReadValue("LoginServer", "缓冲区倍数")));
			RegionId = Config.IniReadValue("LoginServer", "分区号").Trim();
			RegistrationWebsite = ((Config.IniReadValue("LoginServer", "注册网站地址") == "") ? RegistrationWebsite : Config.IniReadValue("LoginServer", "注册网站地址"));
			AllowedMultiLoginCount = ((Config.IniReadValue("LoginServer", "允许多开数量") == "") ? AllowedMultiLoginCount : int.Parse(Config.IniReadValue("LoginServer", "允许多开数量")));
			MultiLoginCheckEnabled = ((Config.IniReadValue("LoginServer", "自动查询多开") == "") ? MultiLoginCheckEnabled : int.Parse(Config.IniReadValue("LoginServer", "自动查询多开")));
			MultiLoginAction = ((Config.IniReadValue("LoginServer", "多开查询操作") == "") ? MultiLoginAction : int.Parse(Config.IniReadValue("LoginServer", "多开查询操作")));
			NodeEnabled = ((Config.IniReadValue("LoginServer", "开启节点") == "") ? NodeEnabled : int.Parse(Config.IniReadValue("LoginServer", "开启节点")));
			RealLineSwitchEnabled = ((Config.IniReadValue("LoginServer", "真实线路切换") == "") ? RealLineSwitchEnabled : int.Parse(Config.IniReadValue("LoginServer", "真实线路切换")));
			RecheckMultiLoginCount = ((Config.IniReadValue("LoginServer", "复查多开数量") == "") ? RecheckMultiLoginCount : int.Parse(Config.IniReadValue("LoginServer", "复查多开数量")));
			RecheckMultiLoginEnabled = ((Config.IniReadValue("LoginServer", "复查查询多开") == "") ? RecheckMultiLoginEnabled : int.Parse(Config.IniReadValue("LoginServer", "复查查询多开")));
			RecheckMultiLoginAction = ((Config.IniReadValue("LoginServer", "复查查询操作") == "") ? RecheckMultiLoginAction : int.Parse(Config.IniReadValue("LoginServer", "复查查询操作")));
			EncryptionEnabled = ((!(Config.IniReadValue("LoginServer", "是否加密") == "")) ? int.Parse(Config.IniReadValue("LoginServer", "是否加密")) : 0);
			string[] regionStatusValues = Config.IniReadValue("LoginServer", "分区线路状态").Split(',');
			for (int regionIndex = 0; regionIndex < 20; regionIndex++)
			{
				RegionLineStatus[regionIndex] = int.Parse(regionStatusValues[regionIndex]);
			}
			Db.Clear();
			Config.Path = Application.StartupPath + "\\config.ini";
			Db.Add("rxjhaccount", new DbClass
			{
				ServerDb = "rxjhaccount",
				SqlConnect = "server=" + Config.IniReadValue("LoginServer", "Server").Trim() + ";uid=" + Config.IniReadValue("LoginServer", "UserName").Trim() + ";pwd=" + Config.IniReadValue("LoginServer", "PassWord").Trim() + ";database=" + Config.IniReadValue("LoginServer", "DataName").Trim()
			});
			NodeServer.Clear();
			int nodeCount = int.Parse(Config.IniReadValue("NodeServer", "ServerCount").Trim());
			for (int nodeIndex = 0; nodeIndex < nodeCount; nodeIndex++)
			{
				NodeServer.Add(nodeIndex, Config.IniReadValue("NodeServer", "ServerAddr" + (nodeIndex + 1)).Trim());
			}
			ServerCount = int.Parse(Config.IniReadValue("LoginServer", "serverCount"));
			ServerList.Clear();
			for (int serverIndex = 0; serverIndex < ServerCount; serverIndex++)
			{
				ServerClass serverClass = new ServerClass();
				serverClass.SERVER_NAME = Config.IniReadValue("server" + serverIndex, "servername");
				serverClass.ServerCount = int.Parse(Config.IniReadValue("server" + serverIndex, "serverCount"));
				for (int lineIndex = 0; lineIndex < serverClass.ServerCount; lineIndex++)
				{
					ServerXlClass serverLine = new ServerXlClass();
					string[] lineFields = Config.IniReadValue("server" + serverIndex, "server" + lineIndex).Split(',');
					serverLine.SERVER_NAME = lineFields[0];
					serverLine.ServerId = lineIndex;
					serverLine.ServerZId = int.Parse(lineFields[4]);
					serverLine.SERVER_IP = lineFields[2];
					serverLine.SERVER_PORT = lineFields[3];
					serverClass.ServerList.Add(serverLine);
				}
				ServerXlClass fallbackLine = new ServerXlClass();
				string[] fallbackFields = Config.IniReadValue("server" + serverIndex, "serverX").Split(',');
				fallbackLine.SERVER_NAME = fallbackFields[0];
				fallbackLine.ServerId = 20;
				fallbackLine.ServerZId = int.Parse(fallbackFields[4]);
				fallbackLine.SERVER_IP = fallbackFields[2];
				fallbackLine.SERVER_PORT = fallbackFields[3];
				serverClass.ServerList.Add(fallbackLine);
				ServerList.Add(serverClass);
			}
			SetConfig3();
			SetConfig4();
			LoadMultiLoginUsers();
			Form1.WriteLine(2, "加载配置文件完成");
		}

		// Nạp nhóm cấu hình kết nối và vận hành bổ sung.
		public void SetConfig3()
		{
			IpBanEnabled = ((!(Config.IniReadValue("LoginServer", "封IP") == "")) ? int.Parse(Config.IniReadValue("LoginServer", "封IP")) : 0);
			BannedRegion = Config.IniReadValue("LoginServer", "封地区");
			UnbannedRegion = Config.IniReadValue("LoginServer", "解地区");
			BannedIpRange = Config.IniReadValue("LoginServer", "封IP段");
			Form1.WriteLine(2, "加载封IP完成");
		}

		// Sinh seed ngẫu nhiên dùng cho các hoạt động khởi tạo LoginServer.
		// Nghiệp vụ: tạo seed ngẫu nhiên phục vụ xử lý server.
		public static int GetRandomSeed()
		{
			byte[] seedBytes = new byte[4];
			new RNGCryptoServiceProvider().GetBytes(seedBytes);
			return BitConverter.ToInt32(seedBytes, 0);
		}

		// Nạp danh sách giới hạn đăng nhập nhiều tài khoản từ cơ sở dữ liệu.
		public void LoadMultiLoginUsers()
		{
			RunMoreClass.Clear();
			DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT    *    FROM    限制IP多开表", "rxjhaccount");
			if (dBToDataTable == null)
			{
				return;
			}
			if (dBToDataTable.Rows.Count == 0)
			{
				Form1.WriteLine(2, "加载多开用户完成----没有数据");
			}
			else
			{
				for (int rowIndex = 0; rowIndex < dBToDataTable.Rows.Count; rowIndex++)
				{
					RunMoreClass runMoreClass = new RunMoreClass();
					runMoreClass.ProcessIdentifier = dBToDataTable.Rows[rowIndex]["FLD_PID"].ToString();
					runMoreClass.ExpirationTime = (DateTime)dBToDataTable.Rows[rowIndex]["FLD_TIME"];
					runMoreClass.AllowedConcurrentSessions = (int)dBToDataTable.Rows[rowIndex]["FLD_NUMBER"];
					if (!RunMoreClass.ContainsKey(runMoreClass.ProcessIdentifier))
					{
						RunMoreClass.Add(runMoreClass.ProcessIdentifier, runMoreClass);
					}
				}
				Form1.WriteLine(2, "加载多开用户完成    数量:" + dBToDataTable.Rows.Count);
			}
			dBToDataTable.Dispose();
		}

		// wrapper tương thích cho caller legacy nạp danh sách multi-login.
		public void 加载多开用户() => LoadMultiLoginUsers();

		// Chuyển địa chỉ IPv4 dạng chuỗi sang số dùng trong quản lý kết nối.
		// Nghiệp vụ: chuyển địa chỉ IPv4 sang số để so sánh mạng.
		public static long IpToInt(string remoteIp)
		{
			char[] addressSeparator = new char[1] { '.' };
			string[] addressSegments = remoteIp.Split(addressSeparator);
			return (long.Parse(addressSegments[0]) << 24) | (long.Parse(addressSegments[1]) << 16) | (long.Parse(addressSegments[2]) << 8) | long.Parse(addressSegments[3]);
		}

		// Nạp nhóm cấu hình server và giới hạn hoạt động cuối cùng.
		public void SetConfig4()
		{
			try
			{
				int nodeAddressIndex = 0;
				if (NodeEnabled != 1)
				{
					return;
				}
				bNodeServer = new byte[(NodeServer.Count + 1) * 4 + 2];
				bNodeServer[0] = (byte)NodeEnabled;
				foreach (string nodeAddress in NodeServer.Values)
				{
					long nodeAddressValue;
					try
					{
						nodeAddressValue = IpToInt(nodeAddress);
					}
					catch
					{
						try
						{
							nodeAddressValue = IpToInt(Dns.GetHostEntry(nodeAddress).AddressList[0].ToString());
							goto end_IL_0068;
						}
						catch
						{
						}
						continue;
						end_IL_0068:;
					}
					if (nodeAddressValue > 0)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(nodeAddressValue), 0, bNodeServer, 2 + nodeAddressIndex * 4, 4);
						nodeAddressIndex++;
					}
				}
				Form1.WriteLine(2, "加载节点服务器完成    节点数量:" + NodeServer.Count);
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Form1.WriteLine(2, "加载节点服务器出错:" + ex2.Message);
			}
		}

		// Gửi lệnh điều khiển tới game client thông qua game server được chọn.
		// Nghiệp vụ: gửi thao tác điều khiển tới client qua game server.
		// Nghiệp vụ: chuyển yêu cầu vận hành từ LoginServer tới client qua GameServer.
		public static void SendClientOperation(string serverId, string worldId, string operationCode)
		{
			if (worldId == null || worldId == "" || serverId == null)
			{
				return;
			}
			foreach (SockClient value in ServerLst.Values)
			{
				if (RxjhClass.IsEquals(value.ServerId, serverId))
				{
					value.SendText("OpClient|" + worldId + "|" + operationCode);
					break;
				}
			}
		}

		// Tra cứu kết nối tài khoản theo mã world của LoginServer.
		// Nghiệp vụ: tra cứu kết nối tài khoản theo world ID.
		// Nghiệp vụ: lấy trạng thái kết nối của tài khoản theo máy chủ thế giới.
		public static NetState GetAccountNetworkState(int worldId)
		{
			if (!ConnectLst.TryGetValue(worldId, out var networkState))
			{
				return null;
			}
			return networkState;
		}

		// wrapper tương thích cho caller legacy tra cứu dữ liệu tài khoản.
		public static NetState 得到帐号数据(int worldId)
		{
			return GetAccountNetworkState(worldId);
		}

		// Xử lý hàng đợi đăng nhập người chơi từ các game server.
		// Nghiệp vụ: xử lý hàng đợi đăng nhập từ các game server.
		// Nghiệp vụ: xử lý hàng đợi yêu cầu máy chủ đang chờ điều phối.
		public static void ProcessSerQueue()
		{
			try
			{
				int processedCount = 0;
				while (processedCount < 200 && Connect.Count > 0)
				{
					processedCount++;
					SevConnClass loginRequest = (SevConnClass)Connect.Dequeue();
					try
					{
						if (loginRequest.UserId.IndexOf(' ', loginRequest.UserId.Length - 1) != -1)
						{
							Form1.WriteLine(1, "用户非法登陆[" + loginRequest.UserId + "]" + loginRequest.UserIp);
						}
						else
						{
							if (!TryKickPlayer(loginRequest.UserId))
							{
								playerS queuedPlayer = QueryPlayer(loginRequest.UserId);
								if (queuedPlayer == null)
								{
									continue;
								}
								string multiLoginSummary = string.Empty;
								int multiLoginCount = CountMultiLoginUsers(loginRequest.BoundAccount, out multiLoginSummary);
				Form1.WriteLine(100, "IP[" + loginRequest.UserIp + "]  目前多开为：" + multiLoginCount + "  允许多开：" + AllowedMultiLoginCount);
				if (multiLoginCount > AllowedMultiLoginCount)
								{
									bool withinExceptionLimit = false;
					if (RunMoreClass.TryGetValue(loginRequest.BoundAccount, out var whitelistEntry) && DateTime.Now < whitelistEntry.ExpirationTime && multiLoginCount <= whitelistEntry.AllowedConcurrentSessions)
									{
										withinExceptionLimit = true;
									}
									if (!withinExceptionLimit)
									{
										Form1.WriteLine(6, "用户非法多开[" + loginRequest.UserId + "]" + loginRequest.BoundAccount + "其他多开账号：" + multiLoginSummary);
						switch (MultiLoginAction)
										{
										case 1:
											RxjhClass.SetUserIdONLINE(queuedPlayer.UserId);
									KickPlayerOnServer(loginRequest.ServerIdentifier, loginRequest.WorldIdentifier);
											lock (Players)
											{
												Players.Remove(queuedPlayer.UserId);
											}
										queuedPlayer.SessionActivityTimer.Dispose();
											return;
										case 2:
											lock (Players)
											{
								foreach (playerS existingAccountPlayer in (IEnumerable<playerS>)Players.Values)
								{
											if (RxjhClass.IsEquals(existingAccountPlayer.BoundAccount, loginRequest.BoundAccount) && int.Parse(existingAccountPlayer.OfflineTraining) == 0)
													{
														RxjhClass.SetUserIdONLINE(queuedPlayer.UserId);
											KickPlayerOnServer(loginRequest.ServerIdentifier, loginRequest.WorldIdentifier);
														lock (Players)
														{
												Players.Remove(existingAccountPlayer.UserId);
														}
											existingAccountPlayer.SessionActivityTimer.Dispose();
														break;
													}
												}
											}
										queuedPlayer.ConnectionState = 0;
										queuedPlayer.ServerId = loginRequest.ServerIdentifier;
										queuedPlayer.WorldId = loginRequest.WorldIdentifier;
										queuedPlayer.BoundAccount = loginRequest.BoundAccount;
											loginRequest.Server.SendText("用户登陆|" + loginRequest.UserId + "|" + loginRequest.WorldID + "|不在线|" + queuedPlayer.OriginalServerIp + "|" + queuedPlayer.OriginalServerPort + "|" + queuedPlayer.SilverSquareServerIp + "|" + queuedPlayer.SilverSquareServerPort + "|" + queuedPlayer.OriginalServerIndex + "|" + queuedPlayer.OriginalServerId);
											break;
										}
									}
									else
									{
										Form1.WriteLine(6, "白名单用户多开[" + loginRequest.UserId + "]" + loginRequest.BoundAccount + "其他多开账号：" + multiLoginSummary);
										queuedPlayer.ConnectionState = 0;
										queuedPlayer.ServerId = loginRequest.ServerIdentifier;
										queuedPlayer.WorldId = loginRequest.WorldIdentifier;
										queuedPlayer.BoundAccount = loginRequest.BoundAccount;
										loginRequest.Server.SendText("用户登陆|" + loginRequest.UserId + "|" + loginRequest.WorldID + "|不在线|" + queuedPlayer.OriginalServerIp + "|" + queuedPlayer.OriginalServerPort + "|" + queuedPlayer.SilverSquareServerIp + "|" + queuedPlayer.SilverSquareServerPort + "|" + queuedPlayer.OriginalServerIndex + "|" + queuedPlayer.OriginalServerId);
									}
								}
								else
								{
									queuedPlayer.ConnectionState = 0;
									queuedPlayer.ServerId = loginRequest.ServerIdentifier;
									queuedPlayer.WorldId = loginRequest.WorldIdentifier;
									queuedPlayer.BoundAccount = loginRequest.BoundAccount;
									loginRequest.Server.SendText("用户登陆|" + loginRequest.UserId + "|" + loginRequest.WorldID + "|不在线|" + queuedPlayer.OriginalServerIp + "|" + queuedPlayer.OriginalServerPort + "|" + queuedPlayer.SilverSquareServerIp + "|" + queuedPlayer.SilverSquareServerPort + "|" + queuedPlayer.OriginalServerIndex + "|" + queuedPlayer.OriginalServerId);
								}
								continue;
							}
							lock (Players)
							{
								Players.Remove(loginRequest.UserId);
							}
							KickPlayerOnServer(loginRequest.ServerID, loginRequest.WorldID);
						}
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "ProcessSerQueue()出错    " + ex.Message);
					}
				}
			}
			catch
			{
			}
		}

		// Đếm các phiên dùng chung tài khoản và tạo danh sách cảnh báo multi-login.
		// Nghiệp vụ: đếm các phiên dùng chung tài khoản và tạo cảnh báo.
		// Nghiệp vụ: đếm các phiên đăng nhập trùng và tạo thông báo kiểm tra.
		public static int CountMultiLoginUsers(string accountName, out string message)
		{
			message = "";
			if (MultiLoginCheckEnabled == 0)
			{
				return 0;
			}
			int matchingPlayerCount = 0;
			foreach (playerS loggedInPlayer in (IEnumerable<playerS>)Players.Values)
			{
				if (loggedInPlayer != null && RxjhClass.IsEquals(loggedInPlayer.BoundAccount, accountName) && loggedInPlayer.OfflineTraining == "0")
				{
					message += loggedInPlayer.UserId;
					message += "        ";
					matchingPlayerCount++;
				}
			}
			message += accountName;
			return matchingPlayerCount;
		}

		// wrapper tương thích cho caller legacy kiểm tra multi-login.
		public static int 查询多开数量(string accountName, out string message)
		{
			return CountMultiLoginUsers(accountName, out message);
		}

		// Phát hàng đợi thông báo server shout tới các game server đang kết nối.
		// Nghiệp vụ: phát hàng đợi shout tới các game server.
		// Nghiệp vụ: phát các tin nhắn truyền âm đang chờ tới máy chủ đích.
		public static void ProcessServerShoutQueue()
		{
			if (LionRoarQueue.Count <= 0)
			{
				return;
			}
			LionRoarEntry shoutEntry = (LionRoarEntry)LionRoarQueue.Dequeue();
			foreach (SockClient serverClient in ServerLst.Values)
			{
				serverClient.SendText("狮子吼|OK|" + shoutEntry.FLD_INDEX + "|" + shoutEntry.UserName + "|" + shoutEntry.TxtId + "|" + shoutEntry.Txt + "|" + shoutEntry.LineId + "|" + shoutEntry.Map + "|" + shoutEntry.Style);
			}
		}

		// wrapper tương thích cho caller legacy xử lý hàng đợi server shout.
		public static void Process狮子吼Queue()
		{
			ProcessServerShoutQueue();
		}

		// Gửi thông báo truyền âm tới toàn bộ game server đang kết nối.
		// Nghiệp vụ: gửi thông điệp truyền âm giữa các server.
		// Nghiệp vụ: gửi tin nhắn truyền âm tới nhân vật hoặc nhóm đích.
		public static void SendVoiceMessage(string characterGlobalId, string name, string targetName, string msg, int msgType, string stringHex)
		{
			foreach (SockClient serverClient in ServerLst.Values)
			{
				serverClient.SendText("传音消息|" + characterGlobalId + "|" + name + "|" + targetName + "|" + msg + "|" + msgType + "|" + stringHex);
			}
		}

		// wrapper tương thích cho caller legacy gửi truyền âm.
		public static void 发送传音消息(string characterGlobalId, string name, string targetName, string message, int messageType, string messageHex)
		{
			SendVoiceMessage(characterGlobalId, name, targetName, message, messageType, messageHex);
		}

		// Gửi thông báo bang hội tới toàn bộ game server đang kết nối.
		// Nghiệp vụ: phát thông báo bang hội tới các server kết nối.
		// Nghiệp vụ: phát thông báo tới thành viên bang hội.
		public static void SendFactionMessage(string factionName, string stringHex)
		{
			foreach (SockClient serverClient in ServerLst.Values)
			{
				serverClient.SendText("帮派消息|" + factionName + "|" + stringHex);
			}
		}

		// wrapper tương thích cho caller legacy gửi thông báo bang hội.
		public static void 发送帮派消息(string factionName, string messageHex)
		{
			SendFactionMessage(factionName, messageHex);
		}

		// Gửi thông báo liên minh tới nhóm server được chỉ định.
		// Nghiệp vụ: gửi tin nhắn liên minh tới nhóm server.
		// Nghiệp vụ: phát thông báo tới các bang hội trong cùng liên minh.
		public static void SendAllianceMessage(string factionName, string username, string msg, string serverGroup)
		{
			foreach (SockClient serverClient in ServerLst.Values)
			{
				serverClient.SendText("同盟聊天|OK|" + factionName + "|" + username + "|" + msg + "|" + int.Parse(serverGroup));
			}
		}

		// wrapper tương thích cho caller legacy gửi thông báo liên minh.
		public static void 发送同盟消息(string factionName, string username, string message, string serverGroup)
		{
			SendAllianceMessage(factionName, username, message, serverGroup);
		}

		// Gửi thông báo hoạt động tới nhóm server được chỉ định.
		// Nghiệp vụ: phát thông báo hoạt động phe tới nhóm server.
		// Nghiệp vụ: phát thông báo hoạt động tới người chơi thuộc nhóm máy chủ.
		public static void SendActivityMessage(string factionName, string username, string msg, string serverGroup)
		{
			foreach (SockClient serverClient in ServerLst.Values)
			{
				serverClient.SendText("活动开启|势力战|" + factionName + "|" + username + "|" + msg + "|" + int.Parse(serverGroup));
			}
		}

		// wrapper tương thích cho caller legacy gửi thông báo hoạt động.
		public static void 发送活动消息(string factionName, string username, string message, string serverGroup)
		{
			SendActivityMessage(factionName, username, message, serverGroup);
		}

		// Thông báo thay đổi cổng tới các server game đang kết nối.
		// Nghiệp vụ: thông báo thay đổi cổng cho toàn bộ game server.
		// Nghiệp vụ: thông báo thay đổi cổng kết nối tới các máy chủ liên quan.
		// Thông báo cho các server game rằng cổng kết nối của LoginServer đã thay đổi.
		public static void NotifyPortChanged()
		{
			if (WGServer.clients == null)
			{
				return;
			}
			foreach (WGSockClient client in WGServer.clients)
			{
				client.SendText("更新服务器端口|" + SecondaryGameLoginPort);
			}
		}

		// wrapper tương thích cho caller legacy thông báo đổi cổng toàn cụm.
		// Chinese wrapper tương thích cho thông báo thay đổi cổng không kèm server.
		public static void 端口更换通知()
		{
			NotifyPortChanged();
		}

		// Thông báo thay đổi cổng cho một server game cụ thể.
		// Nghiệp vụ: thông báo thay đổi cổng cho một game server.
		// Nghiệp vụ: thông báo thay đổi cổng của một máy chủ cụ thể.
		// Thông báo thay đổi cổng của một server game cụ thể mà không đổi payload giao thức.
		public static void NotifyPortChanged(string serverId)
		{
			if (WGServer.clients == null)
			{
				return;
			}
			foreach (WGHandler client in WGServer.clients)
			{
				if (RxjhClass.IsEquals(client.ServerId, serverId))
				{
					client.SendText("更新服务器端口|" + SecondaryGameLoginPort);
				}
			}
		}

		// wrapper tương thích cho caller legacy thông báo đổi cổng theo server.
		// Chinese wrapper tương thích cho thông báo thay đổi cổng theo server.
		public static void 端口更换通知(string serverId)
		{
			NotifyPortChanged(serverId);
		}

		// Ghi nhận yêu cầu chuyển line của người chơi tại LoginServer.
		// Nghiệp vụ: ghi nhận yêu cầu chuyển line của người chơi.
		// Nghiệp vụ: yêu cầu chuyển nhân vật sang máy chủ hoặc line khác.
		// Xử lý yêu cầu chuyển nhân vật sang line/server khác trong phiên đăng nhập.
		public static int NotifyPlayerServerSwitch(string userId)
		{
			int worldId = 0;
			lock (Players)
			{
				foreach (playerS session in (IEnumerable<playerS>)Players.Values)
				{
					if (RxjhClass.IsEquals(session.UserId, userId) && session.ConnectionState == 0)
					{
						session.BeginServerSwitch();
						return int.Parse(session.WorldId);
					}
				}
				return worldId;
			}
		}

		// wrapper tương thích cho caller legacy chuyển line.
		// Chinese wrapper tương thích cho thông báo bắt đầu chuyển line của người chơi.
		public static int 玩家换线通知(string userId)
		{
			return NotifyPlayerServerSwitch(userId);
		}

		// wrapper tương thích cho xác nhận chuyển line legacy.
		public static int 玩家换线完成(string userId)
		{
			return CompletePlayerServerSwitch(userId);
		}

		// Hoàn tất trạng thái chuyển line sau khi server đích xác nhận.
		// Nghiệp vụ: hoàn tất trạng thái chuyển line của người chơi.
		// Nghiệp vụ: hoàn tất trạng thái chuyển máy chủ của nhân vật.
		public static int CompletePlayerServerSwitch(string userId)
		{
			int worldId = 0;
			lock (Players)
			{
				foreach (playerS session in (IEnumerable<playerS>)Players.Values)
				{
					if (RxjhClass.IsEquals(session.UserId, userId) && session.ConnectionState == 0)
					{
						session.ServerSwitchState = 0;
						return int.Parse(session.WorldId);
					}
				}
				return worldId;
			}
		}

		// Dọn các kết nối đã ngắt đang chờ giải phóng.
		// Nghiệp vụ: dọn các phiên đã đóng khỏi hàng đợi quản lý.
		// Nghiệp vụ: dọn các phiên và đối tượng đã được đánh dấu giải phóng.
		public static void ProcessDisposedQueue()
		{
			try
			{
				int disposedCount = 0;
				while (disposedCount < 200 && m_Disposed.Count > 0)
				{
					disposedCount++;
					NetState disposedState = (NetState)m_Disposed.Dequeue();
					try
					{
						disposedState.RemoveWorldId();
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "ProcessDisposedQueue()出错    " + ex.Message);
					}
				}
			}
			catch
			{
			}
		}

		// Đăng ký tài khoản vào bảng theo dõi người chơi đang online.
		// Nghiệp vụ: đăng ký người chơi vừa xác thực thành công.
		// Nghiệp vụ: đăng ký nhân vật vừa xác thực vào danh sách online.
		public static bool RegisterLoggedInPlayer(string userId)
		{
			try
			{
				if (QueryPlayer(userId) == null)
				{
					playerS registeredPlayer = new playerS();
					registeredPlayer.UserId = userId;
					registeredPlayer.ConnectionState = 1;
					lock (Players)
					{
						Players.Add(userId, registeredPlayer);
					}
				}
				if (QueryAccountPlayer(userId) == null)
				{
					playerS accountPlayer = new playerS();
					accountPlayer.UserId = userId;
					accountPlayer.ConnectionState = 1;
					lock (PlayersTemp)
					{
						PlayersTemp.Add(userId, accountPlayer);
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "World.RegisterLoggedInPlayer(id)    错误" + ex.Message);
				return false;
			}
		}

		// wrapper tương thích cho caller legacy đăng ký đăng nhập.
		public static bool 登录玩家(string accountUserId)
		{
			return RegisterLoggedInPlayer(accountUserId);
		}

		// Đồng bộ trạng thái tài khoản bị khóa từ cơ sở dữ liệu.
		// Nghiệp vụ: tải lại trạng thái tài khoản bị cấm.
		// Nghiệp vụ: nạp lại danh sách tài khoản bị khóa từ nguồn dữ liệu quản trị.
		public static void RefreshBannedAccounts()
		{
			RxjhClass.SetUserIdZT();
		}

		// wrapper tương thích cho caller legacy đồng bộ tài khoản bị khóa.
		public static void 查询封号()
		{
			RefreshBannedAccounts();
		}

		// Xóa tài khoản khỏi trạng thái online khi kết thúc phiên.
		// Nghiệp vụ: đăng xuất và giải phóng phiên người chơi.
		// Nghiệp vụ: xử lý đăng xuất và giải phóng trạng thái nhân vật.
		// Đăng xuất người chơi khỏi bảng phiên LoginServer và giải phóng trạng thái liên quan.
		public static void LogoutPlayer(string userId)
		{
			if (QueryPlayer(userId) != null)
			{
				RxjhClass.SetUserIdONLINE(userId);
				lock (Players)
				{
					Players.Remove(userId);
				}
			}
		}

		// wrapper tương thích cho caller legacy đăng xuất.
		// Chinese wrapper tương thích cho thao tác đăng xuất người chơi.
		public static void 登出玩家(string accountUserId)
		{
			LogoutPlayer(accountUserId);
		}

		// Tra cứu bản ghi người chơi đang được LoginServer quản lý.
		// Nghiệp vụ: tra cứu phiên người chơi theo user ID.
		// Nghiệp vụ: tìm phiên nhân vật đang hoạt động theo mã người dùng.
		public static playerS QueryPlayer(string userId)
		{
			lock (Players)
			{
				if (Players.TryGetValue(userId, out var playerSession))
				{
					return playerSession;
				}
			}
			return null;
		}

		// Tra cứu người chơi trong bảng tài khoản tạm của LoginServer.
		// Nghiệp vụ: tra cứu nhân vật thuộc tài khoản đang đăng nhập.
		// Nghiệp vụ: tìm nhân vật theo bảng phiên tài khoản LoginServer.
		public static playerS QueryAccountPlayer(string userId)
		{
			lock (PlayersTemp)
			{
				if (PlayersTemp.TryGetValue(userId, out var playerSession))
				{
					return playerSession;
				}
			}
			return null;
		}

		// Thử yêu cầu ngắt phiên người chơi khỏi server đang phục vụ.
		// Nghiệp vụ: thử ngắt phiên người chơi theo user ID.
		// Nghiệp vụ: yêu cầu ngắt phiên nhân vật nếu người chơi đang trực tuyến.
		public static bool TryKickPlayer(string userId)
		{
			lock (Players)
			{
				foreach (playerS playerSession in (IEnumerable<playerS>)Players.Values)
				{
					if (RxjhClass.IsEquals(playerSession.UserId, userId) && playerSession.ConnectionState == 0)
					{
						KickPlayerOnServer(playerSession.ServerId, playerSession.WorldId);
						if (string.Empty != userId)
						{
							Players.Remove(userId);
						}
						return true;
					}
				}
			}
			return false;
		}

		// wrapper tương thích cho caller legacy kiểm tra kick.
		public static bool 查询踢出玩家(string playerUserId)
		{
			return TryKickPlayer(playerUserId);
		}

		// Đánh dấu người chơi cần bị kick khỏi phiên LoginServer hiện tại.
		private static bool MarkLoginKickPlayerCore(string userId)
		{
			foreach (playerS playerSession in (IEnumerable<playerS>)Players.Values)
			{
				if (RxjhClass.IsEquals(playerSession.UserId, userId))
				{
					playerSession.LoginOut = true;
					return true;
				}
			}
			return false;
		}

		// wrapper tương thích cho caller legacy đánh dấu kick LoginServer.
		public static bool LOGIN踢出玩家(string userId)
		{
			return MarkLoginKickPlayerCore(userId);
		}

		// Đánh dấu tài khoản bị kick để chặn đăng nhập đồng thời.
		// Nghiệp vụ: đánh dấu phiên cần bị kick trong quy trình đăng nhập.
		public static bool MarkLoginKickPlayer(string userId)
		{
			return MarkLoginKickPlayerCore(userId);
		}

		// Đếm số người chơi đang online trên một game server cụ thể.
		// Nghiệp vụ: đếm số người chơi online trên server chỉ định.
		public static int CountOnlinePlayers(string serverId)
		{
			int onlineCount = 0;
			foreach (playerS serverPlayer in Players.Values)
			{
					if (serverPlayer.ServerId == serverId)
				{
					onlineCount++;
				}
			}
			return onlineCount;
		}

		// wrapper tương thích cho caller legacy đếm người chơi online.
		public static int 在线人数(string gameServerId)
		{
			return CountOnlinePlayers(gameServerId);
		}

		// Đóng kết nối LoginServer tới một game server cụ thể.
		// Nghiệp vụ: ngắt và dọn toàn bộ phiên của game server.
		// Đóng trạng thái kết nối của một game server và xử lý các phiên phụ thuộc.
		public static void DisconnectServer(string serverId)
		{
			try
			{
				if (Players == null)
				{
					return;
				}
				ArrayList disconnectedPlayers = new ArrayList();
				foreach (playerS playerSession in (IEnumerable<playerS>)Players.Values)
				{
					if (RxjhClass.IsEquals(playerSession.ServerId, serverId))
					{
						disconnectedPlayers.Add(playerSession);
					}
				}
				foreach (playerS disconnectedPlayer in disconnectedPlayers)
				{
					RxjhClass.SetUserIdONLINE(disconnectedPlayer.UserId);
					if (disconnectedPlayer.SessionActivityTimer != null)
					{
						disconnectedPlayer.SessionActivityTimer.Dispose();
					}
					Players.Remove(disconnectedPlayer.UserId);
				}
			}
			catch
			{
			}
		}

		// wrapper tương thích cho caller legacy ngắt game server.
		// Chinese wrapper tương thích cho thao tác ngắt kết nối game server.
		public static void 服务器断开(string gameServerId)
		{
			DisconnectServer(gameServerId);
		}

		// wrapper tương thích cho caller legacy tra cứu game server.
		public static SockClient 查询服务器(string gameServerId)
		{
			return QueryServer(gameServerId);
		}

		// Tra cứu kết nối game server theo mã server.
		// Nghiệp vụ: tra cứu socket game server theo server ID.
		public static SockClient QueryServer(string serverId)
		{
			foreach (SockClient value in ServerLst.Values)
			{
				if (RxjhClass.IsEquals(value.ServerId, serverId))
				{
					return value;
				}
			}
			return null;
		}

		// wrapper tương thích cho caller legacy tra cứu người chơi.
		public static playerS 查询玩家(string playerUserId)
		{
			return QueryPlayer(playerUserId);
		}

		// wrapper tương thích cho caller legacy tra cứu tài khoản.
		public static playerS 查询账号总表(string accountUserId)
		{
			return QueryAccountPlayer(accountUserId);
		}

		// Gửi yêu cầu kick theo user ID tới các line server đang kết nối.
		// Nghiệp vụ: kick người chơi theo user ID trên LoginServer.
		public static void KickPlayerByUserId(string userId)
		{
			try
			{
				foreach (SockClient serverClient in ServerLst.Values)
				{
					serverClient.SendText("用户踢出ID|" + userId);
				}
			}
			catch (Exception)
			{
			}
		}

		// Gửi yêu cầu kick người chơi tới đúng game server đang giữ phiên.
		// Nghiệp vụ: kick người chơi khỏi một game server cụ thể.
		public static void KickPlayerOnServer(string serverId, string userId)
		{
			try
			{
				if (userId == null || userId == "" || serverId == null)
				{
					return;
				}
				foreach (SockClient serverClient in ServerLst.Values)
				{
					if (RxjhClass.IsEquals(serverClient.ServerId, serverId))
					{
						serverClient.SendText("用户踢出|" + userId);
						break;
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// wrapper tương thích cho caller legacy kick theo user ID ngoài line.
		public static void 踢出非本线ID(string uid)
		{
			KickPlayerByUserId(uid);
		}

		// wrapper tương thích cho caller legacy kick theo server và người dùng.
		public static void 服务器踢出ID(string gameServerId, string playerUserId)
		{
			KickPlayerOnServer(gameServerId, playerUserId);
		}

		// Gửi trạng thái hạn chế của người chơi tới game server đang phục vụ.
		// Nghiệp vụ: thêm người chơi vào danh sách hạn chế theo server/world.
		public static void AddRestrictedUser(string serverId, string worldId, int type, int value)
		{
			try
			{
				if (worldId == null || worldId == "" || !(serverId != string.Empty))
				{
					return;
				}
				foreach (SockClient recheckedPlayer in ServerLst.Values)
				{
					if (RxjhClass.IsEquals(recheckedPlayer.ServerId, serverId))
					{
						recheckedPlayer.SendText("限制用户|" + worldId + "|" + type + "|" + value);
						break;
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Đối chiếu lại các phiên đăng nhập sau khi game server kết nối lại.
		// Nghiệp vụ: đối chiếu lại trạng thái đăng nhập nhận từ game server.
		public static void RecheckUserLogins(string serverId, Dictionary<string, playerS> players)
		{
			try
			{
				new Dictionary<string, playerS>();
				Dictionary<string, playerS> stalePlayers = new Dictionary<string, playerS>();
				new Dictionary<string, playerS>();
				List<playerS> duplicatePlayers = new List<playerS>();
				foreach (playerS recheckedPlayer in players.Values)
				{
					string sqlCommand = "UPDATE   TBL_ACCOUNT   SET   FLD_ONLINE=1   where   FLD_ID='" + recheckedPlayer.UserId + "'";
					DBA.ExeSqlCommand(sqlCommand);
					playerS existingPlayer;
					if (!World.Players.ContainsKey(recheckedPlayer.UserId))
					{
						lock (World.Players)
						{
							World.Players.Add(recheckedPlayer.UserId, recheckedPlayer);
						}
					}
			else if (World.Players.TryGetValue(recheckedPlayer.UserId, out existingPlayer) && !(existingPlayer.UserIp == "127.0.0.1") && !(recheckedPlayer.UserIp == "127.0.0.1") && !(existingPlayer.UserIp == Hasher.GetIP()) && !(recheckedPlayer.UserIp == Hasher.GetIP()) && !(existingPlayer.UserId == "") && !(recheckedPlayer.UserId == "") && existingPlayer.ServerId != recheckedPlayer.ServerId)
					{
						if (existingPlayer.UserId != "")
						{
							duplicatePlayers.Add(existingPlayer);
						}
						if (recheckedPlayer.UserId != "")
						{
							duplicatePlayers.Add(recheckedPlayer);
						}
						Form1.WriteLine(6, "同进在线  ID：[" + existingPlayer.UserId + "]  IP:[" + existingPlayer.UserIp + "]  ServerID:[" + existingPlayer.ServerId + "]  和  [" + recheckedPlayer.UserId + "]  IP:[" + recheckedPlayer.UserIp + "]  ServerID:[" + recheckedPlayer.ServerId + "]");
					}
				}
				lock (World.Players)
				{
					foreach (playerS registeredPlayer in World.Players.Values)
					{
					if (registeredPlayer.ServerId == serverId && !players.ContainsKey(registeredPlayer.UserId) && registeredPlayer.ConnectionState == 0)
						{
							stalePlayers.Add(registeredPlayer.UserId, registeredPlayer);
						}
					}
				}
				foreach (playerS stalePlayer in stalePlayers.Values)
				{
					lock (World.Players)
					{
						World.Players.Remove(stalePlayer.UserId);
					}
				}
				foreach (playerS duplicatePlayer in duplicatePlayers)
				{
						KickPlayerOnServer(duplicatePlayer.ServerId, duplicatePlayer.WorldId);
				}
			}
			catch (Exception)
			{
			}
		}

		// wrapper tương thích cho caller legacy thêm người dùng bị hạn chế.
		public static void 加入限制用户(string serverId, string worldId, int restrictionType, int restrictionValue)
		{
			AddRestrictedUser(serverId, worldId, restrictionType, restrictionValue);
		}

		// wrapper tương thích cho caller legacy kiểm tra lại phiên đăng nhập.
		public static void 复查用户登陆(string gameServerId, Dictionary<string, playerS> players)
		{
			RecheckUserLogins(gameServerId, players);
		}

		// Đồng bộ cờ offline tài khoản sau khi kết thúc phiên.
		// Nghiệp vụ: cập nhật cờ offline tài khoản sau khi logout.
		public static void UpdateAccountOfflineFlag(string userId)
		{
			LogoutPlayer(userId);
		}
	}
}
