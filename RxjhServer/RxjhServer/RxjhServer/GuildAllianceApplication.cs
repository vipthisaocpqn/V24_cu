namespace xxjhServer;

public class GuildAllianceApplication
{
    public string ApplicantGuildName;

    public string LeaderGuildName;
}

// Alias for backward compatibility
public class 门派联盟申请状态 : GuildAllianceApplication
{
    public string 申请门派名字
    {
        get => ApplicantGuildName;
        set => ApplicantGuildName = value;
    }

    public string 盟主门派名字
    {
        get => LeaderGuildName;
        set => LeaderGuildName = value;
    }
}