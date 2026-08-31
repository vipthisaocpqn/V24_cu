using System;
using System.Threading;
using System.Timers;
using loginServer.DbClss;

namespace loginServer
{
	public class playerS
	{
		private System.Timers.Timer sessionActivityTimer = new System.Timers.Timer(600000.0);

		private System.Timers.Timer serverSwitchTimer = new System.Timers.Timer(15000.0);

		// wrapper tương thích cho timer hoạt động phiên legacy.
		public System.Timers.Timer npcyd { get => sessionActivityTimer; set => sessionActivityTimer = value; }
		// wrapper tương thích cho timer chuyển line legacy.
		public System.Timers.Timer 换线timer { get => serverSwitchTimer; set => serverSwitchTimer = value; }

		// Quản lý timer timeout cho quy trình hand-off chuyển line của LoginServer.
		public System.Timers.Timer ServerSwitchTimer { get => serverSwitchTimer; set => serverSwitchTimer = value; }
		// Nghiệp vụ: quản lý timer theo dõi thời gian hoạt động của phiên đăng nhập.
		public System.Timers.Timer SessionActivityTimer { get => sessionActivityTimer; set => sessionActivityTimer = value; }

		private string boundAccount = string.Empty;

		public DateTime time;

		private string userId;

		private int originalServerIndex;

		private string originalServerIp;

		private string originalServerPort;

		private int originalServerId;

		private string silverSquareServerIp;

		private string silverSquareServerPort;

		private string userName;

		private bool isLoggedOut;

		private string offlineTraining;

		private int serverSwitchState;

		private string userIpValue;

		private string serverIdValue;

		private string worldIdValue;

		private string goldTalismanState;

		private string professionState;

		private int connectionCountValue;

		private bool skillStuckState;

		private Thread magicMonsterAttackThreadState;

		private ParameterizedThreadStart magicMonsterAttackStarterState;

		private Thread magicMonsterAttackVariant1ThreadState;

		private ParameterizedThreadStart magicMonsterAttackVariant1StarterState;

		private Thread magicMonsterAttackVariant2ThreadState;

		private ParameterizedThreadStart magicMonsterAttackVariant2StarterState;

		private Thread magicMonsterAttackVariant3ThreadState;

		private ParameterizedThreadStart magicMonsterAttackVariant3StarterState;

		private Thread magicMonsterAttackVariant4ThreadState;

		private ParameterizedThreadStart magicMonsterAttackVariant4StarterState;

		private Thread physicalMonsterAttackThread;

		private ParameterizedThreadStart physicalMonsterAttackStarter;

		private Thread magicPlayerAttackThreadState;

		private ParameterizedThreadStart magicPlayerAttackStarterState;

		private Thread physicalPlayerAttackThread;

		private ParameterizedThreadStart physicalPlayerAttackStarter;

		private Thread physicalMonsterAttackVariant1ThreadState;

		private ParameterizedThreadStart physicalMonsterAttackVariant1StarterState;

		// Nghiệp vụ: lưu cờ packet dùng trong quy trình hand-off chuyển server.
		private int packetServerSwitchFlag;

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

		// wrapper tương thích: chỉ số server gốc dùng trong hand-off.
		public int 原服务器序号
		{
			get
			{
				return OriginalServerIndex;
			}
			set
			{
				OriginalServerIndex = value;
			}
		}

		// wrapper tương thích: địa chỉ IP server gốc của phiên.
		public string 原服务器IP
		{
			get
			{
				return OriginalServerIp;
			}
			set
			{
				OriginalServerIp = value;
			}
		}

		// wrapper tương thích cho cờ packet hand-off legacy.
		public int 封包换线
		{
			get
			{
				return PacketServerSwitchFlag;
			}
			set
			{
				PacketServerSwitchFlag = value;
			}
		}

		// wrapper tương thích: cổng server gốc dùng khi chuyển tuyến.
		public string 原服务器端口
		{
			get
			{
				return OriginalServerPort;
			}
			set
			{
				OriginalServerPort = value;
			}
		}

		// wrapper tương thích: định danh server gốc trong session.
		public int 原服务器ID
		{
			get
			{
				return OriginalServerId;
			}
			set
			{
				OriginalServerId = value;
			}
		}

