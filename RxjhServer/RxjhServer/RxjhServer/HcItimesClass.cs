using System;

namespace xxjhServer;

public class HcItimesClass
{
	private int itemSlotValue;

	private byte[] itemDataValue;

	private byte[] itemIdDataValue;

	private int extractedQigongAttributeTypeValue;

	private int enhancementTypeValue;

	private int enhancementAmountValue;

	private int stageTypeValue;

	private int qigongAttributeTypeValue;

	private int stageAmountValue;

	private Itimesx attribute1Value;

	private Itimesx attribute2Value;

	private Itimesx attribute3Value;

	private Itimesx attribute4Value;

	// Nghiệp vụ: cung cấp vị trí ô item trong quy trình hợp thành.
	public int Slot { get => itemSlotValue; set => itemSlotValue = value; }
	// Nghiệp vụ: lưu dữ liệu byte gốc của item hợp thành.
	public byte[] ItemData { get => itemDataValue; set => itemDataValue = value; }
	// Nghiệp vụ: lưu dữ liệu ID item dùng để tra cứu và kiểm tra hợp thành.
	public byte[] ItemIdData { get => itemIdDataValue; set => itemIdDataValue = value; }
	// Nghiệp vụ: cung cấp dữ liệu số lượng item đã mã hóa.
	public byte[] ItemQuantity => GetItemQuantity();
	// Nghiệp vụ: cung cấp dữ liệu thuộc tính item đã mã hóa.
	public byte[] ItemAttributes => GetItemAttributes();
	// Nghiệp vụ: cung cấp global ID item trong kho dữ liệu hợp thành.
	public byte[] GlobalItemId => GetGlobalItemId();
	// Nghiệp vụ: lưu loại cường hóa của item.
	public int EnhancementType { get => enhancementTypeValue; set => enhancementTypeValue = value; }
	// Nghiệp vụ: lưu số lượng cường hóa của item.
	public int EnhancementAmount { get => enhancementAmountValue; set => enhancementAmountValue = value; }
	// Nghiệp vụ: lưu loại stage của thuộc tính item.
	public int StageType { get => stageTypeValue; set => stageTypeValue = value; }
	// Nghiệp vụ: lưu loại khí công của thuộc tính item.
	public int QigongAttributeType { get => qigongAttributeTypeValue; set => qigongAttributeTypeValue = value; }
	// Nghiệp vụ: lưu loại khí công được tách ra từ item.
	public int ExtractedQigongAttributeType { get => extractedQigongAttributeTypeValue; set => extractedQigongAttributeTypeValue = value; }
	// Nghiệp vụ: lưu số lượng stage của thuộc tính item.
	public int StageAmount { get => stageAmountValue; set => stageAmountValue = value; }
	// Nghiệp vụ: lưu thuộc tính hợp thành thứ nhất của item.
	public Itimesx Attribute1 { get => attribute1Value; set => attribute1Value = value; }
	// Nghiệp vụ: lưu thuộc tính hợp thành thứ hai của item.
	public Itimesx Attribute2 { get => attribute2Value; set => attribute2Value = value; }
	// Nghiệp vụ: lưu thuộc tính hợp thành thứ ba của item.
	public Itimesx Attribute3 { get => attribute3Value; set => attribute3Value = value; }
	// Nghiệp vụ: lưu thuộc tính hợp thành thứ tư của item.
	public Itimesx Attribute4 { get => attribute4Value; set => attribute4Value = value; }

