namespace xxjhServer;

// Nghiệp vụ: model dữ liệu xếp hạng bang hội và nhân vật.
public class GuildRanking
{
    private int alignmentValue;

    private int jobValue;

    private int honorPointsValue;

    private int rebirthValue;

    private int guildLevelValue;

    private int characterLevelValue;

    private string characterNameValue;

    private string serverIdValue;

    private string guildNameValue;

    public string GuildName
    {
        get => guildNameValue;
        set => guildNameValue = value;
    }

    public int GuildLevel
    {
        get => guildLevelValue;
        set => guildLevelValue = value;
    }

    public string ServerId
    {
        get => serverIdValue;
        set => serverIdValue = value;
    }

    public int CharacterLevel
    {
        get => characterLevelValue;
        set => characterLevelValue = value;
    }

    public string CharacterName
    {
        get => characterNameValue;
        set => characterNameValue = value;
    }

    public int HonorPoints
    {
        get => honorPointsValue;
        set => honorPointsValue = value;
    }

    public int Alignment
    {
        get => alignmentValue;
        set => alignmentValue = value;
    }

    public int Job
    {
        get => jobValue;
        set => jobValue = value;
    }

    // Nghiệp vụ: lưu số lần nhân vật đã tái sinh trong bảng xếp hạng bang hội.
    public int Rebirth
    {
        get => rebirthValue;
        set => rebirthValue = value;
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
