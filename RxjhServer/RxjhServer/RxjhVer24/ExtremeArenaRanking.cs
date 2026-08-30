namespace xxjhVer23;

internal class ExtremeArenaxanking : IExtremeArenaxanking
{
	// Nghiệp vụ: lưu thứ hạng hiển thị trong bảng đấu trường.
	public int Rank { get; set; }
	// Nghiệp vụ: lưu phe/thế lực của nhân vật trong bảng đấu trường.
	public int Faction { get; set; }
	// Nghiệp vụ: lưu tên hiển thị của nhân vật trong bảng đấu trường.
	public string Title { get; set; }
	// Nghiệp vụ: lưu cấp độ nhân vật trong bảng đấu trường.
	public int Level { get; set; }
	// Nghiệp vụ: lưu tên môn phái của nhân vật.
	public string GuildName { get; set; }
	// Nghiệp vụ: lưu nghề nghiệp nhân vật.
	public int Profession { get; set; }
	// Nghiệp vụ: lưu điểm đấu trường.
	public int Points { get; set; }
	// Nghiệp vụ: lưu ID môn phái để dựng dữ liệu bảng xếp hạng.
	public int GuildId { get; set; }
	// Nghiệp vụ: lưu cấp chuyển chức của nhân vật.
	public int AdvancementLevel { get; set; }
	// Nghiệp vụ: lưu giới tính để client dựng ngoại hình.
	public int Gender { get; set; }

	// wrapper tương thích cho model ranking legacy.
	// wrapper tương thích cho property ranking legacy.
	public int 排名 { get => Rank; set => Rank = value; }

	// wrapper tương thích cho property faction legacy.
	public int 势力 { get => Faction; set => Faction = value; }

	// wrapper tương thích cho property title legacy.
	public string 称号 { get => Title; set => Title = value; }

	// wrapper tương thích cho property level legacy.
	public int 等级 { get => Level; set => Level = value; }

	// wrapper tương thích cho property guild-name legacy.
	public string 门派 { get => GuildName; set => GuildName = value; }

	// wrapper tương thích cho property profession legacy.
	public int 职业 { get => Profession; set => Profession = value; }

	// wrapper tương thích cho property points legacy.
	public int 点数 { get => Points; set => Points = value; }

	// wrapper tương thích cho property guild-id legacy.
	public int 门派ID { get => GuildId; set => GuildId = value; }

	// wrapper tương thích cho property advancement legacy.
	public int 转职 { get => AdvancementLevel; set => AdvancementLevel = value; }

	// wrapper tương thích cho property gender legacy.
	public int 性别 { get => Gender; set => Gender = value; }
}
