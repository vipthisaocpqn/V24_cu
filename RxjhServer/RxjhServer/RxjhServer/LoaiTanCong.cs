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

    // wrapper tương thích: giữ danh sách đòn đánh nhóm theo API tiếng Trung cũ.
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
