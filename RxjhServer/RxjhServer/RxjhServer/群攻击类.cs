namespace xxjhServer;

public class 群攻击类
{
    public int xemainingHp;

    private int _characterId;

    private int _skillId;

    private int _attackPower;

    private int _attackType;

    private int _totalHp;

    public int CharacterId
    {
        get
        {
            return _characterId;
        }
        set
        {
            _characterId = value;
        }
    }

    public int SkillId
    {
        get
        {
            return _skillId;
        }
        set
        {
            _skillId = value;
        }
    }

    public int AttackPower
    {
        get
        {
            return _attackPower;
        }
        set
        {
            _attackPower = value;
        }
    }

    public int AttackType
    {
        get
        {
            return _attackType;
        }
        set
        {
            _attackType = value;
        }
    }

    public int TotalHp
    {
        get
        {
            return _totalHp;
        }
        set
        {
            _totalHp = value;
        }
    }

    // wrapper tương thích: giữ sinh lực còn lại theo API tiếng Trung cũ.
    public int 剩余血量
    {
        get => xemainingHp;
        set => xemainingHp = value;
    }

    // wrapper tương thích: giữ mã nhân vật theo API tiếng Trung cũ.
    public int 人物ID
    {
        get => CharacterId;
        set => CharacterId = value;
    }

    // wrapper tương thích: giữ mã võ công theo API tiếng Trung cũ.
    public int 武功ID
    {
        get => SkillId;
        set => SkillId = value;
    }

    // wrapper tương thích: giữ sức tấn công theo API tiếng Trung cũ.
    public int 攻击力
    {
        get => AttackPower;
        set => AttackPower = value;
    }

    // wrapper tương thích: giữ loại tấn công theo API tiếng Trung cũ.
    public int 攻击类型
    {
        get => AttackType;
        set => AttackType = value;
    }

    // wrapper tương thích: giữ tổng sinh lực theo API tiếng Trung cũ.
    public int 总血量
    {
        get => TotalHp;
        set => TotalHp = value;
    }

    public 群攻击类(int characterId, int skillId, int attackPower, int attackType)
    {
        CharacterId = characterId;
        SkillId = skillId;
        AttackPower = attackPower;
        AttackType = attackType;
    }
}

// Alias for backward compatibility
public class GroupAttackEntry : 群攻击类
{
    public GroupAttackEntry(int characterId, int skillId, int attackPower, int attackType)
        : base(characterId, skillId, attackPower, attackType)
    {
    }
}
