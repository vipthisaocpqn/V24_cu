using System;
using System.Timers;

namespace xxjhServer;

public class 世界BOSS : IDisposable
{
	private readonly System.Timers.Timer _worldBossSpawnTimer;

	private System.Timers.Timer _worldBossDespawnTimer;

	private readonly DateTime _spawnDeadline;

	private int _spawnCountdownSeconds = 0;

	private DateTime _despawnDeadline;

	private int _despawnCountdownSeconds = 0;

	public 世界BOSS()
	{
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "世界BOSS");
			}
			_spawnDeadline = DateTime.Now.AddMinutes(World.BOSS攻城倒计时);
			_worldBossSpawnTimer = new System.Timers.Timer(20000.0);
			_worldBossSpawnTimer.Elapsed += HandleWorldBossSpawnTimer;
			_worldBossSpawnTimer.Enabled = true;
			_worldBossSpawnTimer.AutoReset = true;
			HandleWorldBossSpawnTimer(null, null);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "世界BOSS 出错：" + ex);
		}
	}

	// Nghiệp vụ: đếm ngược và triệu hồi thế giới BOSS.
	public void HandleWorldBossSpawnTimer(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "世界BOSS时间结束事件1");
		}
		try
		{
			int num = (_spawnCountdownSeconds = (int)_spawnDeadline.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendOtherActivityCountdown(_spawnCountdownSeconds);
			}
		World.BroadcastSystemNotice("距离[世界BOSS]入侵,还剩下[" + _spawnCountdownSeconds + "]秒，出现在[" + 坐标Class.GetMapName(World.世界BOSS出现地图) + "]..", 6, "公告");
			if (_spawnCountdownSeconds <= 0)
			{
				_worldBossSpawnTimer.Enabled = false;
				_worldBossSpawnTimer.Close();
				_worldBossSpawnTimer.Dispose();
				World.AddNpc(World.世界BOSS怪物ID, World.世界BOSS坐标X, World.世界BOSS坐标Y, World.世界BOSS出现地图);
				World.AddNpc(World.世界BOSS怪物ID, 228f, 861f, World.世界BOSS出现地图);
				_despawnDeadline = DateTime.Now.AddMinutes(World.世界BOSS攻城时间);
				_worldBossDespawnTimer = new System.Timers.Timer(30000.0);
				_worldBossDespawnTimer.Elapsed += HandleWorldBossDespawnTimer;
				_worldBossDespawnTimer.Enabled = true;
				_worldBossDespawnTimer.AutoReset = true;
			}
		}
		catch
		{
		}
	}

	// Nghiệp vụ: đếm ngược kết thúc và dọn thế giới BOSS.
	public void HandleWorldBossDespawnTimer(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "BOSS攻城系统_时间结束事件2");
		}
		try
		{
			int num = (_despawnCountdownSeconds = (int)_despawnDeadline.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.SendSystemMessage("距离[世界boss]逃离,还剩下[" + _despawnCountdownSeconds + "]秒，勇士们努力干吧!", 3, "系统提示");
			}
			if (_despawnCountdownSeconds <= 0)
			{
				_worldBossDespawnTimer.Enabled = false;
				_worldBossDespawnTimer.Close();
				_worldBossDespawnTimer.Dispose();
				Dispose();
			}
		}
		catch
		{
		}
	}

	public void Dispose()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "世界boss-Dispose");
		}
		if (_worldBossSpawnTimer != null)
		{
			_worldBossSpawnTimer.Enabled = false;
			_worldBossSpawnTimer.Close();
			_worldBossSpawnTimer.Dispose();
		}
		if (_worldBossDespawnTimer != null)
		{
			_worldBossDespawnTimer.Enabled = false;
			_worldBossDespawnTimer.Close();
			_worldBossDespawnTimer.Dispose();
		}
		World.世界boss = null;
		World.delBoss(World.世界BOSS出现地图, World.世界BOSS怪物ID);
		World.BroadcastSystemNotice("本次世界boss已结束。期待下次的到来！", 6, "公告");
		Form1.WriteLine(22, "世界boss活动结束");
	}

	// wrapper tương thích cho timer triệu hồi thế giới BOSS.
	public void 时间结束事件1(object source, ElapsedEventArgs e) => HandleWorldBossSpawnTimer(source, e);
	// wrapper tương thích cho timer kết thúc thế giới BOSS.
	public void 时间结束事件2(object source, ElapsedEventArgs e) => HandleWorldBossDespawnTimer(source, e);
}
