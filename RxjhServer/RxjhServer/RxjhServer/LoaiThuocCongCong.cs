namespace xxjhServer;

public class LoaiThuocCongCong
{
	private int _medicineId;

	private uint _duration;

	public int 药品ID
	{
		get
		{
			return _medicineId;
		}
		set
		{
			_medicineId = value;
		}
	}

	public uint 时间
	{
		get
		{
			return _duration;
		}
		set
		{
			_duration = value;
		}
	}
}
