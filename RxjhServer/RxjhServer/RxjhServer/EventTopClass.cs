namespace xxjhServer;

public class EventTopClass
{
	// Nghiệp vụ: định danh nhân vật trên toàn bộ server.
	public int GlobalCharacterId { get => globalCharacterIdValue; set => globalCharacterIdValue = value; }
	// Nghiệp vụ: lưu tên nhân vật trong bảng xếp hạng sự kiện.
	public string CharacterName { get => characterNameValue; set => characterNameValue = value; }
	// Nghiệp vụ: lưu tên bang hội của nhân vật.
	public string GuildName { get => guildNameValue; set => guildNameValue = value; }
	// Nghiệp vụ: lưu phe/phái của nhân vật.
	public int Faction { get => factionValue; set => factionValue = value; }
	// Nghiệp vụ: lưu cấp độ nhân vật.
	public int Level { get => levelValue; set => levelValue = value; }
	// Nghiệp vụ: lưu số quái vật nhân vật đã hạ.
	public int KillCount { get => killCountValue; set => killCountValue = value; }
	// Nghiệp vụ: lưu số lần nhân vật bị hạ.
	public int DeathCount { get => deathCountValue; set => deathCountValue = value; }
	// Nghiệp vụ: lưu nghề nghiệp nhân vật.
	public int Job { get => jobValue; set => jobValue = value; }
	// Nghiệp vụ: lưu điểm hạ quái của nhân vật.
	public int MonsterKillScore { get => monsterKillScoreValue; set => monsterKillScoreValue = value; }
	// Nghiệp vụ: lưu điểm hạ người chơi của nhân vật.
	public int PlayerKillScore { get => playerKillScoreValue; set => playerKillScoreValue = value; }

	private int globalCharacterIdValue;
	private string characterNameValue;
	private string guildNameValue;
	private int factionValue;
	private int levelValue;
	private int killCountValue;
	private int deathCountValue;
	private int jobValue;
	private int monsterKillScoreValue;
	private int playerKillScoreValue;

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
