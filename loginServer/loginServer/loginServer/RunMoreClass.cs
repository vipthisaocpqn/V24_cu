using System;

namespace loginServer
{
	public class RunMoreClass
	{
	private string processIdValue;

	private int allowedSessionCountValue;

	private DateTime expirationTimeValue;

		public string PID
		{
			get
			{
			return processIdValue;
			}
			set
			{
			processIdValue = value;
			}
		}

		public int Number
		{
			get
			{
			return allowedSessionCountValue;
			}
			set
			{
			allowedSessionCountValue = value;
			}
		}

		public DateTime Time
		{
			get
			{
			return expirationTimeValue;
			}
			set
			{
			expirationTimeValue = value;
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
