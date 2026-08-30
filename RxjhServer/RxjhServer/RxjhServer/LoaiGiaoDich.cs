using System;
using System.Collections.Concurrent;

namespace xxjhServer;

public class LoaiGiaoDich : IDisposable
{
	public ConcurrentDictionary<long, 交易物品类> 交易物品1;

	public bool DangGiaoDich;

	public long 交易钱;

	private bool _tradeAccepted;

	private Players _trader;

	public bool 交易接受
	{
		get
		{
			return _tradeAccepted;
		}
		set
		{
			_tradeAccepted = value;
		}
	}

	public Players 交易人
	{
		get
		{
			return _trader;
		}
		set
		{
			_trader = value;
		}
	}

	public LoaiGiaoDich()
	{
	}

	public void Dispose()
	{
		try
		{
			DangGiaoDich = false;
			if (交易人 != null)
			{
				交易人.IsWarehouseOpen = false;
				交易人.GiaoDich.交易人.IsWarehouseOpen = false;
				交易人.GiaoDich.DangGiaoDich = false;
				交易人.GiaoDich.交易人 = null;
				交易人 = null;
			}
		}
		catch (Exception)
		{
		}
	}

	public LoaiGiaoDich(Players trader)
	{
		交易人 = trader;
		交易接受 = false;
		交易钱 = 0L;
		交易物品1 = new ConcurrentDictionary<long, 交易物品类>();
	}

	// Đóng giao dịch và giải phóng trạng thái trao đổi của hai nhân vật.
	public void CloseTrade()
	{
		Dispose();
	}

	// wrapper tương thích cho caller legacy đóng giao dịch.
	public void 关闭交易() => CloseTrade();
}
