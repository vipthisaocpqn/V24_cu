using System;
using System.Collections.Concurrent;

namespace xxjhServer;

public class 个人商店类 : IDisposable
{
	public Players 进入人;

	public int 商店类型;

	private bool _personalShopEnabled;

	private bool _personalShopInUse;

	private byte[] _shopNameBytes;

	private ConcurrentDictionary<long, 个人商店物品类> _shopItems;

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
