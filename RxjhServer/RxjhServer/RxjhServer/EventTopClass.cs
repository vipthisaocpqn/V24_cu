namespace xxjhServer;

public class EventTopClass
{
	// Nghiệp vụ: định danh nhân vật trên toàn bộ server.
	public int GlobalCharacterId { get => 全服ID; set => 全服ID = value; }
	// Nghiệp vụ: lưu tên nhân vật trong bảng xếp hạng sự kiện.
	public string CharacterName { get => 人物名; set => 人物名 = value; }
	// Nghiệp vụ: lưu tên bang hội của nhân vật.
	public string GuildName { get => 帮派; set => 帮派 = value; }
	// Nghiệp vụ: lưu phe/phái của nhân vật.
	public int Faction { get => 势力; set => 势力 = value; }
	// Nghiệp vụ: lưu cấp độ nhân vật.
	public int Level { get => 等级; set => 等级 = value; }
	// Nghiệp vụ: lưu số quái vật nhân vật đã hạ.
	public int KillCount { get => 杀人数; set => 杀人数 = value; }
	// Nghiệp vụ: lưu số lần nhân vật bị hạ.
	public int DeathCount { get => 死亡数; set => 死亡数 = value; }
	// Nghiệp vụ: lưu nghề nghiệp nhân vật.
	public int Job { get => 职业; set => 职业 = value; }
	// Nghiệp vụ: lưu điểm hạ quái của nhân vật.
	public int MonsterKillScore { get => 玩家杀怪分数; set => 玩家杀怪分数 = value; }
	// Nghiệp vụ: lưu điểm hạ người chơi của nhân vật.
	public int PlayerKillScore { get => 玩家杀人分数; set => 玩家杀人分数 = value; }
	public int 全服ID;

	public string 人物名;

	public string 帮派;

	public int 势力;

	public int 等级;

	public int 杀人数;

	public int 死亡数;

	public int 职业;

	public int 玩家杀怪分数;

	public int 玩家杀人分数;
}
