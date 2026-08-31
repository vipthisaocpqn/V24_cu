using System.Collections.Generic;
using System.Data.SqlClient;

namespace xxjhVer23;

internal class xxjhWebShopMenu : ICustomMenu
{
	public Dictionary<string, int> MainMenu { get; set; } = new Dictionary<string, int>();


	public Dictionary<int, string> MainMenuCopy { get; set; } = new Dictionary<int, string>();


	public Dictionary<int, string> SubMenu { get; set; } = new Dictionary<int, string>();


	internal static ICustomMenu GetCustomMenus(string connectionString)
	{
		string cmdText = "SELECT MainMenuName, MainMenuID FROM xXJH_WEB_SHOP_MAIN_MENU";
		string cmdText2 = "SELECT SubMenuID, SubMenuName, MainMenuID FROM xXJH_WEB_SHOP_SUB_MENU";
		xxjhWebShopMenu rxjhWebShopMenu = new xxjhWebShopMenu();
		using (SqlConnection sqlConnection = new SqlConnection(connectionString))
		{
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			SqlCommand sqlCommand2 = new SqlCommand(cmdText2, sqlConnection);
			sqlConnection.Open();
			SqlDataReader sqlDataxeader = sqlCommand.ExecuteReader();
			while (sqlDataxeader.Read())
			{
				string text = sqlDataxeader["MainMenuName"].ToString();
				int num = (int)sqlDataxeader["MainMenuID"];
				rxjhWebShopMenu.MainMenu.Add(text, num);
				rxjhWebShopMenu.MainMenuCopy.Add(num, text);
			}
			sqlDataxeader.Close();
			SqlDataReader sqlDataxeader2 = sqlCommand2.ExecuteReader();
			while (sqlDataxeader2.Read())
			{
				int key = (int)sqlDataxeader2["SubMenuID"];
				string text2 = sqlDataxeader2["SubMenuName"].ToString();
				int key2 = (int)sqlDataxeader2["MainMenuID"];
				text2 = rxjhWebShopMenu.MainMenuCopy[key2] + "_" + text2;
				rxjhWebShopMenu.SubMenu.Add(key, text2);
			}
			sqlDataxeader2.Close();
		}
		return rxjhWebShopMenu;
	}
}
