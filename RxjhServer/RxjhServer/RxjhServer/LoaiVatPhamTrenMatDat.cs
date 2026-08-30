using System;
using System.Collections.Concurrent;
using System.Timers;

namespace xxjhServer;

public class LoaiVatPhamTrenMatDat : IDisposable
{
	private System.Timers.Timer npcyd;

	public ConcurrentDictionary<int, Players> PlayList;

	public long id;

	private DateTime _time;

	private LoaiVatPham _groundItem;

	private byte[] _groundItemBytes;

	private float _xxjh_X;

	private float _xxjh_Y;

	private float _xxjh_Z;

	private int _xxjh_Map;

	private Players _itemPriorityPlayer;

	private int _itemSource;

	private int int_1;

	private int _isBoss;

	private int int_2;

	private string int_3;

	private string int_4;

	public DateTime time
	{
		get
		{
			return _time;
		}
		set
		{
			_time = value;
		}
	}

	public LoaiVatPham 物品
	{
		get
		{
			return _groundItem;
		}
		set
		{
			_groundItem = value;
		}
	}

	public byte[] 物品_byte
	{
		get
		{
			return _groundItemBytes;
		}
		set
		{
			_groundItemBytes = value;
		}
	}

	public float xxjh_X
	{
		get
		{
			return _xxjh_X;
		}
		set
		{
			_xxjh_X = value;
		}
	}

	public float xxjh_Y
	{
		get
		{
			return _xxjh_Y;
		}
		set
		{
			_xxjh_Y = value;
		}
	}

	public float xxjh_Z
	{
		get
		{
			return _xxjh_Z;
		}
		set
		{
			_xxjh_Z = value;
		}
	}

	public int xxjh_Map
	{
		get
		{
			return _xxjh_Map;
		}
		set
		{
			_xxjh_Map = value;
		}
	}

	public Players 物品优先权
	{
		get
		{
			return _itemPriorityPlayer;
		}
		set
		{
			_itemPriorityPlayer = value;
		}
	}

	public int 物品来源
	{
		get
		{
			return _itemSource;
		}
		set
		{
			_itemSource = value;
		}
	}

	public int 怪物PID
	{
		get
		{
			return int_1;
		}
		set
		{
			int_1 = value;
		}
	}

	public int 是否BOSS
	{
		get
		{
			return _isBoss;
		}
		set
		{
			_isBoss = value;
		}
	}

	public int 开启公告
	{
		get
		{
			return int_2;
		}
		set
		{
			int_2 = value;
		}
	}

	public string 怪物名字
	{
		get
		{
			return int_3;
		}
		set
		{
			int_3 = value;
		}
	}

	public string 物品名字
	{
		get
		{
			return int_4;
		}
		set
		{
			int_4 = value;
		}
	}

	public void Dispose()
	{
		try
		{
			if (npcyd != null)
			{
				npcyd.Enabled = false;
				npcyd.Close();
				npcyd.Dispose();
				npcyd = null;
			}
			if (PlayList != null)
			{
				PlayList.Clear();
			}
			PlayList = null;
			物品 = null;
			物品优先权 = null;
		}
		catch (Exception)
		{
		}
	}

	public LoaiVatPhamTrenMatDat(byte[] itemData, float x, float y, float z, int map, Players owner, int source)
	{
		PlayList = new ConcurrentDictionary<int, Players>();
		物品优先权 = owner;
		time = DateTime.Now;
		物品 = new LoaiVatPham(itemData);
		物品_byte = itemData;
		id = BitConverter.ToInt64(物品.GetGlobalItemId(), 0);
		xxjh_X = x;
		xxjh_Y = y;
		xxjh_Z = z;
		xxjh_Map = map;
		物品来源 = source;
		npcyd = new System.Timers.Timer(20000.0);
		npcyd.Elapsed += npcydtheout2;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
	}