		// wrapper tương thích: địa chỉ IP server quảng trường ngân phiếu.
		public string 银币广场服务器IP
		{
			get
			{
				return SilverSquareServerIp;
			}
			set
			{
				SilverSquareServerIp = value;
			}
		}

		// wrapper tương thích: cổng server quảng trường ngân phiếu.
		public string 银币广场服务器端口
		{
			get
			{
				return SilverSquareServerPort;
			}
			set
			{
				SilverSquareServerPort = value;
			}
		}

		// wrapper tương thích: tên người dùng legacy, ánh xạ sang UserName.
		public string UserNmae
		{
			get
			{
				return userName;
			}
			set
			{
				userName = value;
			}
		}

		// wrapper tương thích: cờ phiên đã đăng xuất.
		public bool LoginOut
		{
			get
			{
				return isLoggedOut;
			}
			set
			{
				isLoggedOut = value;
			}
		}

		// Nghiệp vụ: English aliases cho state phiên, giữ field legacy làm backing state.
		// Nghiệp vụ: trạng thái packet yêu cầu chuyển server của phiên người chơi.
		public int PacketServerSwitch { get => packetServerSwitchFlag; set => packetServerSwitchFlag = value; }
		// Nghiệp vụ: tên nhân vật/tài khoản dùng trong các bước hand-off.
		public string UserName { get => userName; set => userName = value; }
		// Nghiệp vụ: định danh tài khoản dùng xuyên suốt phiên LoginServer.
		public string AccountId { get => userId; set => userId = value; }
		// Nghiệp vụ: thời điểm bắt đầu phiên để tính timeout hoạt động.
		public DateTime SessionStartTime { get => time; set => time = value; }
		// Nghiệp vụ: xác định phiên đã đăng xuất hoặc đóng hay chưa.
		public bool IsLoggedOut { get => isLoggedOut; set => isLoggedOut = value; }
		// Nghiệp vụ: trạng thái luyện công offline của người chơi.
		public string OfflineTraining { get => offlineTraining; set => offlineTraining = value; }
		// Nghiệp vụ: cờ phiên đang thực hiện chuyển server.
		public int IsServerSwitching { get => serverSwitchState; set => serverSwitchState = value; }
		// Nghiệp vụ: địa chỉ IP dùng để kiểm tra và theo dõi phiên.
		public string PlayerIp { get => UserIp; set => UserIp = value; }
		// Nghiệp vụ: mã server hiện tại của người chơi.
		public string ServerId { get => ServerID; set => ServerID = value; }
		// Nghiệp vụ: mã world hiện tại của người chơi.
		public string WorldId { get => WorldID; set => WorldID = value; }
		// Nghiệp vụ: định danh server hiện tại trong quá trình hand-off.
		public string CurrentServerIdentifier { get => ServerID; set => ServerID = value; }
		// Nghiệp vụ: định danh world hiện tại trao đổi giữa LoginServer và GS.
		public string CurrentWorldIdentifier { get => WorldID; set => WorldID = value; }
		// Nghiệp vụ: trạng thái bùa vàng được đồng bộ trong phiên.
		public string GoldTalisman { get => goldTalismanState; set => goldTalismanState = value; }
		// Nghiệp vụ: nghề nghiệp nhân vật dùng khi chọn và chuyển server.
		public string Profession { get => professionState; set => professionState = value; }
		// Nghiệp vụ: trạng thái kết nối hiện tại của phiên người chơi.
		public int ConnectionState { get => conn; set => conn = value; }
		// Nghiệp vụ: lưu trạng thái luyện công offline của phiên.
		public string OfflineTrainingState { get => offlineTraining; set => offlineTraining = value; }
		// Nghiệp vụ: lưu cờ phiên đang chuyển line/server.
		public int ServerSwitchingState { get => serverSwitchState; set => serverSwitchState = value; }
		// Nghiệp vụ: lưu trạng thái bùa vàng của nhân vật.
		public string GoldTalismanState { get => goldTalismanState; set => goldTalismanState = value; }
		// Nghiệp vụ: lưu nghề nghiệp dùng trong xác thực phiên.
		public string CharacterProfession { get => professionState; set => professionState = value; }
		// Nghiệp vụ: lưu cờ nhân vật bị kẹt thao tác kỹ năng.
		public bool IsSkillStuck { get => skillStuckState; set => skillStuckState = value; }
		// Nghiệp vụ: quản lý worker phép biến thể số một khi xử lý quái.
		public Thread MagicMonsterAttackVariant1Thread { get => magicMonsterAttackVariant1ThreadState; set => magicMonsterAttackVariant1ThreadState = value; }
		// Nghiệp vụ: quản lý callback phép biến thể số một khi xử lý quái.
		public ParameterizedThreadStart MagicMonsterAttackVariant1Starter { get => magicMonsterAttackVariant1StarterState; set => magicMonsterAttackVariant1StarterState = value; }
		// Nghiệp vụ: quản lý worker phép biến thể số hai khi xử lý quái.
		public Thread MagicMonsterAttackVariant2Thread { get => magicMonsterAttackVariant2ThreadState; set => magicMonsterAttackVariant2ThreadState = value; }
		// Nghiệp vụ: quản lý callback phép biến thể số hai khi xử lý quái.
		public ParameterizedThreadStart MagicMonsterAttackVariant2Starter { get => magicMonsterAttackVariant2StarterState; set => magicMonsterAttackVariant2StarterState = value; }
		// Nghiệp vụ: quản lý worker phép biến thể số ba khi xử lý quái.
		public Thread MagicMonsterAttackVariant3Thread { get => magicMonsterAttackVariant3ThreadState; set => magicMonsterAttackVariant3ThreadState = value; }
		// Nghiệp vụ: quản lý callback phép biến thể số ba khi xử lý quái.
		public ParameterizedThreadStart MagicMonsterAttackVariant3Starter { get => magicMonsterAttackVariant3StarterState; set => magicMonsterAttackVariant3StarterState = value; }


