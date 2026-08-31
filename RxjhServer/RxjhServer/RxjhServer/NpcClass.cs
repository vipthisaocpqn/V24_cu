using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Timers;
using xxjhServer.DbClss;
using xxjhServer.HelperTools;
using xxjhServer.Network;

namespace xxjhServer;

public class NpcClass : IDisposable
{
	private static readonly PlayGjClass attackComparerTemplate = new PlayGjClass();

	private readonly object npcSyncLock = new object();

	public Reverser<PlayGjClass> reverser = new Reverser<PlayGjClass>(attackComparerTemplate.GetType(), "攻击数量", ReverserInfo.Direction.DESC);

	public List<PlayGjClass> PlayGjList = new List<PlayGjClass>();

	public ConcurrentDictionary<int, Players> templayer = new ConcurrentDictionary<int, Players>();

	private ConcurrentDictionary<int, Players> playerAttackers;

	public System.Timers.Timer 自动移动;

	public System.Timers.Timer 自动攻击;

	public System.Timers.Timer 自动复活;

	private static Random randomGenerator;

	public ConcurrentDictionary<int, LoaiTrangThaiBatThuong> 异常状态;

	private 灵兽类 beastCompanionValue;

	private float faceDirectionValue1;

	private float faceDirectionValue2;

	private int isNpcValue;

	private string nameValue;

	private int npcIndexValue;

	private int npcTemplateIdValue;

	private double attackValue;

	private double secondaryAttackValue;

	private float positionXValue;

	private float positionYValue;

	private float positionZValue;

	private float spawnXValue;

	private float spawnYValue;

	private float spawnZValue;

	private int mapIdValue;

	private int experienceValue;

	private int maximumHealthValue;

	private int healthValue;

	private int yanwangBlastDamageValue;

	private int levelValue;

	private double defenseValue;

	private double secondaryDefenseValue;

	private int autoAttackValue;

	private int bossFlagValue;

	private int rebirthTierValue;

	private int revivalIntervalValue;

	private bool npcDeathValue;

	private bool oneTimeMonsterValue;

	private bool yanwangBlastEnabledValue;

	public int 怪物数字;

	private bool fatalSkillDeathValue;

	private double fatalDropRateBonusValue;

	private double fatalExperienceBonusValue;

	private double fatalMartialMeritBonusValue;

	private double fatalMoneyBonusValue;

	private static List<int> bossesWithSkills = new List<int> { 15419, 15420, 15421, 15422, 15423, 15424, 16403, 16404 };

	public 灵兽类 PlayCw
	{
		get
		{
			return beastCompanionValue;
		}
		set
		{
			beastCompanionValue = value;
		}
	}

	public int PlayerWid
	{
		get
		{
			if (PlayGjList.Count <= 0)
			{
				return 0;
			}
			try
			{
				PlayGjList.Sort(new Reverser<PlayGjClass>(new PlayGjClass().GetType(), "攻击数量", ReverserInfo.Direction.DESC));
				return PlayGjList[0].攻击全服ID;
			}
			catch (Exception)
			{
				return 0;
			}
		}
	}

	public int BossPlayerWid
	{
		get
		{
			if (PlayGjList.Count <= 0)
			{
				return 0;
			}
			try
			{
				int num = 0;
				int index;
				while (true)
				{
					index = xNG.Next(0, PlayGjList.Count - 1);
					if (PlayGjList[index].攻击数量 >= 100000)
					{
						break;
					}
					num++;
					if (num >= PlayGjList.Count)
					{
						PlayGjList.Sort(new Reverser<PlayGjClass>(new PlayGjClass().GetType(), "攻击数量", ReverserInfo.Direction.DESC));
						return PlayGjList[0].攻击全服ID;
					}
				}
				return PlayGjList[index].攻击全服ID;
			}
			catch (Exception)
			{
				return 0;
			}
		}
	}

	public float FLD_FACE1
	{
		get
		{
			return faceDirectionValue1;
		}
		set
		{
			faceDirectionValue1 = value;
		}
	}

	public float FLD_FACE2
	{
		get
		{
			return faceDirectionValue2;
		}
		set
		{
			faceDirectionValue2 = value;
		}
	}

	public int IsNpc
	{
		get
		{
			return isNpcValue;
		}
		set
		{
			isNpcValue = value;
		}
	}

	public string Name
	{
		get
		{
			return nameValue;
		}
		set
		{
			nameValue = value;
		}
	}

	public int FLD_INDEX
	{
		get
		{
			return npcIndexValue;
		}
		set
		{
			npcIndexValue = value;
		}
	}

	public int FLD_PID
	{
		get
		{
			return npcTemplateIdValue;
		}
		set
		{
			npcTemplateIdValue = value;
		}
	}

	public double FLD_AT
	{
		get
		{
			return attackValue;
		}
		set
		{
			attackValue = value;
		}
	}

	public float xxjh_X
	{
		get
		{
			return positionXValue;
		}
		set
		{
			positionXValue = value;
		}
	}

	public float xxjh_Y
	{
		get
		{
			return positionYValue;
		}
		set
		{
			positionYValue = value;
		}
	}

	public float xxjh_Z
	{
		get
		{
			return positionZValue;
		}
		set
		{
			positionZValue = value;
		}
	}

	public float xxjh_cs_X
	{
		get
		{
			return spawnXValue;
		}
		set
		{
			spawnXValue = value;
		}
	}

	public float xxjh_cs_Y
	{
		get
		{
			return spawnYValue;
		}
		set
		{
			spawnYValue = value;
		}
	}

	public float xxjh_cs_Z
	{
		get
		{
			return spawnZValue;
		}
		set
		{
			spawnZValue = value;
		}
	}

	public int xxjh_Map
	{
		get
		{
			return mapIdValue;
		}
		set
		{
			mapIdValue = value;
		}
	}

	public int xxjh_Exp
	{
		get
		{
			return experienceValue;
		}
		set
		{
			experienceValue = value;
		}
	}

	public int Max_xxjh_HP
	{
		get
		{
			return maximumHealthValue;
		}
		set
		{
			maximumHealthValue = value;
		}
	}

	public int xxjh_HP
	{
		get
		{
			return healthValue;
		}
		set
		{
			healthValue = value;
		}
	}

	public int 阎王爆累计伤害
	{
		get
		{
			return yanwangBlastDamageValue;
		}
		set
		{
			yanwangBlastDamageValue = value;
		}
	}

	public int Level
	{
		get
		{
			return levelValue;
		}
		set
		{
			levelValue = value;
		}
	}

	public double FLD_DF
	{
		get
		{
			return defenseValue;
		}
		set
		{
			defenseValue = value;
		}
	}

	public double FLD_JSAT
	{
		get
		{
			return secondaryAttackValue;
		}
		set
		{
			secondaryAttackValue = value;
		}
	}

	public double FLD_JSDF
	{
		get
		{
			return secondaryDefenseValue;
		}
		set
		{
			secondaryDefenseValue = value;
		}
	}

	public int FLD_AUTO
	{
		get
		{
			return autoAttackValue;
		}
		set
		{
			autoAttackValue = value;
		}
	}

	public int FLD_BOSS
	{
		get
		{
			return bossFlagValue;
		}
		set
		{
			bossFlagValue = value;
		}
	}

	public int FLD_SFYJ
	{
		get
		{
			return rebirthTierValue;
		}
		set
		{
			rebirthTierValue = value;
		}
	}

	public int FLD_NEWTIME
	{
		get
		{
			return revivalIntervalValue;
		}
		set
		{
			revivalIntervalValue = value;
		}
	}

	public bool NPC死亡
	{
		get
		{
			return npcDeathValue;
		}
		set
		{
			npcDeathValue = value;
		}
	}

	public bool 一次性怪
	{
		get
		{
			return oneTimeMonsterValue;
		}
		set
		{
			oneTimeMonsterValue = value;
		}
	}

	public bool 怪物阎王爆
	{
		get
		{
			return yanwangBlastEnabledValue;
		}
		set
		{
			yanwangBlastEnabledValue = value;
		}
	}

	public bool 是否绝命技死亡
	{
		get
		{
			return fatalSkillDeathValue;
		}
		set
		{
			fatalSkillDeathValue = value;
		}
	}

	public double 绝命技死亡爆率加成
	{
		get
		{
			return fatalDropRateBonusValue;
		}
		set
		{
			fatalDropRateBonusValue = value;
		}
	}

	public double 绝命技死亡经验加成
	{
		get
		{
			return fatalExperienceBonusValue;
		}
		set
		{
			fatalExperienceBonusValue = value;
		}
	}

	public double 绝命技死亡历练加成
	{
		get
		{
			return fatalMartialMeritBonusValue;
		}
		set
		{
			fatalMartialMeritBonusValue = value;
		}
	}

	public double 绝命技死亡金钱加成
	{
		get
		{
			return fatalMoneyBonusValue;
		}
		set
		{
			fatalMoneyBonusValue = value;
		}
	}

	// Nghiệp vụ: gửi trạng thái HP hiện tại của NPC tới các client liên quan.
	public void SendCurrentHealth()
	{
		BroadcastCurrentHealth();
	}

	// Gửi lượng HP hiện tại của NPC tới các client trong phạm vi.
	// Nghiệp vụ: phát HP hiện tại của NPC theo packet trạng thái hiện hữu.
	public void BroadcastCurrentHealth()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "NpcClass_发送怪物当前血量");
		}
		string hex = "AA5512000F272E210C0012272E4000A86100A02E630055AA";
		byte[] array = Converter.hexStringToByte(hex);
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_INDEX), 0, array, 10, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_PID), 0, array, 12, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(xxjh_HP), 0, array, 14, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(Max_xxjh_HP), 0, array, 18, 4);
		BroadcastNpcData(array, array.Length);
	}

	// Gửi dữ liệu sát thương của hiệu ứng Diêm Vương Bạo.
	// Nghiệp vụ: phát sát thương hiệu ứng Diêm Vương Bạo tới mục tiêu.
	public void BroadcastYanwangBurstAttack(int droppedHealth, int targetIndex)
	{
		int 掉落血量 = droppedHealth; int INDEX = targetIndex;
		byte[] array = Converter.hexStringToByte("AA551200A42789000C002C0100000F0000000100000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(INDEX), 0, array, 4, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 10, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(掉落血量), 0, array, 18, 2);
		BroadcastNpcData(array, array.Length);
	}

	// Gửi lượng sát thương hiển thị của hiệu ứng báo thù.
	// Nghiệp vụ: phát sát thương hiển thị của hiệu ứng báo thù.
	public void BroadcastRevengeDamage(int droppedHealth)
	{
		int 掉落血量 = droppedHealth;
		byte[] array = Converter.hexStringToByte("AA551200A42789000C002C0100000F0000000100000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_INDEX), 0, array, 4, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 10, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(掉落血量), 0, array, 18, 4);
		BroadcastNpcData(array, array.Length);
	}

	// Kích hoạt hiệu ứng Diêm Vương Bạo trên mục tiêu được chọn.
	// Nghiệp vụ: kích hoạt hiệu ứng Diêm Vương Bạo trên người chơi hợp lệ.
	public void TriggerYanwangBurst(Players players, int ID)
	{
		try
		{
			if (players == null || !IsPlayerWithinRange(100, players))
			{
				return;
			}
			int num = (int)((double)阎王爆累计伤害 * (1.0 + players.神女尸毒爆发)) / World.TyLeGiamSatThuongCuaYama;
			if (num <= 0)
			{
				return;
			}
			int 阎王爆爆炸距离 = World.KhoangCachVuNoCuaYama;
			阎王爆爆炸距离 += (int)players.神女黑花漫开;
			List<NpcClass> list = new List<NpcClass>();
			list = 阎王爆查找范围Npc(players, 阎王爆爆炸距离, 5);
			if (list == null)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				NpcClass npcClass = new NpcClass();
				npcClass = list[i];
				if (npcClass.xxjh_HP > num)
				{
					npcClass.Play_Add(players, num);
					npcClass.xxjh_HP -= num;
				}
				else
				{
					npcClass.Play_Add(players, npcClass.xxjh_HP);
					npcClass.xxjh_HP = 0;
				}
				BroadcastYanwangBurstAttack(num, npcClass.FLD_INDEX);
				if (npcClass.xxjh_HP <= 0 && !npcClass.NPC死亡)
				{
					npcClass.SendDeathData(ID);
				}
			}
			阎王爆累计伤害 = 0;
			怪物阎王爆 = false;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "触发阎王爆-出错：" + ex);
		}
	}

	// Tìm các NPC trong phạm vi để áp dụng hiệu ứng Diêm Vương Bạo.
	// Nghiệp vụ: tìm các NPC trong phạm vi để nhận hiệu ứng Diêm Vương Bạo.
	public List<NpcClass> FindYanwangBurstTargets(Players player, int range, int count)
	{
		int 范围 = range; int 数量 = count;
		try
		{
			List<NpcClass> list = new List<NpcClass>();
			int num = 0;
			foreach (NpcClass value in player.NpcList.Values)
			{
				if (!value.NPC死亡 && value.IsNpc == 0 && 查找范围Npc(范围, value))
				{
					list.Add(value);
					if (num >= 数量)
					{
						break;
					}
					num++;
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "阎王爆查找范围Npc 出错：" + ex);
			return null;
		}
	}

	// Dọn trạng thái hút quái sau khi NPC hoàn tất xử lý mục tiêu.
	// Nghiệp vụ: xóa trạng thái hấp thụ sát thương của NPC.
	public void ClearMonsterAbsorption(Players payer)
	{
		try
		{
			if (payer == null)
			{
				return;
			}
			List<NpcClass> list = new List<NpcClass>();
			foreach (NpcClass value2 in payer.DanhSachTanCongQuaiVat.Values)
			{
				list.Add(value2);
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].怪距离检测(payer))
				{
					payer.DanhSachTanCongQuaiVat.TryRemove(list[i].FLD_INDEX, out var _);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "吸怪-出错：" + ex);
		}
	}

	// Nghiệp vụ: thêm NPC vào danh sách theo dõi của người chơi.
	public void npc_Add(Players payer)
	{
		try
		{
			if (payer != null)
			{
				if (payer.DanhSachTanCongQuaiVat == null)
				{
					payer.DanhSachTanCongQuaiVat = new ConcurrentDictionary<int, NpcClass>();
				}
				if (!payer.DanhSachTanCongQuaiVat.ContainsKey(FLD_INDEX))
				{
					payer.DanhSachTanCongQuaiVat.TryAdd(FLD_INDEX, this);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "引怪 出错：" + ex);
		}
	}

	// Kiểm tra khoảng cách giữa NPC và nhân vật mục tiêu.
// Nghiệp vụ: Kiểm tra NPC có nằm trong phạm vi khoảng cách.
	// Nghiệp vụ: kiểm tra NPC có nằm trong vùng tương tác của người chơi hay không.
	public bool IsNpcWithinRange(Players npcTemp)
	{
		float num = xxjh_X - npcTemp.NhanVatToaDo_X;
		float num2 = xxjh_Y - npcTemp.NhanVatToaDo_Y;
		float num3 = (float)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2);
		if (num3 >= (float)World.吸怪距离 || xxjh_Map != npcTemp.NhanVatToaDo_BanDo || NPC死亡 || xxjh_HP <= 0)
		{
			return true;
		}
		return false;
	}

	// Kiểm tra nhân vật có nằm trong bán kính nghiệp vụ chỉ định hay không.
