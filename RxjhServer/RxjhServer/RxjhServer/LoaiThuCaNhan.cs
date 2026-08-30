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

	public int 传书ID
	{
		get
		{
			return _letterId;
		}
		set
		{
			_letterId = value;
		}
	}

	public string 传书发送人
	{
		get
		{
			return _letterSender;
		}
		set
		{
			_letterSender = value;
		}
	}

	public string 传书内容
	{
		get
		{
			return _letterContent;
		}
		set
		{
			_letterContent = value;
		}
	}

	public DateTime 传书时间
	{
		get
		{
			return _letterTime;
		}
		set
		{
			_letterTime = value;
		}
	}

	public int 是否已读
	{
		get
		{
			return _isRead;
		}
		set
		{
			_isRead = value;
		}
	}

	public int 是否NPC
	{
		get
		{
			return _isNpc;
		}
		set
		{
			_isNpc = value;
		}
	}
}