	public LoaiVatPhamTrenMatDat(byte[] itemData, float x, float y, float z, int map, Players owner, int source, int monsterId, int enableAnnouncement, string monsterName, string itemName, int isBoss)
	{
		PlayList = new ConcurrentDictionary<int, Players>();
		物品优先权 = owner;
		time = DateTime.Now;
		物品 = new LoaiVatPham(itemData);
		物品_byte = itemData;
		id = BitConverter.ToInt64(物品.GetGlobalItemId(), 0);
		xxjh_X = x;
		xxjh_Y = y;
		xxjh_Z = z;
		xxjh_Map = map;
		物品来源 = source;
		怪物PID = monsterId;
		开启公告 = enableAnnouncement;
		怪物名字 = monsterName;
		物品名字 = itemName;
		是否BOSS = isBoss;
		npcyd = new System.Timers.Timer(20000.0);
		npcyd.Elapsed += npcydtheout2;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
	}

	public void npcydtheout()
	{
		LoaiVatPhamTrenMatDat value;
		try
		{
			if (npcyd != null)
			{
				npcyd.Enabled = false;
				npcyd.Close();
				npcyd.Dispose();
				npcyd = null;
			}
			World.ItmeTeM.TryRemove(id, out value);
			获取范围玩家发送地面消失物品数据包();
		}
		catch
		{
		}
		finally
		{
			World.ItmeTeM.TryRemove(id, out value);
			Dispose();
		}
	}

	public void npcydtheout2(object source, ElapsedEventArgs e)
	{
		LoaiVatPhamTrenMatDat value;
		try
		{
			if (npcyd != null)
			{
				npcyd.Enabled = false;
				npcyd.Close();
				npcyd.Dispose();
				npcyd = null;
			}
			World.ItmeTeM.TryRemove(id, out value);
			获取范围玩家发送地面消失物品数据包();
		}
		catch
		{
		}
		finally
		{
			World.ItmeTeM.TryRemove(id, out value);
			Dispose();
		}
	}

	// Gửi packet vật phẩm mặt đất biến mất tới người chơi trong phạm vi.
	public void SendGroundItemDespawnPacket()
	{
		try
		{
			if (PlayList == null)
			{
				return;
			}
			try
			{
				foreach (Players value in PlayList.Values)
				{
						value.RefreshNearbyGroundItems();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "获取范围玩家发送地面消失物品数据包1 出错：" + ex);
			}
			if (PlayList != null)
			{
				PlayList.Clear();
			}
		}
		catch (Exception ex2)
		{
			Form1.WriteLine(1, "获取范围玩家发送地面消失物品数据包3 出错：" + ex2);
		}
	}

	// Gửi packet vật phẩm mặt đất xuất hiện tới người chơi trong phạm vi.
	public void SendGroundItemSpawnPacket()
	{
		try
		{
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (查找范围玩家(400, value))
				{
						value.RefreshNearbyGroundItems();
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "获取范围玩家发送地面增加物品数据包 出错：" + ex);
		}
	}

	// Kiểm tra người chơi có nằm trong phạm vi vật phẩm mặt đất hay không.
	public bool IsPlayerWithinGroundItemRange(int far_, Players Playe)
	{
		if (Playe.NhanVatToaDo_BanDo != xxjh_Map)
		{
			return false;
		}
		float num = Playe.NhanVatToaDo_X - xxjh_X;
		float num2 = Playe.NhanVatToaDo_Y - xxjh_Y;
		return (int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) <= far_;
	}

	// wrapper tương thích cho packet item mặt đất biến mất.
	public void 获取范围玩家发送地面消失物品数据包() => SendGroundItemDespawnPacket();
	// wrapper tương thích cho packet item mặt đất xuất hiện.
	public void 获取范围玩家发送地面增加物品数据包() => SendGroundItemSpawnPacket();
	// wrapper tương thích cho kiểm tra phạm vi item mặt đất.
	public bool 查找范围玩家(int far_, Players Playe) => IsPlayerWithinGroundItemRange(far_, Playe);

	public static LoaiVatPhamTrenMatDat GetItme(long id)
	{
		LoaiVatPhamTrenMatDat value;
		return (!World.ItmeTeM.TryGetValue(id, out value)) ? null : value;
	}
}
