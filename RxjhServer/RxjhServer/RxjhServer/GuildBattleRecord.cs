using System;

namespace xxjhServer;

// Nghiệp vụ: model lưu kết quả trận chiến bang hội.
public class GuildBattleRecord
{
    public int ID;

    public string VictorGuild;

    public string DefeatedGuild;

    public DateTime Time;
}

// Alias for backward compatibility with the historical typo.
public class GuildBattlexecord : GuildBattleRecord
{
}

// Alias for backward compatibility
public class 门派战绩 : GuildBattleRecord
{
    public string 战胜门派
    {
        get => VictorGuild;
        set => VictorGuild = value;
    }

    public string 战败门派
    {
        get => DefeatedGuild;
        set => DefeatedGuild = value;
    }

    public DateTime 时间
    {
        get => Time;
        set => Time = value;
    }
}
