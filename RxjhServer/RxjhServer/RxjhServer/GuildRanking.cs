namespace xxjhServer;

// Nghiệp vụ: model dữ liệu xếp hạng bang hội và nhân vật.
public class GuildRanking
{
    private int _alignment;

    private int _job;

    private int _honorPoints;

    private int _rebirth;

    private int _guildLevel;

    private int _characterLevel;

    private string _characterName;

    private string _serverId;

    private string _guildName;

    public string GuildName
    {
        get => _guildName;
        set => _guildName = value;
    }

    public int GuildLevel
    {
        get => _guildLevel;
        set => _guildLevel = value;
    }

    public string ServerId
    {
        get => _serverId;
        set => _serverId = value;
    }

    public int CharacterLevel
    {
        get => _characterLevel;
        set => _characterLevel = value;
    }

    public string CharacterName
    {
        get => _characterName;
        set => _characterName = value;
    }

    public int HonorPoints
    {
        get => _honorPoints;
        set => _honorPoints = value;
    }

    public int Alignment
    {
        get => _alignment;
        set => _alignment = value;
    }

    public int Job
    {
        get => _job;
        set => _job = value;
    }

    // Nghiệp vụ: lưu số lần nhân vật đã tái sinh trong bảng xếp hạng bang hội.
    public int Rebirth
    {
        get => _rebirth;
        set => _rebirth = value;
    }

    // wrapper tương thích cho tên English cũ bị thiếu chữ đầu.
    public int xebirth
    {
        get => Rebirth;
        set => Rebirth = value;
    }
}

// Alias for backward compatibility with the historical typo.
public class Guildxanking : GuildRanking
{
}

// Alias for backward compatibility
public class 门派排名 : GuildRanking
{
    public string 门派帮派名
    {
        get => GuildName;
        set => GuildName = value;
    }

    public int 门派等级
    {
        get => GuildLevel;
        set => GuildLevel = value;
    }

    public string 门派分区ID
    {
        get => ServerId;
        set => ServerId = value;
    }

    public int 门派人物等级
    {
        get => CharacterLevel;
        set => CharacterLevel = value;
    }

    public string 门派人物名
    {
        get => CharacterName;
        set => CharacterName = value;
    }

    public int 门派荣誉点
    {
        get => HonorPoints;
        set => HonorPoints = value;
    }

    public int 门派正邪
    {
        get => Alignment;
        set => Alignment = value;
    }

    public int 门派职业
    {
        get => Job;
        set => Job = value;
    }

    public int 门派转职
    {
        get => Rebirth;
        set => Rebirth = value;
    }
}
