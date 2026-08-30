namespace loginServer
{
	public class TxtClass
	{
		private int m_type;

		private string m_txt;

		public int type
		{
			get
			{
				return m_type;
			}
			set
			{
				m_type = value;
			}
		}

		// Nghiệp vụ: phân loại màu và mức độ hiển thị của thông báo LoginServer.
		public int MessageType { get => type; set => type = value; }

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

		// Nghiệp vụ: nội dung thông báo được hiển thị trên cửa sổ LoginServer.
		public string MessageText { get => Txt; set => Txt = value; }

		public TxtClass(int type, string txtt)
		{
			m_type = type;
			m_txt = txtt;
		}
	}
}