// Nghiệp vụ: Kiểm tra người chơi có nằm trong phạm vi khoảng cách.
	// Nghiệp vụ: kiểm tra người chơi có nằm trong bán kính xử lý của NPC hay không.
	public bool IsPlayerWithinRange(int searchxange, Players players_0)
	{
		int 查找范围 = searchxange;
		if (xxjh_Map != 43001 && (long)players_0.HP_NhanVat <= 0L)
		{
			return false;
		}
		if (players_0.NhanVatToaDo_BanDo == xxjh_Map)
		{
			if (players_0.NhanVatToaDo_BanDo == 7301 || players_0.NhanVatToaDo_BanDo == 43001)
			{
				查找范围 = 1000;
			}
			float num = players_0.NhanVatToaDo_X - xxjh_X;
			float num2 = players_0.NhanVatToaDo_Y - xxjh_Y;
			float num3 = (int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2);
			return num3 <= (float)查找范围;
		}
		return false;
	}

	public NpcClass()
	{
		randomGenerator = new Random(DateTime.Now.Millisecond);
		playerAttackers = new ConcurrentDictionary<int, Players>();
		double interval = randomGenerator.Next(5000, 15000);
		自动移动 = new System.Timers.Timer(interval);
		自动移动.Elapsed += HandleAutomaticMovementTimer;
		自动移动.AutoReset = true;
		自动移动.Enabled = true;
		自动攻击 = new System.Timers.Timer(1000.0);
		自动攻击.Elapsed += HandleAutomaticAttackTimer;
		自动攻击.AutoReset = true;
		异常状态 = new ConcurrentDictionary<int, LoaiTrangThaiBatThuong>();
		是否绝命技死亡 = false;
		绝命技死亡爆率加成 = 0.0;
		绝命技死亡经验加成 = 0.0;
		绝命技死亡历练加成 = 0.0;
		绝命技死亡金钱加成 = 0.0;
		FLD_JSAT = 0.0;
		FLD_JSDF = 0.0;
	}

	// Nghiệp vụ: thêm người chơi vào danh sách mục tiêu của NPC.
	public void PlayList_Add(Players Play)
	{
		if (!Play.Client.IsOfflineTraining && !Contains(Play))
		{
			playerAttackers.TryAdd(Play.ID_ToanServerCuaNhanVat, Play);
		}
	}

	// Nghiệp vụ: loại người chơi khỏi danh sách mục tiêu của NPC.
	public void PlayList_Remove(Players payer)
	{
		if (Contains(payer))
		{
			playerAttackers.TryRemove(payer.ID_ToanServerCuaNhanVat, out var _);
		}
	}

	// Nghiệp vụ: kiểm tra người chơi có đang nằm trong danh sách mục tiêu NPC.
	public bool Contains(Players payer)
	{
		Players value;
		return playerAttackers != null && playerAttackers.Count != 0 && playerAttackers.TryGetValue(payer.ID_ToanServerCuaNhanVat, out value);
	}

	// Nghiệp vụ: ghi nhận người chơi và lượng HP liên quan trong trạng thái NPC.
	public void Play_Add(Players payer, int healthAmount)
	{
		int 血量 = healthAmount;
		try
		{
			if (血量 < 0 || IsNpc == 1)
			{
				return;
			}
			using (new Lock(npcSyncLock, "Play_Add"))
			{
				for (int i = 0; i < PlayGjList.Count; i++)
				{
					if (i >= PlayGjList.Count)
					{
						continue;
					}
					PlayGjClass playGjClass = PlayGjList[i];
					if (playGjClass != null && playGjClass.攻击全服ID == payer.ID_ToanServerCuaNhanVat)
					{
						playGjClass.攻击数量++;
						playGjClass.攻击血量 += 血量;
						if (playGjClass.攻击血量 >= Max_xxjh_HP)
						{
							playGjClass.攻击血量 = Max_xxjh_HP;
						}
						return;
					}
				}
				PlayGjClass playGjClass2 = new PlayGjClass();
				playGjClass2.攻击数量 = 1;
				playGjClass2.攻击血量 = 血量;
				if (playGjClass2.攻击血量 >= Max_xxjh_HP)
				{
					playGjClass2.攻击血量 = Max_xxjh_HP;
				}
				playGjClass2.攻击全服ID = payer.ID_ToanServerCuaNhanVat;
				PlayGjList.Add(playGjClass2);
				if (PlayGjList[0].攻击全服ID == payer.ID_ToanServerCuaNhanVat && playGjClass2.攻击数量 > 0 && 查找NPC范围距离(World.怪物打人距离, payer))
				{
					BroadcastNpcMovement(payer.NhanVatToaDo_X, payer.NhanVatToaDo_Y, 10, 2);
				}
			}
		}
		catch
		{
		}
	}

	// Nghiệp vụ: dọn danh sách người chơi tạm thời của NPC.
	public void Play_null()
	{
		try
		{
			if (PlayGjList != null && PlayGjList.Count > 0)
			{
				PlayGjList.Clear();
			}
		}
		catch
		{
		}
	}

	// Nghiệp vụ: gửi dữ liệu spawn NPC tới các người chơi lân cận.
	public void SendSpawnDataToNearbyPlayers()
	{
		SendSpawnPacketToNearbyPlayers();
	}

	// Gửi packet xuất hiện NPC tới các nhân vật trong phạm vi.
	// Nghiệp vụ: phát packet spawn NPC theo layout client hiện hữu.
	public void SendSpawnPacketToNearbyPlayers()
	{
		try
		{
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (IsPlayerWithinRange(400, value))
				{
					value.RefreshNearbyNpcs();
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "获取范围玩家发送地面增加Npc数据包   出错：" + ex);
		}
	}

	// Nghiệp vụ: giải phóng trạng thái NPC và các tài nguyên liên quan.
	public void Dispose()
	{
		try
		{
			MapClass.delnpc(xxjh_Map, FLD_INDEX);
			if (自动攻击 != null)
			{
				自动攻击.Enabled = false;
				自动攻击.Close();
				自动攻击.Dispose();
			}
			if (自动移动 != null)
			{
				自动移动.Enabled = false;
				自动移动.Close();
				自动移动.Dispose();
			}
			if (自动复活 != null)
			{
				自动复活.Enabled = false;
				自动复活.Close();
				自动复活.Dispose();
			}
			Play_null();
			if (PlayCw != null)
			{
				PlayCw = null;
			}
		SendDespawnPacketToNearbyPlayers();
			if (templayer != null)
			{
				templayer.Clear();
			}
			if (playerAttackers != null)
			{
				playerAttackers.Clear();
				playerAttackers = null;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "NPC   关闭数据Dispose()   出错：" + ex);
		}
	}

	// Gửi packet biến mất NPC tới các nhân vật trong phạm vi.
	// Nghiệp vụ: phát packet loại NPC khỏi vùng nhìn của người chơi.
	public void SendDespawnPacketToNearbyPlayers()
	{
		if (playerAttackers == null)
		{
			return;
		}
		int num = 0;
		try
		{
			foreach (Players value2 in playerAttackers.Values)
			{
				num = 1;
				if (value2.Client != null)
				{
					num = 2;
					UpdateNpcDeathData(value2);
					更新NPC删除数据(value2);
					if (value2.NpcList.ContainsKey(FLD_INDEX))
					{
						value2.NpcList.TryRemove(FLD_INDEX, out var _);
					}
					num = 3;
				}
			}
			num = 4;
			if (playerAttackers != null)
			{
				num = 5;
				playerAttackers.Clear();
				num = 6;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "NPC   获取范围玩家发送消失数据包3   出错：num=" + num + ex);
		}
	}

	// Nghiệp vụ: kiểm tra NPC có trạng thái bất thường theo mã được yêu cầu.
	public bool ContainsKeyInAbnormalState(int Key)
	{
		LoaiTrangThaiBatThuong value;
		return 异常状态 != null && 异常状态.Count != 0 && 异常状态.TryGetValue(Key, out value);
	}

	public void getbl()
	{
		if (playerAttackers.Count > 0)
		{
			Form1.WriteLine(2, nameValue + "   人物：" + playerAttackers.Count);
			if (自动移动 != null)
			{
				Form1.WriteLine(2, nameValue + "   人物_自动移动：" + 自动移动.Enabled);
			}
			if (自动攻击 != null)
			{
				Form1.WriteLine(2, nameValue + "   人物_自动攻击：" + 自动攻击.Enabled);
			}
			if (自动复活 != null)
			{
				Form1.WriteLine(2, nameValue + "   人物_自动复活：" + 自动复活.Enabled);
			}
		}
		if (PlayGjList.Count > 0)
		{
			Form1.WriteLine(2, nameValue + "   攻击：" + PlayGjList.Count);
		}
		if (PlayCw != null)
		{
			Form1.WriteLine(2, nameValue + "   灵兽：" + PlayCw.Name + "主人名：" + PlayCw.ZrName);
		}
	}

	// Cập nhật vị trí tự động của NPC theo chu kỳ timer.
	private void HandleAutomaticMovementTimer(object source, ElapsedEventArgs e)
	{
		int num = 0;
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "自动移动事件");
		}
		try
		{
			if (xxjh_Map == 43001 && FLD_PID != 16555)
			{
				return;
			}
			num = 1;
			if (FLD_PID == 5)
			{
				Random random = new Random(DateTime.Now.Millisecond);
				int num2 = random.Next(5000, 15000);
				if (自动移动 != null)
				{
					自动移动.Interval = num2;
				}
				else
				{
					自动移动 = new System.Timers.Timer(num2);
						自动移动.Elapsed += HandleAutomaticMovementTimer;
					自动移动.AutoReset = true;
					自动移动.Enabled = true;
				}
				BroadcastNpcMovement(xxjh_cs_X, xxjh_cs_Y, 20, 0);
			}
			else if (IsNpc != 0)
			{
				自动移动.Enabled = false;
			}
			else if (!NPC死亡 && FLD_AT > 0.0 && playerAttackers.Count >= 1)
			{
				num = 2;
				Random random2 = new Random(DateTime.Now.Millisecond);
				int num3 = random2.Next(5000, 15000);
				if (自动移动 != null)
				{
					自动移动.Interval = num3;
				}
				else
				{
					num = 3;
					自动移动 = new System.Timers.Timer(num3);
						自动移动.Elapsed += HandleAutomaticMovementTimer;
					自动移动.AutoReset = true;
					自动移动.Enabled = true;
				}
				if (FLD_AUTO == 1 && CollectNearbyPlayers())
				{
					num = 4;
					自动移动.Enabled = false;
					自动攻击.Enabled = true;
				}
				else if (FLD_PID != 16431 && FLD_PID != 16430 && FLD_PID != 16435)
				{
					num = 5;
					BroadcastNpcMovement(xxjh_cs_X, xxjh_cs_Y, (FLD_PID != 5) ? 50 : 20, 0);
				}
				else
				{
					num = 6;
					自动移动.Enabled = false;
					自动攻击.Enabled = false;
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "[" + num + "]自动移动事件出错：" + ex);
		}
	}

	// Xử lý hồi sinh tự động của NPC sau thời gian chờ.
	private void HandleAutomaticRevivalTimer(object source, ElapsedEventArgs e)
	{
		try
		{
			if (IsNpc == 1)
			{
				自动复活.Enabled = false;
				return;
			}
			自动移动.Enabled = true;
			if (!NPC死亡)
			{
				return;
			}
			if (xxjh_Map == 43001)
			{
				if (讨伐战系统.ExpeditionOccupier == 0)
				{
					UpdateNpcReviveData();
				}
				else if (FLD_PID != 16555)
				{
					地狱火龙副本状态效果消失(isKilledByPlayer: false);
					if (自动复活 != null)
					{
						自动复活.Enabled = false;
						自动复活.Close();
						自动复活.Dispose();
						自动复活 = null;
					}
				}
			}
			else
			{
				UpdateNpcReviveData();
			}
		}
		catch (Exception ex)
		{
			if (自动复活 != null)
			{
				自动复活.Enabled = false;
				自动复活.Close();
				自动复活.Dispose();
				自动复活 = null;
			}
			Form1.WriteLine(1, "自动复活事件1   出错：" + ex);
		}
		finally
		{
			if (自动复活 != null)
			{
				自动复活.Enabled = false;
				自动复活.Close();
				自动复活.Dispose();
				自动复活 = null;
			}
		}
	}

	// Xử lý lượt tấn công tự động của NPC theo trạng thái chiến đấu.
	private void HandleAutomaticAttackTimer(object source, ElapsedEventArgs e)
	{
		int num = 0;
		try
		{
			num = 1;
			if (xxjh_Map == 43001 && FLD_PID != 16555 && FLD_PID != 16556)
			{
				return;
			}
			num = 2;
			if (IsNpc != 0)
			{
				自动攻击.Enabled = false;
				return;
			}
			if (xxjh_HP < 0)
			{
				自动攻击.Enabled = false;
				return;
			}
			num = 3;
			if (FLD_AT <= 0.0)
			{
				return;
			}
			int num2 = (int)(FLD_AT * (World.TyLeTanCongCuaQuai - FLD_JSAT));
			Random random = new Random(DateTime.Now.Millisecond);
			num = 5;
			int num3 = random.Next(num2 - 8, num2 + 8);
			if (playerAttackers.TryGetValue(PlayerWid, out var value))
			{
				switch (value.Player_Zx)
				{
				case 1:
					if (FLD_PID == 15450 || FLD_PID == 15451 || FLD_PID == 15491 || FLD_PID == 15492)
					{
						return;
					}
					break;
				case 2:
					if (FLD_PID == 15452 || FLD_PID == 15453 || FLD_PID == 15493 || FLD_PID == 15494)
					{
						return;
					}
					break;
				}
				if (value.HP_NhanVat > 0 && !value.PlayerDeath && value.GM模式 != 19 && 查找NPC范围距离(World.怪物打人距离, value))
				{
					int num4 = 28;
					double num5 = value.FLD_NhanVatCoBan_PhongThu + value.TongPhongThuNhanVatTruocQuaiVat;
					num = 12;
					if (!value.HasViperOutStatus() && value.Player_Job == 12 && value.牢不可破 > 0.0)
					{
						value.TangThuocTinhTrangPhuc = 0;
						if (value.牢不可破 >= (double)xNG.Next(1, 100))
						{
							num5 += num5 * ((double)value.TrangBiDaMacTrongO[0].AttributeStageCount * 0.005 * 2.0);
							value.TangThuocTinhTrangPhuc = 2;
							value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 1010);
						}
					}
					num = 13;
					bool flag = false;
					if (value.FLD_TrangBi_Them_Giam_PhanTramSucTanCong > 0.0)
					{
						num3 = (int)((double)num3 * (1.0 - value.FLD_TrangBi_Them_Giam_PhanTramSucTanCong));
					}
					if (Level >= 60)
					{
						switch (xNG.Next(0, 10))
						{
						case 1:
							num4 = 28;
							break;
						case 2:
							num4 = 29;
							break;
						case 4:
							num4 = 29;
							break;
						}
						if (num4 == 29)
						{
							num3 = (int)((double)num3 * 1.2);
						}
					}
					num = 14;
					if (value.MidSoulStarShift != 0 && (double)xNG.Next(1, 100) <= (double)value.MidSoulStarShift)
					{
						num3 = 0;
					}
					if (value.Player_Job == 3 && (double)xNG.Next(1, 100) <= value.枪_转攻为守)
					{
						value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 130);
						num5 += (double)value.FLD_TanCong / 2.0;
					}
					if (value.Player_Job == 12 && (double)xNG.Next(1, 100) <= value.卢_转攻为守)
					{
						value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 130);
						num5 += (double)value.FLD_TanCong / 2.0;
					}
					if (value.Player_Job == 10)
					{
						if ((double)xNG.Next(1, 100) <= value.拳师_转攻为守)
						{
							value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 130);
							num5 += (double)value.FLD_TanCong / 2.0;
						}
						if (num4 == 29 && (double)xNG.Next(1, 100) <= value.拳师_金刚不坏)
						{
							value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 554);
							num3 = (int)((double)num3 * 0.1);
						}
						if ((double)xNG.Next(1, 100) <= value.升天五式_不死之躯)
						{
							value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 1021);
							num3 = 0;
						}
					}
					if (value.MidSoulProtection != 0 && xNG.Next(1, 100) <= value.MidSoulProtection)
					{
						value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 406);
						value.NhanVat_MP += num3;
						value.UpdateHealthManaSp();
						num3 = 0;
						num = 15;
					}
					int num6 = ((!((double)num3 > num5)) ? 1 : (num3 - (int)num5));
				if (IsPlayerWithinRange(20, value))
					{
						if (FLD_PID == World.世界BOSS怪物ID && World.世界boss != null && (double)xNG.Next(1, 100) <= 10.0)
						{
							if (value.TrangThaiBatThuong != null)
							{
								if (!value.GetAbnormalState(17))
								{
									LoaiTrangThaiBatThuong value2 = new LoaiTrangThaiBatThuong(value, 2000, 17, 0.0);
									value.TrangThaiBatThuong.TryAdd(17, value2);
									value.KhoaNhanVat = true;
								}
							}
							else
							{
								value.TrangThaiBatThuong = new ConcurrentDictionary<int, LoaiTrangThaiBatThuong>();
								LoaiTrangThaiBatThuong value3 = new LoaiTrangThaiBatThuong(value, 2000, 17, 0.0);
								value.TrangThaiBatThuong.TryAdd(17, value3);
								value.KhoaNhanVat = true;
							}
							num = 16;
						}
						if (value.MidSoulHarmony != 0 && xNG.Next(1, 100) <= value.MidSoulHarmony)
						{
							num6 = (int)((double)num6 * 0.5);
						}
						if (value.FLD_TrangBi_Giam_SatThuong > 0.0)
						{
							num6 -= (int)value.FLD_TrangBi_Giam_SatThuong;
						}
						if (value.Player_Job == 2)
						{
							double num7 = num6;
							if ((double)xNG.Next(1, 110) <= value.剑_升天一气功_护身罡气)
							{
								value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 25);
								num6 = (int)(num7 * 0.5);
							}
						}
						else if (value.Player_Job == 5)
						{
							if ((double)xNG.Next(1, 100) <= value.升天一气功_狂风天意 && !value.ConThinhNo)
							{
								value.NhanVat_SP = value.NhanVatToiDa_SP + 5;
							}
						}
						else if (value.Player_Job == 6)
						{
							if ((double)xNG.Next(1, 110) <= value.刺_三花聚顶)
							{
								value.ChainStrikeAmount = (double)num6 * value.刺_连消带打;
								num6 = 0;
							}
							if ((double)xNG.Next(1, 110) <= value.刺_升天一气功_夜魔缠身)
							{
								num6 = (int)((double)num6 * 0.7);
								value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 370);
							}
							if ((double)xNG.Next(1, 100) <= value.刺_升天二气功_顺水推舟)
							{
								value.RestoreCharacterHealth((int)((double)num6 * 0.2));
								value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 371);
							}
							num = 17;
						}
						else if (value.Player_Job == 9)
						{
							double num8 = num6;
							if ((double)xNG.Next(1, 100) <= value.谭_护身罡气)
							{
								value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 25);
								num6 = (int)(num8 * 0.5);
							}
							if ((double)xNG.Next(1, 110) <= value.谭_升天三气功_以柔克刚 + value.升天五式_惊涛骇浪)
							{
								value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 700);
								num6 = (int)(num8 * (1.0 - value.谭_升天三气功_以柔克刚 * 0.01));
								if (xNG.Next(1, 6) >= 2 && !value.GetAddState(1008001198))
								{
									if (value.DanhSachTrangThaiThem != null && value.GetAddState(1008001198))
									{
										value.DanhSachTrangThaiThem[1008001198].ClearAdditionalStatus();
									}
									LoaiTrangThaiThem 追加状态类2 = new LoaiTrangThaiThem(value, 3000, 1008001198, 0);
									value.DanhSachTrangThaiThem.TryAdd(追加状态类2.FLD_PID, 追加状态类2);
									value.FLD_NhanVat_ThemPhanTram_NeTranh += 0.1;
									value.ApplyStatusEffect(BitConverter.GetBytes(1008001198), 1, 3000);
									value.UpdateSkillsAndStatus();
								}
							}
						}
						if (num6 <= 10)
						{
							num6 = ((xNG.Next(1, 110) > 70) ? xNG.Next(3, 10) : 0);
						}
						int num9 = 0;
						if (value.Player_Job == 11 && value.梅_障力激活 > 0.0)
						{
							num9 = (int)((double)num6 * (value.梅_障力激活 * 2.0 * 0.01));
							if (num9 > value.NhanVat_AP)
							{
								num9 = value.NhanVat_AP;
							}
							value.NhanVat_AP -= num9;
						}
						int num10 = num6 - num9;
						num = 18;
						BroadcastNpcAttack(num10, num4, value.ID_ToanServerCuaNhanVat, num9);
						value.HP_NhanVat -= num10;
						if (value.Player_Job == 1 || value.Player_Job == 7)
						{
							if ((double)num10 <= num5)
							{
								if (!value.ConThinhNo)
								{
									value.NhanVat_SP++;
								}
							}
							else if (!value.ConThinhNo)
							{
								value.NhanVat_SP += 2;
							}
							try
							{
								if ((double)xNG.Next(1, 100) <= ((value.Player_Job != 1) ? value.琴师_升天二气功_三潭映月 : value.怪反伤几率) && num10 > 0)
								{
									if (value.Player_Job == 7)
									{
										value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 391);
									}
									else
									{
										num = 19;
									BroadcastQinReflectDamage(num10, value.ID_ToanServerCuaNhanVat);
									}
									if (num10 <= 0)
									{
										num10 = 1;
									}
									if (xxjh_HP > num10)
									{
										Play_Add(value, num10);
										xxjh_HP -= num10;
									}
									else
									{
										Play_Add(value, xxjh_HP);
										xxjh_HP = 0;
									}
									if (xxjh_HP <= 0 && !NPC死亡)
									{
										flag = true;
									}
								}
							}
							catch (Exception ex)
							{
								Form1.WriteLine(1, "自动攻击事件[" + num + "]琴师/反伤出错：" + ex);
							}
						}
						else if (value.Player_Job == 2)
						{
							if ((double)xNG.Next(1, 100) <= value.剑_升天三气功_火凤临朝 && value.HP_NhanVat <= 0)
							{
								value.HP_NhanVat = 10;
								value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 322);
							}
							if ((double)num10 <= num5)
							{
								if (!value.ConThinhNo)
								{
									value.NhanVat_SP++;
								}
							}
							else if (!value.ConThinhNo)
							{
								value.NhanVat_SP += 2;
							}
						}
						else if (value.Player_Job == 3)
						{
							if (value.枪_狂神降世 != 0.0)
							{
								if (!value.ConThinhNo)
								{
									value.NhanVat_SP += (int)(3.0 + (double)(value.Player_Level * 2) * value.枪_狂神降世);
								}
							}
							else if ((double)num10 <= num5)
							{
								if (!value.ConThinhNo)
								{
									value.NhanVat_SP++;
								}
							}
							else if (!value.ConThinhNo)
							{
								value.NhanVat_SP += 2;
							}
						}
						else if (value.Player_Job == 6)
						{
							if (value.刺_荆轲之怒 != 0.0)
							{
								value.NhanVat_SP += (int)(3.0 + (double)value.Player_Level * 0.5 * 0.01 * value.刺_荆轲之怒);
							}
							else if ((double)num10 <= num5)
							{
								value.NhanVat_SP++;
							}
							else
							{
								value.NhanVat_SP += 2;
							}
						}
						else if (value.Player_Job == 8)
						{
							if ((double)num10 <= num5)
							{
								if (!value.ConThinhNo)
								{
									value.NhanVat_SP++;
								}
							}
							else if (!value.ConThinhNo)
							{
								value.NhanVat_SP += 2;
							}
							try
							{
								if ((double)xNG.Next(1, 100) <= value.韩_追骨吸元)
								{
									double num11 = (double)num10 * value.韩_追骨吸元 * 0.01;
									if (num11 <= 0.0)
									{
										num11 = 1.0;
									}
									num = 22;
									value.RestoreCharacterHealth((int)num11);
									if (xxjh_HP > (int)num11)
									{
										Play_Add(value, (int)num11);
										xxjh_HP -= (int)num11;
									}
									else
									{
										Play_Add(value, xxjh_HP);
										xxjh_HP = 0;
									}
									if (xxjh_HP <= 0)
									{
										flag = true;
									}
								}
							}
							catch (Exception ex2)
							{
								Form1.WriteLine(1, "自动攻击事件[" + num + "]韩飞官追骨吸元反伤出错：" + ex2);
							}
						}
						else if (value.Player_Job == 9)
						{
							if ((double)xNG.Next(1, 100) <= value.谭_升天三气功_火凤临朝 && value.HP_NhanVat <= 0)
							{
								value.HP_NhanVat = 10;
								value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 322);
							}
							if ((double)num10 <= num5)
							{
								if (!value.ConThinhNo)
								{
									value.NhanVat_SP++;
								}
							}
							else if (!value.ConThinhNo)
							{
								value.NhanVat_SP += 2;
							}
						}
						else if (value.Player_Job == 10)
						{
							if (value.拳师_狂神降世 != 0.0)
							{
								if (!value.ConThinhNo)
								{
									value.NhanVat_SP += (int)(3.0 + (double)(value.Player_Level * 2) * value.拳师_狂神降世);
								}
							}
							else if ((double)num10 <= num5)
							{
								if (!value.ConThinhNo)
								{
									value.NhanVat_SP++;
								}
							}
							else if (!value.ConThinhNo)
							{
								value.NhanVat_SP += 2;
							}
						}
						else if (value.Player_Job == 11)
						{
							if ((double)num10 <= num5)
							{
								if (!value.ConThinhNo)
								{
									value.NhanVat_SP++;
								}
							}
							else if (!value.ConThinhNo)
							{
								value.NhanVat_SP += 2;
							}
							if (value.梅_障力恢复 > 0.0 && value.NhanVat_AP * 2 < value.NhanVatToiDa_AP && (double)xNG.Next(1, 100) <= value.梅_障力恢复)
							{
								value.NhanVat_AP = value.NhanVatToiDa_AP;
								value.DisplayLargeText(value.ID_ToanServerCuaNhanVat, 801);
							}
							if (value.梅_愤怒爆发 > 0.0 && xNG.Next(1, 100) <= 40 && value.怒点 < 3)
							{
								value.怒点++;
							}
						}
						else if ((double)num10 <= num5)
						{
							if (!value.ConThinhNo)
							{
								value.NhanVat_SP++;
							}
						}
						else if (!value.ConThinhNo)
						{
							value.NhanVat_SP += 2;
						}
						if (value.FLD_TrangBi_Them_PhanNo > 0 && !value.ConThinhNo)
						{
							value.NhanVat_SP += value.FLD_TrangBi_Them_PhanNo;
						}
						if (value.FLD_TrangBi_Them_PhanTramTrungDoc > 0.0 && (double)xNG.Next(1, 100) <= value.FLD_TrangBi_Them_PhanTramTrungDoc && !ContainsKeyInAbnormalState(3))
						{
							num = 25;
							异常状态.TryAdd(3, new LoaiTrangThaiBatThuong(this, PlayerWid, 60000, 3, 0.0));
						}
						if (value.HP_NhanVat <= 0)
						{
							if (World.BatTatMatKinhNghiemKhiChet == 1 && value.NhanVatToaDo_BanDo != 41001 && value.Player_Level >= 10)
							{
								long num12 = ((long)World.lever[value.Player_Level + 1] - (long)World.lever[value.Player_Level]) / 1000;
								int num13 = xNG.Next(1, 100);
								num12 = ((num13 >= 1 && num13 <= 10) ? num12 : ((num13 >= 11 && num13 <= 20) ? (num12 * 4) : ((num13 >= 21 && num13 <= 30) ? (num12 * 6) : ((num13 >= 31 && num13 <= 40) ? (num12 * 8) : ((num13 >= 41 && num13 <= 50) ? (num12 * 10) : ((num13 >= 51 && num13 <= 60) ? (num12 * 12) : ((num13 >= 61 && num13 <= 70) ? (num12 * 14) : ((num13 >= 71 && num13 <= 80) ? (num12 * 16) : ((num13 < 81 || num13 > 90) ? (num12 * 20) : (num12 * 18))))))))));
								if (value.FLD_TrangBi_Them_Giam_KinhNghiemMatKhiChet > 0.0)
								{
									num12 = (long)((double)num12 * (1.0 - value.FLD_TrangBi_Them_Giam_KinhNghiemMatKhiChet));
									if (num12 < 0)
									{
										num12 = 0L;
									}
								}
								for (int i = 0; i < 15; i++)
								{
									if (BitConverter.ToInt32(value.TrangBiDaMacTrongO[i].物品ID, 0) == 700004)
									{
										num = 26;
										num12 = 0L;
										value.TrangBiDaMacTrongO[i].物品_byte = new byte[World.数据库单个物品大小];
										value.InitializeEquippedItems();
										break;
									}
								}
								if (value.GetAddState(1008000160) || value.GetAddState(1008000159))
								{
									num12 = 0L;
								}
								else if (value.ThuocTheoThoiGian.ContainsKey(1008000142))
								{
									value.ThuocTheoThoiGian.TryRemove(1008000142, out var _);
									value.HieuQuaMoiCuaThuoc(1008000142, 0, 0u, 0u);
									num12 = 0L;
								}
								else
								{
									num = 27;
									if (value.Player_Job == 8 || value.Player_Job == 9 || value.Player_Job == 11 || value.Player_Job == 12 || value.Player_Job == 13)
									{
										if (value.KinhNghiemPhatConLai + num12 < 0)
										{
											value.KinhNghiemPhatConLai = long.MaxValue;
										}
										else
										{
											value.KinhNghiemPhatConLai += num12;
										}
										value.UpdateExperienceAndTraining();
									}
									else
									{
										value.SoKinhNghiemMatKhiChet = num12;
										value.KinhNghiemNhanVat -= num12;
									}
									value.MatKinhNghiemKhiChet = true;
									value.CalculateCharacterBaseData3();
									value.UpdateExperienceAndTraining();
								}
							}
							num = 28;
							自动攻击.Enabled = false;
							自动移动.Enabled = true;
							xxjh_X = xxjh_cs_X;
							xxjh_Y = xxjh_cs_Y;
							xxjh_Z = xxjh_cs_Z;
							num = 29;
							BroadcastNpcMovement(xxjh_cs_X, xxjh_cs_Y, 50, 1);
							value.HP_NhanVat = 0;
							num = 30;
							value.HandleCharacterDeath(FLD_INDEX);
							PlayCw = null;
							num = 31;
							Play_null();
						}
						if (flag)
						{
							num = 32;
							SendDeathData(value.ID_ToanServerCuaNhanVat);
						}
						num = 33;
						value.UpdateHealthManaSp();
					}
					else if (IsPlayerWithinRange(80, value))
					{
						num = 34;
						BroadcastNpcMovement(value.NhanVatToaDo_X, value.NhanVatToaDo_Y, 10, 2);
					}
					else
					{
						num = 35;
						PlayCw = null;
						Play_null();
						自动攻击.Enabled = false;
						自动移动.Enabled = true;
						xxjh_X = xxjh_cs_X;
						xxjh_Y = xxjh_cs_Y;
						xxjh_Z = xxjh_cs_Z;
						BroadcastNpcMovement(xxjh_cs_X, xxjh_cs_Y, 50, 1);
					}
				}
				else
				{
					value.StopAutoAttack();
					num = 6;
					if (value.无敌时间计数器 != null)
					{
						value.无敌时间计数器.Enabled = false;
						value.无敌时间计数器.Close();
						value.无敌时间计数器.Dispose();
						num = 8;
					}
					num = 9;
					PlayCw = null;
					Play_null();
					num = 10;
					自动攻击.Enabled = false;
					自动移动.Enabled = true;
					xxjh_X = xxjh_cs_X;
					xxjh_Y = xxjh_cs_Y;
					xxjh_Z = xxjh_cs_Z;
					num = 11;
					BroadcastNpcMovement(xxjh_cs_X, xxjh_cs_Y, 50, 1);
				}
			}
			else
			{
				num = 36;
				PlayCw = null;
				Play_null();
				自动攻击.Enabled = false;
				自动移动.Enabled = true;
				xxjh_X = xxjh_cs_X;
				xxjh_Y = xxjh_cs_Y;
				xxjh_Z = xxjh_cs_Z;
				BroadcastNpcMovement(xxjh_cs_X, xxjh_cs_Y, 50, 1);
			}
		}
		catch (Exception ex3)
		{
			num = 37;
			PlayCw = null;
			Play_null();
			自动攻击.Enabled = false;
			自动移动.Enabled = true;
			xxjh_X = xxjh_cs_X;
			xxjh_Y = xxjh_cs_Y;
			xxjh_Z = xxjh_cs_Z;
			BroadcastNpcMovement(xxjh_cs_X, xxjh_cs_Y, 50, 1);
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(1, "怪物攻击人物出错" + num + "|" + Name + "丨" + ex3.Message);
			}
		}
	}

	// Tìm danh sách NPC trong phạm vi cho đòn đánh diện rộng.
	// Nghiệp vụ: tìm các NPC hợp lệ cho đòn tấn công diện rộng.
	public List<NpcClass> FindAreaAttackTargets(Players player, int targetCount)
	{
		try
		{
			List<NpcClass> list = new List<NpcClass>();
			int num = 0;
			foreach (NpcClass value in player.NpcList.Values)
			{
				if (!value.NPC死亡 && value.IsNpc == 0 && 查找范围Npc(25, value) && value.npcIndexValue != npcIndexValue)
				{
					list.Add(value);
					if (num >= targetCount)
					{
						break;
					}
					num++;
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "群攻查找范围Npc出错：" + ex);
			return null;
		}
	}

	// Cập nhật dữ liệu NPC mới vào phạm vi hiển thị của nhân vật.
	// Nghiệp vụ: gửi dữ liệu NPC mới vào vùng nhìn của nhân vật.
	public static void UpdateNpcData(ConcurrentDictionary<int, NpcClass> NpcList, Players Playe)
	{
		if (NpcList == null || NpcList.Count <= 0)
		{
			return;
		}
		using 发包类 发包类 = new 发包类();
		发包类.Write4(NpcList.Count);
		foreach (NpcClass value in NpcList.Values)
		{
			Console.WriteLine(value.FLD_PID);
			发包类.Write4(value.FLD_INDEX);
			发包类.Write4(value.FLD_INDEX);
			发包类.Write2(value.FLD_PID);
			if (value.NPC死亡)
			{
				发包类.Write2(0);
			}
			else
			{
				发包类.Write2(1);
			}
			发包类.Write4(value.xxjh_HP);
			发包类.Write4(value.Max_xxjh_HP);
			发包类.Write(value.xxjh_X);
			发包类.Write(value.xxjh_Z);
			发包类.Write(value.xxjh_Y);
			发包类.Write(4f);
			发包类.Write(value.FLD_FACE1);
			发包类.Write(value.FLD_FACE2);
			发包类.Write(value.xxjh_X);
			发包类.Write(value.xxjh_Z);
			发包类.Write(value.xxjh_Y);
			发包类.Write4(0);
			发包类.Write4((value.FLD_BOSS == 1) ? 1 : 0);
			发包类.Write4(11);
			发包类.Write4(0);
			发包类.Write4(0);
			发包类.Write4(uint.MaxValue);
		}
		if (Playe.Client != null)
		{
			Playe.Client.SendPacket(发包类, 26368, Playe.ID_ToanServerCuaNhanVat);
		}
	}

	// Cập nhật packet xóa NPC khỏi phạm vi hiển thị của nhân vật.
	// Nghiệp vụ: gửi packet loại nhiều NPC khỏi vùng nhìn của nhân vật.
	public static void UpdateNpcRemovalData(ConcurrentDictionary<int, NpcClass> NpcList, Players Playe)
	{
		if (NpcList == null || NpcList.Count <= 0)
		{
			return;
		}
		using 发包类 发包类 = new 发包类();
		发包类.Write4(NpcList.Count);
		foreach (NpcClass value in NpcList.Values)
		{
			发包类.Write4(value.FLD_INDEX);
			发包类.Write4(value.FLD_INDEX);
			发包类.Write2(value.FLD_PID);
			发包类.Write4(1);
			发包类.Write4(value.xxjh_HP);
			发包类.Write4(value.Max_xxjh_HP);
			发包类.Write(value.xxjh_X);
			发包类.Write(value.xxjh_Z);
			发包类.Write(value.xxjh_Y);
			发包类.Write4(1082130432);
			发包类.Write(value.FLD_FACE1);
			发包类.Write(value.FLD_FACE2);
			发包类.Write(value.xxjh_X);
			发包类.Write(value.xxjh_Z);
			发包类.Write(value.xxjh_Y);
			发包类.Write4(0);
			发包类.Write4(0);
			发包类.Write4(12);
			发包类.Write4(0);
			发包类.Write4(0);
			发包类.Write4(uint.MaxValue);
		}
		if (Playe.Client != null)
		{
			Playe.Client.SendPacket(发包类, 26624, Playe.ID_ToanServerCuaNhanVat);
		}
	}

	// Xóa NPC hiện tại khỏi danh sách hiển thị của nhân vật.
	// Nghiệp vụ: xóa NPC khỏi phạm vi hiển thị của người chơi.
	// Nghiệp vụ: loại NPC hiện tại khỏi vùng hiển thị của nhân vật.
	public void RemoveNpcFromPlayerView(Players Playe)
	{
		using 发包类 发包类 = new 发包类();
		发包类.Write4(1);
		发包类.Write4(FLD_INDEX);
		发包类.Write4(FLD_INDEX);
		发包类.Write2(FLD_PID);
		发包类.Write4(1);
		发包类.Write4(xxjh_HP);
		发包类.Write4(Max_xxjh_HP);
		发包类.Write(xxjh_X);
		发包类.Write(xxjh_Z);
		发包类.Write(xxjh_Y);
		发包类.Write4(1082130432);
		发包类.Write(FLD_FACE1);
		发包类.Write(FLD_FACE2);
		发包类.Write(xxjh_X);
		发包类.Write(xxjh_Z);
		发包类.Write(xxjh_Y);
		发包类.Write4(0);
		发包类.Write4(0);
		发包类.Write4(12);
		发包类.Write4(0);
		发包类.Write4(0);
		发包类.Write4(uint.MaxValue);
		if (Playe.Client != null)
		{
			Playe.Client.SendPacket(发包类, 26624, Playe.ID_ToanServerCuaNhanVat);
		}
	}

	// Cập nhật trạng thái NPC hồi sinh và thông báo tới người chơi.
	// Nghiệp vụ: cập nhật trạng thái hồi sinh NPC cho vùng nhìn.
	public void UpdateNpcReviveData()
	{
		try
		{
			NPC死亡 = false;
			xxjh_HP = Max_xxjh_HP;
			if (FLD_PID != 15349 && FLD_PID != 15350)
			{
				if (FLD_PID != 15450 && FLD_PID != 15451 && FLD_PID != 15452 && FLD_PID != 15453 && FLD_PID != 15491 && FLD_PID != 15492 && FLD_PID != 15493 && FLD_PID != 15494)
				{
					Random random = new Random();
					int num = random.Next(0, 2);
					double num2 = random.NextDouble() * 50.0;
					double num3 = random.NextDouble() * 50.0;
					if (num == 0)
					{
						xxjh_X = xxjh_cs_X + (float)num2;
						xxjh_Y = xxjh_cs_Y + (float)num3;
					}
					else
					{
						xxjh_X = xxjh_cs_X - (float)num2;
						xxjh_Y = xxjh_cs_Y - (float)num3;
					}
				}
				else
				{
					xxjh_X = xxjh_cs_X;
					xxjh_Y = xxjh_cs_Y;
				}
			}
			else
			{
				xxjh_X = xxjh_cs_X;
				xxjh_Y = xxjh_cs_Y;
			}
			xxjh_Z = xxjh_cs_Z;
			using (发包类 发包类 = new 发包类())
			{
				发包类.Write4(1);
				发包类.Write4(FLD_INDEX);
				发包类.Write4(FLD_INDEX);
				发包类.Write2(FLD_PID);
				发包类.Write2(1);
				发包类.Write4(xxjh_HP);
				发包类.Write4(Max_xxjh_HP);
				发包类.Write(xxjh_X);
				发包类.Write(xxjh_Z);
				发包类.Write(xxjh_Y);
				发包类.Write(4f);
				发包类.Write(FLD_FACE1);
				发包类.Write(FLD_FACE2);
				发包类.Write(xxjh_X);
				发包类.Write(xxjh_Z);
				发包类.Write(xxjh_Y);
				发包类.Write4(0);
				发包类.Write4(128369664);
				发包类.Write4(0);
				发包类.Write4(215040);
				发包类.Write4(0);
				发包类.Write4(786432);
				发包类.Write4(uint.MaxValue);
				BroadcastNpcAreaPacket(发包类, 31488, FLD_INDEX);
			}
			if (自动复活 != null)
			{
				自动复活.Enabled = false;
				自动复活.Close();
				自动复活.Dispose();
				自动复活 = null;
			}
		}
		catch (Exception ex)
		{
			if (自动复活 != null)
			{
				自动复活.Enabled = false;
				自动复活.Close();
				自动复活.Dispose();
				自动复活 = null;
			}
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(1, "更新NPC复活数据出错" + FLD_PID + "|" + Name + ex.Message);
			}
		}
		finally
		{
			if (自动复活 != null)
			{
				自动复活.Close();
				自动复活.Dispose();
				自动复活 = null;
			}
		}
	}

	// Nghiệp vụ: cập nhật dữ liệu NPC chết cho người chơi đang theo dõi.
	private void UpdateNpcDeathData(Players player)
	{
		Players Playe = player;
		using 发包类 发包类 = new 发包类();
		if (Playe.Client != null)
		{
			for (int i = 0; i < 7; i++)
			{
				发包类.Write4(0);
			}
			Playe.Client.SendPacket(发包类, 34816, FLD_INDEX);
		}
	}

	// Nghiệp vụ: phát packet trạng thái NPC chết tới các người chơi trong vùng.
	private void BroadcastNpcDeathData()
	{
		using 发包类 发包类 = new 发包类();
		for (int i = 0; i < 7; i++)
		{
			发包类.Write4(0);
		}
		BroadcastNpcAreaPacket(发包类, 34816, FLD_INDEX);
	}

	// Gửi dữ liệu di chuyển NPC tới các client trong phạm vi.
	// Nghiệp vụ: phát vị trí và hướng di chuyển mới của NPC.
	public void BroadcastNpcMovement(float X, float Y, int sl, int movementType)
	{
		if (FLD_PID == 16556)
		{
			return;
		}
		try
		{
			using 发包类 发包类 = new 发包类();
			Random random = new Random(DateTime.Now.Millisecond);
			int num = xNG.Next(0, 4);
			double num2 = random.NextDouble() * (double)sl;
			double num3 = random.NextDouble() * (double)sl;
			switch (num)
			{
			case 0:
				xxjh_X = X + (float)num2;
				xxjh_Y = Y + (float)num3;
				break;
			case 1:
				xxjh_X = X + (float)num2;
				xxjh_Y = Y - (float)num3;
				break;
			case 2:
				xxjh_X = X - (float)num2;
				xxjh_Y = Y - (float)num3;
				break;
			case 3:
				xxjh_X = X - (float)num2;
				xxjh_Y = Y + (float)num3;
				break;
			}
			发包类.Write(xxjh_X);
			发包类.Write(xxjh_Y);
			发包类.Write(xxjh_Z);
			发包类.Write4(-1);
			if (FLD_PID == 5)
			{
				发包类.Write4(0);
			}
			else if (movementType != 2)
			{
				发包类.Write4(random.Next(0, 2));
			}
			else
			{
				发包类.Write4(movementType);
			}
			double num4 = Math.Sqrt(X * xxjh_X + Y * xxjh_Y);
			发包类.Write((float)num4);
			发包类.Write4(xxjh_HP);
			发包类.Write(xxjh_X);
			发包类.Write(xxjh_Z);
			发包类.Write(xxjh_Y);
			BroadcastNpcAreaPacket(发包类, 29696, FLD_INDEX);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送移动数据 出错" + FLD_PID + "|" + Name + "   " + ex.Message);
		}
	}

	// Gửi dữ liệu đòn tấn công NPC và chỉ số liên quan tới client.
	// Nghiệp vụ: phát packet NPC tấn công tới mục tiêu liên quan.
	public void BroadcastNpcAttack(int attackPower, int attackType, int playerWorldId, int recoveredSpirit)
	{
		try
		{
			if (attackType == 29 && bossesWithSkills.Contains(FLD_PID))
			{
				using 发包类 发包类 = new 发包类();
				发包类.Write4(playerWorldId);
				发包类.Write2(13);
				if (FLD_PID == 15419)
				{
					发包类.Write2(1);
				}
				if (FLD_PID == 15420)
				{
					发包类.Write2(1);
				}
				if (FLD_PID == 15421)
				{
					发包类.Write2(1);
				}
				if (FLD_PID == 15422)
				{
					发包类.Write2(1);
				}
				if (FLD_PID == 15423)
				{
					发包类.Write2(xNG.Next(0, 1));
				}
				if (FLD_PID == 15424)
				{
					发包类.Write2(xNG.Next(0, 1));
				}
				if (FLD_PID == 16403)
				{
					发包类.Write2(1);
				}
				if (FLD_PID == 16404)
				{
					发包类.Write2(1);
				}
				发包类.Write4(3);
				发包类.Write4(1);
				for (int i = 0; i < 8; i++)
				{
					发包类.Write4(0);
				}
				BroadcastNpcAreaPacket(发包类, 290, FLD_INDEX);
			}
			using 发包类 发包类2 = new 发包类();
			发包类2.Write4(playerWorldId);
			发包类2.Write2(1);
			发包类2.Write2(0);
			发包类2.Write4(attackPower);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(recoveredSpirit);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(attackType);
			发包类2.Write(xxjh_X);
			发包类2.Write(15f);
			发包类2.Write(xxjh_Y);
			发包类2.Write(0);
			发包类2.Write(1);
			发包类2.Write2(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(-1);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			发包类2.Write4(0);
			BroadcastNpcAreaPacket(发包类2, 3072, FLD_INDEX);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送攻击数据出错" + FLD_PID + "|" + Name + "丨" + ex);
		}
	}

	// Phát packet tùy biến tới người chơi trong phạm vi NPC.
	// Nghiệp vụ: chuyển tiếp packet hiệu ứng NPC tới vùng người chơi.
	public void BroadcastNpcAreaPacket(发包类 pak, int id, int wordid)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "Players_发送当前范围广播数据");
		}
		try
		{
			if (playerAttackers == null)
			{
				return;
			}
			foreach (Players value2 in playerAttackers.Values)
			{
				if (value2.Client != null && value2.Client.xunning)
				{
					if (!value2.Client.IsOfflineTraining)
					{
						value2.Client.SendPacket(pak, id, wordid);
					}
					continue;
				}
				Players value;
				if (Contains(value2))
				{
					playerAttackers.TryRemove(value2.ID_ToanServerCuaNhanVat, out value);
				}
				if (value2.NpcList != null && value2.NpcList.Count > 0)
				{
					foreach (NpcClass value3 in value2.NpcList.Values)
					{
						if (value3.Contains(value2))
						{
							value3.playerAttackers.TryRemove(value2.ID_ToanServerCuaNhanVat, out value);
						}
					}
				}
				if (value2.Client != null)
				{
					Form1.WriteLine(2, "NPC发送当前范围广播数据删除卡号人物：[" + value2.Userid + "][" + value2.UserName + "]");
					value2.Client.Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "NPC广播数据出错3：" + ex);
		}
	}

	// Cập nhật trạng thái chết của NPC và dọn dữ liệu liên quan.
	// Nghiệp vụ: đồng bộ trạng thái NPC tử vong với các client.
	public void UpdateNpcDeathData()
	{
		int num = 0;
		try
		{
			num = 1;
			if (NPC死亡)
			{
				return;
			}
			num = 2;
			NPC死亡 = true;
			if (一次性怪)
			{
				num = 3;
				if (PlayCw != null)
				{
					num = 4;
					PlayCw = null;
				}
				num = 5;
				Play_null();
				num = 6;
				BroadcastNpcDeathData();
				num = 7;
				Dispose();
				num = 8;
				return;
			}
			num = 9;
			if (自动攻击 != null)
			{
				自动攻击.Enabled = false;
			}
			num = 10;
			if (自动移动 != null)
			{
				自动移动.Enabled = false;
			}
			num = 11;
			if (自动复活 != null)
			{
				自动复活.Interval = FLD_NEWTIME * 1000;
				自动复活.Enabled = true;
			}
			else
			{
				num = 12;
				自动复活 = new System.Timers.Timer(FLD_NEWTIME * 1000);
					自动复活.Elapsed += HandleAutomaticRevivalTimer;
				自动复活.Enabled = true;
			}
			num = 13;
			if (PlayCw != null)
			{
				PlayCw = null;
			}
			num = 14;
			Play_null();
			num = 15;
			BroadcastNpcDeathData();
			num = 16;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "更新死亡数据   出错" + FLD_PID + "|" + Name + "  num:" + num + "/ex:" + ex.Message);
		}
	}

	// Gửi dữ liệu NPC thu thập dược liệu tới client liên quan.
	// Nghiệp vụ: phát dữ liệu thu thập dược liệu theo packet hiện hữu.
	public void BroadcastHerbGatheringData()
	{
		if (IsNpc == 2)
		{
			if (自动复活 != null)
			{
				自动复活.Interval = FLD_NEWTIME * 1000;
				自动复活.Enabled = true;
			}
			else
			{
				自动复活 = new System.Timers.Timer(FLD_NEWTIME * 1000);
					自动复活.Elapsed += HandleAutomaticRevivalTimer;
				自动复活.Enabled = true;
			}
			PlayCw = null;
			Play_null();
			BroadcastNpcDeathData();
		}
	}

	// Gửi packet NPC chết tức thời tới các client trong phạm vi.
	// Nghiệp vụ: phát hiệu ứng tử vong tức thời của NPC.
	public void BroadcastInstantDeathData()
	{
		try
		{
			UpdateAbnormalStatusList();
			if (IsNpc != 1 && !NPC死亡)
			{
				if (PlayCw != null)
				{
					PlayCw = null;
				}
				Play_null();
				BroadcastNpcDeathData();
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送死亡数据1   出错" + FLD_PID + "|" + Name + "   " + ex.Message);
		}
	}

	// Cộng điểm chiến tranh thế lực theo sát thương lên quái.
	// Nghiệp vụ: cộng điểm quái vật chiến tranh môn phái theo sát thương.
	public void AddFactionWarMonsterScore(Players player, int damageAmount)
	{
		try
		{
			if (!player.IsNpcWithinRange(700, this) || damageAmount <= 0)
			{
				return;
			}
			if (damageAmount > Max_xxjh_HP)
			{
				damageAmount = Max_xxjh_HP;
			}
			double num = (double)damageAmount / (double)Max_xxjh_HP;
			if (xxjh_Map == 801 && World.势力战进程 == 3 && World.EventTop.TryGetValue(player.UserName, out var value))
			{
				switch (FLD_PID)
				{
				case 15491:
				{
					int num7 = (int)(num * (double)World.DiemNhanDuocKhiTieuDietQuaiLonTrongTLC);
					value.MonsterKillScore += num7;
					World.势力战邪分数 += num7;
					return;
				}
				case 15492:
				{
					int num4 = (int)(num * (double)World.DiemNhanDuocKhiTieuDietQuaiNhoTrongTLC);
					value.MonsterKillScore += num4;
					World.势力战邪分数 += num4;
					return;
				}
				case 15493:
				{
					int num9 = (int)(num * (double)World.DiemNhanDuocKhiTieuDietQuaiLonTrongTLC);
					value.MonsterKillScore += num9;
					World.势力战正分数 += num9;
					return;
				}
				case 15494:
				{
					int num8 = (int)(num * (double)World.DiemNhanDuocKhiTieuDietQuaiNhoTrongTLC);
					value.MonsterKillScore += num8;
					World.势力战正分数 += num8;
					return;
				}
				case 15450:
				{
					int num6 = (int)(num * (double)World.DiemNhanDuocKhiTieuDietQuaiLonTrongTLC);
					value.MonsterKillScore += num6;
					World.势力战邪分数 += num6;
					if (World.势力战类型 == 1)
					{
						World.eve.FactionWarResultState = 2;
						World.eve.FactionWarEndTime = DateTime.Now;
					}
					return;
				}
				case 15451:
				{
					int num5 = (int)(num * (double)World.DiemNhanDuocKhiTieuDietQuaiNhoTrongTLC);
					value.MonsterKillScore += num5;
					World.势力战邪分数 += num5;
					return;
				}
				case 15452:
				{
					int num3 = (int)(num * (double)World.DiemNhanDuocKhiTieuDietQuaiLonTrongTLC);
					value.MonsterKillScore += num3;
					World.势力战正分数 += num3;
					if (World.势力战类型 == 1)
					{
						World.eve.FactionWarResultState = 1;
						World.eve.FactionWarEndTime = DateTime.Now.AddMinutes(1.0);
					}
					return;
				}
				case 15453:
				{
					int num2 = (int)(num * (double)World.DiemNhanDuocKhiTieuDietQuaiNhoTrongTLC);
					value.MonsterKillScore += num2;
					World.势力战正分数 += num2;
					return;
				}
				}
			}
			if (xxjh_Map == GetFumoCaveMapId(1) && FLD_PID == GetFumoCaveMonsterId(1) && World.伏魔洞副本 != null)
			{
				World.伏魔洞副本.bossgcsj = DateTime.Now.AddMinutes(1.0);
			}
			if (xxjh_Map == GetIcePalaceMapId(1) && FLD_PID == GetIcePalaceMonsterId(1) && World.冰宫内城副本 != null)
			{
				World.冰宫内城副本.bossgcsj = DateTime.Now.AddMinutes(1.0);
			}
			if (xxjh_Map == GetEventInstanceMapId(1) && FLD_PID == GetEventInstanceMonsterId(1) && player.NhanVatToaDo_BanDo == GetEventInstanceMapId(1))
			{
				player.ThoiGianHoatDongCuaDungeon = DateTime.Now.AddMinutes(1.0);
				player.SendOtherActivityCountdown((int)player.ThoiGianHoatDongCuaDungeon.Subtract(DateTime.Now).TotalSeconds);
			}
			if (xxjh_Map == GetEventInstanceMapId(2) && FLD_PID == GetEventInstanceMonsterId(2) && player.NhanVatToaDo_BanDo == GetEventInstanceMapId(2))
			{
				player.ThoiGianHoatDongCuaDungeon = DateTime.Now.AddMinutes(1.0);
				player.SendOtherActivityCountdown((int)player.ThoiGianHoatDongCuaDungeon.Subtract(DateTime.Now).TotalSeconds);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "势力战打死大怪:" + ex.Message + "/" + ex.StackTrace);
		}
	}

	// Nghiệp vụ: lấy mã bản đồ phó bản sự kiện theo cấp độ.
	private int GetEventInstanceMapId(int difficultyTier)
	{
		int 档次 = difficultyTier;
		int result = 0;
		foreach (活动副本怪物 item in World.活动副本怪物列表)
		{
			if (item.ID == 档次)
			{
				result = item.FLD_MID;
			}
		}
		return result;
	}

	// Nghiệp vụ: lấy mã NPC phó bản sự kiện theo cấp độ.
	private int GetEventInstanceMonsterId(int difficultyTier)
	{
		int 档次 = difficultyTier;
		int result = 0;
		foreach (活动副本怪物 item in World.活动副本怪物列表)
		{
			if (item.ID == 档次)
			{
				result = item.FLD_PID;
			}
		}
		return result;
	}

	// Nghiệp vụ: lấy mã bản đồ Phục Ma Động theo cấp độ.
	private int GetFumoCaveMapId(int difficultyTier)
	{
		int 档次 = difficultyTier;
		int result = 0;
		foreach (伏魔洞怪物 item in World.伏魔洞怪物列表)
		{
			if (item.ID == 档次)
			{
				result = item.FLD_MID;
			}
		}
		return result;
	}

	// Nghiệp vụ: lấy mã NPC Phục Ma Động theo cấp độ.
	private int GetFumoCaveMonsterId(int difficultyTier)
	{
		int 档次 = difficultyTier;
		int result = 0;
		foreach (伏魔洞怪物 item in World.伏魔洞怪物列表)
		{
			if (item.ID == 档次)
			{
				result = item.FLD_PID;
			}
		}
		return result;
	}

	// Nghiệp vụ: lấy mã bản đồ nội thành Băng Cung theo cấp độ.
	private int GetIcePalaceMapId(int difficultyTier)
	{
		int 档次 = difficultyTier;
		int result = 0;
		foreach (冰宫内城怪物 item in World.冰宫内城怪物列表)
		{
			if (item.ID == 档次)
			{
				result = item.FLD_MID;
			}
		}
		return result;
	}

	// Nghiệp vụ: lấy mã NPC nội thành Băng Cung theo cấp độ.
	private int GetIcePalaceMonsterId(int difficultyTier)
	{
		int 档次 = difficultyTier;
		int result = 0;
		foreach (冰宫内城怪物 item in World.冰宫内城怪物列表)
		{
			if (item.ID == 档次)
			{
				result = item.FLD_PID;
			}
		}
		return result;
	}

	// Xử lý rơi vật phẩm nhiệm vụ khi NPC chết.
	// Nghiệp vụ: xử lý rơi vật phẩm nhiệm vụ khi NPC bị hạ.
	public void DropQuestItemOnDeath(Players player)
	{
		try
		{
			if (player.PartyId == 0 || player.GiaiDoanToDoi != 2 || !World.W组队.TryGetValue(player.PartyId, out var value))
			{
				DistributeDeathDrop(player, isParty: false);
				return;
			}
				foreach (Players value2 in value.PartyMembers.Values)
			{
				if (IsPlayerWithinRange(1000, value2) && value2.HP_NhanVat > 0 && !value2.PlayerDeath)
				{
					DistributeDeathDrop(value2, (value2.ID_ToanServerCuaNhanVat != player.ID_ToanServerCuaNhanVat) ? true : false);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(2, "掉落任务物品出错   怪物ID-" + FLD_PID + ex.Message);
		}
	}

	// Thực hiện phân phối vật phẩm rơi khi NPC chết.
	// Nghiệp vụ: phân phối vật phẩm rơi sau khi NPC tử vong.
	public void DistributeDeathDrop(Players play, bool isParty)
	{
		try
		{
			foreach (QuestDefinition value in play.NhiemVu.Values)
			{
				if (value.ActiveStageId == 0 || (isParty && !value.IsPartyxewardEnabled))
				{
					continue;
				}
				QuestDefinition questDefinition = QuestDefinition.GetByQuestId(value.ActiveQuestId);
				if (questDefinition == null)
				{
					continue;
				}
				if (value.ActiveQuestId == 45 && 15062 == FLD_PID)
				{
					play.SetQuestItem(900000099, 1);
				}
				if (value.ActiveQuestId == 46 && 15072 == FLD_PID)
				{
					play.SetQuestItem(900000101, 1);
				}
				QuestStage questStage = questDefinition.GetStageById(value.ActiveStageId);
				if (questStage == null)
				{
					continue;
				}
				int num = play.Player_Level - Level;
				int num2 = Level - play.Player_Level;
				if (num >= World.ChenhLechPhanThuongKhiNhanVatVuotCapQuai || num2 >= World.ChenhLechPhanThuongKhiQuaiVuotCapNhanVat)
				{
					if ((play.CheDoDanhQuaiTuDong == 1 || play.CheDoOfflineAutoDanhQuai == 1) && play.NhanVatToaDo_BanDo != 26200)
					{
						play.ReadAutoPlayMap(play, play.Player_Job_leve);
					}
					continue;
				}
				foreach (QuestxequiredItem item in questStage.RequiredItems)
				{
					if (item.NpcPid != 0 || item.NpcPid == 0 || item.NpcPid == FLD_PID)
					{
						int num3 = xNG.Next(1, 100);
						if (!play.CheckItem(item.ItemId, item.ItemQuantity) && num3 >= item.Difficulty)
						{
							play.SetQuestItem(item.ItemId, 1);
							break;
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	// Gửi dữ liệu NPC chết cho nhân vật theo world ID.
	// Nghiệp vụ: gửi dữ liệu tử vong của NPC tới người chơi liên quan.
	// Nghiệp vụ: gửi dữ liệu NPC tử vong tới người chơi liên quan.
	public void SendDeathData(int playerWorldId)
	{
		if (IsNpc == 1 || NPC死亡)
		{
			return;
		}
		NPC死亡 = true;
		int num = 0;
		if (!playerAttackers.TryGetValue(playerWorldId, out var value))
		{
			return;
		}
		try
		{
			Players players = FindTopDamageDealer();
			if (players != null)
			{
				value = players;
			}
			num = 1;
			if (value != null)
			{
				if (!value.Client.IsOfflineTraining && !value.Client.IsCloudTraining && !value.Client.IsBot)
				{
					DropQuestItemOnDeath(value);
				}
				num = 2;
				UpdateAbnormalStatusList();
				num = 3;
				DistributeDeathRewards();
				num = 4;
				SpawnDroppedItems(value);
				num = 5;
				if (FLD_PID == 15261)
				{
					value.AddItemWithAttributes(1000000262, value.GetInventoryEmptySlotPosition(), 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					World.BroadcastSystemNotice("恭喜玩家" + value.UserName + "，在九泉之下击杀王龙获得3根王龙的金条", 6, "公告");
				}
				num = 7;
				switch (xxjh_Map)
				{
				case 5201:
					if (FLD_PID == GetIcePalaceMonsterId(2))
					{
						World.冰宫内城副怪是否死亡++;
					}
					break;
				case 6001:
					if (FLD_PID == 16314)
					{
						value.AddItemWithAttributes(1000001160, value.GetInventoryEmptySlotPosition(), 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
						World.BroadcastSystemNotice("偷走灵宠（蛋）的" + Name + "被抓了", 6, "公告");
					}
					break;
				case 21001:
					if (FLD_PID == GetFumoCaveMonsterId(2))
					{
						World.伏魔洞副怪是否死亡++;
					}
					break;
				case 42001:
					if (World.攻城战进程 != 3 || xxjh_Map != 42001)
					{
						break;
					}
					if (FLD_PID == 16435)
					{
						if (value != null)
						{
							World.天魔神宫占领者 = value.BangChuLienMinhMonPhai;
							World.攻城战进程 = 2;
							World.攻城.DragonPowerReleased = false;
						}
					}
					else
					{
						if (FLD_PID != 16430 && FLD_PID != 16431)
						{
							break;
						}
						if (FLD_PID == 16430)
						{
							World.天魔神宫大门是否死亡 = 1;
						}
						if (FLD_PID == 16431)
						{
							World.天魔神宫东门是否死亡 = 1;
						}
						foreach (Players value2 in World.allConnectedChars.Values)
						{
							if (value2.NhanVatToaDo_BanDo == 42001)
							{
								if (FLD_PID == 16430)
								{
									天魔神宫.天魔神宫正城门已开启(value2);
								}
								if (FLD_PID == 16431)
								{
									天魔神宫.天魔神宫东城门已开启(value2);
								}
							}
						}
					}
					break;
				}
			}
			num = 8;
			if (一次性怪)
			{
				if (PlayCw != null)
				{
					PlayCw = null;
				}
				Play_null();
				BroadcastNpcDeathData();
				Dispose();
				return;
			}
			num = 9;
			if (自动攻击 != null)
			{
				自动攻击.Enabled = false;
			}
			if (自动移动 != null)
			{
				自动移动.Enabled = true;
			}
			num = 10;
			if (自动复活 != null)
			{
				自动复活.Interval = FLD_NEWTIME * 1000;
				自动复活.Enabled = true;
			}
			else
			{
				自动复活 = new System.Timers.Timer(FLD_NEWTIME * 1000);
					自动复活.Elapsed += HandleAutomaticRevivalTimer;
				自动复活.Enabled = true;
			}
			num = 11;
			Play_null();
			BroadcastNpcDeathData();
		}
		catch (Exception ex)
		{
			if (World.是否开启票红字 == 1)
			{
				Form1.WriteLine(1, "发送死亡数据2出错" + FLD_PID + "|" + Name + "丨" + num + "丨" + ex.Message);
			}
		}
	}

	// Nghiệp vụ: tìm người chơi gây tổng sát thương cao nhất lên NPC.
	public Players FindTopDamageDealer()
	{
		int num = 0;
		Players result = null;
		try
		{
			for (int i = 0; i < PlayGjList.Count; i++)
			{
				if (i >= PlayGjList.Count)
				{
					continue;
				}
				PlayGjClass playGjClass = PlayGjList[i];
				if (playGjClass == null)
				{
					continue;
				}
				int 攻击全服ID = playGjClass.攻击全服ID;
				Players players = World.FindPlayerByWorldId(攻击全服ID);
				if (players == null)
				{
					continue;
				}
				if (players.PartyId == 0)
				{
					if (num < playGjClass.攻击血量)
					{
						num = playGjClass.攻击血量;
						result = players;
					}
					continue;
				}
				int num2 = players.CalculatePartyTotalAttackHealth(this, players.PartyId);
				if (num < num2)
				{
					num = num2;
					result = players;
				}
			}
		}
		catch (Exception ex)
		{
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(1, "取最大攻击伤害者出错:" + ex.Message);
			}
		}
		return result;
	}

	// wrapper tương thích cho caller legacy tìm người gây sát thương cao nhất.
	public Players 取最大攻击伤害者() => FindTopDamageDealer();

	// Nghiệp vụ: tính lượng kinh nghiệm người chơi nhận khi hạ NPC.
	public double CalculateExperienceReward()
	{
		try
		{
			double num = (int)((double)xxjh_Exp * World.HeSoNhanKinhNghiem);
			if (World.开启全服经验 != null)
			{
				num *= World.HeSoKinhNghiemKhiThuongGapDoi;
			}
			double maximumValue = num / 10.0 / 3.0;
			return num + NextDouble(0.0, maximumValue);
		}
		catch (Exception ex)
		{
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(1, "获得经验错误" + ex.Message);
			}
			return 0.0;
		}
	}

	// Nghiệp vụ: tạo giá trị ngẫu nhiên trong khoảng dùng cho phần thưởng combat.
	// Nghiệp vụ: sinh giá trị ngẫu nhiên cho tính toán drop và phần thưởng.
	public double NextDouble(double minimumValue, double maximumValue)
	{
		Random random = new Random(DateTime.Now.Millisecond);
		return (random != null) ? (random.NextDouble() * (maximumValue - minimumValue) + minimumValue) : 0.0;
	}

	// Nghiệp vụ: tính lượng tiền người chơi nhận khi hạ NPC.
	public int CalculateMoneyReward()
	{
		try
		{
			int num = (int)((double)xxjh_Exp * World.HeSoNhanTien / 20.0);
			if (World.开启全服经验 != null)
			{
				num *= (int)World.HeSoKinhNghiemKhiThuongGapDoi;
			}
			if (num <= 1)
			{
				num = 1;
			}
			int num2 = num / 3;
			return new Random(DateTime.Now.Millisecond).Next(num - num2, num + num2);
		}
		catch (Exception ex)
		{
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(1, "获得金钱错误" + ex.Message);
			}
			return 0;
		}
	}

	// Nghiệp vụ: tính lượng điểm lịch luyện người chơi nhận khi hạ NPC.
	public int CalculateTrainingReward()
	{
		try
		{
			int num = xxjh_Exp * World.HeSoNhanKyNang / Level / 2;
			if (World.开启全服经验 != null)
			{
				num *= (int)World.HeSoKinhNghiemKhiThuongGapDoi;
			}
			if (num <= 1)
			{
				num = 1;
			}
			int num2 = num / 3;
			return new Random().Next(num - num2, num + num2);
		}
		catch (Exception ex)
		{
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(1, "获得历练错误" + ex.Message);
			}
			return 0;
		}
	}

	// Nghiệp vụ: tính lượng điểm thăng thiên nhận khi hạ NPC.
	public int CalculateAscensionTrainingReward()
	{
		try
		{
			int num = xxjh_Exp * World.HeSoNhanKyNang / Level / 2;
			int num2 = num / 3;
			return new Random().Next(num - num2, num + num2);
		}
		catch (Exception ex)
		{
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(1, "获得升天历练错误" + ex.Message);
			}
			return 0;
		}
	}

	// wrapper tương thích cho caller legacy tính kinh nghiệm NPC.
	public double 获得经验() => CalculateExperienceReward();
	// wrapper tương thích cho caller legacy tính tiền NPC.
	public int 获得钱() => CalculateMoneyReward();
	// wrapper tương thích cho caller legacy tính điểm luyện NPC.
	public int 获得历练() => CalculateTrainingReward();
	// wrapper tương thích cho caller legacy tính điểm thăng thiên NPC.
	public int 获得升天历练() => CalculateAscensionTrainingReward();

	// Phân phối kinh nghiệm, tu luyện và tiền sau khi NPC chết.
	// Nghiệp vụ: điều phối phần thưởng sau khi NPC bị tiêu diệt.
	// Nghiệp vụ: điều phối phần thưởng sau khi NPC bị tiêu diệt.
	public void DistributeDeathRewards()
	{
		int num = 0;
		double num2 = (uint)CalculateMoneyReward();
		double num3 = CalculateExperienceReward();
		double num4 = CalculateTrainingReward();
		double num5 = CalculateAscensionTrainingReward();
		try
		{
			if (是否绝命技死亡)
			{
				num2 += (double)(int)(num2 * 绝命技死亡金钱加成);
				num3 += (double)(int)(num3 * 绝命技死亡经验加成);
				num4 += (double)(int)(num4 * 绝命技死亡历练加成);
				num5 += (double)(int)(num5 * 绝命技死亡历练加成);
			}
			if (FLD_PID == 16556 && World.讨伐战副本 != null)
			{
				讨伐战系统.ExpeditionProgress = 2;
				World.讨伐战副本.RunExpeditionPreparationTimer(null, null);
				World.讨伐战副本.MainBossDead = true;
				World.讨伐战副本.ApplyExpeditionRewardState();
				World.讨伐发奖励();
				World.BroadcastSystemNotice("[" + World.讨伐队伍名 + "]的队伍讨伐副本结束，其他队伍1分钟后.请各位大侠做好进入准备", 6, "公告");
			}
			SortedDictionary<int, int> sortedDictionary = new SortedDictionary<int, int>();
			num = 1;
			for (int i = 0; i < PlayGjList.Count; i++)
			{
				PlayGjClass playGjClass = PlayGjList[i];
				if (playGjClass == null)
				{
					continue;
				}
				Players players = World.FindPlayerByWorldId(playGjClass.攻击全服ID);
				num = 2;
				int num6 = 0;
				if (players == null)
				{
					continue;
				}
				num = 4;
				if (players.PartyId != 0)
				{
					num = 5;
					if (!sortedDictionary.ContainsKey(players.PartyId))
					{
						num = 6;
						num6 = players.CalculatePartyTotalAttackHealth(this, players.PartyId);
						num = 7;
						sortedDictionary.Add(players.PartyId, num6);
						num = 8;
						GrantCombatRewards(players, num6, num3, num4, num2, num5);
						num = 9;
					}
				}
				else
				{
					num = 10;
					if (!sortedDictionary.ContainsKey(players.ID_ToanServerCuaNhanVat))
					{
						num = 11;
						num6 = players.CalculatePersonalAttackHealth(this);
						num = 12;
						sortedDictionary.Add(players.ID_ToanServerCuaNhanVat, num6);
						num = 13;
						GrantCombatRewards(players, num6, num3, num4, num2, num5);
						num = 14;
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(1, "怪物死亡分配经验出错:" + num + "/" + FLD_PID + "/" + ex.Message + "/" + ex.StackTrace);
			}
		}
	}

	// Cộng phần thưởng chiến đấu cho nhân vật theo sát thương đóng góp.
	// Nghiệp vụ: trao kinh nghiệm, tu luyện, tiền và thưởng chuyển chức theo sát thương.
	// Nghiệp vụ: trao kinh nghiệm, tu luyện, tiền và thưởng chuyển chức theo sát thương.
	public void GrantCombatRewards(Players player, int damageAmount, double experience, double training, double money, double ascensionTraining)
	{
		try
		{
			int num = player.Player_Level - Level;
			int num2 = Level - player.Player_Level;
			int num3 = xNG.Next(5, 10);
			if (num > World.ChenhLechKinhNghiemKhiNhanVatVuotCapQuai && num2 > num3 && FLD_BOSS == 0)
			{
				if ((player.CheDoDanhQuaiTuDong == 1 || player.CheDoOfflineAutoDanhQuai == 1) && player.NhanVatToaDo_BanDo != 26200)
				{
					player.ReadAutoPlayMap(player, player.Player_Job_leve);
				}
			}
			else
			{
			if (experience <= 0.0 || !player.IsNpcWithinRange(700, this) || damageAmount <= 0)
				{
					return;
				}
				if (damageAmount > Max_xxjh_HP)
				{
					damageAmount = Max_xxjh_HP;
				}
				if (player.PartyId != 0)
				{
					double num4 = experience * (double)damageAmount / (double)Max_xxjh_HP;
					double num5 = training * (double)damageAmount / (double)Max_xxjh_HP;
					double num6 = money * (double)damageAmount / (double)Max_xxjh_HP;
					double num7 = ascensionTraining * (double)damageAmount / (double)Max_xxjh_HP;
					if (!World.W组队.TryGetValue(player.PartyId, out var value))
					{
						return;
					}
					ConcurrentDictionary<int, Players> concurrentDictionary = new ConcurrentDictionary<int, Players>();
				foreach (Players value2 in value.PartyMembers.Values)
					{
						if (IsPlayerWithinRange(700, value2))
						{
							concurrentDictionary.TryAdd(value2.ID_ToanServerCuaNhanVat, value2);
						}
					}
					if (concurrentDictionary.Count < 1)
					{
						return;
					}
					double num8 = num4 * (1.0 + World.获得队伍加成(value)) / (double)concurrentDictionary.Count;
					double num9 = num5 / (double)concurrentDictionary.Count;
					double num10 = num6 / (double)concurrentDictionary.Count;
					double num11 = num7 / (double)concurrentDictionary.Count;
					{
						foreach (Players value3 in concurrentDictionary.Values)
						{
							double num12 = num8;
							double num13 = num9;
							double num14 = num10;
							double num15 = value3.FLD_NhanVat_TongKinhNghiem;
							double num16 = value3.FLD_NhanVat_TongGold;
							double fLD_人物_总加training = value3.FLD_NhanVat_TongKyNang;
				double num17 = 1.0 - CalculatePartyJobRestriction(value);
							double num18 = 1.0 - value3.LS_Giam_PhanTram_KinhNghiem;
							double num19 = 1.0 - value3.LS_Giam_PhanTram_Gold;
							double num20 = 1.0 - value3.LS_Giam_PhanTram_KyNang;
							if (value.红包)
							{
								num15 += World.TangPhanTramKinhNghiemTuPhanThuongToDoi;
								num16 += World.TangPhanTramTienTuPhanThuongToDoi;
							}
							if (num15 > 0.0)
							{
								num12 *= num15;
							}
							if (num16 > 0.0)
							{
								num14 *= num16;
							}
							if (fLD_人物_总加training > 0.0)
							{
								num13 *= fLD_人物_总加training;
							}
							if (num17 < 1.0)
							{
								num12 *= num17;
							}
							if (num18 < 1.0)
							{
								num12 *= num18;
							}
							if (num19 < 1.0)
							{
								num14 *= num19;
							}
							if (num20 < 1.0)
							{
								num13 *= num20;
							}
							if (value3.MidSoulDestiny != 0 && (double)xNG.Next(1, 100) <= (double)value3.MidSoulDestiny)
							{
								num12 *= 2.0;
										value3.DisplayLargeText(value3.ID_ToanServerCuaNhanVat, 403);
							}
							if (value3.Player_Level <= World.CapKinhNghiemTuyChinh)
							{
								num12 *= World.HeSoKinhNghiemTheoCapTuyChinh;
							}
							else if (value3.Player_Level <= 35)
							{
								num12 *= World.HeSoKinhNghiemChoCapDuoi35;
							}
							else if (value3.Player_Level <= 60)
							{
								num12 *= World.HeSoKinhNghiemChoCapDuoi60;
							}
							else if (value3.Player_Level <= 80)
							{
								num12 *= World.HeSoKinhNghiemChoCapDuoi80;
							}
							else if (value3.Player_Level <= 100)
							{
								num12 *= World.HeSoKinhNghiemChoCapDuoi100;
							}
							else if (value3.Player_Level <= 115)
							{
								num12 *= World.HeSoKinhNghiemChoCapDuoi101;
							}
							else if (value3.Player_Level <= 120)
							{
								num12 *= World.HeSoKinhNghiemChoCapDuoi102;
							}
							else if (value3.Player_Level <= 130)
							{
								num12 *= World.HeSoKinhNghiemChoCapDuoi103;
							}
							else if (value3.Player_Level <= 140)
							{
								num12 *= World.HeSoKinhNghiemChoCapDuoi104;
							}
							else if (value3.Player_Level <= 150)
							{
								num12 *= World.HeSoKinhNghiemChoCapDuoi105;
							}
							else if (value3.Player_Level <= 160)
							{
								num12 *= World.HeSoKinhNghiemChoCapDuoi106;
							}
							if (value3.FLD_SPxEADEx_LEVEL == 1)
							{
								num12 *= World.TangPhanTramKinhNghiemTuCap1GioiThieu;
							}
							else if (value3.FLD_SPxEADEx_LEVEL == 2)
							{
								num12 *= World.TangPhanTramKinhNghiemTuCap2GioiThieu;
							}
							else if (value3.FLD_SPxEADEx_LEVEL == 3)
							{
								num12 *= World.TangPhanTramKinhNghiemTuCap3GioiThieu;
							}
							if (value3.FLD_VIP == 1)
							{
								num12 *= World.PhanTramTangKinhNghiemDanhChoVIP;
								num14 *= World.PhanTramTangVangDanhChoVIP;
								num13 *= World.PhanTramTangKyNangDanhChoVIP;
							}
							if (value3.Id_BangHoi != 0)
							{
								if (value3.LevelBangHoi == 4)
								{
									num12 *= World.TangTiLeKhiBangPhaiCap4;
								}
								else if (value3.LevelBangHoi == 5)
								{
									num12 *= World.TangTiLeKhiBangPhaiCap5;
								}
								else if (value3.LevelBangHoi == 6)
								{
									num12 *= World.TangTiLeKhiBangPhaiCap6;
								}
								else if (value3.LevelBangHoi == 7)
								{
									num12 *= World.TangTiLeKhiBangPhaiCap7;
								}
							}
							if (value3.DaiPhuHoiMau_Them_PhanTramKinhNghiem > 0.0)
							{
								num12 *= 1.0 + value3.DaiPhuHoiMau_Them_PhanTramKinhNghiem;
							}
							if (value3.查询天关地图(value3.NhanVatToaDo_BanDo))
							{
								num12 *= 1.0 + value3.得到天关福利加成(0, value3.NhanVatToaDo_BanDo);
							}
							if (value3.人物灵兽 != null && value3.Config.PetExperiencexate > 0 && !value3.人物灵兽.死亡 && value3.人物灵兽.FLD_LEVEL < 100)
							{
								double num21 = (double)value3.Config.PetExperiencexate * 0.01;
								int num22 = (int)(num12 * num21 * (1.0 + value3.人物灵兽.FLD_灵兽_获得经验增加百分比));
								if (num22 <= 0 || num22 > 2000000000)
								{
									num22 = 0;
								}
								value3.人物灵兽.FLD_EXP += num22;
								value3.人物灵兽.CalculateBaseStats();
								value3.UpdatePetExperienceAndTraining();
								double num23 = num12 * (1.0 - num21);
								if (num23 <= 0.0 || num23 > 2000000000.0)
								{
									num23 = 0.0;
								}
								if (value3.Player_Level < World.GioiHanCapDoToiDa && num < World.ChenhLechKinhNghiemKhiNhanVatVuotCapQuai && num2 < World.ChenhLechKinhNghiemKhiQuaiVuotCapNhanVat)
								{
									value3.KinhNghiemNhanVat += (long)num23;
									value3.SendSpiritOrbPacket(3, (int)num23);
								}
							}
							else
							{
								if (num12 <= 0.0 || num12 > 2000000000.0)
								{
									num12 = 0.0;
								}
								if (value3.Player_Level < World.GioiHanCapDoToiDa && num < World.ChenhLechKinhNghiemKhiNhanVatVuotCapQuai && num2 < World.ChenhLechKinhNghiemKhiQuaiVuotCapNhanVat)
								{
									if (value3.KinhNghiemPhatConLai > 0)
									{
										double num24 = num12 / 2.0;
										double num25 = value3.KinhNghiemPhatConLai;
										if (num24 > num25)
										{
											num24 = num25;
										}
										num12 -= num24;
										value3.KinhNghiemPhatConLai -= (long)num24;
										if (value3.KinhNghiemPhatConLai < 0)
										{
											value3.KinhNghiemPhatConLai = 0L;
										}
									}
									value3.KinhNghiemNhanVat += (long)num12;
									value3.SendSpiritOrbPacket(3, (int)num12);
								}
							}
							value3.Player_ExpErience += (int)num13;
								value3.AscensionTrainingGained += (int)num11;
							if (World.CoBatVuongLongKhong == 1)
							{
								if (value3.NhanVatToaDo_BanDo >= 23001 && value3.NhanVatToaDo_BanDo <= 24000)
								{
									World.王龙的金币 += (uint)(num14 * World.TyLeVangCuuTuyen);
								}
								else
								{
									value3.Player_Money += (uint)num14;
					value3.SendMoneyPrompt((uint)num14);
									value3.UpdateMoneyAndWeight();
								}
							}
							else
							{
								value3.Player_Money += (uint)num14;
				value3.SendMoneyPrompt((uint)num14);
								value3.UpdateMoneyAndWeight();
							}
							value3.CalculateCharacterBaseData3();
							value3.UpdateExperienceAndTraining();
							value3.UpdateMoneyAndWeight();
						}
						return;
					}
				}
				double num26 = experience * (double)damageAmount / (double)Max_xxjh_HP;
				double num27 = training * (double)damageAmount / (double)Max_xxjh_HP;
				double num28 = money * (double)damageAmount / (double)Max_xxjh_HP;
				double num29 = ascensionTraining * (double)damageAmount / (double)Max_xxjh_HP;
				double fLD_人物_总加experience = player.FLD_NhanVat_TongKinhNghiem;
				double fLD_人物_总加money = player.FLD_NhanVat_TongGold;
				double fLD_人物_总加training2 = player.FLD_NhanVat_TongKyNang;
				double num30 = 1.0 - player.LS_Giam_PhanTram_KinhNghiem;
				double num31 = 1.0 - player.LS_Giam_PhanTram_Gold;
				double num32 = 1.0 - player.LS_Giam_PhanTram_KyNang;
				if (fLD_人物_总加experience > 0.0)
				{
					num26 *= fLD_人物_总加experience;
				}
				if (fLD_人物_总加money > 0.0)
				{
					num28 *= fLD_人物_总加money;
				}
				if (fLD_人物_总加training2 > 0.0)
				{
					num27 *= fLD_人物_总加training2;
				}
				if (num30 < 1.0)
				{
					num26 *= num30;
				}
				if (num31 < 1.0)
				{
					num28 *= num31;
				}
				if (num32 < 1.0)
				{
					num27 *= num32;
				}
				if (player.MidSoulDestiny != 0 && (double)xNG.Next(1, 100) <= (double)player.MidSoulDestiny)
				{
					num26 *= 2.0;
					player.DisplayLargeText(player.ID_ToanServerCuaNhanVat, 403);
				}
				if (player.Player_Level <= World.CapKinhNghiemTuyChinh)
				{
					num26 *= World.HeSoKinhNghiemTheoCapTuyChinh;
				}
				else if (player.Player_Level <= 35)
				{
					num26 *= World.HeSoKinhNghiemChoCapDuoi35;
				}
				else if (player.Player_Level <= 60)
				{
					num26 *= World.HeSoKinhNghiemChoCapDuoi60;
				}
				else if (player.Player_Level <= 80)
				{
					num26 *= World.HeSoKinhNghiemChoCapDuoi80;
				}
				else if (player.Player_Level <= 100)
				{
					num26 *= World.HeSoKinhNghiemChoCapDuoi100;
				}
				else if (player.Player_Level <= 115)
				{
					num26 *= World.HeSoKinhNghiemChoCapDuoi101;
				}
				else if (player.Player_Level <= 120)
				{
					num26 *= World.HeSoKinhNghiemChoCapDuoi102;
				}
				else if (player.Player_Level <= 130)
				{
					num26 *= World.HeSoKinhNghiemChoCapDuoi103;
				}
				else if (player.Player_Level <= 140)
				{
					num26 *= World.HeSoKinhNghiemChoCapDuoi104;
				}
				else if (player.Player_Level <= 150)
				{
					num26 *= World.HeSoKinhNghiemChoCapDuoi105;
				}
				else if (player.Player_Level <= 160)
				{
					num26 *= World.HeSoKinhNghiemChoCapDuoi106;
				}
				if (player.FLD_SPxEADEx_LEVEL == 1)
				{
					num26 *= World.TangPhanTramKinhNghiemTuCap1GioiThieu;
				}
				else if (player.FLD_SPxEADEx_LEVEL == 2)
				{
					num26 *= World.TangPhanTramKinhNghiemTuCap2GioiThieu;
				}
				else if (player.FLD_SPxEADEx_LEVEL == 3)
				{
					num26 *= World.TangPhanTramKinhNghiemTuCap1GioiThieu;
				}
				if (player.查询天关地图(player.NhanVatToaDo_BanDo))
				{
					num26 *= 1.0 + player.得到天关福利加成(0, player.NhanVatToaDo_BanDo);
				}
				if (player.FLD_VIP == 1)
				{
					num26 *= World.PhanTramTangKinhNghiemDanhChoVIP;
					num28 *= World.PhanTramTangVangDanhChoVIP;
					num27 *= World.PhanTramTangKyNangDanhChoVIP;
				}
				if (player.Id_BangHoi != 0)
				{
					if (player.LevelBangHoi == 4)
					{
						num26 *= World.TangTiLeKhiBangPhaiCap4;
					}
					else if (player.LevelBangHoi == 5)
					{
						num26 *= World.TangTiLeKhiBangPhaiCap5;
					}
					else if (player.LevelBangHoi == 6)
					{
						num26 *= World.TangTiLeKhiBangPhaiCap6;
					}
					else if (player.LevelBangHoi == 7)
					{
						num26 *= World.TangTiLeKhiBangPhaiCap7;
					}
				}
				if (player.人物灵兽 != null && player.Config.PetExperiencexate > 0 && !player.人物灵兽.死亡 && player.人物灵兽.FLD_LEVEL < 100)
				{
					double num33 = (double)player.Config.PetExperiencexate * 0.01;
					int num34 = (int)(num26 * num33 * (1.0 + player.人物灵兽.FLD_灵兽_获得经验增加百分比));
					if (num34 <= 0 || num34 > 2000000000)
					{
						num34 = 0;
					}
					player.人物灵兽.FLD_EXP += num34;
					player.人物灵兽.CalculateBaseStats();
					player.UpdatePetExperienceAndTraining();
					double num35 = num26 * (1.0 - num33);
					if (num35 <= 0.0 || num35 > 2000000000000.0)
					{
						num35 = 0.0;
					}
					if (player.Player_Level < World.GioiHanCapDoToiDa && num < World.ChenhLechKinhNghiemKhiNhanVatVuotCapQuai && num2 < World.ChenhLechKinhNghiemKhiQuaiVuotCapNhanVat)
					{
						player.KinhNghiemNhanVat += (long)num35;
						player.SendSpiritOrbPacket(3, (int)num35);
					}
				}
				else
				{
					double num36 = num26;
					if (num36 <= 0.0 || num36 > 2000000000000.0)
					{
						num36 = 0.0;
					}
					if (player.Player_Level < World.GioiHanCapDoToiDa && num < World.ChenhLechKinhNghiemKhiNhanVatVuotCapQuai && num2 < World.ChenhLechKinhNghiemKhiQuaiVuotCapNhanVat)
					{
						if (player.KinhNghiemPhatConLai > 0)
						{
							double num37 = num36 / 2.0;
							double num38 = player.KinhNghiemPhatConLai;
							if (num37 > num38)
							{
								num37 = num38;
							}
							num36 -= num37;
							player.KinhNghiemPhatConLai -= (long)num37;
							if (player.KinhNghiemPhatConLai < 0)
							{
								player.KinhNghiemPhatConLai = 0L;
							}
						}
						player.KinhNghiemNhanVat += (long)num36;
						player.SendSpiritOrbPacket(3, (int)num36);
					}
				}
				player.Player_ExpErience += (int)num27;
				player.AscensionTrainingGained += (int)num29;
				if (World.CoBatVuongLongKhong == 1)
				{
					if (player.NhanVatToaDo_BanDo >= 23001 && player.NhanVatToaDo_BanDo <= 24000)
					{
						World.王龙的金币 += (uint)(num28 * World.TyLeVangCuuTuyen);
					}
					else
					{
						player.Player_Money += (uint)num28;
						player.SendMoneyPrompt((uint)num28);
						player.UpdateMoneyAndWeight();
					}
				}
				else
				{
					player.Player_Money += (uint)num28;
					player.SendMoneyPrompt((uint)num28);
					player.UpdateMoneyAndWeight();
				}
				player.CalculateCharacterBaseData3();
				player.UpdateExperienceAndTraining();
				player.UpdateMoneyAndWeight();
			}
		}
		catch (Exception ex)
		{
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(1, "分配experiencetraining游戏币出错:" + ex.Message + "/" + ex.StackTrace);
			}
		}
	}

	// Nghiệp vụ: tính tỷ lệ giảm sát thương theo giới hạn nghề trong party.
	public static double CalculatePartyJobRestriction(组队Class 组队a)
	{
		double result = 0.0;
		if (组队a.限制职业一 >= World.SoLuongGioiHanChoNgheNghiep1)
		{
			result = World.PhanTramGiamChoNgheNghiep1;
		}
		else if (组队a.限制职业二 >= World.SoLuongGioiHanChoNgheNghiep2)
		{
			result = World.PhanTramGiamChoNgheNghiep2;
		}
		return result;
	}

	// Gửi dữ liệu phản sát thương đàn cầm tới client mục tiêu.
	// Nghiệp vụ: phát sát thương phản hồi của hiệu ứng Tần tới người chơi.
	// Nghiệp vụ: phát sát thương phản hồi của hiệu ứng Tần tới mục tiêu.
	public void BroadcastQinReflectDamage(int damage, int playerId)
	{
		byte[] array = Converter.hexStringToByte("AA551B00A42789000C002C0100000F0000000100000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_INDEX), 0, array, 4, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(playerId), 0, array, 10, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(damage), 0, array, 18, 2);
		BroadcastNpcData(array, array.Length);
	}

	// Nghiệp vụ: tạo dữ liệu vật phẩm rơi và trả về packet/item record tương ứng.
	public byte[] DropItem(DropClass drop, Players yxqname, int num2)
	{
		byte[] result;
		try
		{
			long dBItmeId = xxjhClass.GetDBItmeId();
			byte[] array = new byte[World.数据库单个物品大小];
			byte[] bytes = BitConverter.GetBytes(dBItmeId);
			byte[] array2 = new byte[20];
			if (!World.Itme.TryGetValue(drop.FLD_PID, out var value))
			{
				result = null;
			}
			else if (value.FLD_QUESTITEM != 1)
			{
				try
				{
					if (World.Droplog)
					{
						object[] array3 = new object[13]
						{
							"物品掉落--物品名:", drop.FLD_NAME, " 属性1[", drop.FLD_MAGIC0, "]属性2[", drop.FLD_MAGIC1, "]属性3[", drop.FLD_MAGIC2, "]属性4[", drop.FLD_MAGIC3,
							"]属性5[", drop.FLD_MAGIC4, "]"
						};
						Form1.WriteLine(4, string.Concat(array3));
					}
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_MAGIC0), 0, array2, 0, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_MAGIC1), 0, array2, 4, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_MAGIC2), 0, array2, 8, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_MAGIC3), 0, array2, 12, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_MAGIC4), 0, array2, 16, 4);
					Buffer.BlockCopy(bytes, 0, array, 0, 4);
					Buffer.BlockCopy(array2, 0, array, 16, 20);
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_PID), 0, array, 8, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 12, 4);
					if (value.FLD_NJ > 0 && (value.FLD_xESIDE2 == 1 || value.FLD_xESIDE2 == 2 || value.FLD_xESIDE2 == 5 || value.FLD_xESIDE2 == 4 || value.FLD_xESIDE2 == 6))
					{
						Buffer.BlockCopy(BitConverter.GetBytes(1000), 0, array, 60, 2);
					}
				}
				catch (Exception ex)
				{
					Exception ex2 = ex;
					object[] array4 = new object[6] { "掉出物品1 出错 ", FLD_PID, "|", Name, " ", ex2.Message };
					Form1.WriteLine(1, string.Concat(array4));
					result = null;
					return result;
				}
				LoaiVatPhamTrenMatDat 地面物品类2;
				LoaiVatPhamTrenMatDat value2;
				try
				{
					if (FLD_BOSS == 0)
					{
						地面物品类2 = new LoaiVatPhamTrenMatDat(array, xxjh_X, xxjh_Y, xxjh_Z, xxjh_Map, yxqname, 0, FLD_PID, drop.DropNoticeEnabled, Name, drop.FLD_NAME, FLD_BOSS);
					}
					else
					{
						double num3 = xxjh_X;
						double num4 = xxjh_Y;
						switch (num2)
						{
						case 0:
							num3 = xxjh_X + (float)xNG.Next(-5, 5);
							num4 = xxjh_Y + (float)xNG.Next(5, -5);
							break;
						case 1:
							num3 = xxjh_X + (float)xNG.Next(-8, 8);
							num4 = xxjh_Y - (float)xNG.Next(8, -8);
							break;
						case 2:
							num3 = xxjh_X - (float)xNG.Next(-11, 11);
							num4 = xxjh_Y - (float)xNG.Next(11, -11);
							break;
						case 3:
							num3 = xxjh_X - (float)xNG.Next(-14, 14);
							num4 = xxjh_Y + (float)xNG.Next(14, -14);
							break;
						case 4:
							num3 = xxjh_X + (float)xNG.Next(-17, 17);
							num4 = xxjh_Y + (float)xNG.Next(17, -17);
							break;
						case 5:
							num3 = xxjh_X + (float)xNG.Next(-20, 20);
							num4 = xxjh_Y - (float)xNG.Next(20, -20);
							break;
						case 6:
							num3 = xxjh_X - (float)xNG.Next(-23, 23);
							num4 = xxjh_Y - (float)xNG.Next(23, -23);
							break;
						case 7:
							num3 = xxjh_X - (float)xNG.Next(-26, 26);
							num4 = xxjh_Y + (float)xNG.Next(26, -26);
							break;
						case 8:
							num3 = xxjh_X + (float)xNG.Next(-29, 29);
							num4 = xxjh_Y + (float)xNG.Next(29, -29);
							break;
						case 9:
							num3 = xxjh_X + (float)xNG.Next(-32, 32);
							num4 = xxjh_Y - (float)xNG.Next(32, -32);
							break;
						case 10:
							num3 = xxjh_X - (float)xNG.Next(-35, 35);
							num4 = xxjh_Y - (float)xNG.Next(35, -35);
							break;
						case 11:
							num3 = xxjh_X - (float)xNG.Next(-38, 38);
							num4 = xxjh_Y + (float)xNG.Next(38, -38);
							break;
						case 12:
							num3 = xxjh_X - (float)xNG.Next(-35, 35);
							num4 = xxjh_Y - (float)xNG.Next(35, -35);
							break;
						case 13:
							num3 = xxjh_X + (float)xNG.Next(-32, 32);
							num4 = xxjh_Y - (float)xNG.Next(32, -32);
							break;
						case 14:
							num3 = xxjh_X + (float)xNG.Next(-29, 29);
							num4 = xxjh_Y + (float)xNG.Next(29, -29);
							break;
						case 15:
							num3 = xxjh_X - (float)xNG.Next(-26, 26);
							num4 = xxjh_Y + (float)xNG.Next(26, -26);
							break;
						case 16:
							num3 = xxjh_X - (float)xNG.Next(-23, 23);
							num4 = xxjh_Y - (float)xNG.Next(23, -23);
							break;
						case 17:
							num3 = xxjh_X + (float)xNG.Next(-20, 20);
							num4 = xxjh_Y - (float)xNG.Next(20, -20);
							break;
						case 18:
							num3 = xxjh_X + (float)xNG.Next(-17, 17);
							num4 = xxjh_Y + (float)xNG.Next(17, -17);
							break;
						case 19:
							num3 = xxjh_X - (float)xNG.Next(-14, 14);
							num4 = xxjh_Y - (float)xNG.Next(14, -14);
							break;
						case 20:
							num3 = xxjh_X - (float)xNG.Next(-11, 11);
							num4 = xxjh_Y - (float)xNG.Next(11, -11);
							break;
						case 21:
							num3 = xxjh_X + (float)xNG.Next(-8, 8);
							num4 = xxjh_Y - (float)xNG.Next(8, -8);
							break;
						case 22:
							num3 = xxjh_X - (float)xNG.Next(-10, 10);
							num4 = xxjh_Y + (float)xNG.Next(-10, 10);
							break;
						}
						地面物品类2 = new LoaiVatPhamTrenMatDat(array, (float)num3, (float)num4, xxjh_Z, xxjh_Map, yxqname, 0, FLD_PID, drop.DropNoticeEnabled, Name, drop.FLD_NAME, FLD_BOSS);
					}
					if (地面物品类2 == null)
					{
						object[] array5 = new object[4] { "掉出物品2 出错 ", FLD_PID, "|", Name };
						Form1.WriteLine(1, string.Concat(array5));
						result = null;
						return result;
					}
					if (!World.ItmeTeM.TryGetValue(dBItmeId, out value2))
					{
						World.ItmeTeM.TryAdd(dBItmeId, 地面物品类2);
					}
				}
				catch (Exception ex3)
				{
					object[] array6 = new object[6] { "掉出物品3 出错 ", FLD_PID, "|", Name, " ", ex3.Message };
					Form1.WriteLine(1, string.Concat(array6));
					result = null;
					return result;
				}
				try
				{
					if (World.ItmeTeM.TryGetValue(dBItmeId, out value2))
					{
						地面物品类2.SendGroundItemSpawnPacket();
					}
					result = array;
				}
				catch (Exception ex4)
				{
					object[] array7 = new object[6] { "掉出物品4 出错 ", FLD_PID, "|", Name, " ", ex4.Message };
					Form1.WriteLine(1, string.Concat(array7));
					result = null;
				}
			}
			else
			{
				if (yxqname != null)
				{
					int num5 = yxqname.GetInventoryEmptySlot(yxqname);
					if (num5 != -1)
					{
						yxqname.AddItem(bytes, BitConverter.GetBytes(drop.FLD_PID), num5, BitConverter.GetBytes(1), new byte[60]);
					}
				}
				result = null;
			}
		}
		catch (Exception ex5)
		{
			Exception ex6 = ex5;
			object[] array8 = new object[6] { "掉出物品5 出错 ", FLD_PID, "|", Name, " ", ex6.Message };
			Form1.WriteLine(1, string.Concat(array8));
			result = null;
		}
		finally
		{
			drop.FLD_PID = drop.FLD_PIDNew;
			drop.FLD_MAGIC0 = drop.FLD_MAGICNew0;
			drop.FLD_MAGIC1 = drop.FLD_MAGICNew1;
			drop.FLD_MAGIC2 = drop.FLD_MAGICNew2;
			drop.FLD_MAGIC3 = drop.FLD_MAGICNew3;
			drop.FLD_MAGIC4 = drop.FLD_MAGICNew4;
		}
		return result;
	}

	// wrapper tương thích cho caller legacy tính giới hạn nghề party.
	public static double 队伍限制职业(组队Class 组队a) => CalculatePartyJobRestriction(组队a);

	// wrapper tương thích cho caller legacy xử lý vật phẩm rơi.
	public byte[] 掉出物品(DropClass drop, Players yxqname, int num2) => DropItem(drop, yxqname, num2);

	// Khởi tạo vật phẩm rơi quanh NPC cho nhân vật nhận biết.
	// Nghiệp vụ: tạo và đồng bộ vật phẩm rơi sau khi NPC tử vong.
	// Nghiệp vụ: tạo và đồng bộ vật phẩm rơi sau khi NPC tử vong.
	public void SpawnDroppedItems(Players yxqname)
	{
		try
		{
			if (xxjh_Map == 41001)
			{
				yxqname = null;
			}
			if (yxqname == null)
			{
				return;
			}
			switch (FLD_BOSS)
			{
			case 0:
			{
				int num = yxqname.Player_Level - Level;
				int num2 = Level - yxqname.Player_Level;
				if (num < World.ChenhLechPhanThuongKhiNhanVatVuotCapQuai && num2 < World.ChenhLechPhanThuongKhiQuaiVuotCapNhanVat)
				{
					ProcessNormalMonsterDrop(yxqname);
				}
				break;
			}
			case 1:
				if (World.allConnectedChars.TryGetValue(BossPlayerWid, out yxqname) && IsPlayerWithinRange(1000, yxqname))
				{
					ProcessBossMonsterDrop(yxqname);
				}
				break;
			case 2:
				if (IsPlayerWithinRange(1000, yxqname))
				{
					ProcessEliteMonsterDrop(yxqname);
				}
				break;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "暴物品出错：" + ex);
		}
	}

	// Xử lý bảng drop của quái tinh anh.
	// Nghiệp vụ: xử lý bảng drop riêng của quái vật tinh anh.
	public void ProcessEliteMonsterDrop(Players yxqname)
	{
		try
		{
			if (xxjh_Exp <= 0)
			{
				return;
			}
			if (DropClass.高手必掉(xxjh_Map, FLD_PID))
			{
				ProcessElitePlayerDrop(yxqname);
			}
			int num = xNG.Next(1, 8000);
			int num2 = World.TyLexoiDo + 坐标Class.GetMapDropRateBonus(yxqname.NhanVatToaDo_BanDo) + yxqname.NhanVatTyLeChiMang;
			if (World.开启全服经验 != null)
			{
				num2 *= World.HeSoTiLexotVatPhamKhiThuongGapDoi;
			}
			if (yxqname.PartyId != 0 && World.W组队.TryGetValue(yxqname.PartyId, out var value))
			{
				num2 += (int)((double)num2 * World.获得队伍暴率加成(value));
			}
			if (yxqname != null)
			{
				if (yxqname.FLD_NhanVat_Them_PhanTramXacSuatxoiVatPham > 0.0)
				{
					num2 += (int)((double)num2 * yxqname.FLD_NhanVat_Them_PhanTramXacSuatxoiVatPham);
				}
				if (yxqname.查询天关地图(yxqname.NhanVatToaDo_BanDo))
				{
					num2 += (int)yxqname.得到天关福利加成(1, yxqname.NhanVatToaDo_BanDo);
				}
				if (yxqname.DaiPhuHoiMau_Them_TyLeChiMang > 0)
				{
					num2 += yxqname.DaiPhuHoiMau_Them_TyLeChiMang;
				}
				if (yxqname.FLD_VIP == 1)
				{
					num2 *= World.TangTiLexoiDoDanhChoVIP;
				}
				if (yxqname.FLD_SPxEADEx_LEVEL == 1)
				{
					num2 += 20;
				}
				else if (yxqname.FLD_SPxEADEx_LEVEL == 2)
				{
					num2 += 30;
				}
				else if (yxqname.FLD_SPxEADEx_LEVEL == 3)
				{
					num2 += 50;
				}
				if (yxqname.LS_Giam_PhanTram_TyLeChiMang != 0.0)
				{
					num2 = (int)((double)num2 * (1.0 - yxqname.LS_Giam_PhanTram_TyLeChiMang));
				}
			}
			if (num > num2)
			{
				return;
			}
			List<DropClass> gSDrop = DropClass.GetGSDrop(yxqname, Level, xxjh_Map, FLD_PID, num);
			if (gSDrop == null)
			{
				return;
			}
			foreach (DropClass item in gSDrop)
			{
				if (item == null)
				{
					continue;
				}
				int num3 = xNG.Next(item.FLD_SUNX, item.FLD_SUND);
				ItmeClass itmeClass = World.Itme[item.FLD_PID];
				switch (item.FLD_PID)
				{
				case 800000001:
				case 800000002:
				case 800000023:
				case 800000024:
				case 800000025:
				case 800000026:
				case 800000028:
				case 800000030:
				case 800000031:
				case 800000032:
				case 800000033:
				case 800000061:
				case 800000062:
				case 800000071:
					if (item.FLD_MAGIC0 == 10)
					{
						switch (itmeClass.FLD_xESIDE2)
						{
						case 1:
						case 2:
						case 4:
						case 5:
						case 7:
						case 8:
						case 10:
							item.FLD_MAGIC0 = 0;
							item.FLD_MAGIC1 = num3;
							item.FLD_MAGIC2 = num3;
							item.FLD_MAGIC3 = num3;
							item.FLD_MAGIC4 = num3;
							break;
						case 6:
							item.FLD_MAGIC0 = 0;
							item.FLD_MAGIC1 = num3;
							item.FLD_MAGIC2 = num3;
							item.FLD_MAGIC3 = 0;
							item.FLD_MAGIC4 = 0;
							break;
						default:
							item.FLD_MAGIC0 = num3;
							break;
						}
					}
					else if (item.FLD_MAGIC0 == 0)
					{
						item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
					}
					break;
				case 800000046:
					if (item.FLD_MAGIC0 == 0)
					{
						item.FLD_MAGIC0 = xNG.Next(10, 22);
					}
					break;
				case 800000047:
					if (item.FLD_MAGIC0 == 0)
					{
						item.FLD_MAGIC0 = xNG.Next(23, 51);
					}
					break;
				case 1000000321:
					item.FLD_MAGIC0 = xNG.Next(1001, 2999);
					item.FLD_MAGIC1 = xNG.Next(10, 50);
					break;
				case 1000000323:
					item.FLD_MAGIC0 = xNG.Next(1001, 2999);
					item.FLD_MAGIC1 = xNG.Next(100, 150);
					break;
				case 1000000325:
					item.FLD_MAGIC0 = xNG.Next(1001, 2999);
					item.FLD_MAGIC1 = xNG.Next(400, 699);
					break;
				case 1000000327:
					item.FLD_MAGIC0 = xNG.Next(1001, 2999);
					item.FLD_MAGIC1 = xNG.Next(2000, 2499);
					break;
				default:
					if (item.FLD_MAGIC0 == 10)
					{
						switch (itmeClass.FLD_xESIDE2)
						{
						case 1:
						case 2:
						case 4:
						case 5:
						case 7:
						case 8:
						case 10:
							item.FLD_MAGIC0 = 0;
							item.FLD_MAGIC1 = num3;
							item.FLD_MAGIC2 = num3;
							item.FLD_MAGIC3 = num3;
							item.FLD_MAGIC4 = num3;
							break;
						case 6:
							item.FLD_MAGIC0 = 0;
							item.FLD_MAGIC1 = num3;
							item.FLD_MAGIC2 = num3;
							item.FLD_MAGIC3 = 0;
							item.FLD_MAGIC4 = 0;
							break;
						default:
							item.FLD_MAGIC0 = num3;
							break;
						}
					}
					else if (item.FLD_MAGIC0 == 0)
					{
						item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
					}
					break;
				}
				switch (item.FLD_PID)
				{
				case 300204007:
				case 300204008:
				case 300204009:
				case 300204010:
				case 300204026:
				case 300204027:
				case 300204033:
				case 300204034:
				case 300204037:
				case 300204038:
					暴物品到背包(yxqname, item);
					break;
				default:
					DropItem(item, yxqname, xNG.Next(0, 22));
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "暴物品   出错：" + ex);
		}
	}

	// Xử lý drop đặc biệt dành cho nhân vật hạ quái tinh anh.
	// Nghiệp vụ: xử lý drop tinh anh gắn với người chơi tham gia.
	public void ProcessElitePlayerDrop(Players yxqname)
	{
		try
		{
			DropClass dropClass = DropClass.获得高手怪持有物品(xxjh_Map, FLD_PID);
			if (dropClass != null)
			{
				DropItem(dropClass, yxqname, 0);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(0, "BossPlayerDrop error " + ex);
		}
	}

	// Nghiệp vụ: xử lý vật phẩm rơi từ boss cho người chơi.
	public void BossPlayerDrop(Players yxqname)
	{
		try
		{
			DropClass dropClass = DropClass.获得BOSS持有物品(xxjh_Map, FLD_PID);
			if (dropClass != null)
			{
				DropItem(dropClass, yxqname, 0);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(0, "BossPlayerDrop error " + ex);
		}
	}

	// Nghiệp vụ: xử lý toàn bộ vật phẩm rơi khi NPC boss bị tiêu diệt.
	public void ProcessBossMonsterDrop(Players yxqname)
	{
		try
		{
			if (xxjh_Exp <= 0)
			{
				return;
			}
			if (DropClass.boss必掉(xxjh_Map, FLD_PID))
			{
				BossPlayerDrop(yxqname);
			}
			List<DropClass> bossDrop = DropClass.GetBossDrop(yxqname, Level, xxjh_Map, FLD_PID);
			if (bossDrop == null)
			{
				return;
			}
			foreach (DropClass item in bossDrop)
			{
				if (item == null)
				{
					continue;
				}
				int num = xNG.Next(item.FLD_SUNX, item.FLD_SUND);
				ItmeClass itmeClass = World.Itme[item.FLD_PID];
				switch (item.FLD_PID)
				{
				case 800000001:
				case 800000002:
				case 800000023:
				case 800000024:
				case 800000025:
				case 800000026:
				case 800000028:
				case 800000030:
				case 800000031:
				case 800000032:
				case 800000033:
				case 800000061:
				case 800000062:
				case 800000071:
					if (item.FLD_MAGIC0 == 10)
					{
						switch (itmeClass.FLD_xESIDE2)
						{
						case 1:
						case 2:
						case 4:
						case 5:
						case 7:
						case 8:
						case 10:
							item.FLD_MAGIC1 = num;
							item.FLD_MAGIC2 = num;
							item.FLD_MAGIC3 = num;
							item.FLD_MAGIC4 = num;
							break;
						case 6:
							item.FLD_MAGIC1 = num;
							item.FLD_MAGIC2 = num;
							break;
						default:
							item.FLD_MAGIC0 = num;
							break;
						}
					}
					else if (item.FLD_MAGIC0 == 0)
					{
						item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
					}
					break;
				case 800000046:
					if (item.FLD_MAGIC0 == 0)
					{
						item.FLD_MAGIC0 = xNG.Next(10, 22);
					}
					break;
				case 800000047:
					if (item.FLD_MAGIC0 == 0)
					{
						item.FLD_MAGIC0 = xNG.Next(23, 51);
					}
					break;
				case 1000000321:
					item.FLD_MAGIC0 = xNG.Next(1001, 2999);
					item.FLD_MAGIC1 = xNG.Next(10, 50);
					break;
				case 1000000323:
					item.FLD_MAGIC0 = xNG.Next(1001, 2999);
					item.FLD_MAGIC1 = xNG.Next(100, 150);
					break;
				case 1000000325:
					item.FLD_MAGIC0 = xNG.Next(1001, 2999);
					item.FLD_MAGIC1 = xNG.Next(400, 699);
					break;
				case 1000000327:
					item.FLD_MAGIC0 = xNG.Next(1001, 2999);
					item.FLD_MAGIC1 = xNG.Next(2000, 2499);
					break;
				default:
					if (item.FLD_MAGIC0 == 10)
					{
						switch (itmeClass.FLD_xESIDE2)
						{
						case 1:
						case 2:
						case 4:
						case 5:
						case 7:
						case 8:
						case 10:
							item.FLD_MAGIC0 = 0;
							item.FLD_MAGIC1 = num;
							item.FLD_MAGIC2 = num;
							item.FLD_MAGIC3 = num;
							item.FLD_MAGIC4 = num;
							break;
						case 6:
							item.FLD_MAGIC0 = 0;
							item.FLD_MAGIC1 = num;
							item.FLD_MAGIC2 = num;
							item.FLD_MAGIC3 = 0;
							item.FLD_MAGIC4 = 0;
							break;
						default:
							item.FLD_MAGIC0 = num;
							break;
						}
					}
					else if (item.FLD_MAGIC0 == 0)
					{
						item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
					}
					break;
				}
				switch (item.FLD_PID)
				{
				case 300204007:
				case 300204008:
				case 300204009:
				case 300204010:
				case 300204026:
				case 300204027:
				case 300204033:
				case 300204034:
				case 300204037:
				case 300204038:
					暴物品到背包(yxqname, item);
					break;
				default:
					DropItem(item, yxqname, 0);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "暴物品   出错：" + ex);
		}
	}

	// wrapper tương thích cho caller legacy xử lý drop của boss.
	public void BOSS怪掉落(Players yxqname) => ProcessBossMonsterDrop(yxqname);

	// Xử lý bảng drop thông thường của quái vật.
	// Nghiệp vụ: xử lý bảng drop của quái vật thông thường.
	public void ProcessNormalMonsterDrop(Players yxqname)
	{
		try
		{
			if (xxjh_Exp <= 0)
			{
				return;
			}
			int num = xNG.Next(1, 8000);
			int num2 = World.TyLexoiDo + 坐标Class.GetMapDropRateBonus(yxqname.NhanVatToaDo_BanDo) + yxqname.NhanVatTyLeChiMang;
			if (World.开启全服经验 != null)
			{
				num2 *= World.HeSoTiLexotVatPhamKhiThuongGapDoi;
			}
			if (yxqname.PartyId != 0 && World.W组队.TryGetValue(yxqname.PartyId, out var value))
			{
				num2 += (int)((double)num2 * World.获得队伍暴率加成(value));
			}
			if (yxqname != null)
			{
				if (yxqname.FLD_NhanVat_Them_PhanTramXacSuatxoiVatPham > 0.0)
				{
					num2 += (int)((double)num2 * yxqname.FLD_NhanVat_Them_PhanTramXacSuatxoiVatPham);
				}
				if (yxqname.查询天关地图(yxqname.NhanVatToaDo_BanDo))
				{
					num2 += (int)yxqname.得到天关福利加成(1, yxqname.NhanVatToaDo_BanDo);
				}
				if (yxqname.DaiPhuHoiMau_Them_TyLeChiMang > 0)
				{
					num2 += yxqname.DaiPhuHoiMau_Them_TyLeChiMang;
				}
				if (yxqname.FLD_VIP == 1)
				{
					num2 *= World.TangTiLexoiDoDanhChoVIP;
				}
				if (yxqname.FLD_SPxEADEx_LEVEL == 1)
				{
					num2 += 20;
				}
				else if (yxqname.FLD_SPxEADEx_LEVEL == 2)
				{
					num2 += 30;
				}
				else if (yxqname.FLD_SPxEADEx_LEVEL == 3)
				{
					num2 += 50;
				}
				if (yxqname.Id_BangHoi != 0)
				{
					if (yxqname.LevelBangHoi == 4)
					{
						num2 = (int)((double)num2 * 1.02);
					}
					else if (yxqname.LevelBangHoi == 5)
					{
						num2 = (int)((double)num2 * 1.05);
					}
					else if (yxqname.LevelBangHoi == 6)
					{
						num2 = (int)((double)num2 * 1.08);
					}
					else if (yxqname.LevelBangHoi == 7)
					{
						num2 = (int)((double)num2 * 1.12);
					}
				}
				if (yxqname.LS_Giam_PhanTram_TyLeChiMang != 0.0)
				{
					num2 = (int)((double)num2 * (1.0 - yxqname.LS_Giam_PhanTram_TyLeChiMang));
				}
				if (是否绝命技死亡)
				{
					num2 += (int)((double)num2 * 绝命技死亡爆率加成);
				}
			}
			if (num > num2)
			{
				return;
			}
			DropClass drop = DropClass.GetDrop(yxqname, Level, xxjh_Map, FLD_PID);
			if (drop == null)
			{
				return;
			}
			int num3 = xNG.Next(drop.FLD_SUNX, drop.FLD_SUND);
			ItmeClass itmeClass = World.Itme[drop.FLD_PID];
			switch (drop.FLD_PID)
			{
			case 800000001:
			case 800000002:
			case 800000023:
			case 800000024:
			case 800000025:
			case 800000026:
			case 800000028:
			case 800000030:
			case 800000031:
			case 800000032:
			case 800000033:
			case 800000061:
			case 800000062:
			case 800000071:
				if (drop.FLD_MAGIC0 == 10)
				{
					switch (itmeClass.FLD_xESIDE2)
					{
					case 1:
					case 2:
					case 4:
					case 5:
					case 7:
					case 8:
					case 10:
						drop.FLD_MAGIC0 = 0;
						drop.FLD_MAGIC1 = num3;
						drop.FLD_MAGIC2 = num3;
						drop.FLD_MAGIC3 = num3;
						drop.FLD_MAGIC4 = num3;
						break;
					case 6:
						drop.FLD_MAGIC0 = 0;
						drop.FLD_MAGIC1 = num3;
						drop.FLD_MAGIC2 = num3;
						drop.FLD_MAGIC3 = 0;
						drop.FLD_MAGIC4 = 0;
						break;
					default:
						drop.FLD_MAGIC0 = num3;
						break;
					}
				}
				else if (drop.FLD_MAGIC0 == 0)
				{
					drop.FLD_MAGIC0 = World.GetValue(drop.FLD_PID, 3);
				}
				break;
			case 800000046:
				if (drop.FLD_MAGIC0 == 0)
				{
					drop.FLD_MAGIC0 = xNG.Next(10, 22);
				}
				break;
			case 800000047:
				if (drop.FLD_MAGIC0 == 0)
				{
					drop.FLD_MAGIC0 = xNG.Next(23, 51);
				}
				break;
			case 1000000321:
				drop.FLD_MAGIC0 = xNG.Next(1001, 2999);
				drop.FLD_MAGIC1 = xNG.Next(10, 50);
				break;
			case 1000000323:
				drop.FLD_MAGIC0 = xNG.Next(1001, 2999);
				drop.FLD_MAGIC1 = xNG.Next(100, 150);
				break;
			case 1000000325:
				drop.FLD_MAGIC0 = xNG.Next(1001, 2999);
				drop.FLD_MAGIC1 = xNG.Next(400, 699);
				break;
			case 1000000327:
				drop.FLD_MAGIC0 = xNG.Next(1001, 2999);
				drop.FLD_MAGIC1 = xNG.Next(2000, 2499);
				break;
			default:
				if (drop.FLD_MAGIC0 == 10)
				{
					switch (itmeClass.FLD_xESIDE2)
					{
					case 1:
					case 2:
					case 4:
					case 5:
					case 7:
					case 8:
					case 10:
						drop.FLD_MAGIC0 = 0;
						drop.FLD_MAGIC1 = num3;
						drop.FLD_MAGIC2 = num3;
						drop.FLD_MAGIC3 = num3;
						drop.FLD_MAGIC4 = num3;
						break;
					case 6:
						drop.FLD_MAGIC0 = 0;
						drop.FLD_MAGIC1 = num3;
						drop.FLD_MAGIC2 = num3;
						drop.FLD_MAGIC3 = 0;
						drop.FLD_MAGIC4 = 0;
						break;
					default:
						drop.FLD_MAGIC0 = num3;
						break;
					}
				}
				break;
			}
			switch (drop.FLD_PID)
			{
			case 300204007:
			case 300204008:
			case 300204009:
			case 300204010:
			case 300204026:
			case 300204027:
			case 300204033:
			case 300204034:
			case 300204037:
			case 300204038:
				暴物品到背包(yxqname, drop);
				break;
			default:
				DropItem(drop, yxqname, 0);
				break;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "暴物品   出错：" + ex);
		}
	}

	// Đưa vật phẩm rơi trực tiếp vào túi của nhân vật nhận thưởng.
	// Nghiệp vụ: thêm vật phẩm drop vào hành trang người chơi.
	public void AddDropToPlayerInventory(Players yxqname, DropClass item)
	{
		try
		{
			if (yxqname != null)
			{
				Players players = yxqname;
				if (yxqname.PartyId != 0)
				{
					players = yxqname.组队分配(yxqname);
				}
				int num = players.GetInventoryEmptySlot(players);
				if (num != -1)
				{
					players.AddItemWithAttributes(item.FLD_PID, num, 1, item.FLD_MAGIC0, item.FLD_MAGIC1, item.FLD_MAGIC2, item.FLD_MAGIC3, item.FLD_MAGIC4, item.FLD_初级附魂, item.FLD_中级附魂, item.FLD_进化, item.FLD_绑定, 0);
				}
				else
				{
					yxqname.SendSystemMessage("背包没空位了。");
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "暴物品到背包-出错：" + ex);
		}
	}

	// Cập nhật danh sách hiệu ứng bất thường hiện tại của NPC.
	// Nghiệp vụ: cập nhật danh sách trạng thái bất thường của NPC.
	public void UpdateAbnormalStatusList()
	{
		if (异常状态 == null || 异常状态.Count == 0)
		{
			return;
		}
		Queue queue = Queue.Synchronized(new Queue());
		try
		{
			foreach (LoaiTrangThaiBatThuong value2 in 异常状态.Values)
			{
				queue.Enqueue(value2);
			}
			while (queue.Count > 0)
			{
				LoaiTrangThaiBatThuong 异常状态类2 = (LoaiTrangThaiBatThuong)queue.Dequeue();
				异常状态类2.ClearExpiredStatus();
				if (异常状态 != null)
				{
					异常状态.TryRemove(异常状态类2.FLD_PID, out var _);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "MPC异常状态列表出错![" + FLD_INDEX + "]-[" + Name + "]" + ex.Message);
		}
	}

	// Kiểm tra một NPC có nằm trong phạm vi tìm kiếm hay không.
	// Nghiệp vụ: kiểm tra NPC khác có nằm trong bán kính tìm kiếm hay không.
	public bool IsNpcWithinSearchRange(int far_, NpcClass Npc)
	{
		if (Npc.xxjh_Map != xxjh_Map)
		{
			return false;
		}
		float num = Npc.xxjh_X - xxjh_X;
		float num2 = Npc.xxjh_Y - xxjh_Y;
		return (int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) <= far_;
	}

	// Kiểm tra người chơi có nằm trong phạm vi NPC hay không.
	// Nghiệp vụ: kiểm tra người chơi có nằm trong phạm vi xử lý của NPC.
	public bool IsPlayerWithinNpcRange(int far_, Players Playe)
	{
		if (Playe.NhanVatToaDo_BanDo != xxjh_Map)
		{
			return false;
		}
		if (Playe.NhanVatToaDo_BanDo == 7101)
		{
			far_ = 1000;
		}
		float num = Playe.NhanVatToaDo_X - xxjh_X;
		float num2 = Playe.NhanVatToaDo_Y - xxjh_Y;
		return (int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) <= far_;
	}

	// Kiểm tra khoảng cách nghiệp vụ giữa NPC và người chơi.
	// Nghiệp vụ: xác nhận khoảng cách hợp lệ trước khi NPC tương tác.
	public bool IsNpcDistanceValid(int range, Players player)
	{
		if (player.NhanVatToaDo_BanDo != xxjh_Map)
		{
			return false;
		}
		if (player.NhanVatToaDo_BanDo == 7101)
		{
			range = 1000;
		}
		float num = player.NhanVatToaDo_X - xxjh_cs_X;
		float num2 = player.NhanVatToaDo_Y - xxjh_cs_Y;
		return (int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) <= range;
	}

	// Gửi trạng thái biểu tượng trên đầu NPC tới client.
	// Nghiệp vụ: phát thay đổi biểu tượng trạng thái NPC tới client.
	public void BroadcastNpcStatusIcon(int isRemoved)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "NpcClass_发送怪物头上图标");
		}
		string hex = "AA551200E9478B100C0046050000E94700000100000055AA";
		byte[] array = Converter.hexStringToByte(hex);
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_INDEX), 0, array, 14, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(isRemoved), 0, array, 18, 4);
		BroadcastNpcData(array, array.Length);
	}

	// Thu thập và lưu các người chơi đang nằm trong phạm vi NPC.
	// Nghiệp vụ: thu thập người chơi lân cận để xử lý tương tác NPC.
	public bool CollectNearbyPlayers()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "NpcClass_获取范围玩家");
		}
		try
		{
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.HP_NhanVat > 0 && IsPlayerWithinRange(World.引怪距离, value))
				{
					ClearMonsterAbsorption(value);
					if (value.DanhSachTanCongQuaiVat.Count < World.吸怪数量)
					{
						npc_Add(value);
						Play_Add(value, 0);
						return true;
					}
				}
			}
		}
		catch (Exception)
		{
			return false;
		}
		return false;
	}

	// Nghiệp vụ: phát payload NPC tới các client trong vùng.
	public void BroadcastData(byte[] data, int length)
	{
		BroadcastNpcData(data, length);
	}

	// Phát dữ liệu NPC tới các client đã được thu thập trong phạm vi.
	// Nghiệp vụ: phát dữ liệu NPC theo kênh đồng bộ vùng nhìn.
	public void BroadcastNpcData(byte[] data, int length)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "Players_发送当前范围广播数据");
		}
		try
		{
			foreach (Players value2 in playerAttackers.Values)
			{
				Players value;
				if (value2.Client != null)
				{
					if (value2.Client.xunning)
					{
						value2.Client.Send(data, length);
					}
				}
				else
				{
					value2.Client.Dispose();
					playerAttackers.TryRemove(value2.ID_ToanServerCuaNhanVat, out value);
				}
				if (!World.allConnectedChars.ContainsKey(value2.Client.WorldId))
				{
					if (value2.Client != null)
					{
						value2.Client.Dispose();
					}
					playerAttackers.TryRemove(value2.ID_ToanServerCuaNhanVat, out value);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "NPC广播数据2出错2：" + ex);
		}
	}

	// Gửi danh sách NPC của phụ bản thảo phạt đang hiển thị cho người chơi.
	// Nghiệp vụ: đồng bộ quái vật phụ bản đang hiển thị tới nhân vật.
	public static void BroadcastDisplayedDungeonMonsters(ConcurrentDictionary<int, NpcClass> NpcList, Players player)
	{
		if (NpcList == null || NpcList.Count <= 0)
		{
			return;
		}
		foreach (NpcClass value in NpcList.Values)
		{
			if (value.FLD_PID == 16555 || value.FLD_PID == 16556)
			{
				continue;
			}
			if (value.NPC死亡)
			{
				byte[] array = Converter.hexStringToByte("AA5536008E47012230008E4700000000000000000000000001000000A0400000000000004442000000000000000000000000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_INDEX), 0, array, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_INDEX), 0, array, 10, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(value.xxjh_X), 0, array, 26, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.xxjh_Y), 0, array, 34, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.怪物数字), 0, array, 46, 4);
				if (player.Client != null)
				{
					player.Client.Send(array, array.Length);
				}
			}
			else
			{
				byte[] array2 = Converter.hexStringToByte("AA5526008E47052220008E47010000000000000034C20000000000006DC300000000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_INDEX), 0, array2, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_INDEX), 0, array2, 10, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(value.xxjh_X), 0, array2, 18, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.xxjh_Y), 0, array2, 26, 4);
				if (player.Client != null)
				{
					player.Client.Send(array2, array2.Length);
				}
			}
		}
	}

	// Áp dụng hiệu ứng trạng thái của phụ bản Hỏa Long Địa Ngục.
	public void ApplyHellfireDragonDungeonEffect()
	{
		Random random = new Random(DateTime.Now.Millisecond);
		int num = random.Next(1, 400);
		xxjh_X = num - 200;
		num = random.Next(1, 400);
		xxjh_Y = num - 400;
		byte[] array = Converter.hexStringToByte("AA5536008E47012230008E4700000000000000000000000001000000A0400000000000004442000000000000000000000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_INDEX), 0, array, 4, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_INDEX), 0, array, 10, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(xxjh_X), 0, array, 26, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(xxjh_Y), 0, array, 34, 4);
		if (FLD_PID == 16607 || FLD_PID == 16557)
		{
			num = random.Next(2, 5);
			Buffer.BlockCopy(BitConverter.GetBytes(num), 0, array, 46, 4);
			怪物数字 = num;
		}
		BroadcastNpcData(array, array.Length);
		templayer.Clear();
		NPC死亡 = true;
		if (自动攻击 != null)
		{
			自动攻击.Enabled = false;
		}
		if (自动移动 != null)
		{
			自动移动.Enabled = true;
		}
		if (自动复活 != null)
		{
			自动复活.Interval = FLD_NEWTIME * 1000;
			自动复活.Enabled = true;
		}
		else
		{
			自动复活 = new System.Timers.Timer(FLD_NEWTIME * 1000);
			自动复活.Elapsed += HandleAutomaticRevivalTimer;
			自动复活.Enabled = true;
		}
	}

	// Gỡ hiệu ứng phụ bản Hỏa Long Địa Ngục theo kết quả tiêu diệt.
	// Nghiệp vụ: dọn hiệu ứng phụ bản Hỏa Long khi trạng thái kết thúc.
	public void RemoveHellfireDragonDungeonEffect(bool isPlayerKill)
	{
		NPC死亡 = false;
		byte[] array = Converter.hexStringToByte("AA5526008E47052220008E47010000000000000034C20000000000006DC300000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_INDEX), 0, array, 4, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_INDEX), 0, array, 10, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(xxjh_X), 0, array, 18, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(xxjh_Y), 0, array, 26, 4);
		BroadcastNpcData(array, array.Length);
		if (自动复活 != null)
		{
			自动复活.Enabled = false;
			自动复活.Close();
			自动复活.Dispose();
			自动复活 = null;
		}
		if (!isPlayerKill)
		{
			讨伐副本怪物秒人();
		}
	}

	// Xử lý cơ chế NPC phụ bản thảo phạt hạ gục người chơi tức thời.
	public void ExecuteDungeonInstantKill()
	{
		switch (FLD_PID)
		{
		case 16557:
		{
			List<Players> list = new List<Players>();
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 43001 && World.是否讨伐副本危险区域(value) && !value.PlayerDeath && value.DungeonReviveRemainingCount > 0)
				{
					list.Add(value);
				}
			}
			if (list.Count <= 0)
			{
				break;
			}
			for (int i = 0; i < 怪物数字; i++)
			{
				Random random = new Random(DateTime.Now.Millisecond);
				int index = random.Next(0, list.Count - 1);
				Players players = list[index];
				players.HP_NhanVat = 0;
				players.HandleCharacterDeath(FLD_INDEX);
				PlayCw = null;
				Play_null();
				players.UpdateHealthManaSp();
				list.Remove(players);
				if (list.Count == 0)
				{
					break;
				}
			}
			break;
		}
		case 16600:
		{
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (!IsPlayerWithinRange(100, value2) && World.是否讨伐副本危险区域(value2) && value2.DungeonReviveRemainingCount > 0)
				{
					value2.HP_NhanVat = 0;
					value2.HandleCharacterDeath(FLD_INDEX);
					PlayCw = null;
					Play_null();
					value2.UpdateHealthManaSp();
				}
			}
			break;
		}
		case 16602:
		{
			foreach (Players value3 in World.allConnectedChars.Values)
			{
				if (IsPlayerWithinRange(100, value3) && value3.DungeonReviveRemainingCount > 0)
				{
					value3.HP_NhanVat = 0;
					value3.HandleCharacterDeath(FLD_INDEX);
					PlayCw = null;
					Play_null();
					value3.UpdateHealthManaSp();
				}
			}
			break;
		}
		case 16604:
		{
			foreach (Players value4 in World.allConnectedChars.Values)
			{
				if (IsPlayerWithinRange(80, value4) && value4.DungeonReviveRemainingCount > 0)
				{
					value4.HP_NhanVat = 0;
					value4.HandleCharacterDeath(FLD_INDEX);
					PlayCw = null;
					Play_null();
					value4.UpdateHealthManaSp();
				}
			}
			break;
		}
		case 16607:
			if (NPC死亡)
			{
				break;
			}
			{
				foreach (Players value5 in World.allConnectedChars.Values)
				{
					if (World.是否讨伐副本危险区域(value5) && !value5.PlayerDeath && value5.DungeonReviveRemainingCount > 0)
					{
						value5.HP_NhanVat = 0;
						value5.HandleCharacterDeath(FLD_INDEX);
						PlayCw = null;
						Play_null();
						value5.UpdateHealthManaSp();
					}
				}
				break;
			}
		}
	}

	// Phát dữ liệu hồi sinh của nhiều NPC tới người chơi trong phạm vi.
	public static void BroadcastNpcReviveData(ConcurrentDictionary<int, NpcClass> NpcList, Players Playe)
	{
		if (NpcList == null || NpcList.Count <= 0)
		{
			return;
		}
		foreach (NpcClass value in NpcList.Values)
		{
			using 发包类 发包类 = new 发包类();
			发包类.Write4(1);
			发包类.Write4(value.FLD_INDEX);
			发包类.Write4(value.FLD_INDEX);
			发包类.Write2(value.FLD_PID);
			发包类.Write2(1);
			发包类.Write4(value.xxjh_HP);
			发包类.Write4(value.Max_xxjh_HP);
			发包类.Write(value.xxjh_X);
			发包类.Write(value.xxjh_Z);
			发包类.Write(value.xxjh_Y);
			发包类.Write(4f);
			发包类.Write(value.FLD_FACE1);
			发包类.Write(value.FLD_FACE2);
			发包类.Write(value.xxjh_X);
			发包类.Write(value.xxjh_Z);
			发包类.Write(value.xxjh_Y);
			发包类.Write4(0);
			发包类.Write4(128369664);
			发包类.Write4(0);
			发包类.Write4(215040);
			发包类.Write4(0);
			发包类.Write4(786432);
			发包类.Write4(uint.MaxValue);
			if (Playe.Client != null)
			{
			Playe.Client.SendPacket(发包类, 31488, value.FLD_INDEX);
			}
		}
	}

	// wrapper tương thích: gửi HP hiện tại của NPC tới các nhân vật trong vùng.
	public void 发送怪物当前血量() => BroadcastCurrentHealth();
	// wrapper tương thích: broadcast dữ liệu sát thương kỹ năng Diêm Vương Bạo.
	public void 发送阎王爆攻击数据(int healthAmount, int attackIndex) => BroadcastYanwangBurstAttack(healthAmount, attackIndex);
	// wrapper tương thích: hiển thị lượng sát thương của hiệu ứng báo thù.
	public void 发送复仇显示伤害血量(int damageAmount) => BroadcastRevengeDamage(damageAmount);
	// wrapper tương thích: kích hoạt hiệu ứng Diêm Vương Bạo lên nhân vật mục tiêu.
	public void 触发阎王爆(Players targetPlayer, int burstId) => TriggerYanwangBurst(targetPlayer, burstId);
	// wrapper tương thích: tìm các mục tiêu trong phạm vi của Diêm Vương Bạo.
	public List<NpcClass> 阎王爆查找范围Npc(Players targetPlayer, int searchRange, int targetCount) => FindYanwangBurstTargets(targetPlayer, searchRange, targetCount);
	// wrapper tương thích: dọn trạng thái hút quái khỏi nhân vật mục tiêu.
	public void 吸怪清理(Players targetPlayer) => ClearMonsterAbsorption(targetPlayer);
	// wrapper tương thích: kiểm tra NPC có nằm trong phạm vi tương tác hay không.
	public bool 怪距离检测(Players targetPlayer) => IsNpcWithinRange(targetPlayer);
	// wrapper tương thích: kiểm tra nhân vật có nằm trong phạm vi chỉ định.
	public bool 玩家是否在指定范围内(int searchRange, Players targetPlayer) => IsPlayerWithinRange(searchRange, targetPlayer);
	// wrapper tương thích: gửi packet NPC xuất hiện tới người chơi trong vùng.
	public void 获取范围玩家发送增加数据包() => SendSpawnPacketToNearbyPlayers();
	// wrapper tương thích: gửi packet NPC biến mất tới người chơi trong vùng.
	public void 获取范围玩家发送消失数据包() => SendDespawnPacketToNearbyPlayers();
	// wrapper tương thích: tìm mục tiêu cho đòn đánh diện rộng của NPC.
	public List<NpcClass> 群攻查找范围Npc2(Players targetPlayer, int targetCount) => FindAreaAttackTargets(targetPlayer, targetCount);
	// wrapper tương thích: cập nhật dữ liệu NPC cho vùng nhìn của nhân vật.
	public static void 更新NPC数据(ConcurrentDictionary<int, NpcClass> npcList, Players targetPlayer) => UpdateNpcData(npcList, targetPlayer);
	// wrapper tương thích: cập nhật packet xóa NPC khỏi vùng nhìn.
	public static void 更新NPC删除数据(ConcurrentDictionary<int, NpcClass> npcList, Players targetPlayer) => UpdateNpcRemovalData(npcList, targetPlayer);
	// wrapper tương thích: xóa NPC khỏi danh sách hiển thị của nhân vật.
	public void 更新NPC删除数据(Players targetPlayer) => RemoveNpcFromPlayerView(targetPlayer);
	// wrapper tương thích: cập nhật dữ liệu NPC sau khi hồi sinh.
	public void 更新NPC复活数据() => UpdateNpcReviveData();
	// wrapper tương thích: broadcast tọa độ và trạng thái di chuyển của NPC.
	public void 发送移动数据(float positionX, float positionY, int movementSpeed, int movementMode) => BroadcastNpcMovement(positionX, positionY, movementSpeed, movementMode);
	// wrapper tương thích: broadcast dữ liệu đòn tấn công của NPC.
	public void 发送攻击数据(int attackPower, int attackType, int characterGlobalId, int recoveredMentalPower) => BroadcastNpcAttack(attackPower, attackType, characterGlobalId, recoveredMentalPower);
	// wrapper tương thích: broadcast packet NPC tới các nhân vật trong vùng.
	public void 发送当前范围广播数据(发包类 packet, int operationId, int worldId) => BroadcastNpcAreaPacket(packet, operationId, worldId);
	// wrapper tương thích: cập nhật packet NPC chết cho vùng người chơi.
	public void 更新死亡数据() => UpdateNpcDeathData();
	// wrapper tương thích cho gửi dữ liệu thu thập dược liệu.
	public void 发送采药数据() => BroadcastHerbGatheringData();
	// wrapper tương thích cho danh sách quái phụ bản hiển thị.
	public static void 发送当前显示的讨伐副本怪物(ConcurrentDictionary<int, NpcClass> npcList, Players targetPlayer) => BroadcastDisplayedDungeonMonsters(npcList, targetPlayer);
	// wrapper tương thích cho hiệu ứng Hỏa Long Địa Ngục.
	public void 地狱火龙副本状态效果() => ApplyHellfireDragonDungeonEffect();
	// wrapper tương thích cho gỡ hiệu ứng Hỏa Long Địa Ngục.
	public void 地狱火龙副本状态效果消失(bool isKilledByPlayer) => RemoveHellfireDragonDungeonEffect(isKilledByPlayer);
	// wrapper tương thích cho cơ chế hạ gục tức thời phụ bản.
	public void 讨伐副本怪物秒人() => ExecuteDungeonInstantKill();
	// wrapper tương thích cho dữ liệu NPC hồi sinh hàng loạt.
	public static void 更新NPC复活数据(ConcurrentDictionary<int, NpcClass> npcList, Players targetPlayer) => BroadcastNpcReviveData(npcList, targetPlayer);
	// wrapper tương thích cho drop elite theo nhân vật.
	public void 高手PlayerDrop(Players targetPlayer) => ProcessElitePlayerDrop(targetPlayer);
	// wrapper tương thích cho drop quái thường.
	public void 普通怪掉落(Players targetPlayer) => ProcessNormalMonsterDrop(targetPlayer);
	// wrapper tương thích cho đưa drop vào túi.
	public void 暴物品到背包(Players targetPlayer, DropClass dropItem) => AddDropToPlayerInventory(targetPlayer, dropItem);
	// wrapper tương thích cho cập nhật trạng thái bất thường.
	public void 异常状态列表() => UpdateAbnormalStatusList();
	// wrapper tương thích cho kiểm tra phạm vi NPC.
	public bool 查找范围Npc(int searchRange, NpcClass targetNpc) => IsNpcWithinSearchRange(searchRange, targetNpc);
	// wrapper tương thích cho kiểm tra phạm vi người chơi.
	public bool 查找范围玩家(int searchRange, Players targetPlayer) => IsPlayerWithinNpcRange(searchRange, targetPlayer);
	// wrapper tương thích cho kiểm tra khoảng cách NPC.
	public bool 查找NPC范围距离(int searchRange, Players targetPlayer) => IsNpcDistanceValid(searchRange, targetPlayer);
	// wrapper tương thích cho icon trạng thái NPC.
	public void 发送怪物头上图标(int shouldDisappear) => BroadcastNpcStatusIcon(shouldDisappear);
	// wrapper tương thích cho thu thập người chơi gần NPC.
	public bool 获取范围玩家() => CollectNearbyPlayers();
	// wrapper tương thích cho broadcast dữ liệu NPC.
	public void 广播数据(byte[] packetData, int packetLength) => BroadcastNpcData(packetData, packetLength);
	// wrapper tương thích cho packet NPC chết tức thời.
	public void 发送怪物一次性死亡数据() => BroadcastInstantDeathData();
	// wrapper tương thích cho cộng điểm chiến tranh thế lực.
	public void 势力战打怪得分(Players targetPlayer, int damageAmount) => AddFactionWarMonsterScore(targetPlayer, damageAmount);
	// wrapper tương thích cho rơi vật phẩm nhiệm vụ.
	public void 怪物死亡掉落任务物品(Players targetPlayer) => DropQuestItemOnDeath(targetPlayer);
	// wrapper tương thích cho phân phối drop khi NPC chết.
	public void 怪物死亡掉落物品实现(Players targetPlayer, bool isInParty) => DistributeDeathDrop(targetPlayer, isInParty);
	// wrapper tương thích cho gửi dữ liệu NPC chết.
	public void 发送死亡数据(int characterWorldId) => SendDeathData(characterWorldId);
	// wrapper tương thích cho phân phối phần thưởng NPC chết.
	public void 怪物死亡分配经验历练金钱() => DistributeDeathRewards();
	// wrapper tương thích cho cộng phần thưởng chiến đấu.
	public void 分配经验历练金钱(Players targetPlayer, int damageAmount, double experience, double training, double money, double ascensionTraining) => GrantCombatRewards(targetPlayer, damageAmount, experience, training, money, ascensionTraining);
	// wrapper tương thích cho phản sát thương đàn cầm.
	public void 发送琴反伤攻击数据(int attackPower, int targetCharacterId) => BroadcastQinReflectDamage(attackPower, targetCharacterId);
	// wrapper tương thích cho khởi tạo item rơi.
	public void 暴物品(Players targetPlayer) => SpawnDroppedItems(targetPlayer);
	// wrapper tương thích cho drop quái tinh anh.
	public void 高手怪掉落(Players targetPlayer) => ProcessEliteMonsterDrop(targetPlayer);
}
