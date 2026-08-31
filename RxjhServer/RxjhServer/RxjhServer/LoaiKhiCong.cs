using System;

namespace xxjhServer;

public class LoaiKhiCong
{
    private byte[] _skillDataBytes;

    public int SkillId;

    public byte[] SkillDataBytes
    {
        get
        {
            return _skillDataBytes;
        }
        set
         {
            _skillDataBytes = value;
        }
    }

    public int SkillAmount
    {
        get
        {
            return BitConverter.ToInt16(SkillDataBytes, 0);
        }
        set
        {
            Buffer.BlockCopy(BitConverter.GetBytes(value), 0, SkillDataBytes, 0, 2);
        }
    }

    // wrapper tương thích: giữ mã khí công theo API tiếng Trung cũ.
    public int 气功ID
    {
        get => SkillId;
        set => SkillId = value;
    }

    // wrapper tương thích: giữ vùng dữ liệu byte khí công theo API tiếng Trung cũ.
    public byte[] 气功_byte
    {
        get => SkillDataBytes;
        set => SkillDataBytes = value;
    }

    // wrapper tương thích: giữ lượng khí công theo API tiếng Trung cũ.
    public int 气功量
    {
        get => SkillAmount;
        set => SkillAmount = value;
    }

	// Nghiệp vụ: khởi tạo đối tượng khí công mặc định.
	public LoaiKhiCong()
    {
    }

	// Nghiệp vụ: khởi tạo khí công từ dữ liệu byte đã lưu.
	public LoaiKhiCong(byte[] skillDataBytes)
    {
        SkillDataBytes = skillDataBytes;
    }
}
