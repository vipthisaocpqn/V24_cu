namespace xxjhVer23;

public interface ICompetitionPlayer
{
	int ID_ToanServerCuaNhanVat { get; }

	string UserName { get; }

	int Player_Level { get; }

	int Player_Job_leve { get; }

	int Player_WuXun { get; }

	int Player_Job { get; }

	int Player_Zx { get; }

	int Player_Sex { get; }

	int Id_BangHoi { get; }

	string TenBangHoi { get; }

	int NhanVatToaDo_BanDo { get; }

	bool ExtremeArenaIsDeath { get; }

	int ExtremeArenaPoints { get; set; }

	// Nghiệp vụ: gửi thông báo nghiệp vụ tới giao diện người chơi trong cuộc thi.
	void SendSystemMessage(string msg, int msgType, string name);

	// Nghiệp vụ: di chuyển nhân vật tới vị trí event được chỉ định.
	void MoveCharacter(float x, float y, float z, int map);

	// Nghiệp vụ: cấp hoặc cập nhật vật phẩm nhiệm vụ cho nhân vật.
	void SetQuestItem(int itemId, int itemQuantity);

	void ExtremeArenaxeviveInPlace();

	void ExtremeArenaCentralxevive();

	void ExtremeArenaSetxewards(int competitionxesult, int totalDamage, int killCount, int deathCount, int participantCount, ref int points, ref int stampCount);

	void SendFullPacket(byte[] fullPacket);
}