		// wrapper tương thích cho tài khoản liên kết phiên legacy.
		// wrapper tương thích: tài khoản liên kết của nhân vật.
		public string 绑定账号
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

		// wrapper tương thích cho trạng thái luyện công offline legacy.
		// wrapper tương thích: trạng thái luyện công ngoại tuyến.
		public string 离线挂机
		{
			get
			{
				return OfflineMode;
			}
			set
			{
				OfflineMode = value;
			}
		}

		// wrapper tương thích cho cờ hand-off chuyển server legacy.
		// wrapper tương thích: cờ phiên đang chuyển server.
		public int 换线中
		{
			get
			{
				return ServerSwitchState;
			}
			set
			{
				ServerSwitchState = value;
			}
		}

		public string UserIp
		{
			get
			{
				return userIpValue;
			}
			set
			{
				userIpValue = value;
			}
		}

		public string ServerID
		{
			get
			{
				return serverIdValue;
			}
			set
			{
				serverIdValue = value;
			}
		}

		public string WorldID
		{
			get
			{
				return worldIdValue;
			}
			set
			{
				worldIdValue = value;
			}
		}

		// wrapper tương thích: trạng thái kim phù của phiên.
		public string 金符
		{
			get
			{
				return GoldTalisman;
			}
			set
			{
				GoldTalisman = value;
			}
		}

		// wrapper tương thích: nghề nghiệp nhân vật trong session.
		public string 职业
		{
			get
			{
				return Profession;
			}
			set
			{
				Profession = value;
			}
		}

		public int conn
		{
			get
			{
				return connectionCountValue;
			}
			set
			{
				connectionCountValue = value;
			}
		}

		// Cung cấp thời lượng phiên hiện tại để kiểm tra trạng thái kết nối.
		public TimeSpan OnlineTime => GetSessionElapsedTime();

		// wrapper tương thích cho thuộc tính thời lượng phiên legacy.
		public TimeSpan 在线时间 => OnlineTime;

		// wrapper tương thích cho trạng thái khóa thực thi kỹ năng legacy.
		public bool 是否卡技能
		{
			get
			{
				return SkillExecutionBlocked;
			}
			set
			{
				SkillExecutionBlocked = value;
			}
		}

		// wrapper tương thích cho worker tấn công phép quái vật legacy.
		public Thread 魔法攻击怪物
		{
			get
			{
				return MagicMonsterAttackThread;
			}
			set
			{
				MagicMonsterAttackThread = value;
			}
		}

