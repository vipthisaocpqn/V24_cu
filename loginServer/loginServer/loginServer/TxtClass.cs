namespace loginServer
{
	public class TxtClass
	{
		private int messageType;

		private string messageText;

		public int type
		{
			get
			{
				return messageType;
			}
			set
			{
				messageType = value;
			}
		}

		// Nghiệp vụ: phân loại màu và mức độ hiển thị của thông báo LoginServer.
		public int MessageType { get => type; set => type = value; }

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

		// Nghiệp vụ: nội dung thông báo được hiển thị trên cửa sổ LoginServer.
		public string MessageText { get => Txt; set => Txt = value; }

		public TxtClass(int type, string txtt)
		{
			messageType = type;
			messageText = txtt;
		}
	}
}
