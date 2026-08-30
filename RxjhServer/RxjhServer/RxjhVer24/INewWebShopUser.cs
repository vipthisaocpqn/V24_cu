using System.Collections.Generic;

namespace xxjhVer23;

public interface INewWebShopUser
{
	int ID_ToanServerCuaNhanVat { get; }

	string Userid { get; }

	int FLD_xXPIONT { get; }

	int FLD_xXPIONTX { get; }

	void 查百宝阁元宝数();

	bool CheckSingleItemBackpackSpace(INewWebShopSaleItem saleItem, int count);

	bool CheckMultipleItemsBackpackSpace(List<INewWebShopSaleItem> saleItems, List<int> counts);

	void DistributeSingleItemToBackpack(INewWebShopSaleItem saleItem, int count);

	void DistributeMultipleItemsToBackpack(List<INewWebShopSaleItem> saleItems, List<int> counts);

	void SendFullPacket(byte[] fullPacket);
}
