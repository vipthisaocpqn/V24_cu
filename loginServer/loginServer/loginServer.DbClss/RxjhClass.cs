using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using loginServer.HelperTools;

namespace loginServer.DbClss
{
	public class RxjhClass
	{
		// Tra cứu địa chỉ khu vực từ IP để hiển thị và kiểm soát đăng nhập.
		// Nghiệp vụ: lấy địa chỉ IP đã ghi nhận của tài khoản người dùng.
		public static string GetUserIpadds(string ip)
		{
			try
			{
				return new IPScaner().IPLocation(Application.StartupPath + "\\QQWry.Dat", ip);
			}
			catch
			{
				return "";
			}
		}

		// Giảm trạng thái khóa tạm thời của các tài khoản trong database tài khoản.
		// Nghiệp vụ: cập nhật trạng thái tạm thời của các tài khoản đăng nhập.
		public static void SetUserIdZT()
		{
			DBA.ExeSqlCommand("UPDATE TBL_ACCOUNT SET FLD_ZT=FLD_ZT-1 WHERE FLD_ZT>0", "rxjhaccount");
		}

		// wrapper tương thích cho cập nhật IP đăng nhập tài khoản legacy.
		public static void 更新登陆IP(string accountId, string clientIp) => UpdateLoginIp(accountId, clientIp);

		// Cập nhật IP đăng nhập mới nhất của tài khoản vào database tài khoản.
		// Nghiệp vụ: lưu IP đăng nhập mới cho tài khoản.
		public static void UpdateLoginIp(string Userid, string ip)
		{
			DBA.RunProc(new SqlConnection(DBA.getstrConnection("rxjhaccount")), "XWWL_UPDATE_ACCOUNT_LOGINIP", new SqlParameter[2]
			{
				DBA.MakeInParam("@id", SqlDbType.VarChar, 30, Userid),
				DBA.MakeInParam("@ip", SqlDbType.VarChar, 30, ip)
			});
		}

		// Đưa cờ online của tài khoản về trạng thái ngoại tuyến sau khi kết thúc phiên.
		// Nghiệp vụ: đánh dấu tài khoản đang trực tuyến trong hệ thống.
		public static void SetUserIdONLINE(string accountId)
		{
			DBA.ExeSqlCommand("UPDATE TBL_ACCOUNT SET FLD_ONLINE=0 where FLD_ID='" + accountId + "'");
		}

