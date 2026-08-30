using System;
using System.Timers;

namespace xxjhServer;

public class 猜拳系统 : IDisposable
{
	private System.Timers.Timer _rpsTimer;

	private DateTime _roundDeadline;

	private int _countdownSeconds = 0;

	public 猜拳系统()
	{
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "猜拳系统错误1");
			}
			_roundDeadline = DateTime.Now.AddMinutes(World.DemNguocOanTuTi);
			_rpsTimer = new System.Timers.Timer(10000.0);
			_rpsTimer.Elapsed += HandlexockPaperScissorsTimer;
			_rpsTimer.Enabled = true;
			_rpsTimer.AutoReset = true;
			HandlexockPaperScissorsTimer(null, null);
		}
		catch
		{
			Form1.WriteLine(0, "猜拳系统错误2");
		}
	}

	// Nghiệp vụ: xử lý vòng đời timer của trò chơi kéo-búa-bao.
	public void HandlexockPaperScissorsTimer(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "猜拳系统错误3");
		}
		try
		{
			int num = (_countdownSeconds = (int)_roundDeadline.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendOtherActivityCountdown(_countdownSeconds);
				value.SendSystemMessage("距离猜拳开奖还剩下[" + _countdownSeconds + "]秒，亲们准备好了吗？", 10, "猜拳");
				value.SendSystemMessage("购买命令 !猜拳 石头 元宝数", 7, "猜拳");
				value.SendSystemMessage("买1赔" + World.HeSoNhanCashCuaOanTuTi + ",赌一赌吉普变路虎,搏一搏单车变摩托.", 3, "猜拳");
			}
			if (_countdownSeconds > 0)
			{
				return;
			}
			_rpsTimer.Enabled = false;
			_rpsTimer.Close();
			_rpsTimer.Dispose();
			int 石头总元宝数 = World.石头总元宝数;
			int 剪刀总元宝数 = World.剪刀总元宝数;
			int 布总元宝数 = World.布总元宝数;
			int num2 = new Random().Next(1, World.TyLeHoanTraCuaOanTuTi);
			int num3 = 0;
			num3 = ((num2 <= 0 || num2 >= 20) ? Math.Min(Math.Min(石头总元宝数, 剪刀总元宝数), 布总元宝数) : Math.Max(Math.Max(石头总元宝数, 剪刀总元宝数), 布总元宝数));
			if (World.剪刀石头布元开奖 != 0)
			{
				num3 = World.剪刀石头布元开奖;
			}
			if (num3 == World.石头总元宝数)
			{
				World.BroadcastSystemNotice("本期猜拳开奖为[石头]", 10, "猜拳");
				World.BroadcastSystemNotice("本期猜拳开奖为[石头]", 3, "猜拳");
				World.BroadcastSystemNotice("本期猜拳开奖为[石头]", 7, "猜拳");
			}
			else if (num3 == World.剪刀总元宝数)
			{
				World.BroadcastSystemNotice("本期猜拳开奖为[剪刀]", 10, "猜拳");
				World.BroadcastSystemNotice("本期猜拳开奖为[剪刀]", 3, "猜拳");
				World.BroadcastSystemNotice("本期猜拳开奖为[剪刀]", 7, "猜拳");
			}
			else if (num3 == World.布总元宝数)
			{
				World.BroadcastSystemNotice("本期猜拳开奖为[布]", 10, "猜拳");
				World.BroadcastSystemNotice("本期猜拳开奖为[布]", 3, "猜拳");
				World.BroadcastSystemNotice("本期猜拳开奖为[布]", 7, "猜拳");
			}
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (num3 == World.石头总元宝数)
				{
					if (value2.ChoiOanTuTi == "石头")
					{
						value2.AuditGoldData(value2.CashOanTuTi * World.HeSoNhanCashCuaOanTuTi, 1, "猜拳");
						value2.SendSystemMessage("恭喜你猜拳赢了,获得" + value2.CashOanTuTi * World.HeSoNhanCashCuaOanTuTi + "元宝", 3, "猜拳");
						World.BroadcastSystemNotice("恭喜玩家≮" + value2.UserName + "≯石头剪刀布赢了,获得[" + value2.CashOanTuTi * World.HeSoNhanCashCuaOanTuTi + "]元宝", 10, "猜拳");
						value2.ChoiOanTuTi = string.Empty;
					}
				}
				else if (num3 == World.剪刀总元宝数)
				{
					if (value2.ChoiOanTuTi == "剪刀")
					{
						value2.AuditGoldData(value2.CashOanTuTi * World.HeSoNhanCashCuaOanTuTi, 1, "猜拳");
						value2.SendSystemMessage("恭喜你猜拳赢了,获得" + value2.CashOanTuTi * World.HeSoNhanCashCuaOanTuTi + "元宝", 3, "猜拳");
						World.BroadcastSystemNotice("恭喜玩家≮" + value2.UserName + "≯石头剪刀布赢了,获得[" + value2.CashOanTuTi * World.HeSoNhanCashCuaOanTuTi + "]元宝", 10, "猜拳");
						value2.ChoiOanTuTi = string.Empty;
					}
				}
				else if (num3 == World.布总元宝数 && value2.ChoiOanTuTi == "布")
				{
					value2.AuditGoldData(value2.CashOanTuTi * World.HeSoNhanCashCuaOanTuTi, 1, "猜拳");
					value2.SendSystemMessage("恭喜你猜拳赢了,获得" + value2.CashOanTuTi * World.HeSoNhanCashCuaOanTuTi + "元宝", 3, "猜拳");
					World.BroadcastSystemNotice("恭喜玩家≮" + value2.UserName + "≯石头剪刀布赢了,获得[" + value2.CashOanTuTi * World.HeSoNhanCashCuaOanTuTi + "]元宝", 10, "猜拳");
					value2.ChoiOanTuTi = string.Empty;
				}
				if (value2.ChoiOanTuTi != string.Empty)
				{
					value2.SendSystemMessage("很抱歉本局你猜拳输了，不要灰心总是会赢得！", 3, "猜拳");
					value2.ChoiOanTuTi = string.Empty;
				}
			}
			World.猜拳.Dispose();
		}
		catch
		{
			Form1.WriteLine(0, "猜拳系统错误4");
		}
	}

	public void Dispose()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "猜拳系统错误5");
		}
		if (_rpsTimer != null)
		{
			_rpsTimer.Enabled = false;
			_rpsTimer.Close();
			_rpsTimer.Dispose();
		}
		World.剪刀总元宝数 = 0;
		World.石头总元宝数 = 0;
		World.布总元宝数 = 0;
		World.剪刀石头布元开奖 = 0;
		World.猜拳 = null;
	}

	// wrapper tương thích cho timer trò chơi kéo-búa-bao.
	public void 时间结束事件1(object source, ElapsedEventArgs e) => HandlexockPaperScissorsTimer(source, e);
}
