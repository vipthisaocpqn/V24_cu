namespace xxjhVer23;

public static class NewWebShopService
{
	// Nghiệp vụ: tạo dịch vụ web shop với cấu hình server và database.
	public static INewWebShopService Create(int serverId, int serverGroupId, string webShopURL, SqlConnectInfo sqlConnectInfo)
	{
		return new NewWebShop(serverId, serverGroupId, webShopURL, SqlConnectInfo.GetSqlConnectString(sqlConnectInfo));
	}
}
