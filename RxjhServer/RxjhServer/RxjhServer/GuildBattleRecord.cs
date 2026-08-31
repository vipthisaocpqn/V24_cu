using System;

namespace xxjhServer;

// Nghiệp vụ: model lưu kết quả trận chiến bang hội.
public class GuildBattleRecord
{
    // Nghiệp vụ: định danh bản ghi kết quả bang chiến.
    public int ID;

    // Nghiệp vụ: lưu tên bang chiến thắng.
    public string VictorGuild;

    // Nghiệp vụ: lưu tên bang chiến bại.
    public string DefeatedGuild;

    // Nghiệp vụ: lưu thời điểm ghi nhận kết quả.
    public DateTime Time;
}

// Alias for backward compatibility with the historical typo.
public class GuildBattlexecord : GuildBattleRecord
{
}

// Alias for backward compatibility
public class 门派战绩 : GuildBattleRecord
{
    // wrapper tương thích cho bang chiến thắng legacy.
    public string 战胜门派
    {
        get => VictorGuild;
        set => VictorGuild = value;
    }

    // wrapper tương thích cho bang chiến bại legacy.
    public string 战败门派
    {
        get => DefeatedGuild;
        set => DefeatedGuild = value;
    }

    // wrapper tương thích cho thời điểm kết quả legacy.
    public DateTime 时间
    {
        get => Time;
        set => Time = value;
    }
}
