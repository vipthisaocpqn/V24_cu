namespace loginServer
{
	public class SevConnClass
	{
		private SockClient _Server;

		private string userId;

		private string _UserIp;

		private string _ServerID;

		private string _WorldID;

		// Trạng thái tài khoản liên kết khi chuyển phiên giữa các line.
		private string boundAccount;

		// Trạng thái nhân vật đang offline hoặc treo máy.
		private string offlineTraining;

		// Nghiệp vụ: liên kết phiên state với socket GS đang phục vụ.
		public SockClient Server
		{
			get
			{
				return _Server;
			}
			set
			{
				_Server = value;
			}
		}

		// Nghiệp vụ: lưu định danh tài khoản/nhân vật của phiên liên server.
		public string UserId
		{
			get
			{
				return userId;
			}
			set
			{
				userId = value;
			}
		}

		// Nghiệp vụ: lưu địa chỉ IP của phiên kết nối game server.
		public string UserIp
		{
			get
			{
				return _UserIp;
			}
			set
			{
				_UserIp = value;
			}
		}

		// Nghiệp vụ: lưu mã game server sở hữu phiên kết nối.
		public string ServerID
		{
			get
			{
				return _ServerID;
			}
			set
			{
				_ServerID = value;
			}
		}

		// Nghiệp vụ: lưu mã world để định tuyến phiên người chơi.
		public string WorldID
		{
			get
			{
				return _WorldID;
			}
			set
			{
				_WorldID = value;
			}
		}

		// wrapper tương thích cho tài khoản liên kết legacy.
		public string 绑定帐号
		{
			get
			{
				return BoundAccount;
			}
			set
			{
				BoundAccount = value;
			}
		}

		// wrapper tương thích cho trạng thái offline/treo máy legacy.
		public string 离线挂机
		{
			get
			{
				return OfflineTraining;
			}
			set
			{
				OfflineTraining = value;
			}
		}

		// Nghiệp vụ: truy cập socket server bằng tên English canonical.
		public SockClient ServerConnection { get => Server; set => Server = value; }
		// Nghiệp vụ: định danh tài khoản trong kết nối liên server.
		public string UserIdentifier { get => UserId; set => UserId = value; }
		// Nghiệp vụ: địa chỉ IP của kết nối đang quản lý.
		public string ConnectionIp { get => UserIp; set => UserIp = value; }
		// Nghiệp vụ: mã server game đang phục vụ phiên.
		public string ServerIdentifier { get => ServerID; set => ServerID = value; }
		// Nghiệp vụ: mã world dùng để định tuyến phiên người chơi.
		public string WorldIdentifier { get => WorldID; set => WorldID = value; }
		// Nghiệp vụ: tài khoản liên kết khi chuyển phiên giữa các line.
		public string BoundAccount { get => boundAccount; set => boundAccount = value; }
		// Nghiệp vụ: trạng thái nhân vật đang offline hoặc treo máy.
		public string OfflineTraining { get => offlineTraining; set => offlineTraining = value; }
	}
}
