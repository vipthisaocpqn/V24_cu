using System;
using System.Collections.Concurrent;

namespace xxjhServer;

public class 个人商店类 : IDisposable
{
	// wrapper tương thích cho nhân vật đang truy cập shop cá nhân legacy.
	public Players 进入人;

	// Nghiệp vụ: xác định nhân vật đang truy cập shop để điều phối thoát shop và đồng bộ trạng thái.
	public Players EnteringPlayer { get => 进入人; set => 进入人 = value; }

	// wrapper tương thích cho mã phân loại shop cá nhân legacy.
	public int 商店类型;

	// Nghiệp vụ: phân biệt loại shop để chọn đúng quy trình mở, đóng và gửi packet.
	public int ShopType { get => 商店类型; set => 商店类型 = value; }

	private bool _personalShopEnabled;

	private bool _personalShopInUse;

	private byte[] _shopNameBytes;

	private ConcurrentDictionary<long, 个人商店物品类> _shopItems;

	// wrapper tương thích cho trạng thái mở shop cá nhân legacy.
	public bool 个人商店是否开启
	{
		get
		{
			return _personalShopEnabled;
		}
		set
		{
			_personalShopEnabled = value;
		}
	}

	// Nghiệp vụ: xác định shop cá nhân đang mở để cho phép truy cập và broadcast dữ liệu.
	public bool IsPersonalShopEnabled { get => _personalShopEnabled; set => _personalShopEnabled = value; }

	// wrapper tương thích cho trạng thái shop cá nhân đang được sử dụng legacy.
	public bool 个人商店是否使用中
	{
		get
		{
			return _personalShopInUse;
		}
		set
		{
			_personalShopInUse = value;
		}
	}

	// Nghiệp vụ: xác định shop cá nhân đang được nhân vật khác sử dụng trong giao dịch.
	public bool IsPersonalShopInUse { get => _personalShopInUse; set => _personalShopInUse = value; }

	public byte[] 商店名
	{
		get
		{
			return _shopNameBytes;
		}
		set
		{
			_shopNameBytes = value;
		}
	}

	// Nghiệp vụ: cung cấp tên shop cá nhân đã mã hóa để hiển thị cho người chơi khác.
	public byte[] ShopNameBytes { get => _shopNameBytes; set => _shopNameBytes = value; }

	public ConcurrentDictionary<long, 个人商店物品类> 商店物品列表
	{
		get
		{
			return _shopItems;
		}
		set
		{
			_shopItems = value;
		}
	}

	// Nghiệp vụ: quản lý danh sách vật phẩm và giá bán của shop cá nhân.
	public ConcurrentDictionary<long, 个人商店物品类> ShopItems { get => _shopItems; set => _shopItems = value; }

	public 个人商店类()
	{
		_shopItems = new ConcurrentDictionary<long, 个人商店物品类>();
	}

	public void Dispose()
	{
		if (商店物品列表 != null)
		{
			商店物品列表.Clear();
			商店物品列表 = null;
		}
		商店名 = null;
		进入人 = null;
	}
}
