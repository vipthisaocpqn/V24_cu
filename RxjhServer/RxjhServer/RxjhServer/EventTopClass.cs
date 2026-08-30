namespace xxjhServer;

public class EventTopClass
{
	// Nghiệp vụ: định danh nhân vật trên toàn bộ server.
	public int GlobalCharacterId { get => _globalCharacterId; set => _globalCharacterId = value; }
	// Nghiệp vụ: lưu tên nhân vật trong bảng xếp hạng sự kiện.
	public string CharacterName { get => _characterName; set => _characterName = value; }
	// Nghiệp vụ: lưu tên bang hội của nhân vật.
	public string GuildName { get => _guildName; set => _guildName = value; }
	// Nghiệp vụ: lưu phe/phái của nhân vật.
	public int Faction { get => _faction; set => _faction = value; }
	// Nghiệp vụ: lưu cấp độ nhân vật.
	public int Level { get => _level; set => _level = value; }
	// Nghiệp vụ: lưu số quái vật nhân vật đã hạ.
	public int KillCount { get => _killCount; set => _killCount = value; }
	// Nghiệp vụ: lưu số lần nhân vật bị hạ.
	public int DeathCount { get => _deathCount; set => _deathCount = value; }
	// Nghiệp vụ: lưu nghề nghiệp nhân vật.
	public int Job { get => _job; set => _job = value; }
	// Nghiệp vụ: lưu điểm hạ quái của nhân vật.
	public int MonsterKillScore { get => _monsterKillScore; set => _monsterKillScore = value; }
	// Nghiệp vụ: lưu điểm hạ người chơi của nhân vật.
	public int PlayerKillScore { get => _playerKillScore; set => _playerKillScore = value; }

	private int _globalCharacterId;
	private string _characterName;
	private string _guildName;
	private int _faction;
	private int _level;
	private int _killCount;
	private int _deathCount;
	private int _job;
	private int _monsterKillScore;
	private int _playerKillScore;

	// Chinese wrapper tương thích cho field ID nhân vật legacy.
	public int 全服ID { get => GlobalCharacterId; set => GlobalCharacterId = value; }
	// Chinese wrapper tương thích cho tên nhân vật legacy.
	public string 人物名 { get => CharacterName; set => CharacterName = value; }
	// Chinese wrapper tương thích cho tên bang hội legacy.
	public string 帮派 { get => GuildName; set => GuildName = value; }
	// Chinese wrapper tương thích cho phe/phái legacy.
	public int 势力 { get => Faction; set => Faction = value; }
	// Chinese wrapper tương thích cho cấp độ legacy.
	public int 等级 { get => Level; set => Level = value; }
	// Chinese wrapper tương thích cho số hạ gục legacy.
	public int 杀人数 { get => KillCount; set => KillCount = value; }
	// Chinese wrapper tương thích cho số lần bị hạ legacy.
	public int 死亡数 { get => DeathCount; set => DeathCount = value; }
	// Chinese wrapper tương thích cho nghề nghiệp legacy.
	public int 职业 { get => Job; set => Job = value; }
	// Chinese wrapper tương thích cho điểm hạ quái legacy.
	public int 玩家杀怪分数 { get => MonsterKillScore; set => MonsterKillScore = value; }
	// Chinese wrapper tương thích cho điểm hạ người chơi legacy.
	public int 玩家杀人分数 { get => PlayerKillScore; set => PlayerKillScore = value; }
}
