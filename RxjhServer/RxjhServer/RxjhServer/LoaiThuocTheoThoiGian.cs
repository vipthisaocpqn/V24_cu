namespace xxjhServer;

public class LoaiThuocTheoThoiGian
{
	private int _medicineId;

	private uint _duration;

	public int IDThuoc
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

	public uint ThoiGian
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
