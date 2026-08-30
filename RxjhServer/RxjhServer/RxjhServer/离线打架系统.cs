using System;

namespace xxjhServer;

public class 离线打架系统
{
	public static void 离线打架(Players player)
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
			if (player.CheDoOfflinePvP != 1 && player.Id_BangHoi == player.Id_BangHoi)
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
				if (player.CheDoOfflinePvP != 0 || num2 == -1)
				{
				player.SendAutoPickupPacket(player, num);
				}
			}
			float num3 = player.NhanVatToaDo_X - (float)player.ToaDoKhiTreoMayTuDong_X;
			float num4 = player.NhanVatToaDo_Y - (float)player.ToaDoKhiTreoMayTuDong_Y;
			double num5 = (int)Math.Sqrt((double)num3 * (double)num3 + (double)num4 * (double)num4);
			if ((int)num5 > World.离线挂机打怪范围)
			{
				player.OfflineCombatTargetPlayerId = 0;
				player.SendAutoPlayMovementPacket(player, player.ToaDoKhiTreoMayTuDong_X, player.ToaDoKhiTreoMayTuDong_Y, (float)num5);
			}
			else if ((long)player.HP_NhanVat <= 0L || player.PlayerDeath)
			{
			player.MoveCharacter(player.ToaDoKhiTreoMayTuDong_X, player.ToaDoKhiTreoMayTuDong_Y, player.NhanVatToaDo_Z, player.BanDoTreoMayTuDong);
				player.HP_NhanVat = player.NhanVatToiDa_HP;
				player.UpdateHealthManaSp();
				player.PlayerDeath = false;
			}
			else if (player.CheDoOfflinePvP == 1)
			{
				player.ApplyAutoPlayMedicine(player);
				player.AutoChuyenNghe(player);
				打架地图读取(player);
				player.OfflineCombatTargetPlayerId = 获取自动攻击NPC目标(player, player.ToaDoKhiTreoMayTuDong_X, player.ToaDoKhiTreoMayTuDong_Y);
				if (player.OfflineCombatTargetPlayerId < 10000)
				{
					player.SendAutoAttackPacket(player);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "离线打架出错:" + ex.Message);
		}
	}

	private static void 打架地图读取(Players player)
	{
		if (player.NhanVatToaDo_BanDo != 101)
		{
			int num = player.GetRandomNumber(350, 500);
			int num2 = player.GetRandomNumber(1100, 1250);
			player.ToaDoKhiTreoMayTuDong_X = num;
			player.ToaDoKhiTreoMayTuDong_Y = num2;
			player.BanDoTreoMayTuDong = 101;
			player.MoveCharacter(num, num2, 15f, 101);
			player.RefreshNearbyPlayers();
		}
	}

	public static int 获取自动攻击NPC目标(Players player, float float_0, float float_1)
	{
		int result = 0;
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (player.CheDoPKCuaNhanVat > 0 && value.HP_NhanVat > 0 && !value.PlayerDeath && !value.Client.IsOfflineTraining && player.IsPlayerWithinRange(60, value) && player.ID_ToanServerCuaNhanVat != value.ID_ToanServerCuaNhanVat)
			{
				result = value.ID_ToanServerCuaNhanVat;
			}
		}
		return result;
	}
}
