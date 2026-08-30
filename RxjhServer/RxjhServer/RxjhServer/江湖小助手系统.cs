using System;
using System.Collections.Generic;

namespace xxjhServer;

public class 江湖小助手系统
{
	// wrapper tương thích cho trợ lý giang hồ tự động.
	public static void 江湖小助手(Players player) => HandleJianghuAssistant(player);
	// Điều phối tính năng trợ lý giang hồ tự động cho nhân vật.
	public static void HandleJianghuAssistant(Players player)
	{
		try
		{
			if ((int)DateTime.Now.Subtract(player.ThoiGianTreoMayDanhQuai).TotalMilliseconds >= World.内挂打怪说话时间)
			{
				if (World.内挂打怪说话内容.Length != 0)
				{
					player.SendAutoPlayChat(player, World.内挂打怪说话内容);
				}
				player.ThoiGianTreoMayDanhQuai = DateTime.Now;
			}
			if (player.CheDoAuToDanhQuaiTroThu != 1)
			{
				return;
			}
			if (player.HP_NhanVat <= (int)((double)player.NhanVatToiDa_HP * 0.95) && (long)player.HP_NhanVat > 0L)
			{
				int sl = player.NhanVatToiDa_HP - player.HP_NhanVat;
				player.RestoreCharacterHealth(sl);
				player.ApplyCharacterPotionEffect(1000000102);
				player.UpdateHealthManaSp();
			}
			if (player.NhanVat_MP <= (int)((double)player.NhanVatToiDa_MP * 0.95) && (long)player.NhanVat_MP > 0L)
			{
				player.RestoreCharacterMana(20000);
				player.ApplyCharacterPotionEffect(1000000104);
				player.UpdateHealthManaSp();
			}
			long num = player.FindAutoPickupItem(player);
			if (num != 0L && World.ItmeTeM.ContainsKey(num))
			{
				int num2 = player.GetInventoryEmptySlot(player);
				if (player.CheDoAuToDanhQuaiTroThu != 0 || num2 == -1)
				{
				player.SendAutoPickupPacket(player, num);
				}
			}
			float num3 = player.NhanVatToaDo_X - (float)player.ToaDoKhiTreoMayTuDong_X;
			float num4 = player.NhanVatToaDo_Y - (float)player.ToaDoKhiTreoMayTuDong_Y;
			double num5 = (int)Math.Sqrt((double)num3 * (double)num3 + (double)num4 * (double)num4);
			if ((int)num5 > World.离线挂机打怪范围)
			{
				player.OfflineTrainingTargetMonsterId = 0;
				player.SendAutoPlayMovementPacket(player, player.ToaDoKhiTreoMayTuDong_X, player.ToaDoKhiTreoMayTuDong_Y, (float)num5);
				return;
			}
			if (player.CheDoAuToDanhQuaiTroThu == 1)
			{
				player.ApplyAutoPlayMedicine(player);
			}
			player.OfflineTrainingTargetMonsterId = 获取自动攻击NPC目标(player, player.ToaDoKhiTreoMayTuDong_X, player.ToaDoKhiTreoMayTuDong_Y);
			if (player.OfflineTrainingTargetMonsterId > 10000)
			{
				NpcClass npc = MapClass.GetNpc(player.NhanVatToaDo_BanDo, player.OfflineTrainingTargetMonsterId);
				if (npc != null && !npc.NPC死亡 && npc.xxjh_HP > 0)
				{
					float num6 = player.NhanVatToaDo_X - npc.xxjh_X;
					float num7 = player.NhanVatToaDo_Y - npc.xxjh_Y;
					double num8 = (int)Math.Sqrt((double)num6 * (double)num6 + (double)num7 * (double)num7);
					if ((int)num8 <= 30)
					{
						player.SendAutoAttackPacket(player);
					}
					else
					{
						player.SendAutoPlayMovementPacket(player, npc.xxjh_X, npc.xxjh_Y, (float)num8);
					}
				}
			}
			else
			{
				player.SendAutoAttackPacket(player);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "江湖小助手打怪出错:" + ex.Message);
		}
	}

	public static int 获取自动攻击NPC目标(Players player, float float_0, float float_1)
	{
		int result = 0;
		if (player.NpcList != null)
		{
			List<NpcClass> list = new List<NpcClass>();
			foreach (NpcClass value in player.NpcList.Values)
			{
				if (player.TryAutoAttackNpc(player, World.离线挂机打怪范围, value, float_0, float_1) && !value.NPC死亡 && value.IsNpc != 1 && value.xxjh_HP > 0)
				{
					list.Add(value);
				}
			}
			if (list.Count > 0)
			{
				int num = World.离线挂机打怪范围;
				foreach (NpcClass item in list)
				{
					float num2 = item.xxjh_X - player.NhanVatToaDo_X;
					float num3 = item.xxjh_Y - player.NhanVatToaDo_Y;
					float num4 = (float)Math.Sqrt(num2 * num2 + num3 * num3);
					if ((int)num4 < num)
					{
						num = (int)num4;
						result = item.FLD_INDEX;
					}
				}
				list.Clear();
			}
		}
		foreach (Players value2 in World.allConnectedChars.Values)
		{
			if (player.CheDoPKCuaNhanVat > 0 && value2.HP_NhanVat > 0 && value2.CheDoPKCuaNhanVat != 0 && !value2.PlayerDeath && !value2.Client.IsOfflineTraining && player.IsPlayerWithinRange(60, value2) && player.ID_ToanServerCuaNhanVat != value2.ID_ToanServerCuaNhanVat)
			{
				result = value2.ID_ToanServerCuaNhanVat;
			}
		}
		return result;
	}
}
