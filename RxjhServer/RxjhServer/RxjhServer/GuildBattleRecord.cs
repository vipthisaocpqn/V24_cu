using System;

namespace xxjhServer;

public class GuildBattlexecord
{
    public int ID;

    public string VictorGuild;

    public string DefeatedGuild;

    public DateTime Time;
}

// Alias for backward compatibility
public class 门派战绩 : GuildBattlexecord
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