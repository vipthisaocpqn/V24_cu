using System;

namespace xxjhServer;

public class SkillUpgradeMaterial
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

    public int SkillId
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

    public int SkillAmount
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

    // wrapper tương thích: giữ vùng dữ liệu nâng cấp theo API tiếng Trung cũ.
    public byte[] 气功_byte
    {
        get => DataBytes;
        set => DataBytes = value;
    }

    // wrapper tương thích: giữ mã khí công nâng cấp theo API tiếng Trung cũ.
    public int 气功ID
    {
        get => SkillId;
        set => SkillId = value;
    }

    // wrapper tương thích: giữ lượng khí công nâng cấp theo API tiếng Trung cũ.
    public int 气功量
    {
        get => SkillAmount;
        set => SkillAmount = value;
    }

    public SkillUpgradeMaterial()
    {
        DataBytes = new byte[4];
    }

    public SkillUpgradeMaterial(byte[] dataBytes)
    {
        DataBytes = dataBytes;
    }
}

// xetains the legacy type name for existing game-server call sites.
public class LoaiNangCapKhiCongThangThien : SkillUpgradeMaterial
{
	// Nghiệp vụ: khởi tạo cấu hình nâng cấp khí công thăng thiên mặc định.
	public LoaiNangCapKhiCongThangThien()
	{
	}

	// Nghiệp vụ: khởi tạo nâng cấp khí công thăng thiên từ dữ liệu byte.
	public LoaiNangCapKhiCongThangThien(byte[] dataBytes)
		: base(dataBytes)
	{
	}
}
