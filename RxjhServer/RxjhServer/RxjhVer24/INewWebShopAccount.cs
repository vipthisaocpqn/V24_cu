using System.Collections.Generic;

namespace xxjhVer23;

internal interface INewWebShopAccount
{
	INewWebShopUser NewWebShopUser { get; }

	string AccountName { get; }

	int UdefineFunds { get; }

	int xxPiont { get; }

	int GiftedxxPiont { get; }

	List<INewWebShopSaleItem> PurchasedItemList { get; }
}
