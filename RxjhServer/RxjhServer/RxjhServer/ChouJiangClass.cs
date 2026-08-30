using System;
using System.Collections;

namespace xxjhServer;

public class ChouJiangClass
{
	private int _FLD_PID;

	private string _FLD_NAME;

	private int _FLD_PP;

	private int _FLD_NUMBEx;

	private int _FLD_MAGIC0;

	private int _FLD_MAGIC1;

	private int _FLD_MAGIC2;

	private int _FLD_MAGIC3;

	private int _FLD_MAGIC4;

	private int _FLD_MAGIC5;

	private int _noticeEnabled;

	private int _bindingEnabled;

	private int _displayEnabled;

	private int _usageDays;

	public int FLD_PID
	{
		get
		{
			return _FLD_PID;
		}
		set
		{
			_FLD_PID = value;
		}
	}

	public string FLD_NAME
	{
		get
		{
			return _FLD_NAME;
		}
		set
		{
			_FLD_NAME = value;
		}
	}

	public int FLD_PP
	{
		get
		{
			return _FLD_PP;
		}
		set
		{
			_FLD_PP = value;
		}
	}

	public int FLD_MAGIC0
	{
		get
		{
			return _FLD_MAGIC0;
		}
		set
		{
			_FLD_MAGIC0 = value;
		}
	}

	public int FLD_MAGIC1
	{
		get
		{
			return _FLD_MAGIC1;
		}
		set
		{
			_FLD_MAGIC1 = value;
		}
	}

	public int FLD_MAGIC2
	{
		get
		{
			return _FLD_MAGIC2;
		}
		set
		{
			_FLD_MAGIC2 = value;
		}
	}

	public int FLD_MAGIC3
	{
		get
		{
			return _FLD_MAGIC3;
		}
		set
		{
			_FLD_MAGIC3 = value;
		}
	}

	public int FLD_MAGIC4
	{
		get
		{
			return _FLD_MAGIC4;
		}
		set
		{
			_FLD_MAGIC4 = value;
		}
	}

	public int FLD_MAGIC5
	{
		get
		{
			return _FLD_MAGIC5;
		}
		set
		{
			_FLD_MAGIC5 = value;
		}
	}

	// Nghiệp vụ: xác định kết quả xổ số có được phát thông báo hay không.
	public int NoticeEnabled { get => _noticeEnabled; set => _noticeEnabled = value; }
	// Nghiệp vụ: xác định vật phẩm trúng thưởng có bị ràng buộc hay không.
	public int BindingEnabled { get => _bindingEnabled; set => _bindingEnabled = value; }
	// Nghiệp vụ: xác định phần thưởng có được hiển thị cho người chơi hay không.
	public int DisplayEnabled { get => _displayEnabled; set => _displayEnabled = value; }
	// Nghiệp vụ: lưu số ngày sử dụng của phần thưởng xổ số.
	public int UsageDays { get => _usageDays; set => _usageDays = value; }

	// wrapper tương thích cho cờ thông báo lottery legacy.
	public int 是否提示 { get => NoticeEnabled; set => NoticeEnabled = value; }
	// wrapper tương thích cho cờ ràng buộc phần thưởng legacy.
	public int 是否绑定 { get => BindingEnabled; set => BindingEnabled = value; }
	// wrapper tương thích cho cờ hiển thị phần thưởng legacy.
	public int 是否展示 { get => DisplayEnabled; set => DisplayEnabled = value; }
	// wrapper tương thích cho số ngày sử dụng legacy.
	public int 使用天数 { get => UsageDays; set => UsageDays = value; }

	public int FLD_NUMBEx
	{
		get
		{
			return _FLD_NUMBEx;
		}
		set
		{
			_FLD_NUMBEx = value;
		}
	}

	public static ChouJiangClass GetChouJiang()
	{
		ArrayList arrayList = new ArrayList();
		Random random = new Random(BitConverter.ToInt32(Guid.NewGuid().ToByteArray(), 0));
		int num = random.Next(1, 5000);
		foreach (ChouJiangClass item in World.ChouJiang)
		{
			if (item.FLD_PP >= num)
			{
				arrayList.Add(item);
			}
		}
		if (arrayList.Count == 0)
		{
			return null;
		}
		int index = random.Next(0, arrayList.Count);
		return (ChouJiangClass)arrayList[index];
	}
}
