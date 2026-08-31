using System;

namespace xxjhServer;

public class LoaiThuCaNhan
{
	private int _letterId;

	private string _letterSender;

	private string _letterContent;

	private DateTime _letterTime;

	private int _isRead;

	private int _isNpc;

	// Nghiệp vụ: lưu định danh thư cá nhân.
	public int LetterId { get => _letterId; set => _letterId = value; }
	// Nghiệp vụ: lưu người gửi thư cá nhân.
	public string LetterSender { get => _letterSender; set => _letterSender = value; }
	// Nghiệp vụ: lưu nội dung thư cá nhân.
	public string LetterContent { get => _letterContent; set => _letterContent = value; }
	// Nghiệp vụ: lưu thời điểm tạo thư cá nhân.
	public DateTime LetterTime { get => _letterTime; set => _letterTime = value; }
	// Nghiệp vụ: lưu trạng thái đã đọc của thư cá nhân.
	public int IsRead { get => _isRead; set => _isRead = value; }
	// Nghiệp vụ: đánh dấu thư được gửi bởi NPC.
	public int IsNpc { get => _isNpc; set => _isNpc = value; }

	// wrapper tương thích cho API legacy đọc/ghi ID thư.
	public int 传书ID
	{
		get
		{
			return LetterId;
		}
		set
		{
			LetterId = value;
		}
	}

	// wrapper tương thích cho API legacy đọc/ghi người gửi thư.
	public string 传书发送人
	{
		get
		{
			return LetterSender;
		}
		set
		{
			LetterSender = value;
		}
	}

	// wrapper tương thích cho API legacy đọc/ghi nội dung thư.
	public string 传书内容
	{
		get
		{
			return LetterContent;
		}
		set
		{
			LetterContent = value;
		}
	}

	// wrapper tương thích cho API legacy đọc/ghi thời điểm thư.
	public DateTime 传书时间
	{
		get
		{
			return LetterTime;
		}
		set
		{
			LetterTime = value;
		}
	}

	// wrapper tương thích cho API legacy đọc/ghi trạng thái đã đọc.
	public int 是否已读
	{
		get
		{
			return IsRead;
		}
		set
		{
			IsRead = value;
		}
	}

	// wrapper tương thích cho API legacy đọc/ghi cờ thư NPC.
	public int 是否NPC
	{
		get
		{
			return IsNpc;
		}
		set
		{
			IsNpc = value;
		}
	}
}
