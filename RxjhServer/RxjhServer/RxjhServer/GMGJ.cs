using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using xxjhServer.DbClss;

namespace xxjhServer;

public class GMGJ : Form
{
	private string string_0;

	private string string_1;

	private string string_2;

	private string string_3;

	private string string_4;

	private string string_5;

	private string string_6;

	private string string_7;

	private GroupBox groupBox1;

	private Button button1;

	private Label label2;

	private Label label1;

	private ComboBox comboBox12;

	private ComboBox comboBox11;

	private ListBox mb;

	private StatusStrip statusStrip1;

	private ToolStripStatusLabel toolStripStatusLabel1;

	private ToolStripStatusLabel tishi;

	private Label label5;

	private ComboBox comboBox19;

	private TextBox textBox68;

	private TextBox textBox67;

	private TextBox textBox66;

	private TextBox textBox65;

	private TextBox textBox63;

	private ComboBox comboBox18;

	private ComboBox comboBox17;

	private ComboBox comboBox16;

	private ComboBox comboBox15;

	private ComboBox comboBox14;

	private ComboBox comboBox13;

	private Label label46;

	private Label label45;

	private Label label44;

	private Label label43;

	private Label label41;

	private Label label7;

	private GroupBox groupBox2;

	private Button button2;

	private Label label9;

	private TextBox textBox2;

	private Button button5;

	private Button button3;

	private Button button6;

	private Label label12;

	private Label label11;

	private Label label10;

	private Button button10;

	private Button button9;

	private Button button8;

	private TextBox textBox6;

	private TextBox textBox5;

	private TextBox textBox4;

	private Button button13;

	private Button button12;

	private Label label14;

	private Button button18;

	private Button button17;

	private Button button16;

	private Button button15;

	private Button button14;

	private Button button19;

	private TextBox textBox8;

	private Label label6;

	private Button button32;

	private Button button31;

	private Button button30;

	private Button button29;

	private Button button28;

	private Button button27;

	private Button button26;

	private Button button25;

	private Button button24;

	private Button button23;

	private Button button21;

	private Button button34;

	private Button button33;

	private Button button38;

	private TextBox textBox11;

	private Label label17;

	private TextBox textBox13;

	private GroupBox groupBox3;

	private Button button35;

	private TextBox textBox3;

	private Button button4;

	private Label label8;

	private Button button7;

	private Label label15;

	private ListBox listBox2;

	private Label label18;

	private Button button11;

	private TextBox textBox1;

	private TextBox textBox7;

	private Label label4;

	private Button button_3;

	private TextBox textBox_9;

	private Label label_10;

	private Button button_1;

	private Label label_5;

	private TextBox textBox_4;

	private TextBox textBox64;

	private Label label16;

	private TextBox textBoxJH;

	private Label label22;

	private TextBox textBoxZH;

	private Label label20;

	private TextBox textBoxChuHun;

	private Label label19;

	private Button button41;

	private TextBox textBox16;

	private Label label24;

	private Label label25;

	private TextBox textBox17;

	private Label label21;

	public string username
	{
		get
		{
			return string_0;
		}
		set
		{
			string_0 = value;
		}
	}

	public string Player_Level
	{
		get
		{
			return string_1;
		}
		set
		{
			string_1 = value;
		}
	}

	public string Player_Job
	{
		get
		{
			return string_2;
		}
		set
		{
			string_2 = value;
		}
	}

	public string Player_Zx
	{
		get
		{
			return string_3;
		}
		set
		{
			string_3 = value;
		}
	}

	public string Player_Job_leve
	{
		get
		{
			return string_4;
		}
		set
		{
			string_4 = value;
		}
	}

	public string 转生次数
	{
		get
		{
			return string_5;
		}
		set
		{
			string_5 = value;
		}
	}

	public string Player_Sex
	{
		get
		{
			return string_6;
		}
		set
		{
			string_6 = value;
		}
	}

	public string 人物经验
	{
		get
		{
			return string_7;
		}
		set
		{
			string_7 = value;
		}
	}

	/// <summary>
	/// 【GMGJ()】(hàm dựng form) — Khởi tạo form GM chính.
	/// Chức năng: InitializeComponent; đổ dữ liệu nhân vật đang chọn vào textbox (tên/level/nghề/chính-tà/giới tính);
	/// đặt lời nhắc tishi, đặt combobox 13-19 = "无"/"不绑" (không gắn thuộc tính/ không绑定 mặc định).
	/// Liên quan: InitializeComponent, GMGJ_Load, button1_Click (gửi item).
	/// </summary>
	public GMGJ()
	{
		InitializeComponent();
		textBox1.Text = username;
		textBox6.Text = Player_Level;
		textBox8.Text = Player_Job;
		textBox4.Text = Player_Zx;
		textBox5.Text = Player_Job_leve;
		textBox3.Text = Player_Sex;
		tishi.Text = "请认真仔细填写，Xác nhận后即可生效！";
		comboBox13.Text = "无";
		comboBox14.Text = "无";
		comboBox15.Text = "无";
		comboBox16.Text = "无";
		comboBox17.Text = "无";
		comboBox18.Text = "无";
		comboBox19.Text = "不绑";
	}

