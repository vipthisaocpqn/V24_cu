using System;

namespace loginServer
{
	public class RunMoreClass
	{
		private string _PID;

		private int _Number;

		private DateTime _time;

		public string PID
		{
			get
			{
				return _PID;
			}
			set
			{
				_PID = value;
			}
		}

		public int Number
		{
			get
			{
				return _Number;
			}
			set
			{
				_Number = value;
			}
		}

		public DateTime Time
		{
			get
			{
				return _time;
			}
			set
			{
				_time = value;
			}
		}

		// Nghiệp vụ: mã tài khoản dùng làm khóa theo dõi giới hạn đăng nhập đồng thời.
		public string ProcessIdentifier { get => PID; set => PID = value; }

		// Nghiệp vụ: số phiên đăng nhập tối đa được phép theo cấu hình tài khoản.
		public int AllowedConcurrentSessions { get => Number; set => Number = value; }

		// Nghiệp vụ: thời điểm hết hạn của cửa sổ giới hạn đăng nhập.
		public DateTime ExpirationTime { get => Time; set => Time = value; }
	}
}
