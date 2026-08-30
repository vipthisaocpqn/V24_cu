namespace xxjhServer;

public class PlayGjClass
{
	private int _attackWorldId;

	private int _attackQuantity;

	private int _attackHealth;

	public int 攻击全服ID
	{
		get
		{
			return _attackWorldId;
		}
		set
		{
			_attackWorldId = value;
		}
	}

	public int 攻击数量
	{
		get
		{
			return _attackQuantity;
		}
		set
		{
			_attackQuantity = value;
		}
	}

	public int 攻击血量
	{
		get
		{
			return _attackHealth;
		}
		set
		{
			_attackHealth = value;
		}
	}
}
