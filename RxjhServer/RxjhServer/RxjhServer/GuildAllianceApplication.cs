namespace xxjhServer;

public class GuildAllianceApplication
{
    // Nghiệp vụ: lưu tên bang gửi yêu cầu liên minh.
    public string ApplicantGuildName;

    // Nghiệp vụ: lưu tên bang của minh chủ.
    public string LeaderGuildName;
}

// Alias for backward compatibility
public class 门派联盟申请状态 : GuildAllianceApplication
{
    // wrapper tương thích cho tên bang yêu cầu liên minh legacy.
    public string 申请门派名字
    {
        get => ApplicantGuildName;
        set => ApplicantGuildName = value;
    }

    // wrapper tương thích cho tên bang minh chủ legacy.
    public string 盟主门派名字
    {
        get => LeaderGuildName;
        set => LeaderGuildName = value;
    }
}
