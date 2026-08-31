namespace loginServer
{
	// Nghiệp vụ: lưu một thông báo shout được LoginServer định tuyến tới các GS.
	public class LionRoarEntry
	{
		private int fieldIndex;

		private string userName;

		private int textId;

		private string messageText;

		private string userClientIp;

		// Mã line dùng để định tuyến thông báo tới đúng server game.
		private int lineId;

		private int mapId;

		public int m_样式;

		public int FLD_INDEX
		{
			get
			{
				return fieldIndex;
			}
			set
			{
				fieldIndex = value;
			}
		}

		public string UserName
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

		public int TxtId
		{
			get
			{
				return textId;
			}
			set
			{
				textId = value;
			}
		}

		public string Txt
		{
			get
			{
				return messageText;
			}
			set
			{
				messageText = value;
			}
		}

		public string UserClientIP
		{
			get
			{
				return userClientIp;
			}
			set
			{
				userClientIp = value;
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
				return mapId;
			}
			set
			{
				mapId = value;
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
