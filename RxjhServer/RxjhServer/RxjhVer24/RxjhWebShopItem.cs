using System.Collections.Generic;
using System.Data.SqlClient;

namespace xxjhVer23;

internal class xxjhWebShopItem : INewWebShopSaleItem
{
	public int FLD_SALE_ID { get; set; }

	public int FLD_ITEM_ID { get; set; }

	public string FLD_ITEM_NAME { get; set; } = "";


	public string FLD_ITEM_DESC { get; set; } = "";


	public int FLD_SALE_PRICE { get; set; }

	public int FLD_SALE_PRICE_TYPE { get; set; }

	public int FLD_SALE_TYPE1 { get; set; }

	public int FLD_SALE_TYPE2 { get; set; }

	public int FLD_ITEM_MAGIC { get; set; }

	public int FLD_ITEM_MAGIC1 { get; set; }

	public int FLD_ITEM_MAGIC2 { get; set; }

	public int FLD_ITEM_MAGIC3 { get; set; }

	public int FLD_ITEM_MAGIC4 { get; set; }

	public int FLD_INTExMEDIATE_SOUL_ATTxIBUTE { get; set; }

	public int FLD_SOUL_AWAKENING_STAGE { get; set; }

	public int FLD_EVOLUTION_LEVEL { get; set; }

	public int FLD_FOUx_GODS_POWEx { get; set; }

	public int FLD_IS_BOUND { get; set; }

	public int FLD_AVAILABLE_DAYS { get; set; }

	internal static List<INewWebShopSaleItem> GetSaleItems(string connectionString)
	{
		string cmdText = "SELECT * FROM xXJH_WEB_SHOP_ITEM";
		List<INewWebShopSaleItem> list = new List<INewWebShopSaleItem>();
		using SqlConnection sqlConnection = new SqlConnection(connectionString);
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		sqlConnection.Open();
		SqlDataReader sqlDataxeader = sqlCommand.ExecuteReader();
		while (sqlDataxeader.Read())
		{
			xxjhWebShopItem item = new xxjhWebShopItem
			{
				FLD_SALE_ID = (int)sqlDataxeader["FLD_SALE_ID"],
				FLD_ITEM_ID = (int)sqlDataxeader["FLD_ITEM_ID"],
				FLD_ITEM_NAME = (string)sqlDataxeader["FLD_ITEM_NAME"],
				FLD_ITEM_DESC = (string)sqlDataxeader["FLD_ITEM_DESC"],
				FLD_SALE_PRICE = (int)sqlDataxeader["FLD_SALE_PRICE"],
				FLD_SALE_PRICE_TYPE = (int)sqlDataxeader["FLD_SALE_PRICE_TYPE"],
				FLD_SALE_TYPE1 = (int)sqlDataxeader["FLD_SALE_TYPE1"],
				FLD_SALE_TYPE2 = (int)sqlDataxeader["FLD_SALE_TYPE2"],
				FLD_ITEM_MAGIC = (int)sqlDataxeader["FLD_ITEM_MAGIC"],
				FLD_ITEM_MAGIC1 = (int)sqlDataxeader["FLD_ITEM_MAGIC1"],
				FLD_ITEM_MAGIC2 = (int)sqlDataxeader["FLD_ITEM_MAGIC2"],
				FLD_ITEM_MAGIC3 = (int)sqlDataxeader["FLD_ITEM_MAGIC3"],
				FLD_ITEM_MAGIC4 = (int)sqlDataxeader["FLD_ITEM_MAGIC4"],
				FLD_INTExMEDIATE_SOUL_ATTxIBUTE = (int)sqlDataxeader["FLD_INTExMEDIATE_SOUL_ATTxIBUTE"],
				FLD_SOUL_AWAKENING_STAGE = (int)sqlDataxeader["FLD_SOUL_AWAKENING_STAGE"],
				FLD_EVOLUTION_LEVEL = (int)sqlDataxeader["FLD_EVOLUTION_LEVEL"],
				FLD_FOUx_GODS_POWEx = (int)sqlDataxeader["FLD_FOUx_GODS_POWEx"],
				FLD_IS_BOUND = (int)sqlDataxeader["FLD_IS_BOUND"],
				FLD_AVAILABLE_DAYS = (int)sqlDataxeader["FLD_AVAILABLE_DAYS"]
			};
			list.Add(item);
		}
		return list;
	}
}