		// wrapper tương thích cho callback khởi động tấn công phép quái vật legacy.
		public ParameterizedThreadStart 启动魔法攻击怪物
		{
			get
			{
				return StartMagicMonsterAttack;
			}
			set
			{
				StartMagicMonsterAttack = value;
			}
		}

		// wrapper tương thích cho worker tấn công phép quái vật biến thể một legacy.
		public Thread 魔法攻击怪物1
		{
			get
			{
				return magicMonsterAttackVariant1ThreadState;
			}
			set
			{
				magicMonsterAttackVariant1ThreadState = value;
			}
		}

		// wrapper tương thích cho callback khởi động phép quái vật biến thể một legacy.
		public ParameterizedThreadStart 启动魔法攻击怪物1
		{
			get
			{
				return magicMonsterAttackVariant1StarterState;
			}
			set
			{
				magicMonsterAttackVariant1StarterState = value;
			}
		}

		// wrapper tương thích cho worker tấn công phép quái vật biến thể hai legacy.
		public Thread 魔法攻击怪物2
		{
			get
			{
				return magicMonsterAttackVariant2ThreadState;
			}
			set
			{
				magicMonsterAttackVariant2ThreadState = value;
			}
		}

		// wrapper tương thích cho callback khởi động phép quái vật biến thể hai legacy.
		public ParameterizedThreadStart 启动魔法攻击怪物2
		{
			get
			{
				return magicMonsterAttackVariant2StarterState;
			}
			set
			{
				magicMonsterAttackVariant2StarterState = value;
			}
		}

		// wrapper tương thích cho worker tấn công phép quái vật biến thể ba legacy.
		public Thread 魔法攻击怪物3
		{
			get
			{
				return magicMonsterAttackVariant3ThreadState;
			}
			set
			{
				magicMonsterAttackVariant3ThreadState = value;
			}
		}

		// wrapper tương thích cho callback khởi động phép quái vật biến thể ba legacy.
		public ParameterizedThreadStart 启动魔法攻击怪物3
		{
			get
			{
				return magicMonsterAttackVariant3StarterState;
			}
			set
			{
				magicMonsterAttackVariant3StarterState = value;
			}
		}

		// wrapper tương thích cho worker tấn công phép quái vật biến thể bốn legacy.
		public Thread 魔法攻击怪物4
		{
			get
			{
				return magicMonsterAttackVariant4ThreadState;
			}
			set
			{
				magicMonsterAttackVariant4ThreadState = value;
			}
		}

		// wrapper tương thích cho callback khởi động phép quái vật biến thể bốn legacy.
		public ParameterizedThreadStart 启动魔法攻击怪物4
		{
			get
			{
				return magicMonsterAttackVariant4StarterState;
			}
			set
			{
				magicMonsterAttackVariant4StarterState = value;
			}
		}

		// wrapper tương thích cho worker tấn công vật lý quái vật legacy.
		public Thread 物理攻击怪物
		{
			get
			{
				return PhysicalMonsterAttackThread;
			}
			set
			{
				PhysicalMonsterAttackThread = value;
			}
		}

		// wrapper tương thích cho callback khởi động tấn công vật lý quái vật legacy.
		public ParameterizedThreadStart 启动物理攻击怪物
		{
			get
			{
				return StartPhysicalMonsterAttack;
			}
			set
			{
				StartPhysicalMonsterAttack = value;
			}
		}

		// wrapper tương thích cho worker tấn công phép người chơi legacy.
		public Thread 魔法攻击人物
		{
			get
			{
				return MagicPlayerAttackThread;
			}
			set
			{
				MagicPlayerAttackThread = value;
			}
		}

		// wrapper tương thích cho callback khởi động tấn công phép người chơi legacy.
		public ParameterizedThreadStart 启动魔法攻击人物
		{
			get
			{
				return StartMagicPlayerAttack;
			}
			set
			{
				StartMagicPlayerAttack = value;
			}
		}

		// wrapper tương thích cho worker tấn công vật lý người chơi legacy.
		public Thread 物理攻击人物
		{
			get
			{
				return PhysicalPlayerAttackThread;
			}
			set
			{
				PhysicalPlayerAttackThread = value;
			}
		}

		// wrapper tương thích cho callback khởi động tấn công vật lý người chơi legacy.
		public ParameterizedThreadStart 启动物理攻击人物
		{
			get
			{
				return physicalPlayerAttackStarter;
			}
			set
			{
				physicalPlayerAttackStarter = value;
			}
		}

