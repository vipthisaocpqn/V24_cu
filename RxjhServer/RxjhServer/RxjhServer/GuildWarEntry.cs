using System.Collections.Concurrent;

namespace xxjhServer;

public class GuildWarEntry
{
    public string AppliedGuildName = string.Empty;

    public ConcurrentDictionary<int, Players> ApplicantCharacters = new ConcurrentDictionary<int, Players>();

    public int AppliedGuildId;

    public int AppliedMap;

    public int Level;

    public string GuildLeaderName;

    public string MasterName;

    public int Victories;

    public int MasterDeathCount;

    public int CurrentScore;
}

// Alias for backward compatibility
public class 帮战Class : GuildWarEntry
{
    public string 申请帮派名称
    {
        get => AppliedGuildName;
        set => AppliedGuildName = value;
    }

    public ConcurrentDictionary<int, Players> 申请人物列表
    {
        get => ApplicantCharacters;
        set => ApplicantCharacters = value;
    }

    public int 申请帮派ID
    {
        get => AppliedGuildId;
        set => AppliedGuildId = value;
    }

    public int 申请地图
    {
        get => AppliedMap;
        set => AppliedMap = value;
    }

    public int 等级
    {
        get => Level;
        set => Level = value;
    }

    public string 帮派门主
    {
        get => GuildLeaderName;
        set => GuildLeaderName = value;
    }

    public string 帮主名称
    {
        get => MasterName;
        set => MasterName = value;
    }

    public int 胜利
    {
        get => Victories;
        set => Victories = value;
    }

    public int 门主死亡次数
    {
        get => MasterDeathCount;
        set => MasterDeathCount = value;
    }

    public int 当前分数
    {
        get => CurrentScore;
        set => CurrentScore = value;
    }
}