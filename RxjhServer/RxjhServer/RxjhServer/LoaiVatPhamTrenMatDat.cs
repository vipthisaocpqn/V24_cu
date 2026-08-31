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

	// Nghiệp vụ: cung cấp thời điểm tồn tại của vật phẩm rơi.
	public DateTime DropTime { get => _time; set => _time = value; }
	// Nghiệp vụ: cung cấp vật phẩm đang nằm trên mặt đất.
	public LoaiVatPham GroundItem { get => _groundItem; set => _groundItem = value; }
	// Nghiệp vụ: cung cấp dữ liệu byte của vật phẩm rơi.
	public byte[] GroundItemBytes { get => _groundItemBytes; set => _groundItemBytes = value; }
	// Nghiệp vụ: cung cấp tọa độ X của vật phẩm rơi.
	public float DropX { get => _xxjh_X; set => _xxjh_X = value; }
	// Nghiệp vụ: cung cấp tọa độ Y của vật phẩm rơi.
	public float DropY { get => _xxjh_Y; set => _xxjh_Y = value; }
	// Nghiệp vụ: cung cấp tọa độ Z của vật phẩm rơi.
	public float DropZ { get => _xxjh_Z; set => _xxjh_Z = value; }
	// Nghiệp vụ: cung cấp mã bản đồ của vật phẩm rơi.
	public int DropMapId { get => _xxjh_Map; set => _xxjh_Map = value; }
	// Nghiệp vụ: cung cấp nhân vật được ưu tiên nhặt vật phẩm.
	public Players PriorityPlayer { get => _itemPriorityPlayer; set => _itemPriorityPlayer = value; }
	// Nghiệp vụ: cung cấp nguồn phát sinh vật phẩm rơi.
	public int ItemSource { get => _itemSource; set => _itemSource = value; }
	// Nghiệp vụ: cung cấp mã quái vật tạo ra vật phẩm.
	public int MonsterId { get => int_1; set => int_1 = value; }
	// Nghiệp vụ: xác định vật phẩm rơi có phải từ Boss hay không.
	public int IsBoss { get => _isBoss; set => _isBoss = value; }
	// Nghiệp vụ: xác định vật phẩm rơi có bật thông báo hay không.
	public int AnnouncementEnabled { get => int_2; set => int_2 = value; }
	// Nghiệp vụ: lưu tên quái vật và vật phẩm phục vụ thông báo rơi.
	public string MonsterName { get => int_3; set => int_3 = value; }
	// Nghiệp vụ: lưu tên vật phẩm hiển thị khi nhặt.
	public string ItemName { get => int_4; set => int_4 = value; }

	// wrapper tương thích cho API legacy đọc/ghi thời điểm vật phẩm rơi.
	public DateTime time { get => DropTime; set => DropTime = value; }

	// wrapper tương thích cho API legacy đọc/ghi vật phẩm mặt đất.
	public LoaiVatPham 物品 { get => GroundItem; set => GroundItem = value; }

	// wrapper tương thích cho API legacy đọc/ghi bytes vật phẩm mặt đất.
	public byte[] 物品_byte { get => GroundItemBytes; set => GroundItemBytes = value; }

	// wrapper tương thích cho API legacy đọc/ghi tọa độ X.
	public float xxjh_X { get => DropX; set => DropX = value; }

	// wrapper tương thích cho API legacy đọc/ghi tọa độ Y.
	public float xxjh_Y { get => DropY; set => DropY = value; }

	// wrapper tương thích cho API legacy đọc/ghi tọa độ Z.
	public float xxjh_Z { get => DropZ; set => DropZ = value; }

	// wrapper tương thích cho API legacy đọc/ghi mã bản đồ.
	public int xxjh_Map { get => DropMapId; set => DropMapId = value; }

	// wrapper tương thích cho API legacy đọc/ghi nhân vật ưu tiên nhặt.
	public Players 物品优先权 { get => PriorityPlayer; set => PriorityPlayer = value; }

	// wrapper tương thích cho API legacy đọc/ghi nguồn vật phẩm.
	public int 物品来源 { get => ItemSource; set => ItemSource = value; }

	// wrapper tương thích cho API legacy đọc/ghi mã quái vật nguồn.
	public int 怪物PID { get => MonsterId; set => MonsterId = value; }

	// wrapper tương thích cho API legacy đọc/ghi cờ Boss.
	public int 是否BOSS { get => IsBoss; set => IsBoss = value; }

	// wrapper tương thích cho API legacy đọc/ghi cờ thông báo.
	public int 开启公告 { get => AnnouncementEnabled; set => AnnouncementEnabled = value; }

	// wrapper tương thích cho API legacy đọc/ghi tên quái vật.
	public string 怪物名字 { get => MonsterName; set => MonsterName = value; }

	// wrapper tương thích cho API legacy đọc/ghi tên vật phẩm.
	public string 物品名字 { get => ItemName; set => ItemName = value; }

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