		// wrapper tương thích cho worker tấn công vật lý quái vật biến thể legacy.
		public Thread 物理攻击怪物1
		{
			get
			{
				return physicalMonsterAttackVariant1ThreadState;
			}
			set
			{
				physicalMonsterAttackVariant1ThreadState = value;
			}
		}

		// wrapper tương thích cho callback khởi động tấn công vật lý biến thể legacy.
		public ParameterizedThreadStart 启动物理攻击怪物1
		{
			get
			{
				return physicalMonsterAttackVariant1StarterState;
			}
			set
			{
				physicalMonsterAttackVariant1StarterState = value;
			}
		}

		// Quản lý thread MagicMonsterAttackThread phục vụ luồng tự động chiến đấu LoginServer.
		public Thread MagicMonsterAttackThread { get => magicMonsterAttackThreadState; set => magicMonsterAttackThreadState = value; }

		// Quản lý thread StartMagicMonsterAttack phục vụ luồng tự động chiến đấu LoginServer.
		public ParameterizedThreadStart StartMagicMonsterAttack { get => magicMonsterAttackStarterState; set => magicMonsterAttackStarterState = value; }

		// Quản lý thread MagicMonsterAttackThread1 phục vụ luồng tự động chiến đấu LoginServer.
		public Thread MagicMonsterAttackThread1 { get => magicMonsterAttackVariant1ThreadState; set => magicMonsterAttackVariant1ThreadState = value; }

		// Quản lý thread StartMagicMonsterAttack1 phục vụ luồng tự động chiến đấu LoginServer.
		public ParameterizedThreadStart StartMagicMonsterAttack1 { get => magicMonsterAttackVariant1StarterState; set => magicMonsterAttackVariant1StarterState = value; }

		// Quản lý thread MagicMonsterAttackThread2 phục vụ luồng tự động chiến đấu LoginServer.
		public Thread MagicMonsterAttackThread2 { get => magicMonsterAttackVariant2ThreadState; set => magicMonsterAttackVariant2ThreadState = value; }

		// Quản lý thread StartMagicMonsterAttack2 phục vụ luồng tự động chiến đấu LoginServer.
		public ParameterizedThreadStart StartMagicMonsterAttack2 { get => magicMonsterAttackVariant2StarterState; set => magicMonsterAttackVariant2StarterState = value; }

		// Quản lý thread MagicMonsterAttackThread3 phục vụ luồng tự động chiến đấu LoginServer.
		public Thread MagicMonsterAttackThread3 { get => magicMonsterAttackVariant3ThreadState; set => magicMonsterAttackVariant3ThreadState = value; }

		// Quản lý thread StartMagicMonsterAttack3 phục vụ luồng tự động chiến đấu LoginServer.
		public ParameterizedThreadStart StartMagicMonsterAttack3 { get => magicMonsterAttackVariant3StarterState; set => magicMonsterAttackVariant3StarterState = value; }

		// Quản lý thread MagicMonsterAttackThread4 phục vụ luồng tự động chiến đấu LoginServer.
		public Thread MagicMonsterAttackThread4 { get => magicMonsterAttackVariant4ThreadState; set => magicMonsterAttackVariant4ThreadState = value; }

		// Quản lý thread StartMagicMonsterAttack4 phục vụ luồng tự động chiến đấu LoginServer.
		public ParameterizedThreadStart StartMagicMonsterAttack4 { get => magicMonsterAttackVariant4StarterState; set => magicMonsterAttackVariant4StarterState = value; }

		// Quản lý thread PhysicalMonsterAttackThread phục vụ luồng tự động chiến đấu LoginServer.
		public Thread PhysicalMonsterAttackThread { get => physicalMonsterAttackThread; set => physicalMonsterAttackThread = value; }

		// Quản lý thread StartPhysicalMonsterAttack phục vụ luồng tự động chiến đấu LoginServer.
		public ParameterizedThreadStart StartPhysicalMonsterAttack { get => physicalMonsterAttackStarter; set => physicalMonsterAttackStarter = value; }

		// Quản lý thread MagicPlayerAttackThread phục vụ luồng tự động chiến đấu LoginServer.
		public Thread MagicPlayerAttackThread { get => magicPlayerAttackThreadState; set => magicPlayerAttackThreadState = value; }

