using System;
using System.Collections.Generic;
using System.Timers;

namespace xxjhServer;

public class 野外BOSS : IDisposable
{
	// Nghiệp vụ: mốc triệu hồi BOSS ngoài bản đồ.
	private DateTime _fieldBossSpawnTime;

	// Nghiệp vụ: mốc kết thúc thời gian BOSS tồn tại.
	private DateTime _fieldBossDespawnTime;

	// Nghiệp vụ: timer đếm ngược đến lúc triệu hồi BOSS.
	private System.Timers.Timer _fieldBossSpawnTimer;

	// Nghiệp vụ: timer theo dõi thời gian BOSS đang hoạt động.
	private System.Timers.Timer _fieldBossActiveTimer;

	// Nghiệp vụ: danh sách quái BOSS được tạo để dọn khi sự kiện kết thúc.
	private List<NpcClass> _fieldBossMonsters = new List<NpcClass>();

	private bool _isDisposed = false;

	public 野外BOSS()
	{
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(17, "野外BOSS初始化事件");
			}
			string[] array = World.野外BOSS配置.Split('/');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(';');
				if (array2.Length != 0)
				{
					string mapName = 坐标Class.GetMapName(Convert.ToInt32(array2[0]));
					string monSterName = MonSterClss.GetMonSterName(Convert.ToInt32(array2[1]));
					string 内容 = string.Format(World.野外BOSS倒计时 + "分钟后,{0}野外将出现BOSS怪物{1}", new object[2] { mapName, monSterName });
					World.BroadcastSystemNotice(内容, 6, "公告");
				}
			}
			_fieldBossSpawnTime = DateTime.Now.AddMinutes(World.野外BOSS倒计时);
			_fieldBossSpawnTimer = new System.Timers.Timer(10000.0);
			_fieldBossSpawnTimer.Elapsed += HandleFieldBossSpawnTimer;
			_fieldBossSpawnTimer.Enabled = true;
			_fieldBossSpawnTimer.AutoReset = true;
			HandleFieldBossSpawnTimer(null, null);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "野外BOSS初始化事件出错：" + ex);
		}
	}

	// Nghiệp vụ: đếm ngược triệu hồi BOSS ngoài map.
	public void HandleFieldBossSpawnTimer(object sender, ElapsedEventArgs e)
	{
		if (_isDisposed)
		{
			return;
		}
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(17, "野外BOSS结束事件1");
		}
		try
		{
			int num = (int)_fieldBossSpawnTime.Subtract(DateTime.Now).TotalSeconds;
			if (num > 0)
			{
				return;
			}
			_fieldBossSpawnTimer.Stop();
			_fieldBossSpawnTimer.Elapsed -= HandleFieldBossSpawnTimer;
			_fieldBossSpawnTimer.Dispose();
			_fieldBossSpawnTimer = null;
			string[] array = World.野外BOSS配置.Split('/');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(';');
				if (array2.Length != 0)
				{
					NpcClass item = World.AddNpc(Convert.ToInt32(array2[1]), Convert.ToInt32(array2[2]), Convert.ToInt32(array2[3]), Convert.ToInt32(array2[0]), 0, 0, isOneTimeMonster: true, 3600);
					_fieldBossMonsters.Add(item);
					string mapName = 坐标Class.GetMapName(Convert.ToInt32(array2[0]));
					string monSterName = MonSterClss.GetMonSterName(Convert.ToInt32(array2[1]));
					string 内容 = string.Format("{0}野外出现BOSS怪物{1}", new object[2] { mapName, monSterName });
		World.BroadcastSystemNotice(内容, 6, "公告");
				}
			}
			_fieldBossDespawnTime = DateTime.Now.AddMinutes(World.野外BOSS总时间);
			_fieldBossActiveTimer = new System.Timers.Timer(10000.0);
			_fieldBossActiveTimer.Elapsed += HandleFieldBossDespawnTimer;
			_fieldBossActiveTimer.Enabled = true;
			_fieldBossActiveTimer.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "野外BOSS结束事件1出错：" + ex);
		}
	}

	// Nghiệp vụ: đếm ngược kết thúc và xóa BOSS ngoài map.
	public void HandleFieldBossDespawnTimer(object sender, ElapsedEventArgs e)
	{
		if (_isDisposed)
		{
			return;
		}
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(17, "野外BOSS结束事件2");
		}
		try
		{
			int num = (int)_fieldBossDespawnTime.Subtract(DateTime.Now).TotalSeconds;
			if (num > 0)
			{
				return;
			}
			_fieldBossActiveTimer.Stop();
			_fieldBossActiveTimer.Elapsed -= HandleFieldBossDespawnTimer;
			_fieldBossActiveTimer.Dispose();
			_fieldBossActiveTimer = null;
			if (_fieldBossMonsters != null && _fieldBossMonsters.Count > 0)
			{
				List<NpcClass> list = new List<NpcClass>(_fieldBossMonsters);
				foreach (NpcClass item in list)
				{
					try
					{
						World.xemoveEventMonstersByMapAndType(item.xxjh_Map, item.FLD_BOSS);
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "删除BOSS失败: " + ex.Message);
					}
				}
				_fieldBossMonsters.Clear();
			}
			_isDisposed = true;
			World.野外boss = null;
		}
		catch (Exception ex2)
		{
			Form1.WriteLine(1, "野外BOSS结束事件2出错：" + ex2);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_isDisposed)
		{
			return;
		}
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(17, "野外BOSS内存释放事件");
		}
		if (disposing)
		{
			if (_fieldBossSpawnTimer != null)
			{
				_fieldBossSpawnTimer.Stop();
				_fieldBossSpawnTimer.Elapsed -= HandleFieldBossSpawnTimer;
				_fieldBossSpawnTimer.Dispose();
				_fieldBossSpawnTimer = null;
			}
			if (_fieldBossActiveTimer != null)
			{
				_fieldBossActiveTimer.Stop();
				_fieldBossActiveTimer.Elapsed -= HandleFieldBossDespawnTimer;
				_fieldBossActiveTimer.Dispose();
				_fieldBossActiveTimer = null;
			}
			if (_fieldBossMonsters != null && _fieldBossMonsters.Count > 0)
			{
				List<NpcClass> list = new List<NpcClass>(_fieldBossMonsters);
				foreach (NpcClass item in list)
				{
					try
					{
						World.xemoveEventMonstersByMapAndType(item.xxjh_Map, item.FLD_BOSS);
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "Dispose中删除BOSS失败: " + ex.Message);
					}
				}
				_fieldBossMonsters.Clear();
			}
			World.野外boss = null;
		}
		_isDisposed = true;
	}

	~野外BOSS()
	{
		Dispose(disposing: false);
	}

	// wrapper tương thích cho timer triệu hồi BOSS ngoài map.
	public void 时间结束事件1(object sender, ElapsedEventArgs e) => HandleFieldBossSpawnTimer(sender, e);
	// wrapper tương thích cho timer kết thúc BOSS ngoài map.
	public void 时间结束事件2(object sender, ElapsedEventArgs e) => HandleFieldBossDespawnTimer(sender, e);
}