	// wrapper tương thích cho API legacy đọc/ghi vị trí item.
	public int 位置 { get => Slot; set => Slot = value; }
	// wrapper tương thích cho API legacy đọc/ghi dữ liệu item.
	public byte[] 物品 { get => ItemData; set => ItemData = value; }
	// wrapper tương thích cho API legacy đọc/ghi ID item.
	public byte[] 物品id { get => GetItemId(); set => ItemIdData = value; }
	// wrapper tương thích cho API legacy đọc global ID item.
	public byte[] 物品全局ID => GlobalItemId;
	// wrapper tương thích cho API legacy đọc/ghi số lượng item.
	public byte[] 物品数量 { get => ItemQuantity; set => SetItemQuantity(value); }
	// wrapper tương thích cho API legacy đọc thuộc tính item.
	public byte[] 物品属性 => ItemAttributes;
	// wrapper tương thích cho API legacy đọc/ghi loại cường hóa.
	public int 强化类型 { get => EnhancementType; set => EnhancementType = value; }
	// wrapper tương thích cho API legacy đọc/ghi số lượng cường hóa.
	public int 强化数量 { get => EnhancementAmount; set => EnhancementAmount = value; }
	// wrapper tương thích cho API legacy đọc/ghi loại stage.
	public int 阶段类型 { get => StageType; set => StageType = value; }
	// wrapper tương thích cho API legacy đọc/ghi loại khí công.
	public int 气功属性类型 { get => QigongAttributeType; set => QigongAttributeType = value; }
	// wrapper tương thích cho API legacy đọc/ghi loại khí công tách ra.
	public int 截取气功属性类型 { get => ExtractedQigongAttributeType; set => ExtractedQigongAttributeType = value; }
	// wrapper tương thích cho API legacy đọc/ghi số lượng stage.
	public int 阶段数量 { get => StageAmount; set => StageAmount = value; }

	// wrapper tương thích cho API legacy đọc/ghi thuộc tính hợp thành thứ nhất.
	public Itimesx 属性1 { get => Attribute1; set => Attribute1 = value; }
	// wrapper tương thích cho API legacy đọc/ghi thuộc tính hợp thành thứ hai.
	public Itimesx 属性2 { get => Attribute2; set => Attribute2 = value; }
	// wrapper tương thích cho API legacy đọc/ghi thuộc tính hợp thành thứ ba.
	public Itimesx 属性3 { get => Attribute3; set => Attribute3 = value; }
	// wrapper tương thích cho API legacy đọc/ghi thuộc tính hợp thành thứ tư.
	public Itimesx 属性4 { get => Attribute4; set => Attribute4 = value; }

