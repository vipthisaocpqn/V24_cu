using System;
using System.Collections;

namespace xxjhServer;

public class ChouJiangClass
{
	private int lotteryProductIdValue;

	private string lotteryNameValue;

	private int lotteryProbabilityValue;

	private int lotteryNumberValue;

	private int magicValue0;

	private int magicValue1;

	private int magicValue2;

	private int magicValue3;

	private int magicValue4;

	private int magicValue5;

	private int noticeEnabledValue;

	private int bindingEnabledValue;

	private int displayEnabledValue;

	private int usageDaysValue;

	public int FLD_PID
	{
		get
		{
			return lotteryProductIdValue;
		}
		set
		{
			lotteryProductIdValue = value;
		}
	}

	public string FLD_NAME
	{
		get
		{
			return lotteryNameValue;
		}
		set
		{
			lotteryNameValue = value;
		}
	}

	public int FLD_PP
	{
		get
		{
			return lotteryProbabilityValue;
		}
		set
		{
			lotteryProbabilityValue = value;
		}
	}

	public int FLD_MAGIC0
	{
		get
		{
			return magicValue0;
		}
		set
		{
			magicValue0 = value;
		}
	}

	public int FLD_MAGIC1
	{
		get
		{
			return magicValue1;
		}
		set
		{
			magicValue1 = value;
		}
	}

	public int FLD_MAGIC2
	{
		get
		{
			return magicValue2;
		}
		set
		{
			magicValue2 = value;
		}
	}

	public int FLD_MAGIC3
	{
		get
		{
			return magicValue3;
		}
		set
		{
			magicValue3 = value;
		}
	}

	public int FLD_MAGIC4
	{
		get
		{
			return magicValue4;
		}
		set
		{
			magicValue4 = value;
		}
	}

	public int FLD_MAGIC5
	{
		get
		{
			return magicValue5;
		}
		set
		{
			magicValue5 = value;
		}
	}

	// Nghiệp vụ: xác định kết quả xổ số có được phát thông báo hay không.
	public int NoticeEnabled { get => noticeEnabledValue; set => noticeEnabledValue = value; }
	// Nghiệp vụ: xác định vật phẩm trúng thưởng có bị ràng buộc hay không.
	public int BindingEnabled { get => bindingEnabledValue; set => bindingEnabledValue = value; }
	// Nghiệp vụ: xác định phần thưởng có được hiển thị cho người chơi hay không.
	public int DisplayEnabled { get => displayEnabledValue; set => displayEnabledValue = value; }
	// Nghiệp vụ: lưu số ngày sử dụng của phần thưởng xổ số.
	public int UsageDays { get => usageDaysValue; set => usageDaysValue = value; }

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
			return lotteryNumberValue;
		}
		set
		{
			lotteryNumberValue = value;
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