		// Xác thực thông tin tài khoản và trả về trạng thái đăng nhập tương ứng.
		// Nghiệp vụ: xác thực tài khoản và trả về mã kết quả đăng nhập.
		public static int GetUserId(string accountId, string password, string clientIp)
		{
			string sqlCommand = "EXEC   CHECK_ACCOUNT   '" + accountId + "','" + clientIp + "'";
			string sqlCommand2 = "UPDATE   TBL_ACCOUNT   SET   FLD_ONLINE=1   where   FLD_ID='" + accountId + "'";
			DBA.ExeSqlCommand(sqlCommand2);
			DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand);
			if (dBToDataTable == null)
			{
				return -1;
			}
			if (dBToDataTable.Rows.Count == 0)
			{
				dBToDataTable.Dispose();
				return -1;
			}
			string text;
			if (password.Length >= 36)
			{
				byte[] array = new byte[12]
				{
					170, 171, 172, 173, 174, 175, 186, 187, 188, 189,
					190, 191
				};
				text = BitConverter.ToString(new MD5CryptoServiceProvider().ComputeHash(Encoding.ASCII.GetBytes(dBToDataTable.Rows[0]["FLD_PASSWORD"].ToString()))).Replace("-", "").ToLower();
				int num = Convert.ToInt32(password.Remove(2, password.Length - 2), 16);
				int num2 = array[num];
				byte[] array2 = Converter.hexStringToByte(password);
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] ^= (byte)num2;
				}
				string text2 = Converter.ToString(array2).Replace("   ", "").ToLower();
				password = text2.Substring(2, text2.Length - 4);
				Console.WriteLine(text2.Substring(2, text2.Length - 4));
			}
			else
			{
				text = dBToDataTable.Rows[0]["FLD_PASSWORD"].ToString();
			}
			if (text != password)
			{
				dBToDataTable.Dispose();
				return 0;
			}
			if (int.Parse(dBToDataTable.Rows[0]["FLD_ZT"].ToString()) != 0)
			{
				return int.Parse(dBToDataTable.Rows[0]["FLD_ZT"].ToString());
			}
			dBToDataTable.Dispose();
			return -99;
		}

		// Kiểm tra chuỗi tên tài khoản có đúng tập ký tự được LoginServer cho phép.
		// Nghiệp vụ: chuẩn hóa chuỗi đầu vào web trước khi xử lý dữ liệu tài khoản.
		public static int ReplaceComma(string WebString)
		{
			if (Regex.IsMatch(WebString, "^(?:[\\u4e00-\\u9fa5]*\\w*\\s*)+$"))
			{
				return 0;
			}
			return -1;
		}

		// Kiểm tra chuỗi chữ thường dùng trong bước chống dữ liệu đăng nhập bất hợp lệ.
		// Nghiệp vụ: kiểm tra điều kiện ký tự đặc biệt trong dữ liệu tài khoản.
		public static int DAXIE(string WebString)
		{
			if (Regex.IsMatch(WebString, "^[a-z0-9]+$"))
			{
				return 0;
			}
			Form1.WriteLine(5, "用户非法复制注入[" + WebString + "]拦截成功");
			return -1;
		}

		// Kiểm tra một địa chỉ IP có nằm trong danh sách cấm đăng nhập hay không.
		// Nghiệp vụ: kiểm tra trạng thái cấm của địa chỉ IP người dùng.
		public static int GetUserIP(string ip)
		{
			DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 封IP表 WHERE FLD_BANEDIP='" + ip + "'");
			if (dBToDataTable != null && dBToDataTable.Rows.Count != 0)
			{
				return -1;
			}
			return 0;
		}

		// Kiểm tra một dải IP có nằm trong danh sách cấm đăng nhập hay không.
		// Nghiệp vụ: kiểm tra trạng thái cấm của IP mạng hoặc dải IP người dùng.
		public static int GetUserNIP(string nip)
		{
			DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 封IP表 WHERE FLD_BANEDNIP='" + nip + "'");
			if (dBToDataTable != null && dBToDataTable.Rows.Count != 0)
			{
				return -1;
			}
			return 0;
		}

		// So sánh hai chuỗi định danh theo quy tắc tương thích của server.
		public unsafe static bool IsEquals(string str1, string str2)
		{
			if (str1.Length != str2.Length)
			{
				return false;
			}
			bool result = true;
			int num = ((str1.Length % 4 != 0) ? (4 - str1.Length % 4) : 0);
			int num2 = ((str2.Length % 4 != 0) ? (4 - str1.Length % 4) : 0);
			int num3 = ((num > num2) ? num : num2);
			int i;
			for (i = 0; i < num3; i++)
			{
				if (i < num)
				{
					str1 += "  ";
				}
				if (i < num2)
				{
					str2 += "  ";
				}
			}
			fixed (char* ptr = str1)
			{
				fixed (char* ptr3 = str2)
				{
					char* ptr2 = ptr;
					char* ptr4 = ptr3;
					while (i < str1.Length)
					{
						if (*(long*)ptr2 != *(long*)ptr4)
						{
							result = false;
							break;
						}
						i += 4;
						ptr2 += 4;
						ptr4 += 4;
					}
				}
			}
			return result;
		}

		// wrapper tương thích cho tra cứu mã phân khu tài khoản legacy.
		public static string 得到分区ID(string accountId) => GetRegionId(accountId);

		// Tra cứu mã phân khu được gán cho tài khoản trong database tài khoản.
		// Nghiệp vụ: lấy mã phân khu GameServer được phân phối cho tài khoản.
		public static string GetRegionId(string account)
		{
			DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM TBL_ACCOUNT WHERE FLD_ID='" + account + "'");
			string result = "";
			if (dBToDataTable != null)
			{
				if (dBToDataTable.Rows.Count == 0)
				{
					dBToDataTable.Dispose();
					return result;
				}
				string result2 = dBToDataTable.Rows[0]["FLD_FQ"].ToString();
				dBToDataTable.Dispose();
				return result2;
			}
			dBToDataTable.Dispose();
			return result;
		}
	}
}
