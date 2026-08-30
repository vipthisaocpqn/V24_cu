namespace xxjhVer23;

internal interface IExtremeArenaxanking
{
	// Nghiệp vụ: cung cấp thứ hạng hiển thị trong bảng đấu trường.
	int Rank { get; }
	// Nghiệp vụ: cung cấp phe/thế lực của nhân vật trong bảng đấu trường.
	int Faction { get; }
	// Nghiệp vụ: cung cấp tên hiển thị của nhân vật trong bảng đấu trường.
	string Title { get; }
	// Nghiệp vụ: cung cấp cấp độ nhân vật trong bảng đấu trường.
	int Level { get; }
	// Nghiệp vụ: cung cấp tên môn phái của nhân vật.
	string GuildName { get; }
	// Nghiệp vụ: cung cấp nghề nghiệp nhân vật.
	int Profession { get; }
	// Nghiệp vụ: cung cấp điểm đấu trường.
	int Points { get; }
	// Nghiệp vụ: cung cấp ID môn phái để dựng dữ liệu bảng xếp hạng.
	int GuildId { get; }
	// Nghiệp vụ: cung cấp cấp chuyển chức của nhân vật.
	int AdvancementLevel { get; }
	// Nghiệp vụ: cung cấp giới tính để client dựng ngoại hình.
	int Gender { get; }

	int 排名 { get; }

	int 势力 { get; }

	string 称号 { get; }

	int 等级 { get; }

	string 门派 { get; }

	int 职业 { get; }

	int 点数 { get; }

	int 门派ID { get; }

	int 转职 { get; }

	int 性别 { get; }
}
