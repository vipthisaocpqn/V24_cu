using System;

namespace xxjhServer;

public class Itimesx
{
	private int quantityValue;

	private int attributeTypeValue;

	private int qigongAttributeTypeValue;

	private int attributeQuantityValue;

	// Nghiệp vụ: lưu số lượng thuộc tính của item trong dữ liệu hợp thành.
	public int Quantity
	{
		get
		{
			return quantityValue;
		}
		set
		{
			quantityValue = value;
		}
	}

	// Nghiệp vụ: lưu loại thuộc tính chính được mã hóa trong item.
	public int AttributeType
	{
		get
		{
			return attributeTypeValue;
		}
		set
		{
			attributeTypeValue = value;
		}
	}

	// Nghiệp vụ: lưu loại thuộc tính khí công được mã hóa trong item.
	public int QigongAttributeType
	{
		get
		{
			return qigongAttributeTypeValue;
		}
		set
		{
			qigongAttributeTypeValue = value;
		}
	}

	// Nghiệp vụ: lưu giá trị số lượng của thuộc tính item.
	public int AttributeQuantity
	{
		get
		{
			return attributeQuantityValue;
		}
		set
		{
			attributeQuantityValue = value;
		}
	}

	// wrapper tương thích cho API legacy đọc và ghi số lượng thuộc tính.
	public int 数量 { get => Quantity; set => Quantity = value; }
	// wrapper tương thích cho API legacy đọc và ghi loại thuộc tính.
	public int 属性类型 { get => AttributeType; set => AttributeType = value; }
	// wrapper tương thích cho API legacy đọc và ghi loại khí công.
	public int 气功属性类型 { get => QigongAttributeType; set => QigongAttributeType = value; }
	// wrapper tương thích cho API legacy đọc và ghi số lượng thuộc tính.
	public int 属性数量 { get => AttributeQuantity; set => AttributeQuantity = value; }
	// wrapper tương thích cho phân tích thuộc tính stage.
	public void 属性阶段(byte[] value) => ParseAttributeStage(value);

	public Itimesx(byte[] 属性)
	{
		ParseAttributeStage(属性);
	}

	// Phân tích byte thuộc tính stage của item hợp thành.
	public void ParseAttributeStage(byte[] attributes)
	{
		byte[] attributeBytes = attributes;
		string text = BitConverter.ToInt32(attributeBytes, 0).ToString();
		switch (text.Length)
		{
		case 8:
			Quantity = 1;
			AttributeType = int.Parse(text.Substring(0, 1));
			if (AttributeType == 8)
			{
				QigongAttributeType = int.Parse(text.Substring(4, 2));
			}
			if (World.是否支持扩展物品属性位数 == 0)
			{
				AttributeQuantity = int.Parse(text.Substring(6, 2));
			}
			else
			{
				AttributeQuantity = int.Parse(text) - int.Parse(text.Substring(0, 1)) * 10000000;
			}
			break;
		case 9:
			Quantity = 1;
			AttributeType = int.Parse(text.Substring(0, 2));
			if (World.是否支持扩展物品属性位数 == 0)
			{
				AttributeQuantity = int.Parse(text.Substring(7, 2));
			}
			else
			{
				AttributeQuantity = int.Parse(text) - int.Parse(text.Substring(0, 2)) * 10000000;
			}
			break;
		case 10:
			Quantity = 1;
			AttributeType = int.Parse(text.Substring(0, 2));
			if (World.是否支持扩展物品属性位数 == 0)
			{
				AttributeQuantity = int.Parse(text.Substring(7, 2));
			}
			else
			{
				AttributeQuantity = int.Parse(text) - int.Parse(text.Substring(0, 3)) * 10000000;
			}
			break;
		}
	}
}
