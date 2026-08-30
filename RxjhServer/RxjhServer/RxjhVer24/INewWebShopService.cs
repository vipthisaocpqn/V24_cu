namespace xxjhVer23;

public interface INewWebShopService
{
	void xeloadSaleItemAndCustomMenu();

	void OnProcessFullPacket(INewWebShopUser user, byte[] fullPacket);

	void OnUserExit(INewWebShopUser user);
}
