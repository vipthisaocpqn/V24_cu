using System;
using System.Collections.Concurrent;

namespace xxjhServer;

public class LoaiGiaoDich : IDisposable
{
	public ConcurrentDictionary<long, 交易物品类> 交易物品1;

	// Nghiệp vụ: quản lý các vật phẩm nhân vật hiện tại đưa vào giao dịch.
	public ConcurrentDictionary<long, 交易物品类> OfferedItems { get => 交易物品1; set => 交易物品1 = value; }

	// wrapper tương thích cho trạng thái giao dịch legacy.
	public bool DangGiaoDich;

	// Nghiệp vụ: xác định giao dịch đang mở để khóa các thao tác xung đột.
	public bool IsTrading { get => DangGiaoDich; set => DangGiaoDich = value; }

	// wrapper tương thích cho số tiền giao dịch legacy.
	public long 交易钱;

	// Nghiệp vụ: lưu số tiền nhân vật hiện tại đưa vào giao dịch.
	public long TradeMoney { get => 交易钱; set => 交易钱 = value; }

	private bool _tradeAccepted;

	private Players _trader;

	// wrapper tương thích cho cờ chấp nhận giao dịch legacy.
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

	// wrapper tương thích cho nhân vật đối tác giao dịch legacy.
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

	// Nghiệp vụ: khởi tạo trạng thái giao dịch rỗng cho người chơi.
	public LoaiGiaoDich()
	{
	}

	public void Dispose()
	{
		try
		{
			IsTrading = false;
			if (TradePartner != null)
			{
				TradePartner.IsWarehouseOpen = false;
				TradePartner.GiaoDich.TradePartner.IsWarehouseOpen = false;
				TradePartner.GiaoDich.IsTrading = false;
				TradePartner.GiaoDich.TradePartner = null;
				TradePartner = null;
			}
		}
		catch (Exception)
		{
		}
	}

	// Nghiệp vụ: khởi tạo giao dịch và gắn người chơi thực hiện giao dịch.
	public LoaiGiaoDich(Players trader)
	{
		TradePartner = trader;
		IsTradeAccepted = false;
		TradeMoney = 0L;
		OfferedItems = new ConcurrentDictionary<long, 交易物品类>();
	}

	// Đóng giao dịch và giải phóng trạng thái trao đổi của hai nhân vật.
	public void CloseTrade()
	{
		Dispose();
	}

	// Nghiệp vụ: xác định đối tác đã chấp nhận nội dung giao dịch.
	public bool IsTradeAccepted { get => _tradeAccepted; set => _tradeAccepted = value; }

	// Nghiệp vụ: truy cập nhân vật đối tác để kiểm tra và hoàn tất giao dịch hai chiều.
	public Players TradePartner { get => 交易人; set => 交易人 = value; }

	// wrapper tương thích cho caller legacy đóng giao dịch.
	public void 关闭交易() => CloseTrade();
}
