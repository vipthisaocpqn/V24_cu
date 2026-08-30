namespace loginServer
{
	// Nghiệp vụ: lưu một thông báo shout được LoginServer định tuyến tới các GS.
	public class LionRoarEntry
	{
		private int m_FLD_INDEX;

		private string m_UserName;

		private int m_TxtId;

		private string m_txt;

		private string m_UserClientIP;

		// Mã line dùng để định tuyến thông báo tới đúng server game.
		private int lineId;

		private int m_Map;

		public int m_样式;

		public int FLD_INDEX
		{
			get
			{
				return m_FLD_INDEX;
			}
			set
			{
				m_FLD_INDEX = value;
			}
		}

		public string UserName
		{
			get
			{
				return m_UserName;
			}
			set
			{
				m_UserName = value;
			}
		}

		public int TxtId
		{
			get
			{
				return m_TxtId;
			}
			set
			{
				m_TxtId = value;
			}
		}

		public string Txt
		{
			get
			{
				return m_txt;
			}
			set
			{
				m_txt = value;
			}
		}

		public string UserClientIP
		{
			get
			{
				return m_UserClientIP;
			}
			set
			{
				m_UserClientIP = value;
			}
		}

		// Nghiệp vụ: chỉ số line GS nhận thông báo shout.
		public int LineId
		{
			get
			{
				return lineId;
			}
			set
			{
				lineId = value;
			}
		}

		// Nghiệp vụ: kiểu hiển thị của thông báo shout trên client.
		public int Style
		{
			get
			{
				return m_样式;
			}
			set
			{
				m_样式 = value;
			}
		}

		public int Map
		{
			get
			{
				return m_Map;
			}
			set
			{
				m_Map = value;
			}
		}
	}

	// wrapper tương thích cho type Chinese được các caller legacy khởi tạo.
	public class 狮子吼Class : LionRoarEntry
	{
		// wrapper tương thích cho property line legacy.
		public int 线Id { get => LineId; set => LineId = value; }
		// wrapper tương thích cho property style legacy.
		public int 样式 { get => Style; set => Style = value; }
	}
}