	/// <summary>
	/// 【comboBox11_SelectedIndexChanged】— Chọn loại trang bị/vật phẩm → nạp danh sách item theo loại.
	/// Chức năng: map tên loại tiếng Trung (武器/衣服/护手/鞋子/内甲/项链/耳环/戒指/披风/门派战甲/召唤符/灵宠/石头/幸运符/盒子/气功书/技能书/礼包/宠物甲盔环/其他)
	/// sang mã FLD_RESIDE2, SELECT TBL_XWWL_ITEM theo mã → nạp tên vào mb và PID vào comboBox12.
	/// Liên quan: listBox3_SelectedIndexChanged, DBA.GetDBToDataTable, button1_Click.
	/// </summary>
	private void comboBox11_SelectedIndexChanged(object sender, EventArgs e)
	{
		string text = "";
		switch (comboBox11.Text)
		{
		case "武器":
			text = "4";
			break;
		case "衣服":
			text = "1";
			break;
		case "护手":
			text = "2";
			break;
		case "鞋子":
			text = "5";
			break;
		case "内甲":
			text = "6";
			break;
		case "项链":
			text = "7";
			break;
		case "耳环":
			text = "8";
			break;
		case "戒指":
			text = "10";
			break;
		case "男/女披风":
			text = "12";
			break;
		case "门派战甲":
			text = "14";
			break;
		case "灵兽召唤符":
			text = "15";
			break;
		case "召唤书/碎片/弓箭":
			text = "13";
			break;
		case "灵宠类":
			text = "16";
			break;
		case "石头类":
			text = "11";
			break;
		case "幸运符":
			text = "18";
			break;
		case "盒子/箱子":
			text = "17";
			break;
		case "气功书":
			text = "19";
			break;
		case "技能书":
			text = "1972";
			break;
		case "礼包传书卷":
			text = "20";
			break;
		case "宠物甲":
			text = "23";
			break;
		case "宠物盔":
			text = "24";
			break;
		case "宠物环":
			text = "25";
			break;
		case "其他":
			text = "0";
			break;
		}
		mb.Items.Clear();
		comboBox12.Items.Clear();
		string sqlCommand = "select * from TBL_XWWL_ITEM where FLD_RESIDE2='" + text + "'";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "PublicDb");
		for (int i = 0; i < dBToDataTable.Rows.Count; i++)
		{
			mb.Items.Add(dBToDataTable.Rows[i]["FLD_NAME"].ToString());
			comboBox12.Items.Add(dBToDataTable.Rows[i]["FLD_PID"].ToString());
		}
	}

	/// <summary>
	/// 【listBox3_SelectedIndexChanged】— Chọn tên item trong danh sách → đồng bộ PID sang comboBox12.
	/// Chức năng: comboBox12.SelectedIndex = mb.SelectedIndex (giữ cặp tên/PID khớp nhau).
	/// Liên quan: comboBox11_SelectedIndexChanged, button1_Click.
	/// </summary>
	private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
	{
		comboBox12.SelectedIndex = mb.SelectedIndex;
	}

	/// <summary>
	/// 【method_0】(bảng mã thuộc tính) — Mã hóa tên thuộc tính tiếng Trung + giá trị thành mã int.
	/// Chức năng: switch tên (升级成功率90000000/攻击10000000/防御20000000/武功防御110000000/药品2000000000/精炼蓝红2010000000/
	/// 回避60000000/追加伤害100000000/气功等级80000000/内功40000000/武功攻击70000000/经验150000000/精炼追加生命1020000000/生命30000000...)
	/// cộng int_0 → mã thuộc tính; lỗi trả 0.
	/// Liên quan: button1_Click (dùng khi gửi item), tương tự 属性选择 của xWSXB.
	/// </summary>
	private int method_0(string string_8, int int_0)
	{
		try
		{
			if (1 == 0)
			{
			}
			int result = string_8 switch
			{
				"升级成功率%增加" => 90000000 + int_0, 
				"攻击增加" => 10000000 + int_0, 
				"死亡损失经验减少%" => 130000000 + int_0, 
				"获得金钱%增加" => 120000000 + int_0, 
				"命中率增加" => 50000000 + int_0, 
				"防御增加" => 20000000 + int_0, 
				"武功防御力增加" => 110000000 + int_0, 
				"药品数量" => 2000000000 + int_0, 
				"精炼蓝红" => 2010000000 + int_0, 
				"回避率增加" => 60000000 + int_0, 
				"追加伤害值" => 100000000 + int_0, 
				"全部气功等级增加" => 80000000 + int_0, 
				"内功增加" => 40000000 + int_0, 
				"武功攻击力%增加" => 70000000 + int_0, 
				"经验值增加%" => 150000000 + int_0, 
				"精炼追加生命" => 1020000000 + int_0, 
				"生命增加" => 30000000 + int_0, 
				_ => 0, 
			};
			if (1 == 0)
			{
			}
			return result;
		}
		catch
		{
			return 0;
		}
	}

	/// <summary>
	/// 【textBox4_MouseClick】— Click ô chính-tà → nạp lại giá trị gốc Player_Zx.
	/// Liên quan: button8_Click (đổi chính-tà).
	/// </summary>
	private void textBox4_MouseClick(object sender, MouseEventArgs e)
	{
		textBox4.Text = Player_Zx;
	}

	/// <summary>
	/// 【textBox5_MouseClick】— Click ô chuyển-nghề → nạp lại giá trị gốc Player_Job_leve.
	/// Liên quan: button9_Click (đổi chuyển-nghề).
	/// </summary>
	private void textBox5_MouseClick(object sender, MouseEventArgs e)
	{
		textBox5.Text = Player_Job_leve;
	}

	/// <summary>
	/// 【textBox6_MouseClick】— Click ô level → nạp lại giá trị gốc Player_Level.
	/// Liên quan: button10_Click (đổi level).
	/// </summary>
	private void textBox6_MouseClick(object sender, MouseEventArgs e)
	{
		textBox6.Text = Player_Level;
	}

	/// <summary>
	/// 【textBox8_MouseClick】— Click ô nghề → nạp lại giá trị gốc Player_Job.
	/// Liên quan: button19_Click (đổi nghề).
	/// </summary>
	private void textBox8_MouseClick(object sender, MouseEventArgs e)
	{
		textBox8.Text = Player_Job;
	}

	/// <summary>
	/// 【button1_Click】— Nút "gửi trang bị/item" cho người chơi online.
	/// Chức năng: kiểm tra tên + PID; dựng item theo lựa chọn thuộc tính (combobox13-19, method_0) rồi add vào túi
	/// người chơi; lỗi ghi log "给玩家刷装备出错".
	/// Liên quan: method_0 (bảng mã), comboBox11/12, World.检查玩家name, log 给玩家刷装备出错.
	/// </summary>
	private void button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (textBox1.Text == string.Empty)
			{
				tishi.Text = "Vui lòng nhập tên nhân vật";
				return;
			}
			if (comboBox12.Text == string.Empty)
			{
				tishi.Text = "Vui lòng chọn ID vật phẩm";
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			switch (comboBox13.Text)
			{
			case "武器/戒指/强化":
				num = 10000000 + int.Parse(textBox63.Text);
				break;
			case "防具/项链/强化":
				num = 20000000 + int.Parse(textBox63.Text);
				break;
			case "耳环强化":
				num = 30000000 + int.Parse(textBox63.Text);
				break;
			case "披风强化":
				num = 40000000 + int.Parse(textBox63.Text);
				break;
			case "灵宠强化":
				num = 190000000 + int.Parse(textBox63.Text);
				break;
			case "火属性石头":
				num = 2001000 + int.Parse(textBox63.Text);
				break;
			case "水属性石头":
				num = 2002000 + int.Parse(textBox63.Text);
				break;
			case "风属性石头":
				num = 2003000 + int.Parse(textBox63.Text);
				break;
			case "内功属性石头":
				num = 2004000 + int.Parse(textBox63.Text);
				break;
			case "外功属性石头":
				num = 2005000 + int.Parse(textBox63.Text);
				break;
			case "毒属性石头":
				num = 2006000 + int.Parse(textBox63.Text);
				break;
			case "攻击石头":
				num = 100000 + int.Parse(textBox63.Text);
				break;
			case "防御石头":
				num = 200000 + int.Parse(textBox63.Text);
				break;
			case "生命石头":
				num = 300000 + int.Parse(textBox63.Text);
				break;
			case "内功石头":
				num = 400000 + int.Parse(textBox63.Text);
				break;
			case "命中率石头":
				num = 500000 + int.Parse(textBox63.Text);
				break;
			case "回避率石头":
				num = 600000 + int.Parse(textBox63.Text);
				break;
			case "武功攻击力%石头":
				num = 700000 + int.Parse(textBox63.Text);
				break;
			case "全部气功等级石头":
				num = 800000 + int.Parse(textBox63.Text);
				break;
			case "升级成功率%石头":
				num = 900000 + int.Parse(textBox63.Text);
				break;
			case "追加伤害石头":
				num = 1000000 + int.Parse(textBox63.Text);
				break;
			case "武功防御力石头":
				num = 1100000 + int.Parse(textBox63.Text);
				break;
			case "获得金钱%石头":
				num = 1200000 + int.Parse(textBox63.Text);
				break;
			case "死亡经验减少%石头":
				num = 1300000 + int.Parse(textBox63.Text);
				break;
			case "经验值增加%石头":
				num = 1500000 + int.Parse(textBox63.Text);
				break;
			case "药品个数":
				num = 2000000000 + int.Parse(textBox63.Text);
				break;
			}
			int num6 = 0;
			num6 = int.Parse(textBox64.Text) * 100;
			switch (comboBox14.Text)
			{
			case "毒":
				num += 1000006000 + num6;
				break;
			case "外":
				num += 1000005000 + num6;
				break;
			case "内":
				num += 1000004000 + num6;
				break;
			case "风":
				num += 1000003000 + num6;
				break;
			case "水":
				num += 1000002000 + num6;
				break;
			case "火":
				num += 1000001000 + num6;
				break;
			}
			num2 = method_0(comboBox15.Text, int.Parse(textBox65.Text));
			num3 = method_0(comboBox16.Text, int.Parse(textBox66.Text));
			num4 = method_0(comboBox17.Text, int.Parse(textBox67.Text));
			num5 = method_0(comboBox18.Text, int.Parse(textBox68.Text));
			int primarySoulAttachment = int.Parse(textBoxChuHun.Text);
			int intermediateSoulAttachment = int.Parse(textBoxZH.Text);
			int evolutionLevel = int.Parse(textBoxJH.Text);
			int bindState = ((!(comboBox19.Text == "不绑")) ? 1 : 0);
			Players players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				int num7 = players.GetInventoryEmptySlot(players);
				if (num7 == -1)
				{
					tishi.Text = "该玩家没有空位了,请通知玩家清理背包后再尝试";
					return;
				}
				players.AddItemWithAttributes(int.Parse(comboBox12.Text), num7, int.Parse(textBox17.Text), num, num2, num3, num4, num5, primarySoulAttachment, intermediateSoulAttachment, evolutionLevel, bindState, 0);
				players.SendSystemMessage("获得 " + ItmeClass.GetItemName(int.Parse(comboBox12.Text)), 10, "GM提示");
				tishi.Text = "玩家后台已经将物品成功刷入玩家[" + players.UserName + "]背包中";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "给玩家刷装备出错:" + ex.Message);
		}
	}

	/// <summary>
	/// 【button2_Click】— Cộng ngân (元宝) cho người chơi online qua 检察元宝数据(元宝, 1, "在线GM工具").
	/// Liên quan: Players.检察元宝数据, button25_Click (trừ ngân).
	/// </summary>
	private void button2_Click(object sender, EventArgs e)
	{
		int goldAmount = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.AuditGoldData(goldAmount, 1, "在线GM工具");
			tishi.Text = "玩家后台刷取Thêm元宝成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button3_Click】— Cộng vàng游戏币 (Player_Money += num) + UpdateMoneyAndWeight + lưu.
	/// Liên quan: button21_Click (trừ vàng), Players.UpdateMoneyAndWeight.
	/// </summary>
	private void button3_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.Player_Money += num;
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("获得游戏币" + num + "个", 50, "");
			tishi.Text = "玩家后台刷取Thêm金币成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button5_Click】— Cộng历练 (Player_ExpErience += num) + cập nhật client + lưu.
	/// Liên quan: button23_Click (trừ历练), Players.UpdateExperienceAndTraining.
	/// </summary>
	private void button5_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.Player_ExpErience += num;
			players.UpdateExperienceAndTraining();
			players.LuuDuLieuNhanVat();
			tishi.Text = "玩家后台刷取Thêm历练成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button6_Click】— Cộng武勋 qua 武勋加减(武勋, 1, "GM工具2") + tính lại chỉ số + cập nhật client + lưu.
	/// Liên quan: button24_Click (trừ武勋), Players.武勋加减/CalculateCharacterBaseData3.
	/// </summary>
	private void button6_Click(object sender, EventArgs e)
	{
		int martialMeritAmount = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.AdjustMartialMerit(martialMeritAmount, 1, "GM工具2");
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.LuuDuLieuNhanVat();
			tishi.Text = "玩家后台刷取Thêm武勋成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
		players.CalculateCharacterBaseData3();
		players.UpdateHealthManaSp();
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button12_Click】— Cộng tấn công chuyển sinh (TanCong_Them_ChuyenSinh += num) + cập nhật client + lưu.
	/// Liên quan: button26_Click (trừ tấn công).
	/// </summary>
	private void button12_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.TanCong_Them_ChuyenSinh += num;
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("获得攻击" + num);
			tishi.Text = "玩家后台刷取Thêm攻击成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
		players.CalculateCharacterBaseData3();
		players.UpdateHealthManaSp();
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button13_Click】— Cộng phòng thủ chuyển sinh (PhongNgu_Them_ChuyenSinh += num) + cập nhật client + lưu.
	/// Liên quan: button27_Click (trừ phòng thủ).
	/// </summary>
	private void button13_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.PhongNgu_Them_ChuyenSinh += num;
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("获得防御" + num);
			tishi.Text = "玩家后台刷取Thêm防御成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
		players.CalculateCharacterBaseData3();
		players.UpdateHealthManaSp();
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.UpdateMoneyAndWeight();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button14_Click】— Cộng武功防御 (FLD_NhanVat_PhanTramPhongThuVoCong += num) + cập nhật client + lưu.
	/// Liên quan: button28_Click (trừ武功防御).
	/// </summary>
	private void button14_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.FLD_NhanVat_PhanTramPhongThuVoCong += num;
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("获得武功防御" + num);
			tishi.Text = "玩家后台刷取Thêm武功防御成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
		players.CalculateCharacterBaseData3();
		players.UpdateHealthManaSp();
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.UpdateMoneyAndWeight();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button15_Click】— Cộng sinh mệnh chuyển sinh (SinhMenh_Them_ChuyenSinh += num) + cập nhật client + lưu.
	/// Liên quan: button29_Click (trừ sinh mệnh).
	/// </summary>
	private void button15_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.SinhMenh_Them_ChuyenSinh += num;
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("获得生命" + num);
			tishi.Text = "玩家后台刷取Thêm生命成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button16_Click】— Cộng nội công (NhanVatThemToiDa_MP += num) + cập nhật client + lưu.
	/// Liên quan: button30_Click (trừ nội công).
	/// </summary>
	private void button16_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.NhanVatThemToiDa_MP += num;
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("获得内功" + num);
			tishi.Text = "玩家后台刷取Thêm内功成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button17_Click】— Cộng chính xác (FLD_NhanVat_Them_ChinhXac += num) + cập nhật client + lưu.
	/// Liên quan: button31_Click (trừ chính xác).
	/// </summary>
	private void button17_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.FLD_NhanVat_Them_ChinhXac += num;
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("获得命中" + num);
			tishi.Text = "玩家后台刷取Thêm命中成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button18_Click】— Cộng né tránh (FLD_NhanVat_Them_NeTranh += num) + cập nhật client + lưu.
	/// Liên quan: button32_Click (trừ né tránh).
	/// </summary>
	private void button18_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.FLD_NhanVat_Them_NeTranh += num;
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("获得回避" + num);
			tishi.Text = "玩家后台刷取Thêm回避成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button19_Click】— Đổi nghề nhân vật (textBox8 = 1 刀/2 剑/3 枪...): Player_Job = số nhập, thông báo "小退后重上".
	/// Liên quan: textBox8_MouseClick, button9_Click (đổi chuyển-nghề), button10_Click (đổi level).
	/// </summary>
	private void button19_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox8.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			switch (num)
			{
			case 1:
				players.Player_Job = 1;
				players.SendSystemMessage("成功修改职业为[刀客],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取职业Sửa成功";
				break;
			case 2:
				players.Player_Job = 2;
				players.SendSystemMessage("成功修改职业为[剑客],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取职业Sửa成功";
				break;
			case 3:
				players.Player_Job = 3;
				players.SendSystemMessage("成功修改职业为[枪客],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取职业Sửa成功";
				break;
			case 4:
				players.Player_Job = 4;
				players.SendSystemMessage("成功修改职业为[弓手],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取职业Sửa成功";
				break;
			case 5:
				players.Player_Job = 5;
				players.SendSystemMessage("成功修改职业为[医生],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取职业Sửa成功";
				break;
			case 6:
				players.Player_Job = 6;
				players.SendSystemMessage("成功修改职业为[刺客],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取职业Sửa成功";
				break;
			case 7:
				players.Player_Job = 7;
				players.SendSystemMessage("成功修改职业为[琴师],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取职业Sửa成功";
				break;
			case 8:
				players.Player_Job = 8;
				players.SendSystemMessage("成功修改职业为[韩飞官],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取职业Sửa成功";
				break;
			case 9:
				players.Player_Job = 9;
				players.SendSystemMessage("成功修改职业为[谭花灵],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取职业Sửa成功";
				break;
			case 10:
				players.Player_Job = 10;
				players.SendSystemMessage("成功修改职业为[拳师],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取职业Sửa成功";
				break;
			case 11:
				players.Player_Job = 11;
				players.SendSystemMessage("成功修改职业为[梅柳真],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取职业Sửa成功";
				break;
			case 12:
				if (players.Player_Sex == 1)
				{
					players.Player_Job = 12;
					players.SendSystemMessage("成功修改职业为[卢风郎],请小退后重上!", 9, "GM提示");
					tishi.Text = "玩家后台刷取职业Sửa成功";
					break;
				}
				players.SendSystemMessage("卢风郎,职业必须是男性才可以申请转换职业", 10, "系统提示");
				return;
			case 13:
				if (players.Player_Sex == 2)
				{
					players.Player_Job = 13;
					players.Player_Job = 13;
					players.SendSystemMessage("成功修改职业为[东陵神女],请小退后重上!", 9, "GM提示");
					tishi.Text = "玩家后台刷取职业Sửa成功";
					break;
				}
				players.SendSystemMessage("东陵神女,职业必须是女性才可以申请转换职业", 10, "系统提示");
				return;
			}
		}
		else
		{
			tishi.Text = "变更职业的时候玩家必须在线,请检查该玩家是否在线状态";
		}
		players.CalculateCharacterBaseData3();
		players.UpdateHealthManaSp();
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button8_Click】— Đổi chính-tà (正派=1/邪派=2 theo textBox4) + cập nhật client + lưu.
	/// Liên quan: textBox4_MouseClick, button19_Click.
	/// </summary>
	private void button8_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox4.Text);
		int num2 = 1;
		int num3 = 2;
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			if (num == num2)
			{
				players.Player_Zx = num;
				players.SendSystemMessage("成功修改职业为[正/派],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取正邪Sửa成功";
			}
			else if (num == num3)
			{
				players.Player_Zx = num;
				players.SendSystemMessage("成功修改职业为[邪/派],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取正邪Sửa成功";
			}
		}
		else
		{
			tishi.Text = "变更职业的时候玩家必须在线,请检查该玩家是否在线状态";
		}
		players.CalculateCharacterBaseData3();
		players.UpdateHealthManaSp();
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.UpdateMoneyAndWeight();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button9_Click】— Đổi bậc chuyển-nghề (Player_Job_leve, 1..12 theo textBox5) + 更新气功 + cập nhật client + lưu.
	/// Liên quan: textBox5_MouseClick, button10_Click, Players.更新气功.
	/// </summary>
	private void button9_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox5.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			int num2 = num;
			int num3 = num2;
			if ((uint)(num3 - 1) <= 12u)
			{
				players.Player_Job_leve = num;
				players.SendSystemMessage("您已成功修改为[" + num + "转],请小退后重上!", 9, "GM提示");
				tishi.Text = "玩家后台刷取转职Sửa成功";
			}
		}
		else
		{
			tishi.Text = "变更职业的时候玩家必须在线,请检查该玩家是否在线状态";
		}
		players.CalculateCharacterBaseData3();
		players.UpdateHealthManaSp();
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.UpdateMoneyAndWeight();
		players.LuuDuLieuNhanVat();
		players.RecalculateQiGongStats();
	}

	/// <summary>
	/// 【button10_Click】— Đổi level (Player_Level = textBox6): reset kinh nghiệm, 升级后的提示, 更新气功, cập nhật client + broadcast + lưu.
	/// Liên quan: textBox6_MouseClick, Players.CalculateCharacterBaseData3, 更新广播人物数据.
	/// </summary>
	private void button10_Click(object sender, EventArgs e)
	{
		int player_Level = int.Parse(textBox6.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.Player_Level = player_Level;
			players.CalculateCharacterBaseData3();
			players.UpgradeLevelPrompt(1);
			players.KinhNghiemNhanVat = 0L;
			players.RecalculateQiGongStats();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.BroadcastPlayerData();
			players.SendSystemMessage("您已成功修改为[" + player_Level + "级],请小退后重上!", 9, "GM提示");
			tishi.Text = "玩家后台刷取等级Sửa成功";
		}
		else
		{
			tishi.Text = "变更职业的时候玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button21_Click】— Trừ vàng游戏币 (Player_Money -= num) + thông báo "被系统扣除" + lưu.
	/// Liên quan: button3_Click (cộng vàng).
	/// </summary>
	private void button21_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.Player_Money -= num;
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("被系统扣除" + num + "游戏币", 50, "");
			tishi.Text = "玩家后台刷取减少金币成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button23_Click】— Trừ历练 (Player_ExpErience -= num) + cập nhật client + lưu.
	/// Liên quan: button5_Click (cộng历练).
	/// </summary>
	private void button23_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.Player_ExpErience -= num;
			players.SendSystemMessage("被系统扣除" + num + "历练", 50, "");
			tishi.Text = "玩家后台刷取减少历练成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button24_Click】— Trừ武勋 qua 武勋加减(武勋, 0, "GM工具2") + cập nhật client + lưu.
	/// Liên quan: button6_Click (cộng武勋).
	/// </summary>
	private void button24_Click(object sender, EventArgs e)
	{
		int martialMeritAmount = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.AdjustMartialMerit(martialMeritAmount, 0, "GM工具2");
			tishi.Text = "玩家后台刷取减少武勋成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
		players.CalculateCharacterBaseData3();
		players.UpdateHealthManaSp();
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button25_Click】— Trừ ngân (检察元宝数据(元宝, 0, "在线GM工具2")).
	/// Liên quan: button2_Click (cộng ngân), Players.检察元宝数据.
	/// </summary>
	private void button25_Click(object sender, EventArgs e)
	{
		int goldAmount = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.AuditGoldData(goldAmount, 0, "在线GM工具2");
			tishi.Text = "玩家后台刷取减少元宝成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button26_Click】— Trừ tấn công chuyển sinh (TanCong_Them_ChuyenSinh -= num, kẹp FL D_NhanVat_Them_TanCong ≥ 0) + cập nhật + lưu.
	/// Liên quan: button12_Click (cộng tấn công).
	/// </summary>
	private void button26_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.TanCong_Them_ChuyenSinh -= num;
			if (players.FLD_NhanVat_Them_TanCong < 0)
			{
				players.FLD_NhanVat_Them_TanCong = 0;
			}
			players.SendSystemMessage("被系统减少攻击" + num, 50, "");
			tishi.Text = "玩家后台刷取减少攻击成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
		players.CalculateCharacterBaseData3();
		players.UpdateHealthManaSp();
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.UpdateMoneyAndWeight();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button27_Click】— Trừ phòng thủ chuyển sinh (PhongNgu_Them_ChuyenSinh -= num, kẹp FL D_NhanVat_Them_PhongThu ≥ 0) + cập nhật + lưu.
	/// Liên quan: button13_Click (cộng phòng thủ).
	/// </summary>
	private void button27_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.PhongNgu_Them_ChuyenSinh -= num;
			if (players.FLD_NhanVat_Them_PhongThu < 0)
			{
				players.FLD_NhanVat_Them_PhongThu = 0;
			}
			players.SendSystemMessage("被系统减少防御" + num, 50, "");
			tishi.Text = "玩家后台刷取减少防御成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
		players.CalculateCharacterBaseData3();
		players.UpdateHealthManaSp();
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.UpdateMoneyAndWeight();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button28_Click】— Trừ武功防御 (FLD_NhanVat_PhanTramPhongThuVoCong -= num) + cập nhật + lưu.
	/// Liên quan: button14_Click (cộng武功防御).
	/// </summary>
	private void button28_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.FLD_NhanVat_PhanTramPhongThuVoCong -= num;
			players.SendSystemMessage("被系统减少武功防御" + num, 50, "");
			tishi.Text = "玩家后台刷取减少武功防御成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
		players.CalculateCharacterBaseData3();
		players.UpdateHealthManaSp();
		players.UpdateSkillsAndStatus();
		players.UpdateExperienceAndTraining();
		players.UpdateMoneyAndWeight();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【button29_Click】— Trừ sinh mệnh chuyển sinh (SinhMenh_Them_ChuyenSinh -= num) + cập nhật + lưu.
	/// Liên quan: button15_Click (cộng sinh mệnh).
	/// </summary>
	private void button29_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.SinhMenh_Them_ChuyenSinh -= num;
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("被系统减少生命" + num, 50, "");
			tishi.Text = "玩家后台刷取减少生命成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button30_Click】— Trừ nội công (NhanVatThemToiDa_MP -= num) + cập nhật + lưu.
	/// Liên quan: button16_Click (cộng nội công).
	/// </summary>
	private void button30_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.NhanVatThemToiDa_MP -= num;
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("被系统减少内功" + num, 50, "");
			tishi.Text = "玩家后台刷取减少内功成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button31_Click】— Trừ chính xác (FLD_NhanVat_Them_ChinhXac -= num) + cập nhật + lưu.
	/// Liên quan: button17_Click (cộng chính xác).
	/// </summary>
	private void button31_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.FLD_NhanVat_Them_ChinhXac -= num;
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("被系统减少命中" + num, 50, "");
			tishi.Text = "玩家后台刷取减少命中成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button32_Click】— Trừ né tránh (FLD_NhanVat_Them_NeTranh -= num) + cập nhật + lưu.
	/// Liên quan: button18_Click (cộng né tránh).
	/// </summary>
	private void button32_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.FLD_NhanVat_Them_NeTranh -= num;
			players.CalculateCharacterBaseData3();
			players.UpdateHealthManaSp();
			players.UpdateSkillsAndStatus();
			players.UpdateExperienceAndTraining();
			players.UpdateMoneyAndWeight();
			players.LuuDuLieuNhanVat();
			players.SendSystemMessage("被系统减少回避" + num, 50, "");
			tishi.Text = "玩家后台刷取减少回避成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button33_Click】— Cộng钻石 (FLD_RXPIONTX += num) + LuuDuLieuCash + thông báo.
	/// Liên quan: button34_Click (trừ钻石), Players.LuuDuLieuCash.
	/// </summary>
	private void button33_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.FLD_RXPIONTX += num;
			players.LuuDuLieuCash();
			players.SendSystemMessage("获得" + num + "钻石", 50, "");
			tishi.Text = "玩家后台刷取Thêm钻石成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button34_Click】— Trừ钻石 (FLD_RXPIONTX -= num) + LuuDuLieuCash + thông báo.
	/// Liên quan: button33_Click (cộng钻石).
	/// </summary>
	private void button34_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox2.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			players.FLD_RXPIONTX -= num;
			players.LuuDuLieuCash();
			players.SendSystemMessage("被系统扣除" + num + "钻石", 50, "");
			tishi.Text = "玩家后台刷取减少钻石成功";
		}
		else
		{
			tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
		}
	}

	/// <summary>
	/// 【button38_Click】— Cấp/gia hạn VIP theo số ngày (textBox11): FL D_VIP=1, FL D_VIPTIM = now + num ngày,
	/// thông báo + 保存会员数据 + lưu.
	/// Liên quan: Players.保存会员数据, FL D_VIP/FL D_VIPTIM.
	/// </summary>
	private void button38_Click(object sender, EventArgs e)
	{
		int num = int.Parse(textBox11.Text);
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			if (World.allConnectedChars.TryGetValue(players.ID_ToanServerCuaNhanVat, out var _))
			{
				DateTime now = DateTime.Now;
				now = DateTime.Now.AddDays(num);
				players.FLD_VIP = 1;
				players.FLD_VIPTIM = now;
				players.SendSystemMessage("恭喜您获得" + num + "天的VIP！", 9, "系统提示");
				players.SendSystemMessage("你的VIP结束时间是:" + players.FLD_VIPTIM.ToString("yyyy年MM月dd日 hh时mm分"), 9, "系统提示");
				players.SendSystemMessage("续时成功,你的VIP结束时间是:" + players.FLD_VIPTIM.ToString("yyyy年MM月dd日 hh时mm分"), 9, "系统提示");
				players.LuuDuLieuNhanVat();
				players.SaveMembershipData();
			}
			tishi.Text = "玩家后台刷会员成功";
		}
		else
		{
			tishi.Text = "刷取属性时玩家必须在线,请检查该玩家是否在线状态";
		}
		players.SaveMembershipData();
		players.LuuDuLieuNhanVat();
	}

	/// <summary>
	/// 【GMGJ_Load】— Sự kiện Load của form GM (chỉ đặt trạng thái ban đầu; nội dung chính ở constructor).
	/// Liên quan: GMGJ().
	/// </summary>
	private void GMGJ_Load(object sender, EventArgs e)
	{
	}

	/// <summary>
	/// 【InitializeComponent】— Code designer dựng toàn bộ control form GM (~200 control).
	/// Chức năng: sinh tự động bởi VS Designer — KHÔNG sửa tay nếu không mở designer.
	/// Liên quan: GMGJ() (gọi).
	/// </summary>
	private void InitializeComponent()
	{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GMGJ));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label25 = new System.Windows.Forms.Label();
            this.textBox17 = new System.Windows.Forms.TextBox();
            this.button41 = new System.Windows.Forms.Button();
            this.textBox16 = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.textBoxJH = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.textBoxZH = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.textBoxChuHun = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.textBox64 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.button_1 = new System.Windows.Forms.Button();
            this.button_3 = new System.Windows.Forms.Button();
            this.textBox_4 = new System.Windows.Forms.TextBox();
            this.label_5 = new System.Windows.Forms.Label();
            this.textBox_9 = new System.Windows.Forms.TextBox();
            this.label_10 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.button35 = new System.Windows.Forms.Button();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.button7 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button34 = new System.Windows.Forms.Button();
            this.button33 = new System.Windows.Forms.Button();
            this.button32 = new System.Windows.Forms.Button();
            this.button31 = new System.Windows.Forms.Button();
            this.button30 = new System.Windows.Forms.Button();
            this.button29 = new System.Windows.Forms.Button();
            this.button28 = new System.Windows.Forms.Button();
            this.button27 = new System.Windows.Forms.Button();
            this.button26 = new System.Windows.Forms.Button();
            this.button25 = new System.Windows.Forms.Button();
            this.button24 = new System.Windows.Forms.Button();
            this.button23 = new System.Windows.Forms.Button();
            this.button21 = new System.Windows.Forms.Button();
            this.button18 = new System.Windows.Forms.Button();
            this.button17 = new System.Windows.Forms.Button();
            this.button16 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button38 = new System.Windows.Forms.Button();
            this.textBox11 = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.button19 = new System.Windows.Forms.Button();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.button10 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.comboBox19 = new System.Windows.Forms.ComboBox();
            this.textBox68 = new System.Windows.Forms.TextBox();
            this.textBox67 = new System.Windows.Forms.TextBox();
            this.textBox66 = new System.Windows.Forms.TextBox();
            this.textBox65 = new System.Windows.Forms.TextBox();
            this.textBox63 = new System.Windows.Forms.TextBox();
            this.comboBox18 = new System.Windows.Forms.ComboBox();
            this.comboBox17 = new System.Windows.Forms.ComboBox();
            this.comboBox16 = new System.Windows.Forms.ComboBox();
            this.comboBox15 = new System.Windows.Forms.ComboBox();
            this.comboBox14 = new System.Windows.Forms.ComboBox();
            this.comboBox13 = new System.Windows.Forms.ComboBox();
            this.label46 = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox12 = new System.Windows.Forms.ComboBox();
            this.comboBox11 = new System.Windows.Forms.ComboBox();
            this.mb = new System.Windows.Forms.ListBox();
            this.textBox13 = new System.Windows.Forms.TextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tishi = new System.Windows.Forms.ToolStripStatusLabel();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.LightGray;
            this.groupBox1.Controls.Add(this.label25);
            this.groupBox1.Controls.Add(this.textBox17);
            this.groupBox1.Controls.Add(this.button41);
            this.groupBox1.Controls.Add(this.textBox16);
            this.groupBox1.Controls.Add(this.label24);
            this.groupBox1.Controls.Add(this.textBoxJH);
            this.groupBox1.Controls.Add(this.label22);
            this.groupBox1.Controls.Add(this.textBoxZH);
            this.groupBox1.Controls.Add(this.label20);
            this.groupBox1.Controls.Add(this.textBoxChuHun);
            this.groupBox1.Controls.Add(this.label19);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.textBox64);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.label21);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.button38);
            this.groupBox1.Controls.Add(this.textBox11);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.button19);
            this.groupBox1.Controls.Add(this.textBox8);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.button10);
            this.groupBox1.Controls.Add(this.button9);
            this.groupBox1.Controls.Add(this.button8);
            this.groupBox1.Controls.Add(this.textBox6);
            this.groupBox1.Controls.Add(this.textBox5);
            this.groupBox1.Controls.Add(this.textBox4);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.comboBox19);
            this.groupBox1.Controls.Add(this.textBox68);
            this.groupBox1.Controls.Add(this.textBox67);
            this.groupBox1.Controls.Add(this.textBox66);
            this.groupBox1.Controls.Add(this.textBox65);
            this.groupBox1.Controls.Add(this.textBox63);
            this.groupBox1.Controls.Add(this.comboBox18);
            this.groupBox1.Controls.Add(this.comboBox17);
            this.groupBox1.Controls.Add(this.comboBox16);
            this.groupBox1.Controls.Add(this.comboBox15);
            this.groupBox1.Controls.Add(this.comboBox14);
            this.groupBox1.Controls.Add(this.comboBox13);
            this.groupBox1.Controls.Add(this.label46);
            this.groupBox1.Controls.Add(this.label45);
            this.groupBox1.Controls.Add(this.label44);
            this.groupBox1.Controls.Add(this.label43);
            this.groupBox1.Controls.Add(this.label41);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.comboBox12);
            this.groupBox1.Controls.Add(this.comboBox11);
            this.groupBox1.Controls.Add(this.mb);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.Location = new System.Drawing.Point(5, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(940, 681);
            this.groupBox1.TabIndex = 63;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "物品Sửa/Thêm";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label25.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.label25.Location = new System.Drawing.Point(557, 341);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(71, 16);
            this.label25.TabIndex = 205;
            this.label25.Text = "物品数量";
            // 
            // textBox17
            // 
            this.textBox17.BackColor = System.Drawing.SystemColors.Window;
            this.textBox17.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox17.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.textBox17.Location = new System.Drawing.Point(638, 338);
            this.textBox17.MaxLength = 7;
            this.textBox17.Name = "textBox17";
            this.textBox17.Size = new System.Drawing.Size(75, 26);
            this.textBox17.TabIndex = 204;
            this.textBox17.Text = "1";
            // 
            // button41
            // 
            this.button41.BackColor = System.Drawing.SystemColors.Window;
            this.button41.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button41.Font = new System.Drawing.Font("新宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button41.ForeColor = System.Drawing.Color.Red;
            this.button41.Location = new System.Drawing.Point(181, 147);
            this.button41.Name = "button41";
            this.button41.Size = new System.Drawing.Size(111, 26);
            this.button41.TabIndex = 202;
            this.button41.Text = "Tìm vật phẩm";
            this.button41.UseVisualStyleBackColor = false;
            this.button41.Click += new System.EventHandler(this.button41_Click);
            // 
            // textBox16
            // 
            this.textBox16.BackColor = System.Drawing.Color.White;
            this.textBox16.Font = new System.Drawing.Font("新宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox16.Location = new System.Drawing.Point(14, 147);
            this.textBox16.Name = "textBox16";
            this.textBox16.Size = new System.Drawing.Size(158, 26);
            this.textBox16.TabIndex = 201;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("新宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label24.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label24.Location = new System.Drawing.Point(15, 130);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(75, 14);
            this.label24.TabIndex = 200;
            this.label24.Text = "Tìm kiếm物品:";
            // 
            // textBoxJH
            // 
            this.textBoxJH.BackColor = System.Drawing.Color.White;
            this.textBoxJH.Location = new System.Drawing.Point(819, 301);
            this.textBoxJH.Name = "textBoxJH";
            this.textBoxJH.Size = new System.Drawing.Size(75, 26);
            this.textBoxJH.TabIndex = 184;
            this.textBoxJH.Text = "0";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label22.ForeColor = System.Drawing.Color.Olive;
            this.label22.Location = new System.Drawing.Point(728, 305);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(75, 16);
            this.label22.TabIndex = 183;
            this.label22.Text = "进化阶段";
            // 
            // textBoxZH
            // 
            this.textBoxZH.BackColor = System.Drawing.Color.White;
            this.textBoxZH.Location = new System.Drawing.Point(640, 300);
            this.textBoxZH.Name = "textBoxZH";
            this.textBoxZH.Size = new System.Drawing.Size(73, 26);
            this.textBoxZH.TabIndex = 182;
            this.textBoxZH.Text = "0";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label20.ForeColor = System.Drawing.Color.Olive;
            this.label20.Location = new System.Drawing.Point(549, 304);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(75, 16);
            this.label20.TabIndex = 181;
            this.label20.Text = "中魂属性";
            // 
            // textBoxChuHun
            // 
            this.textBoxChuHun.BackColor = System.Drawing.Color.White;
            this.textBoxChuHun.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBoxChuHun.Location = new System.Drawing.Point(640, 264);
            this.textBoxChuHun.Name = "textBoxChuHun";
            this.textBoxChuHun.Size = new System.Drawing.Size(73, 26);
            this.textBoxChuHun.TabIndex = 180;
            this.textBoxChuHun.Text = "0";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label19.ForeColor = System.Drawing.Color.Olive;
            this.label19.Location = new System.Drawing.Point(549, 267);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(75, 16);
            this.label19.TabIndex = 179;
            this.label19.Text = "初魂阶段";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label16.ForeColor = System.Drawing.Color.Purple;
            this.label16.Location = new System.Drawing.Point(543, 107);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(75, 14);
            this.label16.TabIndex = 178;
            this.label16.Text = "装备属性:";
            // 
            // textBox64
            // 
            this.textBox64.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox64.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.textBox64.Location = new System.Drawing.Point(830, 100);
            this.textBox64.Name = "textBox64";
            this.textBox64.Size = new System.Drawing.Size(75, 26);
            this.textBox64.TabIndex = 0;
            this.textBox64.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(10, 72);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 24);
            this.label4.TabIndex = 177;
            this.label4.Text = "Tên người chơi:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(135, 72);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(158, 26);
            this.textBox1.TabIndex = 176;
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.LightGray;
            this.groupBox3.Controls.Add(this.button_1);
            this.groupBox3.Controls.Add(this.button_3);
            this.groupBox3.Controls.Add(this.textBox_4);
            this.groupBox3.Controls.Add(this.label_5);
            this.groupBox3.Controls.Add(this.textBox_9);
            this.groupBox3.Controls.Add(this.label_10);
            this.groupBox3.Controls.Add(this.textBox7);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.button35);
            this.groupBox3.Controls.Add(this.listBox2);
            this.groupBox3.Controls.Add(this.textBox3);
            this.groupBox3.Controls.Add(this.button7);
            this.groupBox3.Controls.Add(this.button4);
            this.groupBox3.Controls.Add(this.button11);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label18);
            this.groupBox3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.groupBox3.Location = new System.Drawing.Point(11, 405);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(282, 244);
            this.groupBox3.TabIndex = 175;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Tra cứu玩家";
            // 
            // button_1
            // 
            this.button_1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button_1.Location = new System.Drawing.Point(189, 63);
            this.button_1.Name = "button_1";
            this.button_1.Size = new System.Drawing.Size(84, 27);
            this.button_1.TabIndex = 67;
            this.button_1.Text = "确定Sửa";
            this.button_1.UseVisualStyleBackColor = true;
            this.button_1.Click += new System.EventHandler(this.button_1_Click);
            // 
            // button_3
            // 
            this.button_3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.button_3.Location = new System.Drawing.Point(190, 206);
            this.button_3.Name = "button_3";
            this.button_3.Size = new System.Drawing.Size(83, 25);
            this.button_3.TabIndex = 183;
            this.button_3.Text = "Xác nhận cấp quyền";
            this.button_3.UseVisualStyleBackColor = true;
            this.button_3.Click += new System.EventHandler(this.button_3_Click);
            // 
            // textBox_4
            // 
            this.textBox_4.Location = new System.Drawing.Point(156, 64);
            this.textBox_4.Name = "textBox_4";
            this.textBox_4.Size = new System.Drawing.Size(27, 23);
            this.textBox_4.TabIndex = 65;
            // 
            // label_5
            // 
            this.label_5.AutoSize = true;
            this.label_5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label_5.Location = new System.Drawing.Point(6, 69);
            this.label_5.Name = "label_5";
            this.label_5.Size = new System.Drawing.Size(144, 14);
            this.label_5.TabIndex = 66;
            this.label_5.Text = "1是封号|0是解封号:";
            // 
            // textBox_9
            // 
            this.textBox_9.ForeColor = System.Drawing.Color.Red;
            this.textBox_9.Location = new System.Drawing.Point(87, 206);
            this.textBox_9.Name = "textBox_9";
            this.textBox_9.Size = new System.Drawing.Size(97, 23);
            this.textBox_9.TabIndex = 182;
            this.textBox_9.Text = "19";
            // 
            // label_10
            // 
            this.label_10.AutoSize = true;
            this.label_10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label_10.Location = new System.Drawing.Point(21, 209);
            this.label_10.Name = "label_10";
            this.label_10.Size = new System.Drawing.Size(61, 14);
            this.label_10.TabIndex = 178;
            this.label_10.Text = "Quyền GM:";
            // 
            // textBox7
            // 
            this.textBox7.Location = new System.Drawing.Point(87, 169);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(97, 23);
            this.textBox7.TabIndex = 177;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(7, 100);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(75, 14);
            this.label15.TabIndex = 8;
            this.label15.Text = "Danh sách nhân vật:";
            // 
            // button35
            // 
            this.button35.BackColor = System.Drawing.SystemColors.Window;
            this.button35.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button35.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button35.ForeColor = System.Drawing.Color.Fuchsia;
            this.button35.Location = new System.Drawing.Point(190, 134);
            this.button35.Name = "button35";
            this.button35.Size = new System.Drawing.Size(83, 26);
            this.button35.TabIndex = 167;
            this.button35.Text = "Tra cứu điểm";
            this.button35.UseVisualStyleBackColor = false;
            this.button35.Click += new System.EventHandler(this.button35_Click);
            // 
            // listBox2
            // 
            this.listBox2.FormattingEnabled = true;
            this.listBox2.ItemHeight = 14;
            this.listBox2.Location = new System.Drawing.Point(87, 100);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(97, 60);
            this.listBox2.TabIndex = 7;
            this.listBox2.Click += new System.EventHandler(this.listBox2_Click);
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.SystemColors.Window;
            this.textBox3.Location = new System.Drawing.Point(88, 31);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(96, 23);
            this.textBox3.TabIndex = 168;
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.White;
            this.button7.Location = new System.Drawing.Point(190, 31);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(83, 23);
            this.button7.TabIndex = 9;
            this.button7.Text = "Tìm kiếm";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.SystemColors.Window;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button4.ForeColor = System.Drawing.Color.Navy;
            this.button4.Location = new System.Drawing.Point(190, 102);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(83, 26);
            this.button4.TabIndex = 166;
            this.button4.Text = "查元宝";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button11
            // 
            this.button11.BackColor = System.Drawing.Color.White;
            this.button11.Location = new System.Drawing.Point(190, 169);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(83, 23);
            this.button11.TabIndex = 0;
            this.button11.Text = "Xác nhận更改";
            this.button11.UseVisualStyleBackColor = false;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(31, 35);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 16);
            this.label8.TabIndex = 165;
            this.label8.Text = "帐号:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.ForeColor = System.Drawing.Color.Red;
            this.label18.Location = new System.Drawing.Point(7, 173);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(75, 14);
            this.label18.TabIndex = 4;
            this.label18.Text = "改新名字:";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("新宋体", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label21.ForeColor = System.Drawing.Color.Red;
            this.label21.Location = new System.Drawing.Point(118, 230);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(120, 9);
            this.label21.TabIndex = 173;
            this.label21.Text = "角色正邪: 1为正 / 2为邪";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.LightGray;
            this.groupBox2.Controls.Add(this.button34);
            this.groupBox2.Controls.Add(this.button33);
            this.groupBox2.Controls.Add(this.button32);
            this.groupBox2.Controls.Add(this.button31);
            this.groupBox2.Controls.Add(this.button30);
            this.groupBox2.Controls.Add(this.button29);
            this.groupBox2.Controls.Add(this.button28);
            this.groupBox2.Controls.Add(this.button27);
            this.groupBox2.Controls.Add(this.button26);
            this.groupBox2.Controls.Add(this.button25);
            this.groupBox2.Controls.Add(this.button24);
            this.groupBox2.Controls.Add(this.button23);
            this.groupBox2.Controls.Add(this.button21);
            this.groupBox2.Controls.Add(this.button18);
            this.groupBox2.Controls.Add(this.button17);
            this.groupBox2.Controls.Add(this.button16);
            this.groupBox2.Controls.Add(this.button15);
            this.groupBox2.Controls.Add(this.button14);
            this.groupBox2.Controls.Add(this.button13);
            this.groupBox2.Controls.Add(this.button12);
            this.groupBox2.Controls.Add(this.button6);
            this.groupBox2.Controls.Add(this.button5);
            this.groupBox2.Controls.Add(this.button3);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.textBox2);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox2.ForeColor = System.Drawing.Color.DarkMagenta;
            this.groupBox2.Location = new System.Drawing.Point(546, 380);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(385, 291);
            this.groupBox2.TabIndex = 65;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "属性Sửa";
            // 
            // button34
            // 
            this.button34.BackColor = System.Drawing.SystemColors.Window;
            this.button34.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button34.Location = new System.Drawing.Point(290, 70);
            this.button34.Name = "button34";
            this.button34.Size = new System.Drawing.Size(89, 30);
            this.button34.TabIndex = 155;
            this.button34.Text = "减少积分";
            this.button34.UseVisualStyleBackColor = false;
            this.button34.Click += new System.EventHandler(this.button34_Click);
            // 
            // button33
            // 
            this.button33.BackColor = System.Drawing.SystemColors.Window;
            this.button33.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button33.Location = new System.Drawing.Point(195, 70);
            this.button33.Name = "button33";
            this.button33.Size = new System.Drawing.Size(89, 30);
            this.button33.TabIndex = 154;
            this.button33.Text = "Thêm积分";
            this.button33.UseVisualStyleBackColor = false;
            this.button33.Click += new System.EventHandler(this.button33_Click);
            // 
            // button32
            // 
            this.button32.BackColor = System.Drawing.SystemColors.Window;
            this.button32.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button32.ForeColor = System.Drawing.Color.Teal;
            this.button32.Location = new System.Drawing.Point(290, 212);
            this.button32.Name = "button32";
            this.button32.Size = new System.Drawing.Size(89, 30);
            this.button32.TabIndex = 153;
            this.button32.Text = "减少回避";
            this.button32.UseVisualStyleBackColor = false;
            this.button32.Click += new System.EventHandler(this.button32_Click);
            // 
            // button31
            // 
            this.button31.BackColor = System.Drawing.SystemColors.Window;
            this.button31.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button31.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button31.Location = new System.Drawing.Point(100, 248);
            this.button31.Name = "button31";
            this.button31.Size = new System.Drawing.Size(89, 30);
            this.button31.TabIndex = 152;
            this.button31.Text = "减少命中";
            this.button31.UseVisualStyleBackColor = false;
            this.button31.Click += new System.EventHandler(this.button31_Click);
            // 
            // button30
            // 
            this.button30.BackColor = System.Drawing.SystemColors.Window;
            this.button30.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button30.ForeColor = System.Drawing.Color.MediumSlateBlue;
            this.button30.Location = new System.Drawing.Point(290, 176);
            this.button30.Name = "button30";
            this.button30.Size = new System.Drawing.Size(89, 30);
            this.button30.TabIndex = 151;
            this.button30.Text = "减少内功";
            this.button30.UseVisualStyleBackColor = false;
            this.button30.Click += new System.EventHandler(this.button30_Click);
            // 
            // button29
            // 
            this.button29.BackColor = System.Drawing.SystemColors.Window;
            this.button29.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button29.ForeColor = System.Drawing.Color.Red;
            this.button29.Location = new System.Drawing.Point(100, 212);
            this.button29.Name = "button29";
            this.button29.Size = new System.Drawing.Size(89, 30);
            this.button29.TabIndex = 150;
            this.button29.Text = "减少生命";
            this.button29.UseVisualStyleBackColor = false;
            this.button29.Click += new System.EventHandler(this.button29_Click);
            // 
            // button28
            // 
            this.button28.BackColor = System.Drawing.SystemColors.Window;
            this.button28.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button28.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button28.Location = new System.Drawing.Point(290, 248);
            this.button28.Name = "button28";
            this.button28.Size = new System.Drawing.Size(89, 30);
            this.button28.TabIndex = 149;
            this.button28.Text = "减少武防";
            this.button28.UseVisualStyleBackColor = false;
            this.button28.Click += new System.EventHandler(this.button28_Click);
            // 
            // button27
            // 
            this.button27.BackColor = System.Drawing.SystemColors.Window;
            this.button27.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button27.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.button27.Location = new System.Drawing.Point(290, 106);
            this.button27.Name = "button27";
            this.button27.Size = new System.Drawing.Size(89, 30);
            this.button27.TabIndex = 148;
            this.button27.Text = "减少防御";
            this.button27.UseVisualStyleBackColor = false;
            this.button27.Click += new System.EventHandler(this.button27_Click);
            // 
            // button26
            // 
            this.button26.BackColor = System.Drawing.SystemColors.Window;
            this.button26.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button26.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button26.Location = new System.Drawing.Point(100, 142);
            this.button26.Name = "button26";
            this.button26.Size = new System.Drawing.Size(89, 30);
            this.button26.TabIndex = 147;
            this.button26.Text = "减少攻击";
            this.button26.UseVisualStyleBackColor = false;
            this.button26.Click += new System.EventHandler(this.button26_Click);
            // 
            // button25
            // 
            this.button25.BackColor = System.Drawing.SystemColors.Window;
            this.button25.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button25.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button25.ForeColor = System.Drawing.Color.Fuchsia;
            this.button25.Location = new System.Drawing.Point(100, 70);
            this.button25.Name = "button25";
            this.button25.Size = new System.Drawing.Size(89, 30);
            this.button25.TabIndex = 146;
            this.button25.Text = "减少元宝";
            this.button25.UseVisualStyleBackColor = false;
            this.button25.Click += new System.EventHandler(this.button25_Click);
            // 
            // button24
            // 
            this.button24.BackColor = System.Drawing.SystemColors.Window;
            this.button24.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button24.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button24.Location = new System.Drawing.Point(290, 142);
            this.button24.Name = "button24";
            this.button24.Size = new System.Drawing.Size(89, 30);
            this.button24.TabIndex = 145;
            this.button24.Text = "减少武勋";
            this.button24.UseVisualStyleBackColor = false;
            this.button24.Click += new System.EventHandler(this.button24_Click);
            // 
            // button23
            // 
            this.button23.BackColor = System.Drawing.SystemColors.Window;
            this.button23.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button23.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button23.Location = new System.Drawing.Point(100, 176);
            this.button23.Name = "button23";
            this.button23.Size = new System.Drawing.Size(89, 30);
            this.button23.TabIndex = 144;
            this.button23.Text = "减少历练";
            this.button23.UseVisualStyleBackColor = false;
            this.button23.Click += new System.EventHandler(this.button23_Click);
            // 
            // button21
            // 
            this.button21.BackColor = System.Drawing.SystemColors.Window;
            this.button21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button21.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button21.Location = new System.Drawing.Point(100, 106);
            this.button21.Name = "button21";
            this.button21.Size = new System.Drawing.Size(89, 30);
            this.button21.TabIndex = 142;
            this.button21.Text = "减少金币";
            this.button21.UseVisualStyleBackColor = false;
            this.button21.Click += new System.EventHandler(this.button21_Click);
            // 
            // button18
            // 
            this.button18.BackColor = System.Drawing.SystemColors.Window;
            this.button18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button18.ForeColor = System.Drawing.Color.Teal;
            this.button18.Location = new System.Drawing.Point(195, 212);
            this.button18.Name = "button18";
            this.button18.Size = new System.Drawing.Size(89, 30);
            this.button18.TabIndex = 141;
            this.button18.Text = "Thêm回避";
            this.button18.UseVisualStyleBackColor = false;
            this.button18.Click += new System.EventHandler(this.button18_Click);
            // 
            // button17
            // 
            this.button17.BackColor = System.Drawing.SystemColors.Window;
            this.button17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button17.Location = new System.Drawing.Point(5, 248);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(89, 30);
            this.button17.TabIndex = 140;
            this.button17.Text = "Thêm命中";
            this.button17.UseVisualStyleBackColor = false;
            this.button17.Click += new System.EventHandler(this.button17_Click);
            // 
            // button16
            // 
            this.button16.BackColor = System.Drawing.SystemColors.Window;
            this.button16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button16.ForeColor = System.Drawing.Color.MediumSlateBlue;
            this.button16.Location = new System.Drawing.Point(195, 176);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(89, 30);
            this.button16.TabIndex = 139;
            this.button16.Text = "Thêm内功";
            this.button16.UseVisualStyleBackColor = false;
            this.button16.Click += new System.EventHandler(this.button16_Click);
            // 
            // button15
            // 
            this.button15.BackColor = System.Drawing.SystemColors.Window;
            this.button15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button15.ForeColor = System.Drawing.Color.Red;
            this.button15.Location = new System.Drawing.Point(5, 212);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(89, 30);
            this.button15.TabIndex = 138;
            this.button15.Text = "Thêm生命";
            this.button15.UseVisualStyleBackColor = false;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // button14
            // 
            this.button14.BackColor = System.Drawing.SystemColors.Window;
            this.button14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button14.Location = new System.Drawing.Point(195, 248);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(89, 30);
            this.button14.TabIndex = 137;
            this.button14.Text = "Thêm武防";
            this.button14.UseVisualStyleBackColor = false;
            this.button14.Click += new System.EventHandler(this.button14_Click);
            // 
            // button13
            // 
            this.button13.BackColor = System.Drawing.SystemColors.Window;
            this.button13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.button13.Location = new System.Drawing.Point(195, 106);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(89, 30);
            this.button13.TabIndex = 136;
            this.button13.Text = "Thêm防御";
            this.button13.UseVisualStyleBackColor = false;
            this.button13.Click += new System.EventHandler(this.button13_Click);
            // 
            // button12
            // 
            this.button12.BackColor = System.Drawing.SystemColors.Window;
            this.button12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button12.Location = new System.Drawing.Point(5, 142);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(89, 30);
            this.button12.TabIndex = 135;
            this.button12.Text = "Thêm攻击";
            this.button12.UseVisualStyleBackColor = false;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.SystemColors.Window;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button6.Location = new System.Drawing.Point(195, 142);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(89, 30);
            this.button6.TabIndex = 134;
            this.button6.Text = "Thêm武勋";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.SystemColors.Window;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button5.Location = new System.Drawing.Point(5, 176);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(89, 30);
            this.button5.TabIndex = 133;
            this.button5.Text = "Thêm历练";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.SystemColors.Window;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button3.Location = new System.Drawing.Point(5, 106);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(89, 30);
            this.button3.TabIndex = 131;
            this.button3.Text = "Thêm金币";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.Location = new System.Drawing.Point(47, 34);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 16);
            this.label9.TabIndex = 130;
            this.label9.Text = "数量:";
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.SystemColors.Info;
            this.textBox2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox2.Location = new System.Drawing.Point(100, 31);
            this.textBox2.MaxLength = 68888;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(206, 26);
            this.textBox2.TabIndex = 127;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.Window;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button2.ForeColor = System.Drawing.Color.Fuchsia;
            this.button2.Location = new System.Drawing.Point(6, 70);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(89, 30);
            this.button2.TabIndex = 126;
            this.button2.Text = "Thêm元宝";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button38
            // 
            this.button38.BackColor = System.Drawing.SystemColors.Window;
            this.button38.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button38.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button38.ForeColor = System.Drawing.Color.Red;
            this.button38.Location = new System.Drawing.Point(179, 363);
            this.button38.Name = "button38";
            this.button38.Size = new System.Drawing.Size(113, 36);
            this.button38.TabIndex = 161;
            this.button38.Text = "ThêmVIP会员";
            this.button38.UseVisualStyleBackColor = false;
            this.button38.Click += new System.EventHandler(this.button38_Click);
            // 
            // textBox11
            // 
            this.textBox11.BackColor = System.Drawing.Color.White;
            this.textBox11.Location = new System.Drawing.Point(99, 369);
            this.textBox11.Name = "textBox11";
            this.textBox11.Size = new System.Drawing.Size(73, 26);
            this.textBox11.TabIndex = 154;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label17.ForeColor = System.Drawing.Color.Red;
            this.label17.Location = new System.Drawing.Point(15, 372);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(77, 16);
            this.label17.TabIndex = 153;
            this.label17.Text = "VIP天数:";
            // 
            // button19
            // 
            this.button19.BackColor = System.Drawing.SystemColors.Window;
            this.button19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button19.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button19.ForeColor = System.Drawing.Color.Olive;
            this.button19.Location = new System.Drawing.Point(181, 200);
            this.button19.Name = "button19";
            this.button19.Size = new System.Drawing.Size(111, 26);
            this.button19.TabIndex = 145;
            this.button19.Text = "Sửa职业";
            this.button19.UseVisualStyleBackColor = false;
            this.button19.Click += new System.EventHandler(this.button19_Click);
            // 
            // textBox8
            // 
            this.textBox8.BackColor = System.Drawing.Color.White;
            this.textBox8.Location = new System.Drawing.Point(102, 201);
            this.textBox8.Name = "textBox8";
            this.textBox8.Size = new System.Drawing.Size(70, 26);
            this.textBox8.TabIndex = 144;
            this.textBox8.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox8_MouseClick);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.ForeColor = System.Drawing.Color.Olive;
            this.label6.Location = new System.Drawing.Point(11, 205);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 16);
            this.label6.TabIndex = 143;
            this.label6.Text = "玩家职业:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.LightGray;
            this.label14.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label14.ForeColor = System.Drawing.Color.Red;
            this.label14.Location = new System.Drawing.Point(11, 33);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(441, 16);
            this.label14.TabIndex = 141;
            this.label14.Text = "Thông báo：玩家必须是在线状态.先填写玩家名字再进行更改。";
            // 
            // button10
            // 
            this.button10.BackColor = System.Drawing.SystemColors.Window;
            this.button10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button10.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button10.Location = new System.Drawing.Point(179, 322);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(113, 35);
            this.button10.TabIndex = 139;
            this.button10.Text = "Sửa等级";
            this.button10.UseVisualStyleBackColor = false;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.SystemColors.Window;
            this.button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button9.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button9.ForeColor = System.Drawing.Color.Teal;
            this.button9.Location = new System.Drawing.Point(181, 279);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(111, 37);
            this.button9.TabIndex = 138;
            this.button9.Text = "Sửa转职";
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.SystemColors.Window;
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button8.ForeColor = System.Drawing.Color.Gray;
            this.button8.Location = new System.Drawing.Point(181, 242);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(111, 31);
            this.button8.TabIndex = 137;
            this.button8.Text = "Sửa正邪";
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // textBox6
            // 
            this.textBox6.BackColor = System.Drawing.Color.White;
            this.textBox6.Location = new System.Drawing.Point(99, 327);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(73, 26);
            this.textBox6.TabIndex = 134;
            this.textBox6.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox6_MouseClick);
            // 
            // textBox5
            // 
            this.textBox5.BackColor = System.Drawing.Color.White;
            this.textBox5.Location = new System.Drawing.Point(99, 285);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(73, 26);
            this.textBox5.TabIndex = 133;
            this.textBox5.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox5_MouseClick);
            // 
            // textBox4
            // 
            this.textBox4.BackColor = System.Drawing.Color.White;
            this.textBox4.Location = new System.Drawing.Point(99, 242);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(73, 26);
            this.textBox4.TabIndex = 132;
            this.textBox4.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox4_MouseClick);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label12.Location = new System.Drawing.Point(8, 330);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(84, 16);
            this.label12.TabIndex = 129;
            this.label12.Text = "玩家等级:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label11.ForeColor = System.Drawing.Color.Teal;
            this.label11.Location = new System.Drawing.Point(8, 288);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(84, 16);
            this.label11.TabIndex = 128;
            this.label11.Text = "玩家转职:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label10.ForeColor = System.Drawing.Color.Gray;
            this.label10.Location = new System.Drawing.Point(8, 246);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(84, 16);
            this.label10.TabIndex = 127;
            this.label10.Text = "玩家正邪:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.LightGray;
            this.label7.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(550, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(185, 36);
            this.label7.TabIndex = 125;
            this.label7.Text = "Thông báo：强化最高99、属性最高10、\r\n\r\n      其他四个属性最高2个9";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.label5.Location = new System.Drawing.Point(729, 269);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 16);
            this.label5.TabIndex = 124;
            this.label5.Text = "是否绑定";
            // 
            // comboBox19
            // 
            this.comboBox19.BackColor = System.Drawing.SystemColors.Window;
            this.comboBox19.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox19.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox19.ForeColor = System.Drawing.Color.DarkRed;
            this.comboBox19.FormattingEnabled = true;
            this.comboBox19.Items.AddRange(new object[] {
            "不绑",
            "绑定"});
            this.comboBox19.Location = new System.Drawing.Point(819, 264);
            this.comboBox19.Name = "comboBox19";
            this.comboBox19.Size = new System.Drawing.Size(75, 24);
            this.comboBox19.TabIndex = 123;
            // 
            // textBox68
            // 
            this.textBox68.BackColor = System.Drawing.SystemColors.Window;
            this.textBox68.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox68.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.textBox68.Location = new System.Drawing.Point(830, 223);
            this.textBox68.MaxLength = 7;
            this.textBox68.Name = "textBox68";
            this.textBox68.Size = new System.Drawing.Size(75, 26);
            this.textBox68.TabIndex = 122;
            this.textBox68.Text = "0";
            // 
            // textBox67
            // 
            this.textBox67.BackColor = System.Drawing.SystemColors.Window;
            this.textBox67.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox67.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.textBox67.Location = new System.Drawing.Point(830, 193);
            this.textBox67.MaxLength = 7;
            this.textBox67.Name = "textBox67";
            this.textBox67.Size = new System.Drawing.Size(75, 26);
            this.textBox67.TabIndex = 121;
            this.textBox67.Text = "0";
            // 
            // textBox66
            // 
            this.textBox66.BackColor = System.Drawing.SystemColors.Window;
            this.textBox66.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox66.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.textBox66.Location = new System.Drawing.Point(830, 163);
            this.textBox66.MaxLength = 7;
            this.textBox66.Name = "textBox66";
            this.textBox66.Size = new System.Drawing.Size(75, 26);
            this.textBox66.TabIndex = 120;
            this.textBox66.Text = "0";
            // 
            // textBox65
            // 
            this.textBox65.BackColor = System.Drawing.SystemColors.Window;
            this.textBox65.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox65.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.textBox65.Location = new System.Drawing.Point(830, 131);
            this.textBox65.MaxLength = 7;
            this.textBox65.Name = "textBox65";
            this.textBox65.Size = new System.Drawing.Size(75, 26);
            this.textBox65.TabIndex = 119;
            this.textBox65.Text = "0";
            // 
            // textBox63
            // 
            this.textBox63.BackColor = System.Drawing.SystemColors.Window;
            this.textBox63.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox63.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.textBox63.Location = new System.Drawing.Point(830, 70);
            this.textBox63.MaxLength = 7;
            this.textBox63.Name = "textBox63";
            this.textBox63.Size = new System.Drawing.Size(75, 26);
            this.textBox63.TabIndex = 117;
            this.textBox63.Text = "0";
            // 
            // comboBox18
            // 
            this.comboBox18.BackColor = System.Drawing.SystemColors.Info;
            this.comboBox18.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox18.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.comboBox18.FormattingEnabled = true;
            this.comboBox18.Items.AddRange(new object[] {
            "无",
            "攻击增加",
            "防御增加",
            "生命增加",
            "内功增加",
            "命中率增加",
            "回避率增加",
            "武功攻击力%增加",
            "全部气功等级增加",
            "升级成功率%增加",
            "追加伤害值",
            "武功防御力增加",
            "获得金钱%增加",
            "死亡损失经验减少%",
            "经验值增加%",
            "精炼追加生命",
            "精炼蓝红",
            "药品数量"});
            this.comboBox18.Location = new System.Drawing.Point(624, 225);
            this.comboBox18.MaxDropDownItems = 18;
            this.comboBox18.Name = "comboBox18";
            this.comboBox18.Size = new System.Drawing.Size(200, 24);
            this.comboBox18.TabIndex = 116;
            // 
            // comboBox17
            // 
            this.comboBox17.BackColor = System.Drawing.SystemColors.Info;
            this.comboBox17.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox17.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.comboBox17.FormattingEnabled = true;
            this.comboBox17.Items.AddRange(new object[] {
            "无",
            "攻击增加",
            "防御增加",
            "生命增加",
            "内功增加",
            "命中率增加",
            "回避率增加",
            "武功攻击力%增加",
            "全部气功等级增加",
            "升级成功率%增加",
            "追加伤害值",
            "武功防御力增加",
            "获得金钱%增加",
            "死亡损失经验减少%",
            "经验值增加%",
            "精炼追加生命",
            "精炼蓝红",
            "药品数量"});
            this.comboBox17.Location = new System.Drawing.Point(624, 195);
            this.comboBox17.MaxDropDownItems = 18;
            this.comboBox17.Name = "comboBox17";
            this.comboBox17.Size = new System.Drawing.Size(200, 24);
            this.comboBox17.TabIndex = 115;
            // 
            // comboBox16
            // 
            this.comboBox16.BackColor = System.Drawing.SystemColors.Info;
            this.comboBox16.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox16.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.comboBox16.FormattingEnabled = true;
            this.comboBox16.Items.AddRange(new object[] {
            "无",
            "攻击增加",
            "防御增加",
            "生命增加",
            "内功增加",
            "命中率增加",
            "回避率增加",
            "武功攻击力%增加",
            "全部气功等级增加",
            "升级成功率%增加",
            "追加伤害值",
            "武功防御力增加",
            "获得金钱%增加",
            "死亡损失经验减少%",
            "经验值增加%",
            "精炼追加生命",
            "精炼蓝红",
            "药品数量"});
            this.comboBox16.Location = new System.Drawing.Point(624, 165);
            this.comboBox16.MaxDropDownItems = 18;
            this.comboBox16.Name = "comboBox16";
            this.comboBox16.Size = new System.Drawing.Size(200, 24);
            this.comboBox16.TabIndex = 114;
            // 
            // comboBox15
            // 
            this.comboBox15.BackColor = System.Drawing.SystemColors.Info;
            this.comboBox15.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox15.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.comboBox15.FormattingEnabled = true;
            this.comboBox15.Items.AddRange(new object[] {
            "无",
            "攻击增加",
            "防御增加",
            "生命增加",
            "内功增加",
            "命中率增加",
            "回避率增加",
            "武功攻击力%增加",
            "全部气功等级增加",
            "升级成功率%增加",
            "追加伤害值",
            "武功防御力增加",
            "获得金钱%增加",
            "死亡损失经验减少%",
            "经验值增加%",
            "精炼追加生命",
            "精炼蓝红",
            "药品数量"});
            this.comboBox15.Location = new System.Drawing.Point(624, 133);
            this.comboBox15.MaxDropDownItems = 18;
            this.comboBox15.Name = "comboBox15";
            this.comboBox15.Size = new System.Drawing.Size(200, 24);
            this.comboBox15.TabIndex = 113;
            // 
            // comboBox14
            // 
            this.comboBox14.BackColor = System.Drawing.SystemColors.Info;
            this.comboBox14.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox14.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.comboBox14.FormattingEnabled = true;
            this.comboBox14.Items.AddRange(new object[] {
            "无",
            "火",
            "水",
            "风",
            "内",
            "外",
            "毒"});
            this.comboBox14.Location = new System.Drawing.Point(624, 102);
            this.comboBox14.MaxDropDownItems = 18;
            this.comboBox14.Name = "comboBox14";
            this.comboBox14.Size = new System.Drawing.Size(200, 24);
            this.comboBox14.TabIndex = 112;
            // 
            // comboBox13
            // 
            this.comboBox13.BackColor = System.Drawing.SystemColors.Info;
            this.comboBox13.DisplayMember = "1";
            this.comboBox13.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox13.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.comboBox13.FormattingEnabled = true;
            this.comboBox13.Items.AddRange(new object[] {
            "无",
            "武器/戒指/强化",
            "防具/项链/强化",
            "耳环强化",
            "披风强化",
            "灵宠强化",
            "药品个数",
            "-----------------",
            "火属性石头",
            "水属性石头",
            "风属性石头",
            "毒属性石头",
            "内功属性石头",
            "外功属性石头",
            "-----------------",
            "攻击石头",
            "防御石头",
            "生命石头",
            "内功石头",
            "命中率石头",
            "回避率石头",
            "追加伤害石头",
            "获得金钱%石头",
            "武功防御力石头",
            "武功攻击力%石头",
            "经验值增加%石头",
            "升级成功率%石头",
            "全部气功等级石头",
            "死亡经验减少%石头"});
            this.comboBox13.Location = new System.Drawing.Point(624, 72);
            this.comboBox13.MaxDropDownItems = 26;
            this.comboBox13.Name = "comboBox13";
            this.comboBox13.Size = new System.Drawing.Size(200, 24);
            this.comboBox13.TabIndex = 111;
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label46.ForeColor = System.Drawing.Color.Purple;
            this.label46.Location = new System.Drawing.Point(543, 230);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(75, 14);
            this.label46.TabIndex = 110;
            this.label46.Text = "第四属性:";
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label45.ForeColor = System.Drawing.Color.Navy;
            this.label45.Location = new System.Drawing.Point(543, 200);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(75, 14);
            this.label45.TabIndex = 109;
            this.label45.Text = "第三属性:";
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label44.ForeColor = System.Drawing.Color.Teal;
            this.label44.Location = new System.Drawing.Point(543, 170);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(75, 14);
            this.label44.TabIndex = 108;
            this.label44.Text = "第二属性:";
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label43.ForeColor = System.Drawing.Color.Green;
            this.label43.Location = new System.Drawing.Point(543, 138);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(75, 14);
            this.label43.TabIndex = 107;
            this.label43.Text = "第一属性:";
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label41.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label41.Location = new System.Drawing.Point(543, 77);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(75, 14);
            this.label41.TabIndex = 105;
            this.label41.Text = "石头属性:";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button1.ForeColor = System.Drawing.Color.Honeydew;
            this.button1.Location = new System.Drawing.Point(765, 333);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(129, 33);
            this.button1.TabIndex = 71;
            this.button1.Text = "确定发送";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.LightGray;
            this.label2.Font = new System.Drawing.Font("新宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(118, 187);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(165, 10);
            this.label2.TabIndex = 67;
            this.label2.Text = "职业顺序:1刀_2剑_3枪_4弓_5医_6刺";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.Purple;
            this.label1.Location = new System.Drawing.Point(212, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 14);
            this.label1.TabIndex = 66;
            this.label1.Text = "物品分类:";
            // 
            // comboBox12
            // 
            this.comboBox12.BackColor = System.Drawing.SystemColors.Window;
            this.comboBox12.FormattingEnabled = true;
            this.comboBox12.Location = new System.Drawing.Point(302, 104);
            this.comboBox12.MaxDropDownItems = 33;
            this.comboBox12.Name = "comboBox12";
            this.comboBox12.Size = new System.Drawing.Size(224, 24);
            this.comboBox12.TabIndex = 65;
            // 
            // comboBox11
            // 
            this.comboBox11.BackColor = System.Drawing.Color.White;
            this.comboBox11.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox11.Font = new System.Drawing.Font("新宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.comboBox11.FormattingEnabled = true;
            this.comboBox11.Items.AddRange(new object[] {
            "武器",
            "衣服",
            "护手",
            "鞋子",
            "内甲",
            "耳环",
            "项链",
            "戒指",
            "男/女披风",
            "门派战甲",
            "灵兽召唤符",
            "石头类",
            "灵宠类",
            "幸运符",
            "气功书",
            "技能书",
            "盒子/箱子",
            "礼包传书卷",
            "召唤书/碎片/弓箭",
            "宠物甲",
            "宠物盔",
            "宠物环",
            "其他"});
            this.comboBox11.Location = new System.Drawing.Point(302, 72);
            this.comboBox11.MaxDropDownItems = 20;
            this.comboBox11.Name = "comboBox11";
            this.comboBox11.Size = new System.Drawing.Size(224, 27);
            this.comboBox11.TabIndex = 64;
            this.comboBox11.SelectedIndexChanged += new System.EventHandler(this.comboBox11_SelectedIndexChanged);
            // 
            // mb
            // 
            this.mb.BackColor = System.Drawing.Color.White;
            this.mb.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.mb.FormattingEnabled = true;
            this.mb.ItemHeight = 20;
            this.mb.Location = new System.Drawing.Point(302, 130);
            this.mb.Name = "mb";
            this.mb.Size = new System.Drawing.Size(224, 524);
            this.mb.TabIndex = 63;
            this.mb.SelectedIndexChanged += new System.EventHandler(this.listBox3_SelectedIndexChanged);
            // 
            // textBox13
            // 
            this.textBox13.BackColor = System.Drawing.Color.White;
            this.textBox13.Location = new System.Drawing.Point(125, 664);
            this.textBox13.Name = "textBox13";
            this.textBox13.Size = new System.Drawing.Size(123, 21);
            this.textBox13.TabIndex = 171;
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.tishi});
            this.statusStrip1.Location = new System.Drawing.Point(0, 684);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(948, 22);
            this.statusStrip1.TabIndex = 64;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.BackColor = System.Drawing.Color.White;
            this.toolStripStatusLabel1.ForeColor = System.Drawing.Color.Blue;
            this.toolStripStatusLabel1.LinkColor = System.Drawing.Color.Red;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(140, 17);
            this.toolStripStatusLabel1.Text = "属性信息Sửa成功Thông báo：";
            // 
            // tishi
            // 
            this.tishi.ForeColor = System.Drawing.Color.Red;
            this.tishi.Name = "tishi";
            this.tishi.Size = new System.Drawing.Size(0, 17);
            // 
            // GMGJ
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(948, 706);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "GMGJ";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "在线GM工具";
            this.Load += new System.EventHandler(this.GMGJ_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

	}

	/// <summary>
	/// 【button4_Click】— Tra ngân (FLD_RXPIONT) của tài khoản theo textBox3 từ TBL_ACCOUNT (rxjhaccount).
	/// Chức năng: SELECT FLD_RXPIONT WHERE FLD_ID = account; hiển thị số ngân hoặc báo "账号错误".
	/// Liên quan: button35_Click (tra积分), button_1_Click (đổi trạng thái tài khoản).
	/// </summary>
	private void button4_Click(object sender, EventArgs e)
	{
		if (textBox3.Text == string.Empty)
		{
			tishi.Text = "请输入玩家账号";
			return;
		}
		string sqlCommand = "select FLD_RXPIONT FROM [TBL_ACCOUNT] where FLD_ID = '" + textBox3.Text + "'";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "rxjhaccount");
		if (dBToDataTable.Rows.Count >= 1)
		{
			tishi.Text = "当前玩家元宝数量为:" + dBToDataTable.Rows[0]["FLD_RXPIONT"].ToString();
		}
		else
		{
			tishi.Text = "你输入的账号Lỗi!";
		}
	}

	/// <summary>
	/// 【button35_Click】— Tra积分 (FLD_JF) của tài khoản theo textBox3 từ TBL_ACCOUNT.
	/// Liên quan: button4_Click (tra ngân).
	/// </summary>
	private void button35_Click(object sender, EventArgs e)
	{
		if (textBox3.Text == string.Empty)
		{
			tishi.Text = "请输入玩家账号";
			return;
		}
		string sqlCommand = "select FLD_JF FROM [TBL_ACCOUNT] where FLD_ID = '" + textBox3.Text + "'";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "rxjhaccount");
		if (dBToDataTable.Rows.Count >= 1)
		{
			tishi.Text = "当前玩家积分数量为:" + dBToDataTable.Rows[0]["FLD_JF"].ToString();
		}
		else
		{
			tishi.Text = "你输入的账号Lỗi!";
		}
	}

	/// <summary>
	/// 【button11_Click】— Đổi tên nhân vật OFFLINE (textBox1 → textBox7).
	/// Chức năng: từ chối nếu người chơi đang online; từ chối nếu còn trong TBL_XWWL_GuildMember/Guild (phải rời门派);
	/// UPDATE TBL_XWWL_Char + TBL_XWWL_Warehouse SET FLD_NAME = tên mới (theo FLD_ID + tên cũ); nạp lại danh sách nhân vật.
	/// Liên quan: button7_Click (liệt kê nhân vật theo tài khoản), DBA.ExeSqlCommand (SQL giữ nguyên).
	/// </summary>
	private void button11_Click(object sender, EventArgs e)
	{
		if (textBox1.Text.Trim() == string.Empty || textBox7.Text.Trim() == string.Empty)
		{
			tishi.Text = "玩家名字不能为空";
			return;
		}
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			tishi.Text = "当前玩家在线,请离线后在更改";
			return;
		}
		string sqlCommand = "SELECT * FROM TBL_XWWL_GuildMember WHERE name ='" + textBox1.Text + "'";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand);
		string sqlCommand2 = "SELECT * FROM TBL_XWWL_Guild WHERE G_Master ='" + textBox1.Text + "'";
		DataTable dBToDataTable2 = DBA.GetDBToDataTable(sqlCommand2);
		if (dBToDataTable.Rows.Count > 0 || dBToDataTable2.Rows.Count > 0)
		{
			tishi.Text = "请通知玩家退出门派后在更名";
			return;
		}
		string sqlCommand3 = "UPDATE TBL_XWWL_Char SET FLD_NAME = @sTemp WHERE FLD_ID = @Userid AND FLD_NAME = @Username";
		SqlParameter[] prams = new SqlParameter[3]
		{
			SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, textBox3.Text),
			SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, textBox1.Text),
			SqlDBA.MakeInParam("@sTemp", SqlDbType.VarChar, 30, textBox7.Text)
		};
		DBA.ExeSqlCommand(sqlCommand3, prams);
		sqlCommand3 = "UPDATE TBL_XWWL_Warehouse SET FLD_NAME = @sTemp WHERE FLD_ID = @Userid AND FLD_NAME = @Username";
		SqlParameter[] prams2 = new SqlParameter[3]
		{
			SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, textBox3.Text),
			SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, textBox1.Text),
			SqlDBA.MakeInParam("@sTemp", SqlDbType.VarChar, 30, textBox7.Text)
		};
		DBA.ExeSqlCommand(sqlCommand3, prams2);
		tishi.Text = "换名成功请进入游戏查看";
		listBox2.Items.Clear();
		string sqlCommand4 = "select * from TBL_XWWL_Char  where fld_id='" + textBox3.Text + "'";
		DataTable dBToDataTable3 = DBA.GetDBToDataTable(sqlCommand4);
		for (int i = 0; i < dBToDataTable3.Rows.Count; i++)
		{
			listBox2.Items.Add(dBToDataTable3.Rows[i]["FLD_NAME"].ToString());
		}
	}

	/// <summary>
	/// 【button7_Click】— Liệt kê các nhân vật của tài khoản (TBL_XWWL_Char WHERE fld_id = textBox3) vào listBox2.
	/// Liên quan: button11_Click, listBox2_Click.
	/// </summary>
	private void button7_Click(object sender, EventArgs e)
	{
		if (textBox3.Text == string.Empty)
		{
			tishi.Text = "请输入玩家账号";
			return;
		}
		listBox2.Items.Clear();
		string sqlCommand = "select * from TBL_XWWL_Char  where fld_id='" + textBox3.Text + "'";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand);
		for (int i = 0; i < dBToDataTable.Rows.Count; i++)
		{
			listBox2.Items.Add(dBToDataTable.Rows[i]["FLD_NAME"].ToString());
		}
		tishi.Text = "Tra cứu完毕";
	}

	/// <summary>
	/// 【listBox2_Click】— Chọn nhân vật trong danh sách → gán tên vào textBox1.
	/// Liên quan: button7_Click.
	/// </summary>
	private void listBox2_Click(object sender, EventArgs e)
	{
		textBox1.Text = listBox2.Text;
	}

	/// <summary>
	/// 【button_3_Click】— Đặt quyền GM (FLD_J9) cho nhân vật OFFLINE theo textBox_9.
	/// Chức năng: từ chối nếu online; UPDATE TBL_XWWL_Char SET FLD_J9 = giá trị WHERE FLD_NAME = tên (GameServer).
	/// Liên quan: button_1_Click (đổi trạng thái tài khoản), DBA (GameServer).
	/// </summary>
	private void button_3_Click(object sender, EventArgs e)
	{
		if (textBox1.Text.Trim() == string.Empty)
		{
			tishi.Text = "玩家名字不能为空";
			return;
		}
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			tishi.Text = "当前玩家在线,请离线后在更改";
			return;
		}
		string arg = textBox1.Text;
		string arg2 = textBox_9.Text;
		string sqlCommand = string.Format("UPDATE TBL_XWWL_Char SET FLD_J9 = '{1}' WHERE FLD_NAME = '{0}'", arg, arg2);
		DBA.GetDBToDataTable(sqlCommand, "GameServer");
		tishi.Text = "设置GM权限成功";
	}

	/// <summary>
	/// 【button_1_Click】— Đổi trạng thái tài khoản (FLD_ZT) theo textBox_4 (khóa/mở tài khoản OFFLINE).
	/// Chức năng: từ chối nếu nhân vật online; UPDATE TBL_ACCOUNT SET FLD_ZT = giá trị WHERE FLD_ID = tài khoản (rxjhaccount).
	/// Liên quan: button_3_Click, 封号 (khóa trong game).
	/// </summary>
	private void button_1_Click(object sender, EventArgs e)
	{
		if (textBox3.Text == string.Empty)
		{
			tishi.Text = "请输入玩家账号";
			return;
		}
			Players players = World.FindPlayerByName(textBox1.Text);
		if (players != null)
		{
			tishi.Text = "当前玩家在线,请离线后在更改";
			return;
		}
		string arg = textBox3.Text;
		string arg2 = textBox_4.Text;
		string sqlCommand = string.Format("UPDATE TBL_ACCOUNT SET FLD_ZT = '{1}' WHERE FLD_ID = '{0}'", arg, arg2);
		DBA.GetDBToDataTable(sqlCommand, "rxjhaccount");
		tishi.Text = "Sửa成功!";
	}

	/// <summary>
	/// 【button41_Click】— Gửi item loại "召唤书/碎片" hoặc "门派战甲" theo loại chọn ở comboBox11.
	/// Chức năng: map loại sang mã FLD_RESIDE2 (13/14...) rồi thêm item tương tự button1.
	/// Liên quan: button1_Click, comboBox11_SelectedIndexChanged.
	/// </summary>
	private void button41_Click(object sender, EventArgs e)
	{
		string text = "";
		string text2 = comboBox11.Text;
		string text3 = textBox16.Text;
		switch (text2)
		{
		case "召唤书/碎片":
			if (text2 == "召唤书/碎片")
			{
				text = "13";
			}
			break;
		case "门派战甲":
			if (text2 == "门派战甲")
			{
				text = "14";
			}
			break;
		case "其他":
			if (text2 == "其他")
			{
				text = "0";
			}
			break;
		case "灵兽召唤符":
			if (text2 == "灵兽召唤符")
			{
				text = "15";
			}
			break;
		case "灵宠召唤符":
			if (text2 == "灵宠召唤符")
			{
				text = "16";
			}
			break;
		case "武器":
			if (text2 == "武器")
			{
				text = "4";
			}
			break;
		case "衣服":
			if (text2 == "衣服")
			{
				text = "1";
			}
			break;
		case "项链":
			if (text2 == "项链")
			{
				text = "7";
			}
			break;
		case "石头类":
			if (text2 == "石头类")
			{
				text = "11";
			}
			break;
		case "幸运符":
			if (text2 == "幸运符")
			{
				text = "18";
			}
			break;
		case "护手":
			if (text2 == "护手")
			{
				text = "2";
			}
			break;
		case "耳环":
			if (text2 == "耳环")
			{
				text = "8";
			}
			break;
		case "戒指":
			if (text2 == "戒指")
			{
				text = "10";
			}
			break;
		case "盒子/箱子":
			if (text2 == "盒子/箱子")
			{
				text = "17";
			}
			break;
		case "鞋子":
			if (text2 == "鞋子")
			{
				text = "5";
			}
			break;
		case "男/女披风":
			if (text2 == "男/女披风")
			{
				text = "12";
			}
			break;
		case "内甲":
			if (text2 == "内甲")
			{
				text = "6";
			}
			break;
		case "礼包传书卷":
			if (text2 == "礼包传书卷")
			{
				text = "20";
			}
			break;
		case "技能书":
			if (text2 == "技能书")
			{
				text = "1792";
			}
			break;
		case "气功书":
			if (text2 == "气功书")
			{
				text = "19";
			}
			break;
		}
		mb.Items.Clear();
		comboBox12.Items.Clear();
		textBox16.Clear();
		string sqlCommand = ((!(text3 == "")) ? ("select * from TBL_XWWL_ITEM  WHERE FLD_NAME LIKE'%" + text3 + "%' or FLD_PID LIKE'%" + text3 + "%'") : ((text2 == "全部") ? "select * from TBL_XWWL_ITEM " : ((!(text2 == "宝珠装备")) ? ("select * from TBL_XWWL_ITEM where FLD_RESIDE2='" + text + "'") : "select * from TBL_XWWL_ITEM where FLD_RESIDE2 >= 32 and  FLD_RESIDE2  <= 36")));
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "PublicDb");
		for (int i = 0; i < dBToDataTable.Rows.Count; i++)
		{
			string text4 = ((!(dBToDataTable.Rows[i]["FLD_ZX"].ToString() == "1")) ? ((!(dBToDataTable.Rows[i]["FLD_ZX"].ToString() == "2")) ? "中" : "邪") : "正");
			string text5 = (((int)dBToDataTable.Rows[i]["FLD_SEX"] != 1) ? (((int)dBToDataTable.Rows[i]["FLD_SEX"] != 2) ? "" : "女") : "男");
			mb.Items.Add("[" + text4 + text5 + dBToDataTable.Rows[i]["FLD_LEVEL"].ToString() + "级]" + dBToDataTable.Rows[i]["FLD_NAME"].ToString());
			comboBox12.Items.Add(dBToDataTable.Rows[i]["FLD_PID"].ToString());
		}
	}
}
