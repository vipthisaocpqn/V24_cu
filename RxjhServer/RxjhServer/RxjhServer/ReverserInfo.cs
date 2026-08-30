namespace xxjhServer;

public struct ReverserInfo
{
	public enum Direction
	{
		ASC,
		DESC
	}

	public enum Target
	{
		CUSTOMEx,
		FOxM,
		FIELD,
		SExVEx
	}

	public string name;

	public Direction direction;

	public Target target;
}
