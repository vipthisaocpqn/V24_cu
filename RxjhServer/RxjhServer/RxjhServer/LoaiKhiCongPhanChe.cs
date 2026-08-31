using System;

namespace xxjhServer;

public class CounterSkillRecipe
{
    private byte[] _dataBytes;

    public byte[] DataBytes
    {
        get
        {
            return _dataBytes;
        }
        set
        {
            _dataBytes = value;
        }
    }

    public int CounterSkillId
    {
        get
        {
            return BitConverter.ToInt16(DataBytes, 0);
        }
        set
        {
            Buffer.BlockCopy(BitConverter.GetBytes(value), 0, DataBytes, 0, 2);
        }
    }

    public int CounterSkillAmount
    {
        get
        {
            return BitConverter.ToInt16(DataBytes, 2);
        }
        set
        {
            Buffer.BlockCopy(BitConverter.GetBytes(value), 0, DataBytes, 2, 2);
        }
    }

    // wrapper tương thích: giữ vùng dữ liệu phản chế theo API tiếng Trung cũ.
    public byte[] 反制气功_byte
    {
        get => DataBytes;
        set => DataBytes = value;
    }

    // wrapper tương thích: giữ mã khí công phản chế theo API tiếng Trung cũ.
    public int 反制气功ID
    {
        get => CounterSkillId;
        set => CounterSkillId = value;
    }

    // wrapper tương thích: giữ lượng khí công phản chế theo API tiếng Trung cũ.
    public int 反制气功量
    {
        get => CounterSkillAmount;
        set => CounterSkillAmount = value;
    }

    public CounterSkillRecipe()
    {
        DataBytes = new byte[4];
    }

    public CounterSkillRecipe(byte[] dataBytes)
    {
        DataBytes = dataBytes;
    }
}

// xetains the legacy type name for existing game-server call sites.
public class LoaiKhiCongPhanChe : CounterSkillRecipe
{
	// Nghiệp vụ: khởi tạo cấu hình khí công phản chế mặc định.
	public LoaiKhiCongPhanChe()
	{
	}

	// Nghiệp vụ: khởi tạo khí công phản chế từ dữ liệu byte.
	public LoaiKhiCongPhanChe(byte[] dataBytes)
		: base(dataBytes)
	{
	}
}
