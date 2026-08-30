using System;

namespace xxjhServer;

public class LoaiXacNhanTanCong
{
	private int _characterId;

	private int _skillId;

	private bool _attackState;

	private int _attackType;

	private DateTime _attackTime;

	private int _attackInterval;

	public int _攻击者人物ID;

	public int 人物ID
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

	public int 攻击者人物ID
	{
		get
		{
			return _攻击者人物ID;
		}
		set
		{
			_攻击者人物ID = value;
		}
	}

	public int 武功ID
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

	public bool 攻击状态
	{
		get
		{
			return _attackState;
		}
		set
		{
			_attackState = value;
		}
	}

	public int 攻击类型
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

	public DateTime 攻击时间
	{
		get
		{
			return _attackTime;
		}
		set
		{
			_attackTime = value;
		}
	}

	public int 攻击间隔
	{
		get
		{
			return _attackInterval;
		}
		set
		{
			_attackInterval = value;
		}
	}

	public LoaiXacNhanTanCong()
	{
		攻击者人物ID = 0;
		人物ID = 0;
		武功ID = 0;
		攻击状态 = false;
		攻击类型 = 0;
		攻击间隔 = 0;
		攻击时间 = DateTime.Now;
	}

	// Khởi tạo dữ liệu xác nhận một lượt tấn công của nhân vật.
	public void InitializeAttackConfirmation(int attackerCharacterId, int characterId, int skillId, int attackType, int attackInterval)
	{
		攻击者人物ID = attackerCharacterId;
		人物ID = characterId;
		武功ID = skillId;
		攻击类型 = attackType;
		攻击间隔 = attackInterval;
		攻击时间 = DateTime.Now;
		攻击状态 = true;
	}

	// wrapper tương thích cho khởi tạo xác nhận tấn công.
	public void 初始化(int attackerCharacterId, int characterId, int skillId, int attackType, int attackInterval) => InitializeAttackConfirmation(attackerCharacterId, characterId, skillId, attackType, attackInterval);
}
