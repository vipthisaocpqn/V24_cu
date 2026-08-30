using System;

namespace xxjhServer;

public class 交易物品类 : IDisposable
{
	private int _itemQuantity;

	private LoaiVatPham _item;

	public int 物品数量
	{
		get
		{
			return _itemQuantity;
		}
		set
		{
			_itemQuantity = value;
		}
	}

	public LoaiVatPham 物品
	{
		get
		{
			return _item;
		}
		set
		{
			_item = value;
		}
	}

	public void Dispose()
	{
		物品 = null;
	}
}
