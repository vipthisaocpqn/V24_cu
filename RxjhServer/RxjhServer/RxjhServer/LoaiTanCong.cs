using System;
using System.Collections.Generic;

namespace xxjhServer;

public class LoaiTanCong : IDisposable
{
    public List<群攻击类> GroupAttacks;

    private int _characterId;

    private int _skillId;

    private int _attackPower;

    private int _attackType;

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

    // Chinese compatibility wrappers
    public int 人物ID
    {
        get => CharacterId;
        set => CharacterId = value;
    }

    public int 武功ID
    {
        get => SkillId;
        set => SkillId = value;
    }

    public int 攻击力
    {
        get => AttackPower;
        set => AttackPower = value;
    }

    public int 攻击类型
    {
        get => AttackType;
        set => AttackType = value;
    }

    public List<群攻击类> 群攻
    {
        get => GroupAttacks;
        set => GroupAttacks = value;
    }

	// Nghiệp vụ: tạo dữ liệu đòn đánh đầy đủ cho một lần tấn công nhân vật.
	public LoaiTanCong(int characterId, int skillId, int attackPower, int attackType, int groupAttackLevel, bool isLuFengLang)
    {
        CharacterId = characterId;
        SkillId = skillId;
        AttackPower = attackPower;
        AttackType = attackType;
        if (groupAttackLevel == 4 || isLuFengLang)
        {
            GroupAttacks = new List<群攻击类>();
        }
    }

    public void Dispose()
    {
        if (GroupAttacks != null)
        {
            GroupAttacks.Clear();
            GroupAttacks = null;
        }
    }

	// Nghiệp vụ: tạo dữ liệu đòn đánh cơ bản không có thông tin nhóm.
	public LoaiTanCong(int characterId, int skillId, int attackPower, int attackType)
    {
        CharacterId = characterId;
        SkillId = skillId;
        AttackPower = attackPower;
        AttackType = attackType;
    }
}

// Alias for backward compatibility
public class AttackTypeEntry : LoaiTanCong
{
    public AttackTypeEntry(int characterId, int skillId, int attackPower, int attackType, int groupAttackLevel, bool isLuFengLang)
        : base(characterId, skillId, attackPower, attackType, groupAttackLevel, isLuFengLang)
    {
    }

    public AttackTypeEntry(int characterId, int skillId, int attackPower, int attackType)
        : base(characterId, skillId, attackPower, attackType)
    {
    }
}
