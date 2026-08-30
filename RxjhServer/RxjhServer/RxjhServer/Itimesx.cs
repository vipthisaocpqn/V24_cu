using System;

namespace xxjhServer;

public class Itimesx
{
	// wrapper tương thích cho phân tích thuộc tính stage.
	public void 属性阶段(byte[] value) => ParseAttributeStage(value);
	private int _quantity;

	private int _attributeType;

	private int _qigongAttributeType;

	private int _attributeQuantity;

	public int 数量
	{
		get
		{
			return _quantity;
		}
		set
		{
			_quantity = value;
		}
	}

	public int 属性类型
	{
		get
		{
			return _attributeType;
		}
		set
		{
			_attributeType = value;
		}
	}

	public int 气功属性类型
	{
		get
		{
			return _qigongAttributeType;
		}
		set
		{
			_qigongAttributeType = value;
		}
	}

	public int 属性数量
	{
		get
		{
			return _attributeQuantity;
		}
		set
		{
			_attributeQuantity = value;
		}
	}

	public Itimesx(byte[] 属性)
	{
		属性阶段(属性);
	}

	// Phân tích byte thuộc tính stage của item hợp thành.
	public void ParseAttributeStage(byte[] attributes)
	{
		byte[] 属性 = attributes;
		string text = BitConverter.ToInt32(属性, 0).ToString();
		switch (text.Length)
		{
		case 8:
			数量 = 1;
			属性类型 = int.Parse(text.Substring(0, 1));
			if (属性类型 == 8)
			{
				气功属性类型 = int.Parse(text.Substring(4, 2));
			}
			if (World.是否支持扩展物品属性位数 == 0)
			{
				属性数量 = int.Parse(text.Substring(6, 2));
			}
			else
			{
				属性数量 = int.Parse(text) - int.Parse(text.Substring(0, 1)) * 10000000;
			}
			break;
		case 9:
			数量 = 1;
			属性类型 = int.Parse(text.Substring(0, 2));
			if (World.是否支持扩展物品属性位数 == 0)
			{
				属性数量 = int.Parse(text.Substring(7, 2));
			}
			else
			{
				属性数量 = int.Parse(text) - int.Parse(text.Substring(0, 2)) * 10000000;
			}
			break;
		case 10:
			数量 = 1;
			属性类型 = int.Parse(text.Substring(0, 2));
			if (World.是否支持扩展物品属性位数 == 0)
			{
				属性数量 = int.Parse(text.Substring(7, 2));
			}
			else
			{
				属性数量 = int.Parse(text) - int.Parse(text.Substring(0, 3)) * 10000000;
			}
			break;
		}
	}
}