	public int FLD_MAGIC4
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品, 32, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品, 32, 4);
		}
	}

	public int FLD_FJ_觉醒
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品, 62, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品, 62, 4);
		}
	}

	public int FLD_FJ_四神之力
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(物品, 71, array, 0, 1);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品, 71, 1);
		}
	}

	public int FLD_FJ_进化
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品, 68, array, 0, 2);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品, 68, 2);
		}
	}

	public int FLD_FJ_NJ
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(物品, 60, array, 0, 2);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品, 60, 2);
		}
	}

	public int FLD_FJ_中级附魂
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(物品, 40, array, 0, 2);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			if (value > 0)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(1), 0, 物品, 38, 2);
			}
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品, 40, 2);
		}
	}

	// Đọc vùng byte thuộc tính của item dùng trong nghiệp vụ hợp thành.
	private byte[] GetItemAttributesCore()
	{
		byte[] array = new byte[60];
		try
		{
			Buffer.BlockCopy(物品, 16, array, 0, 60);
		}
		catch
		{
		}
		return array;
	}

	// Đọc ID item từ payload dữ liệu item hợp thành.
	private byte[] GetItemIdCore()
	{
		byte[] array = new byte[4];
		try
		{
			Buffer.BlockCopy(物品, 8, array, 0, 4);
		}
		catch
		{
		}
		return array;
	}

	// Đọc số lượng item từ payload dữ liệu item hợp thành.
	private byte[] GetItemQuantityCore()
	{
		byte[] array = new byte[4];
		try
		{
			Buffer.BlockCopy(物品, 12, array, 0, 4);
		}
		catch
		{
		}
		return array;
	}

	// Ghi số lượng item vào đúng vùng dữ liệu hợp thành.
	private void SetItemQuantityCore(byte[] quantity)
	{
		Buffer.BlockCopy(quantity, 0, 物品, 12, 4);
	}

	// Chuẩn hóa và ghi bốn slot thuộc tính item vào payload.
	public void ConfigureAttributes()
	{
		ConfigureAttributesCore();
	}

	private void ConfigureAttributesCore()
	{
		try
		{
			string s = "00000000";
			string s2 = "00000000";
			string s3 = "00000000";
			string s4 = "00000000";
			if (World.是否支持扩展物品属性位数 == 0)
			{
				if (属性1.属性数量 != 0)
				{
					s = ((Attribute1.AttributeQuantity >= 10) ? ((Attribute1.AttributeType != 8 || Attribute1.QigongAttributeType == 0) ? (Attribute1.AttributeType + "00000" + Attribute1.AttributeQuantity) : ((Attribute1.QigongAttributeType.ToString().Length > 2) ? (Attribute1.AttributeType + "00" + Attribute1.QigongAttributeType + "0" + Attribute1.AttributeQuantity) : (Attribute1.AttributeType + "000" + Attribute1.QigongAttributeType + "0" + Attribute1.AttributeQuantity))) : ((Attribute1.AttributeType != 8 || Attribute1.QigongAttributeType == 0) ? (Attribute1.AttributeType + "000000" + Attribute1.AttributeQuantity) : ((Attribute1.QigongAttributeType.ToString().Length > 2) ? (Attribute1.AttributeType + "00" + Attribute1.QigongAttributeType + "0" + Attribute1.AttributeQuantity) : (Attribute1.AttributeType + "000" + Attribute1.QigongAttributeType + "0" + Attribute1.AttributeQuantity))));
				}
				if (属性2.属性数量 != 0)
				{
					s2 = ((Attribute2.AttributeQuantity >= 10) ? ((Attribute2.AttributeType != 8 || Attribute2.QigongAttributeType == 0) ? (Attribute2.AttributeType + "00000" + Attribute2.AttributeQuantity) : ((Attribute2.QigongAttributeType.ToString().Length > 2) ? (Attribute2.AttributeType + "00" + Attribute2.QigongAttributeType + "0" + Attribute2.AttributeQuantity) : (Attribute2.AttributeType + "000" + Attribute2.QigongAttributeType + "0" + Attribute2.AttributeQuantity))) : ((Attribute2.AttributeType != 8 || Attribute2.QigongAttributeType == 0) ? (Attribute2.AttributeType + "000000" + Attribute2.AttributeQuantity) : ((Attribute2.QigongAttributeType.ToString().Length > 2) ? (Attribute2.AttributeType + "00" + Attribute2.QigongAttributeType + "0" + Attribute2.AttributeQuantity) : (Attribute2.AttributeType + "000" + Attribute2.QigongAttributeType + "0" + Attribute2.AttributeQuantity))));
				}
				if (属性3.属性数量 != 0)
				{
					s3 = ((Attribute3.AttributeQuantity >= 10) ? ((Attribute3.AttributeType != 8 || Attribute3.QigongAttributeType == 0) ? (Attribute3.AttributeType + "00000" + Attribute3.AttributeQuantity) : ((Attribute3.QigongAttributeType.ToString().Length > 2) ? (Attribute3.AttributeType + "00" + Attribute3.QigongAttributeType + "0" + Attribute3.AttributeQuantity) : (Attribute3.AttributeType + "000" + Attribute3.QigongAttributeType + "0" + Attribute3.AttributeQuantity))) : ((Attribute3.AttributeType != 8 || Attribute3.QigongAttributeType == 0) ? (Attribute3.AttributeType + "000000" + Attribute3.AttributeQuantity) : ((Attribute3.QigongAttributeType.ToString().Length > 2) ? (Attribute3.AttributeType + "00" + Attribute3.QigongAttributeType + "0" + Attribute3.AttributeQuantity) : (Attribute3.AttributeType + "000" + Attribute3.QigongAttributeType + "0" + Attribute3.AttributeQuantity))));
				}
				if (属性4.属性数量 != 0)
				{
					s4 = ((Attribute4.AttributeQuantity >= 10) ? ((Attribute4.AttributeType != 8 || Attribute4.QigongAttributeType == 0) ? (Attribute4.AttributeType + "00000" + Attribute4.AttributeQuantity) : ((Attribute4.QigongAttributeType.ToString().Length > 2) ? (Attribute4.AttributeType + "00" + Attribute4.QigongAttributeType + "0" + Attribute4.AttributeQuantity) : (Attribute4.AttributeType + "000" + Attribute4.QigongAttributeType + "0" + Attribute4.AttributeQuantity))) : ((Attribute4.AttributeType != 8 || Attribute4.QigongAttributeType == 0) ? (Attribute4.AttributeType + "000000" + Attribute4.AttributeQuantity) : ((Attribute4.QigongAttributeType.ToString().Length > 2) ? (Attribute4.AttributeType + "00" + Attribute4.QigongAttributeType + "0" + Attribute4.AttributeQuantity) : (Attribute4.AttributeType + "000" + Attribute4.QigongAttributeType + "0" + Attribute4.AttributeQuantity))));
				}
			}
			else
			{
				if (属性1.属性数量 != 0)
				{
					switch (属性1.属性数量.ToString().Length)
					{
					case 1:
						s = ((属性1.属性类型 != 8 || 属性1.气功属性类型 == 0) ? (属性1.属性类型 + "000000" + 属性1.属性数量) : ((属性1.气功属性类型.ToString().Length > 2) ? (属性1.属性类型 + "00" + 属性1.气功属性类型 + "0" + 属性1.属性数量) : (属性1.属性类型 + "000" + 属性1.气功属性类型 + "0" + 属性1.属性数量)));
						break;
					case 2:
						s = 属性1.属性类型 + "00000" + 属性1.属性数量;
						break;
					case 3:
						s = 属性1.属性类型 + "0000" + 属性1.属性数量;
						break;
					case 4:
						s = 属性1.属性类型 + "000" + 属性1.属性数量;
						break;
					case 5:
						s = 属性1.属性类型 + "00" + 属性1.属性数量;
						break;
					}
				}
				if (属性2.属性数量 != 0)
				{
					switch (属性2.属性数量.ToString().Length)
					{
					case 1:
						s2 = ((属性2.属性类型 != 8 || 属性2.气功属性类型 == 0) ? (属性2.属性类型 + "000000" + 属性2.属性数量) : ((属性2.气功属性类型.ToString().Length > 2) ? (属性2.属性类型 + "00" + 属性2.气功属性类型 + "0" + 属性2.属性数量) : (属性2.属性类型 + "000" + 属性2.气功属性类型 + "0" + 属性2.属性数量)));
						break;
					case 2:
						s2 = 属性2.属性类型 + "00000" + 属性2.属性数量;
						break;
					case 3:
						s2 = 属性2.属性类型 + "0000" + 属性2.属性数量;
						break;
					case 4:
						s2 = 属性2.属性类型 + "000" + 属性2.属性数量;
						break;
					case 5:
						s2 = 属性2.属性类型 + "00" + 属性2.属性数量;
						break;
					}
				}
				if (属性3.属性数量 != 0)
				{
					switch (属性3.属性数量.ToString().Length)
					{
					case 1:
						s3 = ((属性3.属性类型 != 8 || 属性3.气功属性类型 == 0) ? (属性3.属性类型 + "000000" + 属性3.属性数量) : ((属性3.气功属性类型.ToString().Length > 2) ? (属性3.属性类型 + "00" + 属性3.气功属性类型 + "0" + 属性3.属性数量) : (属性3.属性类型 + "000" + 属性3.气功属性类型 + "0" + 属性3.属性数量)));
						break;
					case 2:
						s3 = 属性3.属性类型 + "00000" + 属性3.属性数量;
						break;
					case 3:
						s3 = 属性3.属性类型 + "0000" + 属性3.属性数量;
						break;
					case 4:
						s3 = 属性3.属性类型 + "000" + 属性3.属性数量;
						break;
					case 5:
						s3 = 属性3.属性类型 + "00" + 属性3.属性数量;
						break;
					}
				}
				if (属性4.属性数量 != 0)
				{
					switch (属性4.属性数量.ToString().Length)
					{
					case 1:
						s4 = ((属性4.属性类型 != 8 || 属性4.气功属性类型 == 0) ? (属性4.属性类型 + "000000" + 属性4.属性数量) : ((属性4.气功属性类型.ToString().Length > 2) ? (属性4.属性类型 + "00" + 属性4.气功属性类型 + "0" + 属性4.属性数量) : (属性4.属性类型 + "000" + 属性4.气功属性类型 + "0" + 属性4.属性数量)));
						break;
					case 2:
						s4 = 属性4.属性类型 + "00000" + 属性4.属性数量;
						break;
					case 3:
						s4 = 属性4.属性类型 + "0000" + 属性4.属性数量;
						break;
					case 4:
						s4 = 属性4.属性类型 + "000" + 属性4.属性数量;
						break;
					case 5:
						s4 = 属性4.属性类型 + "00" + 属性4.属性数量;
						break;
					}
				}
			}
			byte[] bytes = BitConverter.GetBytes(int.Parse(s));
			byte[] bytes2 = BitConverter.GetBytes(int.Parse(s2));
			byte[] bytes3 = BitConverter.GetBytes(int.Parse(s3));
			byte[] bytes4 = BitConverter.GetBytes(int.Parse(s4));
			byte[] dst = 物品;
			Buffer.BlockCopy(bytes, 0, dst, 20, 4);
			Buffer.BlockCopy(bytes2, 0, 物品, 24, 4);
			Buffer.BlockCopy(bytes3, 0, 物品, 28, 4);
			Buffer.BlockCopy(bytes4, 0, 物品, 32, 4);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "合成设置属性出错：" + ex);
		}
	}

	// Đọc bốn slot thuộc tính từ payload để phục vụ nghiệp vụ item.
	public void CalculateAttributes()
	{
		CalculateAttributesCore();
	}

	private void CalculateAttributesCore()
	{
		try
		{
			byte[] dst = new byte[4];
			byte[] dst2 = new byte[4];
			byte[] dst3 = new byte[4];
			byte[] dst4 = new byte[4];
			Buffer.BlockCopy(物品, 20, dst, 0, 4);
			Buffer.BlockCopy(物品, 24, dst2, 0, 4);
			Buffer.BlockCopy(物品, 28, dst3, 0, 4);
			Buffer.BlockCopy(物品, 32, dst4, 0, 4);
			属性1 = new Itimesx(dst);
			属性2 = new Itimesx(dst2);
			属性3 = new Itimesx(dst3);
			属性4 = new Itimesx(dst4);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "合成得到属性出错：" + ex);
		}
	}

	// Mã hóa enhancement và stage hiện tại vào payload item.
	public void ConfigureStageAttributes()
	{
		ConfigureStageAttributesCore();
	}

	private void ConfigureStageAttributesCore()
	{
		try
		{
			string s = "00000000";
			string s2 = "0000000000";
			if (强化数量 != 0)
			{
				string text3;
				if (强化类型 == 19 && 强化数量 > 99)
				{
					string text = 强化类型.ToString();
					string text2 = 强化数量.ToString();
					text3 = text + "0000" + text2;
				}
				else if (强化数量 >= 10)
				{
					string text4 = 强化类型.ToString();
					string text5 = 强化数量.ToString();
					text3 = text4 + "00000" + text5;
				}
				else
				{
					string text6 = 强化类型.ToString();
					string text7 = 强化数量.ToString();
					text3 = text6 + "000000" + text7;
				}
				s = text3;
			}
			if (阶段数量 != 0)
			{
				阶段数量--;
				string text8 = 阶段类型.ToString();
				string text9 = 阶段数量.ToString();
				s2 = "100000" + text8 + text9 + "00";
			}
			Buffer.BlockCopy(BitConverter.GetBytes(int.Parse(s) + int.Parse(s2)), 0, 物品, 16, 4);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "合成设置阶段属性出错：" + ex);
		}
	}

	// Đọc global ID 8 byte của item hợp thành.
	private byte[] GetGlobalItemIdCore()
	{
		byte[] array = new byte[8];
		try
		{
			Buffer.BlockCopy(物品, 0, array, 0, 8);
		}
		catch
		{
		}
		return array;
	}

	// Đọc stage và enhancement từ payload để áp dụng vào đối tượng item.
	public void ApplyEnhancementAttributeStage()
	{
		ApplyEnhancementAttributeStageCore();
	}

	private void ApplyEnhancementAttributeStageCore()
	{
		try
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品, 16, array, 0, 4);
			string text = BitConverter.ToInt32(array, 0).ToString();
			switch (text.Length)
			{
			case 1:
				阶段数量 = int.Parse(text.Substring(0, 1));
				break;
			case 2:
				阶段数量 = int.Parse(text.Substring(0, 2));
				break;
			case 6:
				阶段类型 = int.Parse(text.Substring(0, 1));
				if (阶段类型 == 8)
				{
					气功属性类型 = int.Parse(text.Substring(1, 3));
					截取气功属性类型 = int.Parse(text.Substring(2, 2));
					阶段数量 = int.Parse(text.Substring(4, 2));
				}
				else if (World.是否支持扩展物品属性位数 == 0)
				{
					阶段数量 = int.Parse(text.Substring(4, 2));
				}
				else
				{
					阶段数量 = int.Parse(text) - int.Parse(text.Substring(0, 1)) * 100000;
				}
				break;
			case 7:
				阶段类型 = int.Parse(text.Substring(0, 1));
				if (阶段类型 == 2)
				{
					阶段类型 = int.Parse(text.Substring(3, 1));
					break;
				}
				阶段类型 = int.Parse(text.Substring(0, 2));
				if (World.是否支持扩展物品属性位数 == 0)
				{
					阶段数量 = int.Parse(text.Substring(5, 2));
				}
				else
				{
					阶段数量 = int.Parse(text) - int.Parse(text.Substring(0, 2)) * 100000;
				}
				break;
			case 8:
				强化类型 = int.Parse(text.Substring(0, 1));
				强化数量 = int.Parse(text.Substring(text.Length - 3, 3));
				break;
			case 9:
				if (int.Parse(text.Substring(0, 1)) == 4)
				{
					强化类型 = int.Parse(text.Substring(0, 1));
					强化数量 = int.Parse(text) - int.Parse(text.Substring(0, 2)) * 10000000;
				}
				else if (int.Parse(text.Substring(0, 2)) == 19)
				{
					强化类型 = int.Parse(text.Substring(0, 2));
					强化数量 = int.Parse(text) - int.Parse(text.Substring(0, 2)) * 10000000;
				}
				else
				{
					强化类型 = int.Parse(text.Substring(0, 2));
					强化数量 = int.Parse(text.Substring(text.Length - 2, 2));
				}
				break;
			case 10:
				阶段类型 = int.Parse(text.Substring(6, 1));
				阶段数量 = int.Parse(text.Substring(7, 1)) + 1;
				强化类型 = int.Parse(text.Substring(2, 1));
				强化数量 = int.Parse(text.Substring(text.Length - 2, 2));
				break;
			case 3:
			case 4:
			case 5:
				break;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "合成强化属性阶段出错：" + ex);
		}
	}

	// Cung cấp vùng byte thuộc tính item cho các nghiệp vụ hợp thành.
	public byte[] GetItemAttributes() => GetItemAttributesCore();
	// Cung cấp ID item cho các nghiệp vụ hợp thành.
	public byte[] GetItemId() => GetItemIdCore();
	// Cung cấp số lượng item cho các nghiệp vụ hợp thành.
	public byte[] GetItemQuantity() => GetItemQuantityCore();
	// Cập nhật số lượng item qua API English canonical.
	public void SetItemQuantity(byte[] quantity) => SetItemQuantityCore(quantity);
	// Cung cấp global ID item qua API English canonical.
	public byte[] GetGlobalItemId() => GetGlobalItemIdCore();
	// wrapper tương thích cho caller legacy đọc thuộc tính item.
	public byte[] 得到物品属性() => GetItemAttributes();
	// wrapper tương thích cho caller legacy đọc ID item.
	public byte[] 得到物品Id() => GetItemId();
	// wrapper tương thích cho caller legacy đọc số lượng item.
	public byte[] 得到物品数量() => GetItemQuantity();
	// wrapper tương thích cho caller legacy ghi số lượng item.
	public void 设置物品数量(byte[] 数量) => SetItemQuantity(数量);
	// wrapper tương thích cho caller legacy cấu hình thuộc tính.
	public void 设置属性() => ConfigureAttributes();
	// wrapper tương thích cho caller legacy đọc thuộc tính.
	public void 得到属性() => CalculateAttributes();
	// wrapper tương thích cho caller legacy cấu hình stage.
	public void 设置阶段属性() => ConfigureStageAttributes();
	// wrapper tương thích cho caller legacy đọc global ID.
	public byte[] 得到全局ID() => GetGlobalItemId();
	// wrapper tương thích cho caller legacy áp dụng stage enhancement.
	public void 强化属性阶段() => ApplyEnhancementAttributeStage();
}
