using System;
using System.Timers;

namespace loginServer
{
	public class KillClass
	{
		public Timer npcyd = new Timer(300000.0);

		// Nghiệp vụ: timer kiểm soát thời điểm kết thúc phiên chờ kick.
		public Timer ExpirationTimer { get => npcyd; set => npcyd = value; }

		public DateTime time;

		// Nghiệp vụ: thời điểm hết hạn của phiên đang bị theo dõi.
		public DateTime ExpirationTime { get => time; set => time = value; }

		private string userId;

		private int _conn;

		private int _move;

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

		public int conn
		{
			get
			{
				return _conn;
			}
			set
			{
				_conn = value;
			}
		}

		public int move
		{
			get
			{
				return _move;
			}
			set
			{
				_move = value;
			}
		}

		// Nghiệp vụ: số lần kết nối lỗi của địa chỉ đang bị theo dõi.
		public int ConnectionAttemptCount { get => conn; set => conn = value; }
		// Nghiệp vụ: số lần yêu cầu di chuyển/chuyển line trong thời gian chờ.
		public int MovementAttemptCount { get => move; set => move = value; }

		public KillClass()
		{
			time = DateTime.Now.AddMinutes(5.0);
			npcyd.Elapsed += HandleExpiration;
			npcyd.Enabled = true;
		}

		// Kết thúc phiên chờ kick và giải phóng timer của LoginServer.
		public void HandleExpiration(object source, ElapsedEventArgs e)
		{
			lock (World.KillList)
			{
				World.KillList.Remove(UserId);
			}
			npcyd.Close();
			npcyd.Dispose();
		}

		// wrapper tương thích cho callback timer legacy.
		public void 时间结束事件(object timerSource, ElapsedEventArgs timerEvent) => HandleExpiration(timerSource, timerEvent);
	}
}