		// Quản lý thread StartMagicPlayerAttack phục vụ luồng tự động chiến đấu LoginServer.
		public ParameterizedThreadStart StartMagicPlayerAttack { get => magicPlayerAttackStarterState; set => magicPlayerAttackStarterState = value; }

		// Quản lý thread PhysicalPlayerAttackThread phục vụ luồng tự động chiến đấu LoginServer.
		public Thread PhysicalPlayerAttackThread { get => physicalPlayerAttackThread; set => physicalPlayerAttackThread = value; }

		// Quản lý thread StartPhysicalPlayerAttack phục vụ luồng tự động chiến đấu LoginServer.
		public ParameterizedThreadStart StartPhysicalPlayerAttack { get => physicalPlayerAttackStarter; set => physicalPlayerAttackStarter = value; }

		// Quản lý thread PhysicalMonsterAttackThread1 phục vụ luồng tự động chiến đấu LoginServer.
		public Thread PhysicalMonsterAttackThread1 { get => physicalMonsterAttackVariant1ThreadState; set => physicalMonsterAttackVariant1ThreadState = value; }

		// Quản lý thread StartPhysicalMonsterAttack1 phục vụ luồng tự động chiến đấu LoginServer.
		public ParameterizedThreadStart StartPhysicalMonsterAttack1 { get => physicalMonsterAttackVariant1StarterState; set => physicalMonsterAttackVariant1StarterState = value; }

		public playerS()
		{
			LoginOut = false;
			time = DateTime.Now;
			npcyd.Elapsed += HandleSessionTimeout;
			npcyd.Enabled = true;
		}

		// Bắt đầu trạng thái chuyển line và hẹn thời gian timeout hand-off.
		// Nghiệp vụ: bắt đầu chuyển phiên người chơi sang server game khác.
		// Nghiệp vụ: đánh dấu phiên bắt đầu chuyển line và khởi động timeout hand-off.
		// Nghiệp vụ: bắt đầu chuyển phiên người chơi sang server game khác.
		public void BeginServerSwitch()
		{
			IsServerSwitching = 1;
			ServerSwitchTimer = new System.Timers.Timer(15000.0);
			ServerSwitchTimer.Elapsed += HandleServerSwitchTimeout;
			ServerSwitchTimer.Enabled = true;
			ServerSwitchTimer.AutoReset = false;
		}

		// Hoàn tất chuyển line và dọn phiên cũ khỏi bảng LoginServer.
		// Nghiệp vụ: hoàn tất chuyển phiên sau khi server đích xác nhận.
		// Nghiệp vụ: hoàn tất hand-off và trả phiên về trạng thái hoạt động bình thường.
		// Nghiệp vụ: hoàn tất bàn giao phiên sau khi server đích xác nhận.
		public void CompleteServerSwitch()
		{
			IsServerSwitching = 0;
			if (RxjhClass.IsEquals(WorldId, "0"))
			{
				RxjhClass.SetUserIdONLINE(AccountId);
				lock (World.Players)
				{
					World.Players.Remove(AccountId);
				}
			}
			if (ServerSwitchTimer != null)
			{
				ServerSwitchTimer.Enabled = false;
				ServerSwitchTimer.Close();
				ServerSwitchTimer.Dispose();
				ServerSwitchTimer = null;
			}
		}

		// Dọn phiên LoginServer khi timer hoạt động của người chơi hết hạn.
		// Nghiệp vụ: xử lý timeout của phiên người chơi đang đăng nhập.
		// Nghiệp vụ: xử lý timeout phiên đăng nhập và giải phóng trạng thái chờ.
		// Nghiệp vụ: xử lý hết hạn phiên và giải phóng trạng thái đăng nhập.
		public void HandleSessionTimeout(object source, ElapsedEventArgs e)
		{
			if (ConnectionState == 1)
			{
				RxjhClass.SetUserIdONLINE(AccountId);
				World.Players.Remove(AccountId);
			}
			npcyd.Close();
			npcyd.Dispose();
		}

