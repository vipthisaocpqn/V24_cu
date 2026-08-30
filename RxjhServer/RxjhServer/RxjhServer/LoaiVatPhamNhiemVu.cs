using System;

namespace xxjhServer;

public class LoaiVatPhamNhiemVu
{
	public byte[] 物品_byte;

	public int 物品ID
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 0, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 0, 4);
		}
	}

	public int 物品数量
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(物品_byte, 4, array, 0, 4);
			return BitConverter.ToInt32(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 物品_byte, 4, 4);
		}
	}

	public LoaiVatPhamNhiemVu(byte[] itemData)
	{
		物品_byte = itemData;
	}
}
