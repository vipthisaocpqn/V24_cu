using System;
using xxjhServer.DbClss;
using xxjhServer.HelperTools;

namespace xxjhServer;

public class MissionClass : IDisposable
{
	// wrapper tương thích cho nhiệm vụ chuyển cấp mười một.
	public void 十一转任务(int questId, int operationId, int missionStageId) => HandlePromotionEleven(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp mười hai.
	public void 十二转任务(int questId, int operationId, int missionStageId) => HandlePromotionTwelve(questId, operationId, missionStageId);
	// wrapper tương thích cho cập nhật phase nhiệm vụ.
	public void 设置任务(int questId, int missionStageId) => SetMissionStage(questId, missionStageId);
	// wrapper tương thích cho nhiệm vụ bí mật Ngưng Thần Châu.
	public void 凝神珠秘密(int questId, int operationId, int missionStageId) => HandleConcentrationOrbSecret(questId, operationId, missionStageId);
	private Players Play;

	public MissionClass(Players Playr)
	{
		Play = Playr;
	}

	// Nghiệp vụ: giải phóng tham chiếu nhân vật khi kết thúc vòng đời xử lý nhiệm vụ.
	public void Dispose()
	{
		Play = null;
	}

	// Điều phối packet thao tác nhiệm vụ từ client.
	// Nghiệp vụ: phân tích packet nhiệm vụ và điều phối thao tác tương ứng.
	// Nghiệp vụ: phân tích packet nhiệm vụ và điều phối xử lý chuyển chức tương ứng.
	public void HandleMissionPacket(byte[] data, int length)
	{
		Play.ModifyPacket(data, length);
		int num = BitConverter.ToUInt16(data, 10);
		int num2 = BitConverter.ToUInt16(data, 12);
		int 任务阶段ID = BitConverter.ToInt16(data, 14);
		switch (num)
		{
		case 18:
			HandlePromotionOne(num, num2, 任务阶段ID);
			return;
		case 11:
			HandlePromotionTwoGood(num, num2, 任务阶段ID);
			return;
		case 12:
			HandlePromotionTwoEvil(num, num2, 任务阶段ID);
			return;
		case 45:
			HandlePromotionThreeGood(num, num2, 任务阶段ID);
			return;
		case 46:
			HandlePromotionThreeEvil(num, num2, 任务阶段ID);
			return;
		case 73:
			HandlePromotionFourGood(num, num2, 任务阶段ID);
			return;
		case 74:
		case 81:
		case 82:
			HandlePromotionFourEvil(num, num2, 任务阶段ID);
			return;
		case 178:
			HandlePromotionFive(num, num2, 任务阶段ID);
			return;
		case 300:
			HandlePromotionSix(num, num2, 任务阶段ID);
			return;
		case 301:
			HandlePromotionSeven(num, num2, 任务阶段ID);
			return;
		case 400:
		case 401:
		case 402:
		case 403:
		case 404:
		case 405:
		case 406:
		case 407:
		case 408:
		case 410:
			HandlePromotionEight(num, num2, 任务阶段ID);
			return;
		case 615:
		case 617:
		case 620:
			HandlePromotionNine(num, num2, 任务阶段ID);
			return;
		case 748:
		case 749:
		case 750:
			HandlePromotionTen(num, num2, 任务阶段ID);
			return;
		case 790:
			HandlePromotionEleven(num, num2, 任务阶段ID);
			return;
		case 791:
			HandlePromotionTwelve(num, num2, 任务阶段ID);
			return;
		case 9202:
			HandleConcentrationOrbSecret(num, num2, 任务阶段ID);
			return;
		case 1002:
			HandlePetPromotionOne(num, num2, 任务阶段ID);
			return;
		case 1003:
			HandlePetPromotionTwoGood(num, num2, 任务阶段ID);
			return;
		case 1004:
			HandlePetPromotionTwoEvil(num, num2, 任务阶段ID);
			return;
		case 1005:
			HandlePetPromotionThreeGood(num, num2, 任务阶段ID);
			return;
		case 1006:
			HandlePetPromotionThreeEvil(num, num2, 任务阶段ID);
			return;
		}
		if (num2 == 1)
		{
			BuildMissionHint(num, 11, 任务阶段ID);
		}
		if (num2 == 3)
		{
			BuildMissionHint(num, 31, 任务阶段ID);
		}
		if (num2 == 5)
		{
			BuildMissionHint(num, 51, 任务阶段ID);
		}
	}

	// Xử lý nhiệm vụ chuyển cấp một của linh thú.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp một của linh thú.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp linh thú lần một.
	public void HandlePetPromotionOne(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.人物灵兽 == null)
			{
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else if (Play.人物灵兽.FLD_LEVEL < 15 || Play.人物灵兽.FLD_JOB_LEVEL != 0)
			{
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
			Play.ChangePetProfession(0, 1);
			BuildMissionHint(missionId, 21, 1);
			Play.人物灵兽.CalculateBaseStats();
			Play.UpdatePetHealthManaSp();
			Play.UpdatePetSkillsAndStatus();
			Play.UpdatePetWeight();
			Play.UpdateSummonedPetEquipmentDisplay(Play);
			Play.SendCharacterMissionData();
			Play.SendSystemMessage("灵兽1转成功", 10, "系统提示");
			break;
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp hai chính phái của linh thú.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp hai chính phái của linh thú.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp linh thú chính phái lần hai.
	public void HandlePetPromotionTwoGood(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.人物灵兽 == null)
			{
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else if (Play.人物灵兽.FLD_LEVEL < 50 || Play.人物灵兽.FLD_JOB_LEVEL != 1)
			{
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
			Play.ChangePetProfession(1, 2);
			BuildMissionHint(missionId, 21, 1);
			Play.人物灵兽.CalculateBaseStats();
			Play.UpdatePetHealthManaSp();
			Play.UpdatePetSkillsAndStatus();
			Play.UpdatePetWeight();
			Play.UpdateSummonedPetEquipmentDisplay(Play);
			Play.SendCharacterMissionData();
			Play.SendSystemMessage("灵兽2转成功", 10, "系统提示");
			break;
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp hai tà phái của linh thú.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp hai tà phái của linh thú.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp linh thú tà phái lần hai.
	public void HandlePetPromotionTwoEvil(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.人物灵兽 == null)
			{
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else if (Play.人物灵兽.FLD_LEVEL < 50 || Play.人物灵兽.FLD_JOB_LEVEL != 1)
			{
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
			Play.ChangePetProfession(2, 2);
			BuildMissionHint(missionId, 21, 1);
			Play.人物灵兽.CalculateBaseStats();
			Play.UpdatePetHealthManaSp();
			Play.UpdatePetSkillsAndStatus();
			Play.UpdatePetWeight();
			Play.UpdateSummonedPetEquipmentDisplay(Play);
			Play.SendCharacterMissionData();
			Play.SendSystemMessage("灵兽2转成功", 10, "系统提示");
			break;
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp ba chính phái của linh thú.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp ba chính phái của linh thú.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp linh thú chính phái lần ba.
	public void HandlePetPromotionThreeGood(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.人物灵兽 == null)
			{
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else if (Play.人物灵兽.FLD_LEVEL < 75 || Play.人物灵兽.FLD_JOB_LEVEL != 2)
			{
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
			Play.ChangePetProfession(1, 3);
			BuildMissionHint(missionId, 21, 1);
			Play.人物灵兽.CalculateBaseStats();
			Play.UpdatePetHealthManaSp();
			Play.UpdatePetSkillsAndStatus();
			Play.UpdatePetWeight();
			Play.UpdateSummonedPetEquipmentDisplay(Play);
			Play.SendCharacterMissionData();
			Play.SendSystemMessage("灵兽3转成功", 10, "系统提示");
			break;
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp ba tà phái của linh thú.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp ba tà phái của linh thú.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp linh thú tà phái lần ba.
	public void HandlePetPromotionThreeEvil(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.人物灵兽 == null)
			{
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else if (Play.人物灵兽.FLD_LEVEL < 75 || Play.人物灵兽.FLD_JOB_LEVEL != 2)
			{
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
			Play.ChangePetProfession(2, 3);
			BuildMissionHint(missionId, 21, 1);
			Play.人物灵兽.CalculateBaseStats();
			Play.UpdatePetHealthManaSp();
			Play.UpdatePetSkillsAndStatus();
			Play.UpdatePetWeight();
			Play.UpdateSummonedPetEquipmentDisplay(Play);
			Play.SendCharacterMissionData();
			Play.SendSystemMessage("灵兽3转成功", 10, "系统提示");
			break;
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Tạo phản hồi hướng dẫn cho thao tác nhiệm vụ của nhân vật.
	// Nghiệp vụ: tạo và gửi thông báo hướng dẫn tiến độ nhiệm vụ.
	// Nghiệp vụ: tạo và gửi hướng dẫn cho bước nhiệm vụ hiện tại.
	public void BuildMissionHint(int missionId, int operationId, int missionStageId)
	{
		int missionIdentifier = missionId; int operationCode = operationId; int missionStage = missionStageId;
		byte[] array = Converter.hexStringToByte("AA551400000084000600120033000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(missionIdentifier), 0, array, 10, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(operationCode), 0, array, 12, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(missionStage), 0, array, 14, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(Play.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Play.Client != null)
		{
			Play.Client.Send(array, array.Length);
		}
	}

	// Xử lý nhiệm vụ chuyển cấp một của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp một của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp nhân vật lần một.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển chức lần một của nhân vật.
	public void HandlePromotionOne(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 10 || Play.Player_Job_leve >= 1)
			{
				Play.SendSystemMessage("申请[一]转职必须是10级。");
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
			if (Play.Player_Level >= 10 && Play.Player_Job_leve < 1 && Play.HasJobChangeWeapon())
			{
				Play.ChangeCharacterClass(0, 1);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.LearnNewQigong(5, 0);
				Play.UpdatePlayerData(Play);
				Play.更新装备效果to(Play, Play);
				Play.UpdateSkillsAndStatus();
			}
			break;
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp hai chính phái của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp hai chính phái của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp chính phái lần hai.
	// Nghiệp vụ: xử lý chuyển chức lần hai cho nhân vật chính phái.
	public void HandlePromotionTwoGood(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 35 || Play.Player_Job_leve != 1 || Play.Player_Zx != 0)
			{
				Play.SendSystemMessage("申请[二]转职必须是35级一转。");
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 35 || Play.Player_Job_leve >= 2 || Play.Player_Zx != 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(1, 2);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.LearnNewQigong(6, 0);
				Play.GoddessSkillPoints += 5;
				Play.UpdatePlayerData(Play);
				Play.更新装备效果to(Play, Play);
				Play.UpdateSkillsAndStatus();
				if (World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(900000401, num, 20, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp hai tà phái của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp hai tà phái của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp tà phái lần hai.
	// Nghiệp vụ: xử lý chuyển chức lần hai cho nhân vật tà phái.
	public void HandlePromotionTwoEvil(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 35 || Play.Player_Job_leve != 1 || Play.Player_Zx != 0)
			{
				Play.SendSystemMessage("申请[二]转职必须是35级一转。");
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 35 || Play.Player_Job_leve >= 2 || Play.Player_Zx != 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(2, 2);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.LearnNewQigong(6, 0);
				Play.GoddessSkillPoints += 5;
				Play.UpdatePlayerData(Play);
				Play.更新装备效果to(Play, Play);
				Play.UpdateSkillsAndStatus();
				if (World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(900000401, num, 20, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp ba chính phái.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp ba chính phái của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp chính phái lần ba.
	// Nghiệp vụ: xử lý chuyển chức lần ba cho nhân vật chính phái.
	public void HandlePromotionThreeGood(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 60 || Play.Player_Job_leve != 2 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[三]转职必须是60级二转。");
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 60 || Play.Player_Job_leve >= 3 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 3);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.LearnNewQigong(7, 0);
				Play.GoddessSkillPoints += 5;
				Play.UpdateSkillsAndStatus();
				Play.InitializeEquippedItems();
				Play.UpdatePlayerData(Play);
				if (Play.Player_Job == 8)
				{
					Play.AddItemWithAttributes(1000000564, num, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				int num2 = Play.GetInventoryEmptySlot(Play);
				if (num2 != -1 && World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000518, num2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp ba tà phái.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp ba tà phái của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp tà phái lần ba.
	// Nghiệp vụ: xử lý chuyển chức lần ba cho nhân vật tà phái.
	public void HandlePromotionThreeEvil(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 60 || Play.Player_Job_leve != 2 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[三]转职必须是60级二转。");
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 60 || Play.Player_Job_leve >= 3 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 3);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.LearnNewQigong(7, 0);
				Play.GoddessSkillPoints += 5;
				Play.UpdatePlayerData(Play);
				Play.UpdateSkillsAndStatus();
				if (Play.Player_Job == 8)
				{
					Play.AddItemWithAttributes(1000000564, num, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				int num2 = Play.GetInventoryEmptySlot(Play);
				if (num2 != -1 && World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000518, num2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp bốn chính phái.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp bốn chính phái của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp chính phái lần bốn.
	// Nghiệp vụ: xử lý chuyển chức lần bốn cho nhân vật chính phái.
	public void HandlePromotionFourGood(int missionId, int operationId, int missionStageId)
	{
		if (operationId == 1)
		{
			if (Play.Player_Level < 80 || Play.Player_Job_leve != 3 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[四]转职必须是80级三转。");
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
		}
		switch (operationId)
		{
		case 2:
		{
			if (Play.Player_Level < 80 || Play.Player_Job_leve >= 4 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 4);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.LearnNewQigong(8, 0);
				Play.LearnNewQigong(9, 0);
				Play.SendFourthJobSkillBook(num);
				Play.GoddessSkillPoints += 5;
				Play.UpdatePlayerData(Play);
				Play.UpdateSkillsAndStatus();
				int num2 = Play.GetInventoryEmptySlot(Play);
				if (num2 != -1 && World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000519, num2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp bốn tà phái.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp bốn tà phái của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp tà phái lần bốn.
	// Nghiệp vụ: xử lý chuyển chức lần bốn cho nhân vật tà phái.
	public void HandlePromotionFourEvil(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 80 || Play.Player_Job_leve != 3 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[四]转职必须是80级三转。");
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 80 || Play.Player_Job_leve >= 4 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 4);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.LearnNewQigong(8, 0);
				Play.LearnNewQigong(9, 0);
				Play.SendFourthJobSkillBook(num);
				Play.GoddessSkillPoints += 5;
				Play.UpdatePlayerData(Play);
				Play.UpdateSkillsAndStatus();
				int num2 = Play.GetInventoryEmptySlot(Play);
				if (num2 != -1 && World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000519, num2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp năm của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp năm của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp lần năm.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển chức lần năm.
	public void HandlePromotionFive(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 100 || Play.Player_Job_leve != 4 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[五]转职必须是100级四转。");
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 100 || Play.Player_Job_leve >= 5 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 5);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.LearnNewQigong(10, 0);
				Play.LearnSkill(0, 25);
				Play.LearnSkill(0, 26);
				Play.LearnSkill(0, 27);
				Play.UpdatePlayerData(Play);
				Play.UpdateExperienceAndTraining();
				Play.GoddessSkillPoints += 5;
				Play.UpdateSkillsAndStatus();
				if (World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000520, num, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp sáu của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp sáu của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp lần sáu.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển chức lần sáu.
	public void HandlePromotionSix(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 115 || Play.Player_Job_leve != 5 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[升天一]转职必须是110级五转。");
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 115 || Play.Player_Job_leve >= 6 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 6);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.SendSixthJobSkillBook(num);
				Play.UpdatePlayerData(Play);
				Play.UpdateExperienceAndTraining();
				Play.InitializeEquippedItems();
				Play.GoddessSkillPoints += 5;
				Play.UpdateSkillsAndStatus();
				int num2 = Play.GetInventoryEmptySlot(Play);
				if (num2 != -1 && World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000521, num2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp bảy của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp bảy của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp lần bảy.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển chức lần bảy.
	public void HandlePromotionSeven(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 120 || Play.Player_Job_leve != 6 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[升天二]转职必须是120级升天一。");
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 120 || Play.Player_Job_leve >= 7 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 7);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.SendSeventhJobSkillBook(num);
				Play.UpdatePlayerData(Play);
				Play.UpdateExperienceAndTraining();
				Play.InitializeEquippedItems();
				Play.GoddessSkillPoints += 10;
				Play.UpdateSkillsAndStatus();
				int num2 = Play.GetInventoryEmptySlot(Play);
				if (num2 != -1 && World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000534, num2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp tám của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp tám của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp lần tám.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển chức lần tám.
	public void HandlePromotionEight(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 130 || Play.Player_Job_leve != 7 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[升天三]转职必须是130级升天二。");
				BuildMissionHint(missionId, 12, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 130 || Play.Player_Job_leve >= 8 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 8);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.SendEighthJobSkillBook(num);
				Play.UpdatePlayerData(Play);
				Play.UpdateExperienceAndTraining();
				Play.InitializeEquippedItems();
				Play.GoddessSkillPoints += 10;
				Play.UpdateSkillsAndStatus();
				int num2 = Play.GetInventoryEmptySlot(Play);
				if (num2 != -1 && World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000515, num2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp chín của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp chín của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp lần chín.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển chức lần chín.
	public void HandlePromotionNine(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 140 || Play.Player_Job_leve != 8 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[升天四]转职必须是140级升天三。");
				BuildMissionHint(missionId, 10, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 140 || Play.Player_Job_leve >= 9 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 9);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.GoddessSkillPoints += 10;
				Play.SendNinthJobSkillBook(num);
				Play.UpdatePlayerData(Play);
				Play.UpdateExperienceAndTraining();
				Play.InitializeEquippedItems();
				Play.UpdateSkillsAndStatus();
				int num2 = Play.GetInventoryEmptySlot(Play);
				if (num2 != -1 && World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000526, num2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp mười của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp mười của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp lần mười.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển chức lần mười.
	public void HandlePromotionTen(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 150 || Play.Player_Job_leve != 9 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[升天五]转职必须是150级升天四。");
				BuildMissionHint(missionId, 10, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 150 || Play.Player_Job_leve >= 10 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 10);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.GoddessSkillPoints += 10;
				Play.SendTenthJobSkillBook(num);
				Play.UpdatePlayerData(Play);
				Play.UpdateExperienceAndTraining();
				Play.InitializeEquippedItems();
				Play.UpdateSkillsAndStatus();
				int num2 = Play.GetInventoryEmptySlot(Play);
				if (num2 != -1 && World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000525, num2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp mười một của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp mười một của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp lần mười một.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển chức lần mười một.
	public void HandlePromotionEleven(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 160 || Play.Player_Job_leve != 10 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[升天六]转职必须是160级升天五。");
				BuildMissionHint(missionId, 10, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 160 || Play.Player_Job_leve >= 11 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 11);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.GoddessSkillPoints += 10;
				Play.SendEleventhJobSkillBook(num);
				Play.UpdatePlayerData(Play);
				Play.UpdateExperienceAndTraining();
				Play.InitializeEquippedItems();
				Play.UpdateSkillsAndStatus();
				int num2 = Play.GetInventoryEmptySlot(Play);
				if (num2 != -1 && World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000529, num2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Xử lý nhiệm vụ chuyển cấp mười hai của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển cấp mười hai của nhân vật.
	// Nghiệp vụ: xử lý nhiệm vụ chuyển chức lần mười hai.
	public void HandlePromotionTwelve(int missionId, int operationId, int missionStageId)
	{
		switch (operationId)
		{
		case 1:
			if (Play.Player_Level < 170 || Play.Player_Job_leve != 11 || Play.Player_Zx == 0)
			{
				Play.SendSystemMessage("申请[升天七]转职必须是170级升天六。");
				BuildMissionHint(missionId, 10, missionStageId);
			}
			else
			{
				BuildMissionHint(missionId, 11, missionStageId);
			}
			break;
		case 2:
		{
			if (Play.Player_Level < 170 || Play.Player_Job_leve >= 12 || Play.Player_Zx == 0 || !Play.HasJobChangeWeapon())
			{
				break;
			}
			int num = Play.GetInventoryEmptySlot(Play);
			if (num != -1)
			{
				Play.ChangeCharacterClass(Play.Player_Zx, 12);
				Play.SendJobChangeWeapon();
				BuildMissionHint(missionId, 21, 1);
				SetMissionStage(missionId, 1);
				Play.GoddessSkillPoints += 28;
				Play.SendTwelfthJobSkillBook(num);
				Play.StoreCounterQigong();
				Play.UpdatePlayerData(Play);
				Play.UpdateExperienceAndTraining();
				Play.InitializeEquippedItems();
				Play.UpdateSkillsAndStatus();
				int num2 = Play.GetInventoryEmptySlot(Play);
				if (num2 != -1 && World.GoiQuaTangKhiChuyenChuc != 0)
				{
					Play.AddItemWithAttributes(1008000529, num2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
			}
			else
			{
				Play.SendSystemMessage("背包空位不足。");
				BuildMissionHint(missionId, 31, missionStageId);
			}
			break;
		}
		case 3:
			BuildMissionHint(missionId, 31, missionStageId);
			break;
		case 4:
			if (Play.NhiemVu.ContainsKey(missionId))
			{
				Play.NhiemVu.TryRemove(missionId, out var _);
			}
			BuildMissionHint(missionId, 41, missionStageId);
			break;
		case 5:
			BuildMissionHint(missionId, 51, missionStageId);
			break;
		}
	}

	// Cập nhật trạng thái phase nhiệm vụ của nhân vật.
	// Nghiệp vụ: cập nhật phase hiện tại của nhiệm vụ nhân vật.
	// Nghiệp vụ: cập nhật trạng thái hoàn thành của bước nhiệm vụ chuyển chức.
	public void SetMissionStage(int missionId, int missionStageId)
	{
		if (Play.NhiemVu.TryGetValue(missionId, out var value))
		{
			value.ActiveStageId = missionStageId;
			return;
		}
		QuestDefinition questDefinition = new QuestDefinition();
		questDefinition.ActiveQuestId = missionId;
		questDefinition.ActiveStageId = missionStageId;
		if (!Play.NhiemVu.ContainsKey(missionId))
		{
			Play.NhiemVu.TryAdd(missionId, questDefinition);
		}
	}

	// Xử lý nhiệm vụ bí mật Ngưng Thần Châu.
	// Nghiệp vụ: xử lý nhánh bí mật của nhiệm vụ Ngưng Thần Châu.
	public void HandleConcentrationOrbSecret(int missionId, int operationId, int missionStageId)
	{
		if (missionStageId == 0)
		{
			switch (operationId)
			{
			case 1:
				BuildMissionHint(missionId, 11, missionStageId);
				break;
			case 2:
				BuildMissionHint(missionId, 21, missionStageId);
				设置任务(missionId, 1);
				break;
			case 3:
				BuildMissionHint(missionId, 31, missionStageId);
				break;
			}
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		for (int i = 0; i < 36; i++)
		{
			if (BitConverter.ToInt32(Play.TuiOTrangBi[i].物品ID, 0) == 1000000161)
			{
				num = 1;
			}
			else if (BitConverter.ToInt32(Play.TuiOTrangBi[i].物品ID, 0) == 1000000162)
			{
				num2 = 1;
			}
			else if (BitConverter.ToInt32(Play.TuiOTrangBi[i].物品ID, 0) == 1000000163)
			{
				num3 = 1;
			}
			else if (BitConverter.ToInt32(Play.TuiOTrangBi[i].物品ID, 0) == 1000000164)
			{
				num4 = 1;
			}
			else if (BitConverter.ToInt32(Play.TuiOTrangBi[i].物品ID, 0) == 1000000199)
			{
				num5 = 1;
			}
		}
		if (num == 0 || num2 == 0 || num3 == 0 || num4 == 0 || num5 == 0)
		{
			BuildMissionHint(missionId, 12, missionStageId);
			return;
		}
		for (int j = 0; j < 36; j++)
		{
			if (BitConverter.ToInt32(Play.TuiOTrangBi[j].物品ID, 0) == 1000000161)
			{
				Play.xemoveItem(j, 1);
			}
			else if (BitConverter.ToInt32(Play.TuiOTrangBi[j].物品ID, 0) == 1000000162)
			{
				Play.xemoveItem(j, 1);
			}
			else if (BitConverter.ToInt32(Play.TuiOTrangBi[j].物品ID, 0) == 1000000163)
			{
				Play.xemoveItem(j, 1);
			}
			else if (BitConverter.ToInt32(Play.TuiOTrangBi[j].物品ID, 0) == 1000000164)
			{
				Play.xemoveItem(j, 1);
			}
			else if (BitConverter.ToInt32(Play.TuiOTrangBi[j].物品ID, 0) == 1000000199)
			{
				Play.xemoveItem(j, 1);
			}
		}
		Play.AddItem(BitConverter.GetBytes(xxjhClass.GetDBItmeId()), BitConverter.GetBytes(1000000365), Play.GetInventoryEmptySlot(Play), BitConverter.GetBytes(1), new byte[60]);
		BuildMissionHint(missionId, 11, 2);
		SetMissionStage(missionId, 3);
	}

	// wrapper tương thích cho packet nhiệm vụ, giữ entry point legacy của client.
	public void 任务(byte[] data, int length) => HandleMissionPacket(data, length);
	// wrapper tương thích cho nhiệm vụ chuyển cấp ba chính phái và chuyển tiếp sang English handler.
	public void 三转任务正(int questId, int operationId, int missionStageId) => HandlePromotionThreeGood(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp ba tà phái và chuyển tiếp sang English handler.
	public void 三转任务邪(int questId, int operationId, int missionStageId) => HandlePromotionThreeEvil(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp bốn chính phái và chuyển tiếp sang English handler.
	public void 四转任务正(int questId, int operationId, int missionStageId) => HandlePromotionFourGood(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp bốn tà phái và chuyển tiếp sang English handler.
	public void 四转任务邪(int questId, int operationId, int missionStageId) => HandlePromotionFourEvil(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp năm.
	public void 五转任务(int questId, int operationId, int missionStageId) => HandlePromotionFive(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp sáu.
	public void 六转任务(int questId, int operationId, int missionStageId) => HandlePromotionSix(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp bảy.
	public void 七转任务(int questId, int operationId, int missionStageId) => HandlePromotionSeven(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp tám.
	public void 八转任务(int questId, int operationId, int missionStageId) => HandlePromotionEight(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp chín.
	public void 九转任务(int questId, int operationId, int missionStageId) => HandlePromotionNine(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp mười.
	public void 十转任务(int questId, int operationId, int missionStageId) => HandlePromotionTen(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp một linh thú.
	public void 灵兽一转任务(int questId, int operationId, int missionStageId) => HandlePetPromotionOne(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp hai chính phái linh thú.
	public void 灵兽二转正(int questId, int operationId, int missionStageId) => HandlePetPromotionTwoGood(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp hai tà phái linh thú.
	public void 灵兽二转邪(int questId, int operationId, int missionStageId) => HandlePetPromotionTwoEvil(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp ba chính phái linh thú.
	public void 灵兽三转正(int questId, int operationId, int missionStageId) => HandlePetPromotionThreeGood(questId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp ba tà phái linh thú.
	public void 灵兽三转邪(int questId, int operationId, int missionStageId) => HandlePetPromotionThreeEvil(questId, operationId, missionStageId);
	// wrapper tương thích cho hướng dẫn nhiệm vụ.
	public void 任务提示(int missionId, int operationId, int missionStageId) => BuildMissionHint(missionId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp một nhân vật.
	public void 一转任务(int missionId, int operationId, int missionStageId) => HandlePromotionOne(missionId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp hai chính phái.
	public void 二转任务正(int missionId, int operationId, int missionStageId) => HandlePromotionTwoGood(missionId, operationId, missionStageId);
	// wrapper tương thích cho nhiệm vụ chuyển cấp hai tà phái.
	public void 二转任务邪(int missionId, int operationId, int missionStageId) => HandlePromotionTwoEvil(missionId, operationId, missionStageId);
}