		// Dọn phiên chuyển line khi hand-off không hoàn tất đúng hạn.
		// Nghiệp vụ: xử lý timeout khi chuyển người chơi giữa các line.
		// Nghiệp vụ: xử lý timeout chuyển line và khôi phục trạng thái phiên.
		// Nghiệp vụ: xử lý timeout khi chuyển phiên giữa các game server.
		public void HandleServerSwitchTimeout(object source, ElapsedEventArgs e)
		{
			if (IsServerSwitching == 1)
			{
				RxjhClass.SetUserIdONLINE(AccountId);
				lock (World.Players)
				{
					World.Players.Remove(AccountId);
				}
			}
			if (ServerSwitchTimer != null)
			{
				ServerSwitchTimer.Enabled = false;
				ServerSwitchTimer.Close();
				ServerSwitchTimer.Dispose();
				ServerSwitchTimer = null;
			}
		}

		// Theo dõi trạng thái khóa kỹ năng để điều phối thread chiến đấu tự động.
		public bool SkillExecutionBlocked { get => skillStuckState; set => skillStuckState = value; }

		// Nghiệp vụ: lưu số thứ tự server nguồn trong quy trình chuyển line.
		public int OriginalServerIndex { get => originalServerIndex; set => originalServerIndex = value; }
		// Nghiệp vụ: lưu địa chỉ IP server nguồn để hoàn tất hand-off.
		public string OriginalServerIp { get => originalServerIp; set => originalServerIp = value; }
		// Nghiệp vụ: lưu cổng kết nối của server nguồn.
		public string OriginalServerPort { get => originalServerPort; set => originalServerPort = value; }
		// Nghiệp vụ: lưu ID server nguồn trong phiên đăng nhập.
		public int OriginalServerId { get => originalServerId; set => originalServerId = value; }
		// Nghiệp vụ: lưu IP quảng trường bạc được dùng khi chuyển server.
		public string SilverSquareServerIp { get => silverSquareServerIp; set => silverSquareServerIp = value; }
		// Nghiệp vụ: lưu cổng quảng trường bạc trong phiên hand-off.
		public string SilverSquareServerPort { get => silverSquareServerPort; set => silverSquareServerPort = value; }
		// Nghiệp vụ: liên kết tài khoản gốc với nhân vật đang hand-off.
		public string BoundAccount { get => boundAccount; set => boundAccount = value; }
		// Nghiệp vụ: lưu trạng thái treo máy/offline của phiên người chơi.
		public string OfflineMode { get => offlineTraining; set => offlineTraining = value; }
		// Nghiệp vụ: lưu trạng thái đang chuyển server của phiên hand-off.
		public int ServerSwitchState { get => serverSwitchState; set => serverSwitchState = value; }
		// Nghiệp vụ: lưu cờ packet chuyển server theo hợp đồng giao tiếp hiện hữu.
		public int PacketServerSwitchFlag { get => packetServerSwitchFlag; set => packetServerSwitchFlag = value; }

		// wrapper tương thích cho caller legacy bắt đầu chuyển line.
		// wrapper tương thích cho API bắt đầu chuyển line legacy.
		// wrapper tương thích: bắt đầu quy trình chuyển server của phiên.
		public void 换线() { BeginServerSwitch(); }

		// wrapper tương thích cho caller legacy hoàn tất chuyển line.
		// wrapper tương thích cho API hoàn tất chuyển line legacy.
		// wrapper tương thích: hoàn tất quy trình chuyển server của phiên.
		public void 换线完成() { CompleteServerSwitch(); }

		// wrapper tương thích cho callback timer legacy hết hạn.
		// wrapper tương thích cho callback timeout phiên legacy.
		// wrapper tương thích: xử lý hết hạn timer của phiên đăng nhập.
		public void 时间结束事件(object timerSource, ElapsedEventArgs timerEvent) { HandleSessionTimeout(timerSource, timerEvent); }

		// wrapper tương thích cho callback timeout chuyển line legacy.
		// wrapper tương thích cho callback timeout chuyển line legacy.
		// wrapper tương thích: xử lý hết hạn timer chuyển server.
		public void 换线时间结束事件(object timerSource, ElapsedEventArgs timerEvent) { HandleServerSwitchTimeout(timerSource, timerEvent); }

		// Tính khoảng thời gian phiên đăng nhập đã tồn tại để xử lý timeout.
		private TimeSpan GetSessionElapsedTime()
		{
			return DateTime.Now.Subtract(time);
		}
	}
}
