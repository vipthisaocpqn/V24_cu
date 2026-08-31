using System.Collections.Concurrent;

namespace xxjhServer;

public class GuildWarEntry
{
    // Nghiệp vụ: lưu tên bang hội đăng ký bang chiến.
    public string AppliedGuildName = string.Empty;

    // Nghiệp vụ: lưu danh sách nhân vật thuộc bang đăng ký.
    public ConcurrentDictionary<int, Players> ApplicantCharacters = new ConcurrentDictionary<int, Players>();

    // Nghiệp vụ: lưu ID bang hội đăng ký.
    public int AppliedGuildId;

    // Nghiệp vụ: lưu bản đồ diễn ra bang chiến.
    public int AppliedMap;

    // Nghiệp vụ: lưu cấp độ bang chiến.
    public int Level;

    // Nghiệp vụ: lưu tên chưởng môn bang đăng ký.
    public string GuildLeaderName;

    // Nghiệp vụ: lưu tên bang chủ.
    public string MasterName;

    // Nghiệp vụ: lưu số trận thắng.
    public int Victories;

    // Nghiệp vụ: lưu số lần bang chủ tử trận.
    public int MasterDeathCount;

    // Nghiệp vụ: lưu điểm bang chiến hiện tại.
    public int CurrentScore;
}

// Alias for backward compatibility
public class 帮战Class : GuildWarEntry
{
    // wrapper tương thích cho tên bang đăng ký legacy.
    public string 申请帮派名称
    {
        get => AppliedGuildName;
        set => AppliedGuildName = value;
    }

    // wrapper tương thích cho danh sách nhân vật đăng ký legacy.
    public ConcurrentDictionary<int, Players> 申请人物列表
    {
        get => ApplicantCharacters;
        set => ApplicantCharacters = value;
    }

    // wrapper tương thích cho ID bang đăng ký legacy.
    public int 申请帮派ID
    {
        get => AppliedGuildId;
        set => AppliedGuildId = value;
    }

    // wrapper tương thích cho bản đồ bang chiến legacy.
    public int 申请地图
    {
        get => AppliedMap;
        set => AppliedMap = value;
    }

    // wrapper tương thích cho cấp độ bang chiến legacy.
    public int 等级
    {
        get => Level;
        set => Level = value;
    }

    // wrapper tương thích cho tên chưởng môn legacy.
    public string 帮派门主
    {
        get => GuildLeaderName;
        set => GuildLeaderName = value;
    }

    // wrapper tương thích cho tên bang chủ legacy.
    public string 帮主名称
    {
        get => MasterName;
        set => MasterName = value;
    }

    // wrapper tương thích cho số trận thắng legacy.
    public int 胜利
    {
        get => Victories;
        set => Victories = value;
    }

    // wrapper tương thích cho số lần bang chủ tử trận legacy.
    public int 门主死亡次数
    {
        get => MasterDeathCount;
        set => MasterDeathCount = value;
    }

    // wrapper tương thích cho điểm hiện tại legacy.
    public int 当前分数
    {
        get => CurrentScore;
        set => CurrentScore = value;
    }
}
