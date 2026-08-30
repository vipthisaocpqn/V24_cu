namespace xxjhServer;

public class GuildMember
{
    public int ID;

    public string Name;

    public string GuildName;

    public string Job;
}

// Alias for backward compatibility
public class 门派成员 : GuildMember
{
    public string NAME
    {
        get => Name;
        set => Name = value;
    }

    public string GNAME
    {
        get => GuildName;
        set => GuildName = value;
    }

    public string JOB
    {
        get => Job;
        set => Job = value;
    }
}