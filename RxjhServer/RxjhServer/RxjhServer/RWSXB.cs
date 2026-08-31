using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using xxjhServer.DbClss;
using xxjhServer.HelperTools;

namespace xxjhServer;

/// <summary>
/// 【xWSXB】— Form GM tool (WinForms) chỉnh sửa dữ liệu nhân vật và gửi vật phẩm trực tiếp.
/// Chức năng: giao diện quản trị gồm: tra cứu thông tin nhân vật online (查看玩家信息), sửa chỉ số (buttonPlayerEdit),
/// cộng/trừ tiền-vật phẩm (buttonPlayerAdd/Sub), gửi item có thuộc tính (buttonSendItem), xem túi/trang bị,
/// gửi banner/packet tùy chỉnh... Dùng nội bộ cho GM; các thao tác tác động trực tiếp lên Players/World.
/// Liên quan: World.allConnectedChars/检查玩家name, PlayersBes (các trường dữ liệu), ItmeClass.GetItmeID, DBA (PublicDb), GMGJ (form cùng họ).
/// </summary>
public class xWSXB : Form
{
	/// <summary>
	/// 【ListBoxItem】— Lớp con (nested class) gói 1 dòng chọn trong ListBox của form.
	/// Chức năng: giữ cặp (ItemText hiển thị, ItemValue giá trị ẩn — thường là ID toàn server của nhân vật);
	/// override ToString() để ListBox hiển thị đúng ItemText.
	/// Liên quan: GMGJ_Load/buttonShuaXin (nạp danh sách người chơi vào listBoxAllPlayer).
	/// </summary>
	public class ListBoxItem
	{
		public string ItemText;

		public int ItemValue;

		/// <summary>
		/// 【ListBoxItem(text, val)】(hàm dựng) — Tạo phần tử ListBox với text hiển thị và giá trị ẩn.
		/// Chức năng: gán ItemText = text, ItemValue = val.
		/// Liên quan: ToString (hiển thị ItemText).
		/// </summary>
		public ListBoxItem(string text, int val)
		{
			ItemText = text;
			ItemValue = val;
		}

		/// <summary>
		/// 【ToString】— Trả về ItemText để ListBox hiển thị.
		/// Chức năng: override để ListBox.Items.Add(new ListBoxItem(...)) hiển thị tên thay vì tên lớp.
		/// Liên quan: ListBoxItem (lớp chứa).
		/// </summary>
		public override string ToString()
		{
			return ItemText;
		}
	}

	private IContainer components = new Container();

	public TextBox textBoxName;

	private TabControl tabControl1;

	private TabPage tabPage1;

	private GroupBox groupBox1;

	private Button buttonITEMSelect;

	private TextBox textBoxSTSX;

	private ComboBox comboBoxST;

	private TextBox textBoxSTDM;

	private Label label18;

	private Label label17;

	private TextBox textBoxJH;

	private Label label16;

	private TextBox textBoxTS;

	private CheckBox checkBoxBD;

	private Label label15;

	private TextBox textBoxZHH;

	private Label label13;

	private TextBox textBoxCHH;

	private TextBox textBoxFJ0;

	private ComboBox comboBoxFJSX;

	private ComboBox comboBoxFJQH;

	private TextBox textBoxSX4;

	private TextBox textBoxSX3;

	private TextBox textBoxSX2;

	private TextBox textBoxSX1;

	private ComboBox comboBoxSX3;

	private ComboBox comboBoxSX2;

	private ComboBox comboBoxSX1;

	private TextBox textBoxFJ1;

	private ComboBox comboBoxSX4;

	private TextBox textBoxPID;

	private Label label40;

	private Button buttonSendItem;

	private Label label3;

	private TextBox textBoxNUM;

	private ListBox listBoxALLITEM;

	private ComboBox comboBoxITEMTYPE;

	private Label label14;

	private Label label6;

	private TextBox textBoxSXFJDM;

	private Label label11;

	private TextBox textBoxSXDM1;

	private Label label10;

	private TextBox textBoxSXDM2;

	private Label label9;

	private TextBox textBoxSXDM3;

	private Label label8;

	private TextBox textBoxSXDM4;

	private TabPage tabPage2;

	private TabPage tabPage3;

	private ListBox listBoxAllPlayer;

	private GroupBox groupBox2;

	private Button buttonClearPublicItem;

	private Button buttonClearQiGong;

	private Button buttonClearKongFu;

	private Button buttonClearZTData;

	private Button buttonClearQData;

	private Button buttonCleraQItem;

	private Button buttonClearZBItem;

	private Button buttonClearItem;

	private GroupBox groupBox3;

	private TextBox textBoxPlayerSTWG;

	private Label label2;

	private TextBox textBoxPlayerY;

	private Label label4;

	private TextBox textBoxPlayerX;

	private Label label5;

	private TextBox textBoxPlayerMap;

	private Label label7;

	private TextBox textBoxPlayerLL;

	private TextBox textBoxPlayerWuXun;

	private TextBox textBoxPlayerEXP;

	private TextBox textBoxPlayerMoney;

	private TextBox textBoxPlayerJobLevel;

	private TextBox textBoxPlayerJob;

	private TextBox textBoxPlayerLevel;

	private TextBox textBoxxXPIONT;

	private TextBox textBoxUserID;

	private TextBox textBoxWorldID;

	private Label label19;

	private Label label20;

	private Label label21;

	private Label label22;

	private Label label23;

	private Label label24;

	private Label label25;

	private Label label26;

	private Label label27;

	private Label label28;

	private GroupBox groupBox4;

	private TabPage tabPage4;

	private GroupBox groupBox5;

	private CheckBox checkBox1;

	private TextBox textBoxPack;

	private Label label29;

	private Button buttonSendPack;

	private Button buttonSeeZBItem;

	private ListView listViewItem1;

	private ColumnHeader columnHeader_0;

	private ColumnHeader columnHeader_1;

	private ColumnHeader columnHeader_2;

	private ColumnHeader columnHeader_3;

	private ColumnHeader columnHeader_8;

	private ColumnHeader columnHeader_4;

	private ColumnHeader columnHeader_5;

	private ColumnHeader columnHeader_6;

	private Button buttonSeePackItem;

	private Button button1;

	private Button buttonShuaXin;

	private Label label12;

	private TextBox textBoxSE;

	private Button button2;

	private TextBox textBoxPlayerSXValue;

	private Label label32;

	private ComboBox comboBoxPlayerSXSelect;

	private Label label30;

	private Button buttonPlayerSub;

	private Button buttonPlayerAdd;

	private Button buttonPlayerEdit;

	private TextBox textBox1;

	private Label label31;

	private TextBox textBox2;

	private Label label33;

	private Button button3;

	public TextBox textBoxKey;

	private Label label34;

	private Button button4;

	private Label label35;

	private TextBox textBoxShenLi;

	private ColumnHeader columnHeader1;

	private Button button6;

	private Button button7;

	private TextBox textBox10;

	private TextBox textBox9;

	private TextBox textBox8;

	private TextBox textBox7;

	private TextBox textBox6;

	private TextBox textBox5;

	private TextBox textBox4;

	private Label label43;

	private Label label42;

	private Label label41;

	private Label label39;

	private Label label38;

	private Label label37;

	private Label label36;

	private TextBox textBox3;

	private Label label1;

	private Button button8;

	private TextBox textBox11;

	private Label label44;

	private Button button11;

	private Button button10;

	private Button button9;

	private Button button12;

	private Button button14;

	private Button button13;

	private Button button5;

	private ContextMenuStrip contextMenuStrip1;

	private ToolStripMenuItem 删除数据;

	private ToolStripMenuItem 绑定物品;

	private ToolStripMenuItem 解绑物品;

	private TextBox textBox13;

	private TextBox textBox12;

	private Label label46;

	private Label label45;

	private ColumnHeader columnHeader2;

	private TextBox textBox15;

	private TextBox textBox14;

	private Label label48;

	private Label label47;

	private Button button15;

	private Button button17;

	private Button button16;

	private Button button18;

	private ColumnHeader columnHeader3;

	private ColumnHeader columnHeader4;

	private Label label53;

	private Label label52;

	private Label label51;

	private Label label50;

	private TextBox textBox20;

	private TextBox textBox19;

	private TextBox textBox18;

	private TextBox textBox17;

	private TextBox textBox16;

	private Label label49;

	private Label label54;

	private TextBox textBox21;

	private Button button19;

	private Button button20;

	private TextBox textBox22;

	private Label label55;

	public int 序列号 = 0;

	/// <summary>
	/// 【xWSXB()】(hàm dựng form) — Khởi tạo giao diện GM tool.
	/// Chức năng: gọi InitializeComponent (dựng control designer), reset 序列号 = 0, gắn contextMenuStrip1
	/// cho listViewItem1 và đăng ký sự kiện contextMenuStrip1.Closed.
	/// Liên quan: InitializeComponent, contextMenuStrip1_Closed, 序列号.
	/// </summary>
	public xWSXB()
	{
		InitializeComponent();
		序列号 = 0;
		listViewItem1.ContextMenuStrip = contextMenuStrip1;
		contextMenuStrip1.Closed += contextMenuStrip1_Closed;
	}

	/// <summary>
	/// 【contextMenuStrip1_Closed】— Sự kiện menu chuột phải vừa đóng.
	/// Chức năng: gán lại listViewItem1.ContextMenuStrip = contextMenuStrip1 để menu tiếp theo vẫn gắn đúng control.
	/// Liên quan: xWSXB() (đăng ký sự kiện).
	/// </summary>
	private void contextMenuStrip1_Closed(object sender, ToolStripDropDownClosedEventArgs e)
	{
		listViewItem1.ContextMenuStrip = contextMenuStrip1;
	}

	/// <summary>
	/// 【GMGJ_Load】— Sự kiện Load của form (tên kế thừa từ form GMGJ cũ).
	/// Chức năng: khởi tạo giá trị mặc định cho các textbox/comboBox (số lượng, mã thuộc tính...), xóa danh sách người chơi
	/// rồi nạp lại từ World.allConnectedChars vào listBoxAllPlayer (ListBoxItem: UserName + ID toàn server);
	/// nếu textBoxName có sẵn tên thì tự chọn và gọi 查看玩家信息; nạp loại item vào comboBoxITEMTYPE qua ItemDef.
	/// Liên quan: ListBoxItem, World.allConnectedChars, 查看玩家信息, ItemDef.AddComBoxItemxeside2.
	/// </summary>
	private void GMGJ_Load(object sender, EventArgs e)
	{
		textBoxNUM.Text = "1";
		textBoxSXFJDM.Text = "0";
		textBoxSXDM1.Text = "0";
		textBoxSXDM2.Text = "0";
		textBoxSXDM3.Text = "0";
		textBoxSXDM4.Text = "0";
		comboBoxITEMTYPE.Text = "请选择";
		listBoxAllPlayer.Items.Clear();
		comboBoxFJQH.SelectedIndex = 0;
		comboBoxFJSX.SelectedIndex = 0;
		comboBoxSX1.SelectedIndex = 0;
		comboBoxSX2.SelectedIndex = 0;
		comboBoxSX3.SelectedIndex = 0;
		comboBoxSX4.SelectedIndex = 0;
		foreach (Players value in World.allConnectedChars.Values)
		{
			ListBoxItem item = new ListBoxItem(value.UserName, value.ID_ToanServerCuaNhanVat);
			listBoxAllPlayer.Items.Add(item);
		}
		if (textBoxName.Text.Length > 0)
		{
			listBoxAllPlayer.SelectedIndex = listBoxAllPlayer.FindStringExact(textBoxName.Text, 0);
			查看玩家信息();
		}
		ItemDef.AddComBoxItemxeside2(comboBoxITEMTYPE);
	}

	/// <summary>
	/// 【查看玩家信息】(xem thông tin nhân vật) — Đọc dữ liệu nhân vật online đổ lên các textbox của form.
	/// Chức năng: theo textBoxName tìm qua World.检查玩家name; điền WorldID/UserID/ngân/level/nghề/tiền/kinh nghiệm/武勋/历练/
	/// bản đồ-tọa độ/điểm vũ công thăng thiên/chính tà/神女/ chuyển sinh/tỉ lệ chí mạng/giết-chết/IP đăng nhập/TitlePoints/số tiền kho...
	/// Liên quan: World.检查玩家name, xxjhClass.GetUserIpadds, buttonPlayerEdit (đọc lại từ cùng các textbox để ghi).
	/// </summary>
	private void 查看玩家信息()
	{
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players != null)
		{
			textBoxWorldID.Text = players.ID_ToanServerCuaNhanVat.ToString();
			textBoxUserID.Text = players.Userid;
			textBoxxXPIONT.Text = players.FLD_RXPIONT.ToString();
			textBoxName.Text = players.UserName;
			textBoxPlayerLevel.Text = players.Player_Level.ToString();
			textBoxPlayerJob.Text = players.Player_Job.ToString();
			textBoxPlayerJobLevel.Text = players.Player_Job_leve.ToString();
			textBoxPlayerMoney.Text = players.Player_Money.ToString();
			textBoxPlayerEXP.Text = players.KinhNghiemNhanVat.ToString();
			textBoxPlayerWuXun.Text = players.Player_WuXun.ToString();
			textBoxPlayerLL.Text = players.Player_ExpErience.ToString();
			textBoxPlayerMap.Text = players.NhanVatToaDo_BanDo.ToString();
			textBoxPlayerX.Text = players.NhanVatToaDo_X.ToString();
			textBoxPlayerY.Text = players.NhanVatToaDo_Y.ToString();
			textBoxPlayerSTWG.Text = players.DiemVoCongThangThien.ToString();
			textBoxSE.Text = players.NhanVatChinhTa.ToString();
			textBoxShenLi.Text = players.GoddessSkillPoints.ToString();
			textBox3.Text = players.SoLanChuyenSinh.ToString();
			textBox4.Text = players.TanCong_Them_ChuyenSinh.ToString();
			textBox5.Text = players.PhongNgu_Them_ChuyenSinh.ToString();
			textBox6.Text = players.SinhMenh_Them_ChuyenSinh.ToString();
			textBox7.Text = players.NhanVatTyLeChiMang.ToString();
			textBox8.Text = players.SoLanGietNguoi.ToString();
			textBox9.Text = players.SoLanBiGiet.ToString();
			textBox10.Text = players.ThoiGianOnlineCuoiCung.ToString();
			textBox12.Text = players.SoTienTrongKhoCaNhan.ToString();
			textBox13.Text = players.SoTienTrongKhoLuuChung.ToString();
			textBox16.Text = players.TitlePoints.ToString();
			textBox17.Text = players.玫瑰称号积分.ToString();
			textBox18.Text = players.FLD_RXPIONTX.ToString();
			textBox19.Text = players.FixedDamage.ToString();
			textBox20.Text = players.GMTool_XacSuat_CuongHoa_HopThanh.ToString();
			textBox21.Text = players.NapTichLuy.ToString();
			textBox14.Text = xxjhClass.GetUserIpadds(players.zastcoginip).ToString();
			textBox15.Text = xxjhClass.GetUserIpadds(players.lastloginip).ToString();
			textBox22.Text = players.GameSecurityCode.ToString();
		}
	}

	/// <summary>
	/// 【comboBoxITEMTYPE_SelectedIndexChanged】— Chọn loại vật phẩm → nạp danh sách item theo loại.
	/// Chức năng: xóa listBoxALLITEM rồi SELECT TBL_XWWL_ITEM WHERE FLD_RESIDE2 = loại đã chọn (PublicDb),
	/// thêm cặp (PID, tên) vào danh sách.
	/// Liên quan: listBoxALLITEM_SelectedIndexChanged (chọn item cụ thể), DBA.GetDBToDataTable.
	/// </summary>
	private void comboBoxITEMTYPE_SelectedIndexChanged(object sender, EventArgs e)
	{
		string text = ((ItemDef.MyItem)comboBoxITEMTYPE.SelectedItem).Value.ToString();
		listBoxALLITEM.Items.Clear();
		string sqlCommand = "select * from TBL_XWWL_ITEM where FLD_RESIDE2='" + text + "'";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "PublicDb");
		for (int i = 0; i < dBToDataTable.Rows.Count; i++)
		{
			KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>(dBToDataTable.Rows[i]["FLD_PID"].ToString(), dBToDataTable.Rows[i]["FLD_NAME"].ToString());
			listBoxALLITEM.Items.Add(keyValuePair);
		}
		dBToDataTable.Dispose();
	}

	/// <summary>
	/// 【listBoxALLITEM_SelectedIndexChanged】— Chọn vật phẩm cụ thể trong danh sách.
	/// Chức năng: lấy cặp (PID, tên) đang chọn, gán vào textBoxPID và truy vấn lại TBL_XWWL_ITEM theo PID để xác nhận.
	/// Liên quan: comboBoxITEMTYPE_SelectedIndexChanged (nguồn danh sách), buttonSendItem_Click (dùng textBoxPID).
	/// </summary>
	private void listBoxALLITEM_SelectedIndexChanged(object sender, EventArgs e)
	{
		KeyValuePair<string, string> keyValuePair = (KeyValuePair<string, string>)listBoxALLITEM.SelectedItem;
		textBoxPID.Text = keyValuePair.Key;
		string sqlCommand = "select * from TBL_XWWL_ITEM where FLD_PID='" + textBoxPID.Text + "'";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "PublicDb");
		if (dBToDataTable != null && dBToDataTable.Rows.Count > 0)
		{
			textBoxPID.Text = dBToDataTable.Rows[0]["FLD_PID"].ToString();
			dBToDataTable.Dispose();
		}
	}

	/// <summary>
	/// 【buttonSendItem_Click】— Nút "gửi vật phẩm": add item có thuộc tính vào túi nhân vật.
	/// Chức năng: kiểm tra tên + PID; lấy template ItmeClass.GetItmeID (không tồn tại → báo lỗi); số lượng = textBoxNUM
	/// (item FLD_SIDE=0 xếp chồng) hoặc 1; mỗi món: tìm ô trống qua GetInventoryEmptySlot (hết chỗ → dừng) rồi gọi
	/// AddItemWithAttributes — nhánh FLD_RESIDE2=99 dùng bộ tham số đơn, nhánh thường dùng đủ mã thuộc tính
	/// (SXDM1-4, CHH, ZHH, JH, 绑定 checkBoxBD, TS). Báo lỗi nếu người chơi offline.
	/// Liên quan: ItmeClass.GetItmeID, Players.GetInventoryEmptySlot, Players.AddItemWithAttributes, World.检查玩家name.
	/// </summary>
	private void buttonSendItem_Click(object sender, EventArgs e)
	{
		try
		{
			if (string.IsNullOrEmpty(textBoxName.Text) || string.IsNullOrEmpty(textBoxPID.Text))
			{
				return;
			}
		Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				ItmeClass itmeID = ItmeClass.GetItmeID(int.Parse(textBoxPID.Text));
				if (itmeID == null)
				{
					MessageBox.Show("发送失败，所选物品不存在");
					return;
				}
				int num = 1;
				if (itmeID.FLD_SIDE == 0)
				{
					num = int.Parse(textBoxNUM.Text);
				}
				for (int i = 0; i < num; i++)
				{
					int num2 = players.GetInventoryEmptySlot(players);
					if (num2 == -1)
					{
						MessageBox.Show("没有空位");
						break;
					}
					if (itmeID.FLD_RESIDE2 == 99)
					{
						players.AddItemWithAttributes(int.Parse(textBoxPID.Text), num2, int.Parse(textBoxNUM.Text), int.Parse(textBoxSTDM.Text), 0, 0, 0, 0, 0, 0, 0, checkBoxBD.Checked ? 1 : 0, 0);
					}
					else
					{
						players.AddItemWithAttributes(int.Parse(textBoxPID.Text), num2, int.Parse(textBoxNUM.Text), int.Parse(textBoxSXFJDM.Text), int.Parse(textBoxSXDM1.Text), int.Parse(textBoxSXDM2.Text), int.Parse(textBoxSXDM3.Text), int.Parse(textBoxSXDM4.Text), int.Parse(textBoxCHH.Text), int.Parse(textBoxZHH.Text), int.Parse(textBoxJH.Text), checkBoxBD.Checked ? 1 : 0, int.Parse(textBoxTS.Text));
					}
					MessageBox.Show("发送物品成功");
				}
			}
			else
			{
				MessageBox.Show("该玩家没有在线请重新输入");
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	/// <summary>
	/// 【comboBoxSX1_SelectedIndexChanged】— Chọn loại thuộc tính 1 → tính lại mã thuộc tính 1.
	/// Chức năng: gọi 属性选择(loại, giá trị textBoxSX1) ghi mã vào textBoxSXDM1; lỗi parse bỏ qua.
	/// Liên quan: 属性选择 (bảng mã), textBoxSX1_TextChanged, buttonSendItem_Click (dùng SXDM1).
	/// </summary>
	private void comboBoxSX1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXDM1.Text = 属性选择(comboBoxSX1.SelectedItem.ToString(), int.Parse(textBoxSX1.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【comboBoxSX2_SelectedIndexChanged】— Chọn loại thuộc tính 2 → tính lại mã thuộc tính 2 (như SX1).
	/// Chức năng: 属性选择 → textBoxSXDM2.
	/// Liên quan: 属性选择, textBoxSX2_TextChanged.
	/// </summary>
	private void comboBoxSX2_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXDM2.Text = 属性选择(comboBoxSX2.SelectedItem.ToString(), int.Parse(textBoxSX2.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【comboBoxSX3_SelectedIndexChanged】— Chọn loại thuộc tính 3 → tính lại mã thuộc tính 3 (như SX1).
	/// Chức năng: 属性选择 → textBoxSXDM3.
	/// Liên quan: 属性选择, textBoxSX3_TextChanged.
	/// </summary>
	private void comboBoxSX3_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXDM3.Text = 属性选择(comboBoxSX3.SelectedItem.ToString(), int.Parse(textBoxSX3.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【comboBoxSX4_SelectedIndexChanged】— Chọn loại thuộc tính 4 → tính lại mã thuộc tính 4 (như SX1).
	/// Chức năng: 属性选择 → textBoxSXDM4.
	/// Liên quan: 属性选择, textBoxSX4_TextChanged.
	/// </summary>
	private void comboBoxSX4_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXDM4.Text = 属性选择(comboBoxSX4.SelectedItem.ToString(), int.Parse(textBoxSX4.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【textBoxSX1_TextChanged】— Số giá trị thuộc tính 1 thay đổi → tính lại mã thuộc tính 1.
	/// Chức năng: 属性选择(comboBoxSX1, textBoxSX1) → textBoxSXDM1; lỗi parse bỏ qua.
	/// Liên quan: 属性选择, comboBoxSX1_SelectedIndexChanged.
	/// </summary>
	private void textBoxSX1_TextChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXDM1.Text = 属性选择(comboBoxSX1.SelectedItem.ToString(), int.Parse(textBoxSX1.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【textBoxSX2_TextChanged】— Số giá trị thuộc tính 2 thay đổi → tính lại mã thuộc tính 2.
	/// Chức năng: 属性选择(comboBoxSX2, textBoxSX2) → textBoxSXDM2.
	/// Liên quan: 属性选择, comboBoxSX2_SelectedIndexChanged.
	/// </summary>
	private void textBoxSX2_TextChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXDM2.Text = 属性选择(comboBoxSX2.SelectedItem.ToString(), int.Parse(textBoxSX2.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【textBoxSX3_TextChanged】— Số giá trị thuộc tính 3 thay đổi → tính lại mã thuộc tính 3.
	/// Chức năng: 属性选择(comboBoxSX3, textBoxSX3) → textBoxSXDM3.
	/// Liên quan: 属性选择, comboBoxSX3_SelectedIndexChanged.
	/// </summary>
	private void textBoxSX3_TextChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXDM3.Text = 属性选择(comboBoxSX3.SelectedItem.ToString(), int.Parse(textBoxSX3.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【textBoxSX4_TextChanged】— Số giá trị thuộc tính 4 thay đổi → tính lại mã thuộc tính 4.
	/// Chức năng: 属性选择(comboBoxSX4, textBoxSX4) → textBoxSXDM4.
	/// Liên quan: 属性选择, comboBoxSX4_SelectedIndexChanged.
	/// </summary>
	private void textBoxSX4_TextChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXDM4.Text = 属性选择(comboBoxSX4.SelectedItem.ToString(), int.Parse(textBoxSX4.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【comboBoxFJQH_SelectedIndexChanged】— Chọn loại cường hóa/附魂 → tính lại mã thuộc tính phụ.
	/// Chức năng: gọi 附加属性选择(FJQH, FJ0, FJSX, FJ1) ghi vào textBoxSXFJDM; lỗi parse bỏ qua.
	/// Liên quan: 附加属性选择, comboBoxFJSX_SelectedIndexChanged, textBoxFJ0/FJ1_TextChanged.
	/// </summary>
	private void comboBoxFJQH_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXFJDM.Text = 附加属性选择((comboBoxFJQH.SelectedItem == null) ? "无" : comboBoxFJQH.SelectedItem.ToString(), int.Parse(textBoxFJ0.Text), (comboBoxFJSX.SelectedItem == null) ? "无" : comboBoxFJSX.SelectedItem.ToString(), int.Parse(textBoxFJ1.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【comboBoxFJSX_SelectedIndexChanged】— Chọn loại thuộc tính phụ → tính lại mã (như FJQH).
	/// Chức năng: 附加属性选择 → textBoxSXFJDM.
	/// Liên quan: 附加属性选择, comboBoxFJQH_SelectedIndexChanged.
	/// </summary>
	private void comboBoxFJSX_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXFJDM.Text = 附加属性选择((comboBoxFJQH.SelectedItem == null) ? "无" : comboBoxFJQH.SelectedItem.ToString(), int.Parse(textBoxFJ0.Text), (comboBoxFJSX.SelectedItem == null) ? "无" : comboBoxFJSX.SelectedItem.ToString(), int.Parse(textBoxFJ1.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【textBoxFJ0_TextChanged】— Giá trị cường hóa thay đổi → tính lại mã thuộc tính phụ.
	/// Chức năng: 附加属性选择(FJQH, FJ0, FJSX, FJ1) → textBoxSXFJDM.
	/// Liên quan: 附加属性选择, comboBoxFJQH/FJSX_SelectedIndexChanged.
	/// </summary>
	private void textBoxFJ0_TextChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXFJDM.Text = 附加属性选择((comboBoxFJQH.SelectedItem == null) ? "无" : comboBoxFJQH.SelectedItem.ToString(), int.Parse(textBoxFJ0.Text), (comboBoxFJSX.SelectedItem == null) ? "无" : comboBoxFJSX.SelectedItem.ToString(), int.Parse(textBoxFJ1.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【textBoxFJ1_TextChanged】— Giá trị thuộc tính phụ thay đổi → tính lại mã (như FJ0).
	/// Chức năng: 附加属性选择 → textBoxSXFJDM.
	/// Liên quan: 附加属性选择, comboBoxFJQH/FJSX_SelectedIndexChanged.
	/// </summary>
	private void textBoxFJ1_TextChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSXFJDM.Text = 附加属性选择((comboBoxFJQH.SelectedItem == null) ? "无" : comboBoxFJQH.SelectedItem.ToString(), int.Parse(textBoxFJ0.Text), (comboBoxFJSX.SelectedItem == null) ? "无" : comboBoxFJSX.SelectedItem.ToString(), int.Parse(textBoxFJ1.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【附加属性选择】(chọn thuộc tính phụ) — Tính mã thuộc tính phụ từ loại cường hóa + loại phụ.
	/// Chức năng: theo QHTYPE (武器强化/戒指强化... = 10000000 + số lượng; các loại khác cộng bậc tương ứng) cộng với
	/// FJSXTYPE (附魂...), trả về mã int ghép 2 phần — dùng làm tham số thuộc tính khi gửi item.
	/// Liên quan: comboBoxFJQH/FJSX, textBoxFJ0/FJ1, 属性选择 (bảng mã chính).
	/// </summary>
	// Nghiệp vụ: tạo mã thuộc tính phụ từ loại cường hóa và hiệu ứng phụ được chọn.
	private int BuildAdditionalAttributeCode(string QHTYPE, int QHNUM, string FJSXTYPE, int FJSXNUM)
	{
		int num = 0;
		try
		{
			if (QHTYPE != null)
			{
				switch (QHTYPE)
				{
				case "武器强化":
				case "戒指强化":
					num += 10000000 + QHNUM;
					break;
				case "防具强化":
				case "项链强化":
					num += 20000000 + QHNUM;
					break;
				case "披风强化":
					num += 40000000 + QHNUM;
					break;
				case "耳环强化":
					num += 30000000 + QHNUM;
					break;
				case "药品次数":
					num += 2000000000 + QHNUM;
					break;
				case "灵宠强化":
					num += 50000000 + QHNUM;
					break;
				}
			}
			if (FJSXTYPE != null)
			{
				int num2 = (FJSXNUM - 1) * 100;
				switch (FJSXTYPE)
				{
				case "火":
					num += 1000001000 + num2;
					break;
				case "水":
					num += 1000002000 + num2;
					break;
				case "风":
					num += 1000003000 + num2;
					break;
				case "内":
					num += 1000004000 + num2;
					break;
				case "外":
					num += 1000005000 + num2;
					break;
				case "毒":
					num += 1000006000 + num2;
					break;
				}
			}
		}
		catch
		{
			return num;
		}
		return num;
	}

	// wrapper tương thích: giữ tên Chinese cho caller nội bộ tạo mã thuộc tính phụ.
	private int 附加属性选择(string QHTYPE, int QHNUM, string FJSXTYPE, int FJSXNUM) => BuildAdditionalAttributeCode(QHTYPE, QHNUM, FJSXTYPE, FJSXNUM);

	/// <summary>
	/// 【属性选择】(chọn thuộc tính) — Bảng mã hóa tên thuộc tính + giá trị thành mã int của item.
	/// Chức năng: theo txt (tên thuộc tính: tấn công/phòng thủ/HP/MP/chính xác/né tránh/力/气/体/魂...) tính mã =
	/// cơ sở từng loại + giá trị sx — kết quả là các mã FLD_MAGIC0-4 khi GM gửi item.
	/// Liên quan: comboBoxSX1-4/textBoxSX1-4 (nguồn đầu vào), buttonSendItem_Click (dùng mã), 附加属性选择 (nhóm phụ).
	/// </summary>
	// Nghiệp vụ: tạo mã thuộc tính chính từ tên thuộc tính và giá trị nhập.
	private int BuildPrimaryAttributeCode(string txt, int sx)
	{
		try
		{
			if (txt != null)
			{
				switch (txt.Length)
				{
				case 7:
					switch (txt[2])
					{
					case '药':
						if (!(txt == "精九药品恢复量"))
						{
							if (!(txt == "精蓝药品恢复量"))
							{
								break;
							}
							return 1010000000 + sx;
						}
						return 1000000000 + sx;
					case '防':
						if (!(txt == "武功防御力增加"))
						{
							break;
						}
						return 110000000 + sx;
					case '金':
						if (!(txt == "获得金钱%增加"))
						{
							break;
						}
						return 120000000 + sx;
					case '命':
						if (!(txt == "武功命中%增加"))
						{
							break;
						}
						return 190000000 + sx;
					case '回':
						if (!(txt == "武功回避%增加"))
						{
							break;
						}
						return 200000000 + sx;
					}
					break;
				case 6:
					switch (txt[1])
					{
					case '九':
						if (!(txt == "精九追加生命"))
						{
							break;
						}
						return 1020000000 + sx;
					case '蓝':
						if (!(txt == "精蓝追加内力"))
						{
							break;
						}
						return 1030000000 + sx;
					case '验':
						if (!(txt == "经验值增加%"))
						{
							break;
						}
						return 150000000 + sx;
					}
					break;
				case 5:
					switch (txt[0])
					{
					case '无':
						if (!(txt == "无双恢复量"))
						{
							break;
						}
						return 1110000000 + sx;
					case '命':
						if (!(txt == "命中率增加"))
						{
							break;
						}
						return 50000000 + sx;
					case '回':
						if (!(txt == "回避率增加"))
						{
							break;
						}
						return 60000000 + sx;
					case '追':
						if (!(txt == "追加伤害值"))
						{
							break;
						}
						return 100000000 + sx;
					}
					break;
				case 4:
					switch (txt[0])
					{
					case '攻':
						if (!(txt == "攻击增加"))
						{
							break;
						}
						return 10000000 + sx;
					case '防':
						if (!(txt == "防御增加"))
						{
							break;
						}
						return 20000000 + sx;
					case '生':
						if (!(txt == "生命增加"))
						{
							break;
						}
						return 30000000 + sx;
					case '内':
						if (!(txt == "内功增加"))
						{
							break;
						}
						return 40000000 + sx;
					}
					break;
				case 8:
					switch (txt[0])
					{
					case '武':
						if (!(txt == "武功攻击力%增加"))
						{
							break;
						}
						return 70000000 + sx;
					case '全':
						if (!(txt == "全部气功等级增加"))
						{
							break;
						}
						return 80000000 + sx;
					case '升':
						if (!(txt == "升级成功率%增加"))
						{
							break;
						}
						return 90000000 + sx;
					}
					break;
				case 3:
					if (!(txt == "耐久度"))
					{
						break;
					}
					return 2000000000 + sx;
				case 9:
					if (!(txt == "死亡损失经验减少%"))
					{
						break;
					}
					return 130000000 + sx;
				}
			}
			return 0;
		}
		catch
		{
			return 0;
		}
	}

	// Nghiệp vụ: tạo mã thuộc tính đá từ loại hiển thị và giá trị nhập.
	// wrapper tương thích: giữ tên Chinese cho caller nội bộ tạo mã thuộc tính chính.
	private int 属性选择(string txt, int sx) => BuildPrimaryAttributeCode(txt, sx);

	private int BuildStoneAttributeCode(string txt, int sx)
	{
		try
		{
			if (txt != null)
			{
				switch (txt)
				{
				case "攻击增加":
					return 100000 + sx;
				case "防御增加":
					return 200000 + sx;
				case "生命增加":
					return 300000 + sx;
				case "内功增加":
					return 400000 + sx;
				case "命中率增加":
					return 500000 + sx;
				case "回避率增加":
					return 600000 + sx;
				case "追加伤害值":
					return 1000000 + sx;
				case "武功攻击力%增加":
					return 700000 + sx;
				case "全部气功等级增加":
					return 800000 + sx;
				case "升级成功率%增加":
					return 900000 + sx;
				case "武功防御力增加":
					return 1100000 + sx;
				case "获得金钱%增加":
					return 1200000 + sx;
				case "火":
					return 2001000;
				case "水":
					return 2002000;
				case "风":
					return 2003000;
				case "内":
					return 2004000;
				case "外":
					return 2005000;
				case "毒":
					return 2006000;
				case "死亡损失经验减少%":
					return 1300000 + sx;
				case "经验值增加%":
					return 1500000 + sx;
				}
			}
			return 0;
		}
		catch
		{
			return 0;
		}
	}

	// wrapper tương thích: giữ tên Chinese cho caller nội bộ tạo mã thuộc tính đá.
	private int 石头属性选择(string txt, int sx) => BuildStoneAttributeCode(txt, sx);

	/// <summary>
	/// 【comboBoxST_SelectedIndexChanged】— Chọn loại thuộc tính đặc biệt (ST) → tính mã tương ứng.
	/// Chức năng: tính mã cho textBoxSTDM theo loại ST chọn; lỗi parse bỏ qua.
	/// Liên quan: textBoxSTSX_TextChanged, buttonSendItem_Click (nhánh FLD_RESIDE2=99 dùng STDM).
	/// </summary>
	private void comboBoxST_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSTDM.Text = 石头属性选择(comboBoxST.SelectedItem.ToString(), int.Parse(textBoxSTSX.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【textBoxSTSX_TextChanged】— Giá trị thuộc tính đặc biệt thay đổi → tính lại mã ST.
	/// Chức năng: tính mã STDM theo loại ST + giá trị mới.
	/// Liên quan: comboBoxST_SelectedIndexChanged.
	/// </summary>
	private void textBoxSTSX_TextChanged(object sender, EventArgs e)
	{
		try
		{
			textBoxSTDM.Text = 石头属性选择(comboBoxST.SelectedItem.ToString(), int.Parse(textBoxSTSX.Text)).ToString();
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 【buttonITEMSelect_Click】— Nút chọn item từ danh sách vào form.
	/// Chức năng: gán item đang chọn trong listBoxALLITEM vào các trường tương ứng.
	/// Liên quan: listBoxALLITEM_SelectedIndexChanged, buttonClearItem_Click.
	/// </summary>
	private void buttonITEMSelect_Click(object sender, EventArgs e)
	{
		ItemSel itemSel = new ItemSel();
		itemSel.PID = textBoxPID;
		itemSel.NAME = null;
		itemSel.Show();
	}

	/// <summary>
	/// 【buttonClearItem_Click】— Nút xóa trắng phần thông tin item trên form.
	/// Chức năng: reset các textbox mã/thuộc tính item về rỗng/0.
	/// Liên quan: buttonITEMSelect_Click, buttonClearZBItem_Click, buttonCleraQItem_Click.
	/// </summary>
	private void buttonClearItem_Click(object sender, EventArgs e)
	{
		try
		{
		Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				players.清理背包();
				MessageBox.Show("清理背包完成");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "奥里给2" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【buttonClearZBItem_Click】— Nút xóa trắng phần trang bị (ZB = 装备) trên form.
	/// Chức năng: reset dữ liệu trang bị đang hiển thị.
	/// Liên quan: buttonSeeZBItem_Click, buttonClearItem_Click.
	/// </summary>
	private void buttonClearZBItem_Click(object sender, EventArgs e)
	{
		try
		{
		Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				for (int i = 0; i < players.TrangBiDaMacTrongO.Length; i++)
				{
					players.TrangBiDaMacTrongO[i].物品_byte = new byte[60];
				}
				players.UpdatePlayerData(players);
			players.BroadcastPlayerData();
				players.RecalculateEquipmentEffects();
				players.CalculateCharacterEquipmentData();
				players.UpdateSkillsAndStatus();
				players.UpdateMoneyAndWeight();
				players.UpdateHealthManaSp();
				players.LuuDuLieuNhanVat();
				MessageBox.Show("清理已穿装备完成");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "奥里给7" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【buttonCleraQItem_Click】— Nút xóa trắng phần item nhiệm vụ (Q = Quest, chính tả "Clera" lệch của Clear).
	/// Chức năng: reset dữ liệu item nhiệm vụ đang hiển thị.
	/// Liên quan: buttonClearQData_Click.
	/// </summary>
	private void buttonCleraQItem_Click(object sender, EventArgs e)
	{
		try
		{
		Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				for (int i = 0; i < players.VatPhamNhiemVu.Length; i++)
				{
					players.VatPhamNhiemVu[i].物品_byte = new byte[60];
				}
				players.UpdatePlayerData(players);
				players.LuuDuLieuNhanVat();
				players.发送任务物品列表();
				MessageBox.Show("清理人物物品完成");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "奥里给10" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【buttonClearQData_Click】— Nút xóa trắng dữ liệu nhiệm vụ.
	/// Chức năng: reset các trường dữ liệu quest trên form.
	/// Liên quan: buttonCleraQItem_Click.
	/// </summary>
	private void buttonClearQData_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				players.NhiemVu.Clear();
				players.UpdatePlayerData(players);
				players.LuuDuLieuNhanVat();
				players.SendCharacterMissionData();
				MessageBox.Show("清理任务完成");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "奥里给8" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【buttonClearZTData_Click】— Nút xóa trắng dữ liệu trạng thái (ZT = 状态).
	/// Chức năng: reset các trường trạng thái/buff trên form.
	/// Liên quan: nhóm buttonClear*.
	/// </summary>
	private void buttonClearZTData_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players == null)
			{
				return;
			}
			if (players.DanhSachTrangThaiThem != null)
			{
				foreach (LoaiTrangThaiThem value in players.DanhSachTrangThaiThem.Values)
				{
					if (value.FLD_PID != 1008001043 && value.FLD_PID != 1008001042)
					{
						value.ClearAdditionalStatus();
					}
				}
			}
			if (players.DanhSachTrangThaiThemMoi != null)
			{
				players.ClearNewAdditionalStatusList();
			}
			players.LuuDuLieuNhanVat();
			players.UpdatePlayerData(players);
			players.BroadcastPlayerData();
			players.RecalculateQiGongStats();
			players.RecalculateEquipmentEffects();
			players.CalculateCharacterEquipmentData();
			players.UpdateSkillsAndStatus();
			players.UpdateMoneyAndWeight();
			players.UpdateHealthManaSp();
			players.ClearAssistStatus();
			MessageBox.Show("清理状态完成");
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "奥里给9" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【buttonClearKongFu_Click】— Nút xóa trắng dữ liệu vũ công (KongFu = 功夫/武功).
	/// Chức năng: reset các trường kỹ năng/vũ công trên form.
	/// Liên quan: buttonClearQiGong_Click.
	/// </summary>
	private void buttonClearKongFu_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				players.VoCongMoi = new LoaiVoCong[5, 32];
				players.LuuDuLieuNhanVat();
				players.UpdatePlayerData(players);
			players.BroadcastPlayerData();
				players.RecalculateEquipmentEffects();
				players.CalculateCharacterEquipmentData();
				players.UpdateSkillsAndStatus();
				players.UpdateMoneyAndWeight();
				players.UpdateHealthManaSp();
				players.ClearAssistStatus();
				MessageBox.Show("清理武功完成");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "奥里给11" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【buttonClearQiGong_Click】— Nút xóa trắng dữ liệu khí công.
	/// Chức năng: reset các trường khí công trên form.
	/// Liên quan: buttonClearKongFu_Click.
	/// </summary>
	private void buttonClearQiGong_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				players.气功Clear();
				players.NangCapKhiCongThangThien.Clear();
				players.RecalculateQiGongStats();
				players.LuuDuLieuNhanVat();
				players.UpdatePlayerData(players);
			players.BroadcastPlayerData();
				players.RecalculateEquipmentEffects();
				players.CalculateCharacterEquipmentData();
				players.UpdateSkillsAndStatus();
				players.UpdateMoneyAndWeight();
				players.UpdateHealthManaSp();
				players.ClearAssistStatus();
				MessageBox.Show("清理气功完成");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "button789" + ex.Message);
		}
	}

	/// <summary>
	/// 【buttonClearPublicItem_Click】— Nút xóa trắng item công cộng/kho chung.
	/// Chức năng: reset phần hiển thị item PublicDb/kho chung.
	/// Liên quan: nhóm buttonClear*.
	/// </summary>
	private void buttonClearPublicItem_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				players.ThuocCongCong.Clear();
				players.LuuDuLieuNhanVat();
				players.UpdatePlayerData(players);
			players.BroadcastPlayerData();
				players.RecalculateEquipmentEffects();
				players.CalculateCharacterEquipmentData();
				players.UpdateSkillsAndStatus();
				players.UpdateMoneyAndWeight();
				players.UpdateHealthManaSp();
				players.ClearAssistStatus();
				MessageBox.Show("清理药品完成");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "奥里给12" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【listBoxAllPlayer_SelectedIndexChanged】— Chọn người chơi trong danh sách online.
	/// Chức năng: lấy ListBoxItem đang chọn, gán tên vào textBoxName để các chức năng khác thao tác.
	/// Liên quan: GMGJ_Load/buttonShuaXin (nạp danh sách), 查看玩家信息.
	/// </summary>
	private void listBoxAllPlayer_SelectedIndexChanged(object sender, EventArgs e)
	{
		ListBoxItem listBoxItem = (ListBoxItem)listBoxAllPlayer.SelectedItem;
		textBoxName.Text = listBoxItem.ItemText;
		if (textBoxName.Text.Length > 0)
		{
			listBoxAllPlayer.SelectedIndex = listBoxAllPlayer.FindStringExact(textBoxName.Text, 0);
			查看玩家信息();
		}
	}

	/// <summary>
	/// 【buttonSendPack_Click】— Nút gửi packet tùy chỉnh thô (hex) tới client người chơi.
	/// Chức năng: chuyển textBoxPack từ hex → byte[] (Converter.hexStringToByte2), nếu checkBox1 tick thì ghi
	/// ID toàn server vào 2 byte đầu, gửi bằng Client.Send单包封装发送. Tool debug packet — cẩn trọng khi dùng.
	/// Liên quan: Converter.hexStringToByte2, NetState.Send单包封装发送, button2_Click (tương tự).
	/// </summary>
	private void buttonSendPack_Click(object sender, EventArgs e)
	{
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null || players.Client == null)
		{
			return;
		}
		byte[] array = Converter.hexStringToByte2(textBoxPack.Text);
		if (array.Length > 10)
		{
			if (checkBox1.Checked)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(players.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			}
			players.Client.Send(array, array.Length);
		}
	}

	/// <summary>
	/// 【buttonSeePackItem_Click】— Nút xem item trong túi của người chơi.
	/// Chức năng: đọc túi TuiOTrangBi của nhân vật textBoxName và hiển thị danh sách item lên form.
	/// Liên quan: buttonSeeZBItem_Click (xem trang bị), PlayersBes.TuiOTrangBi.
	/// </summary>
	private void buttonSeePackItem_Click(object sender, EventArgs e)
	{
		序列号 = 1;
		listViewItem1.Items.Clear();
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null)
		{
			return;
		}
		for (int i = 0; i < players.TuiOTrangBi.Length; i++)
		{
			LoaiVatPham 物品类2 = players.TuiOTrangBi[i];
			if (物品类2 != null)
			{
				string[] array = new string[12];
				try
				{
					array[0] = i.ToString();
					array[1] = 物品类2.ItemId.ToString();
					array[2] = 物品类2.GetItemName();
					array[3] = 物品类2.FLD_MAGIC0.ToString();
					array[4] = 物品类2.FLD_MAGIC1.ToString();
					array[5] = 物品类2.FLD_MAGIC2.ToString();
					array[6] = 物品类2.FLD_MAGIC3.ToString();
					array[7] = 物品类2.FLD_MAGIC4.ToString();
					array[8] = 物品类2.ItemQuantity.ToString();
					array[9] = 物品类2.GlobalItemId.ToString();
					array[10] = ((物品类2.FLD_道具锁时间 == 0) ? "无" : xxjhClass.GetCharacterNameByItemTimeKey(物品类2.FLD_道具锁时间));
					array[11] = ((!物品类2.物品绑定) ? "无" : "绑定中");
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "奥里给13" + ex.StackTrace);
				}
				listViewItem1.Items.Insert(listViewItem1.Items.Count, new ListViewItem(array));
			}
		}
	}

	/// <summary>
	/// 【buttonSeeZBItem_Click】— Nút xem trang bị đang mặc của người chơi.
	/// Chức năng: đọc mảng trang bị (TrangBiMangTran/kho "个人穿戴") và hiển thị lên form.
	/// Liên quan: buttonSeePackItem_Click, buttonClearZBItem_Click.
	/// </summary>
	private void buttonSeeZBItem_Click(object sender, EventArgs e)
	{
		序列号 = 8;
		listViewItem1.Items.Clear();
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null)
		{
			return;
		}
		for (int i = 0; i < players.TrangBiDaMacTrongO.Length; i++)
		{
			LoaiVatPham 物品类2 = players.TrangBiDaMacTrongO[i];
			if (物品类2 != null)
			{
				string[] array = new string[12];
				try
				{
					array[0] = i.ToString();
					array[1] = 物品类2.ItemId.ToString();
					array[2] = 物品类2.GetItemName();
					array[3] = 物品类2.FLD_MAGIC0.ToString();
					array[4] = 物品类2.FLD_MAGIC1.ToString();
					array[5] = 物品类2.FLD_MAGIC2.ToString();
					array[6] = 物品类2.FLD_MAGIC3.ToString();
					array[7] = 物品类2.FLD_MAGIC4.ToString();
					array[8] = 物品类2.ItemQuantity.ToString();
					array[9] = 物品类2.GlobalItemId.ToString();
					array[10] = ((物品类2.FLD_道具锁时间 == 0) ? "无" : xxjhClass.GetCharacterNameByItemTimeKey(物品类2.FLD_道具锁时间));
					array[11] = ((!物品类2.物品绑定) ? "无" : "绑定中");
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "奥里给14" + ex.StackTrace);
				}
				listViewItem1.Items.Insert(listViewItem1.Items.Count, new ListViewItem(array));
			}
		}
	}

	/// <summary>
	/// 【button1_Click】— Nút gửi banner (thông báo quảng bá) tới người chơi.
	/// Chức năng: gọi SendBannerAnnouncement(textBoxPack) cho nhân vật theo tên; lỗi bỏ qua.
	/// Liên quan: PlayersBes.SendBannerAnnouncement/横幅公告, World.检查玩家name.
	/// </summary>
	private void button1_Click(object sender, EventArgs e)
	{
		try
		{
		World.FindPlayerByName(textBoxName.Text)?.SendBannerAnnouncement(textBoxPack.Text);
		}
		catch
		{
		}
	}

	/// <summary>
	/// 【buttonShuaXin_Click】— Nút làm mới (刷新) danh sách người chơi online.
	/// Chức năng: xóa listBoxAllPlayer rồi nạp lại từ World.allConnectedChars (UserName + ID toàn server).
	/// Liên quan: GMGJ_Load (nạp lần đầu), ListBoxItem.
	/// </summary>
	private void buttonShuaXin_Click(object sender, EventArgs e)
	{
		listBoxAllPlayer.Items.Clear();
		foreach (Players value in World.allConnectedChars.Values)
		{
			ListBoxItem item = new ListBoxItem(value.UserName, value.ID_ToanServerCuaNhanVat);
			listBoxAllPlayer.Items.Add(item);
		}
	}

	/// <summary>
	/// 【button2_Click】— Nút gửi packet hex thô (tương tự buttonSendPack nhưng không bắt lỗi).
	/// Chức năng: hex → byte[]; nếu checkBox1 tick thì chèn ID người chơi vào 2 byte đầu; gửi Send单包封装发送
	/// nếu packet dài &gt; 10 byte; người chơi offline/client null thì bỏ qua.
	/// Liên quan: buttonSendPack_Click, Converter.hexStringToByte2.
	/// </summary>
	private void button2_Click(object sender, EventArgs e)
	{
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null || players.Client == null)
		{
			return;
		}
		byte[] array = Converter.hexStringToByte2(textBoxPack.Text);
		if (array.Length > 10)
		{
			if (checkBox1.Checked)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(players.ID_ToanServerCuaNhanVat), 0, array, 0, 2);
			}
			players.Client.SendSinglePacketFramed(array, array.Length);
		}
	}

	/// <summary>
	/// 【textBoxName_KeyDown】— Nhấn Enter trong ô tên → tự chọn người chơi và xem thông tin.
	/// Chức năng: nếu phím xeturn và tên khác rỗng: chọn trong listBoxAllPlayer rồi gọi 查看玩家信息.
	/// Liên quan: 查看玩家信息, listBoxAllPlayer.
	/// </summary>
	private void textBoxName_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return && textBoxName.Text.Length > 0)
		{
			listBoxAllPlayer.SelectedIndex = listBoxAllPlayer.FindStringExact(textBoxName.Text, 0);
			查看玩家信息();
		}
	}

	/// <summary>
	/// 【buttonPlayerEdit_Click】— Nút "sửa nhân vật": ghi toàn bộ dữ liệu từ form vào nhân vật online.
	/// Chức năng: QueryCashShopCurrency trước để có số dư mới; gán từ textbox: ngân/đá (LuuDuLieuCash), level, nghề cấp,
	/// kinh nghiệm, 武勋, 历练, bản đồ, chính tà, tiền, điểm vũ công thăng thiên, 神女, chuyển sinh (+3 chỉ số cộng thêm),
	/// tỉ lệ chí mạng, giết/chết, tiền 2 kho, TitlePoints/玫瑰, 固定伤害, tỉ lệ cường hóa, nạp tích lũy, GameSecurityCode (lưu riêng
	/// qua xxjhClass.保存安全码数据 nếu đổi); sau đó LuuDuLieuNhanVat + cập nhật client (UpdateMoneyAndWeight,
	/// UpdateExperienceAndTraining, UpdateSkillsAndStatus, 更新人物数据, UpdateHealthManaSp).
	/// Liên quan: 查看玩家信息 (đọc/ghi cùng bộ textbox), Players.LuuDuLieuNhanVat, xxjhClass.保存安全码数据.
	/// </summary>
	private void buttonPlayerEdit_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				players.QueryCashShopCurrency();
				players.FLD_RXPIONT = int.Parse(textBoxxXPIONT.Text);
				players.FLD_RXPIONTX = int.Parse(textBox18.Text);
				players.LuuDuLieuCash();
				players.Player_Level = int.Parse(textBoxPlayerLevel.Text);
				players.Player_Job_leve = int.Parse(textBoxPlayerJobLevel.Text);
				players.KinhNghiemNhanVat = long.Parse(textBoxPlayerEXP.Text);
				players.Player_WuXun = int.Parse(textBoxPlayerWuXun.Text);
				players.Player_ExpErience = int.Parse(textBoxPlayerLL.Text);
				players.NhanVatToaDo_BanDo = int.Parse(textBoxPlayerMap.Text);
				players.NhanVatChinhTa = int.Parse(textBoxSE.Text);
				players.Player_Money = long.Parse(textBoxPlayerMoney.Text);
				players.DiemVoCongThangThien = int.Parse(textBoxPlayerSTWG.Text);
				players.GoddessSkillPoints = int.Parse(textBoxShenLi.Text);
				players.SoLanChuyenSinh = int.Parse(textBox3.Text);
				players.TanCong_Them_ChuyenSinh = int.Parse(textBox4.Text);
				players.PhongNgu_Them_ChuyenSinh = int.Parse(textBox5.Text);
				players.SinhMenh_Them_ChuyenSinh = int.Parse(textBox6.Text);
				players.NhanVatTyLeChiMang = int.Parse(textBox7.Text);
				players.SoLanGietNguoi = int.Parse(textBox8.Text);
				players.SoLanBiGiet = int.Parse(textBox9.Text);
				players.SoTienTrongKhoCaNhan = long.Parse(textBox12.Text);
				players.SoTienTrongKhoLuuChung = long.Parse(textBox13.Text);
				players.TitlePoints = int.Parse(textBox16.Text);
				players.玫瑰称号积分 = int.Parse(textBox17.Text);
				players.FixedDamage = int.Parse(textBox19.Text);
				players.GMTool_XacSuat_CuongHoa_HopThanh = double.Parse(textBox20.Text);
				players.NapTichLuy = int.Parse(textBox21.Text);
				if (players.GameSecurityCode != textBox22.Text)
				{
					xxjhClass.SaveAccountSecurityCode(players.Userid, textBox22.Text.Trim());
				}
				players.GameSecurityCode = textBox22.Text;
				players.LuuDuLieuNhanVat();
				players.UpdateMoneyAndWeight();
				players.UpdateExperienceAndTraining();
				players.UpdateSkillsAndStatus();
				players.UpdatePlayerData(players);
				players.UpdateHealthManaSp();
				MessageBox.Show("Sửa人物数据成功");
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Sửa人物数据Sửa出错：" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【buttonPlayerAdd_Click】— Nút "cộng" tài nguyên cho nhân vật (tiền/vật phẩm/điểm...).
	/// Chức năng: đọc giá trị từ form và cộng vào các trường tương ứng của nhân vật rồi lưu + cập nhật client.
	/// Liên quan: buttonPlayerEdit_Click, buttonPlayerSub_Click, Players.LuuDuLieuNhanVat.
	/// </summary>
	private void buttonPlayerAdd_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players == null)
			{
				return;
			}
			if (comboBoxPlayerSXSelect.Text != null)
			{
				switch (comboBoxPlayerSXSelect.Text)
				{
				case "人物元宝":
					players.AuditGoldData(int.Parse(textBoxPlayerSXValue.Text), 1, "GM工具3");
					break;
				case "人物钻石":
					players.AuditDiamondData(int.Parse(textBoxPlayerSXValue.Text), 1, "GM工具3");
					break;
				case "人物等级":
					players.Player_Level += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "人物转职":
					players.Player_Job_leve += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "人物经验":
					players.KinhNghiemNhanVat += long.Parse(textBoxPlayerSXValue.Text);
					break;
				case "人物武勋":
					players.AdjustMartialMerit(int.Parse(textBoxPlayerSXValue.Text), 1, "GM工具3");
					break;
				case "人物历练":
					players.Player_ExpErience += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "善恶值":
					players.NhanVatChinhTa += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "游戏币":
					players.Player_Money += long.Parse(textBoxPlayerSXValue.Text);
					break;
				case "升天武功点":
					players.DiemVoCongThangThien += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "神女神力点":
					players.GoddessSkillPoints += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "转生次数":
					players.SoLanChuyenSinh += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "转生攻击":
					players.TanCong_Them_ChuyenSinh += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "转生防御":
					players.PhongNgu_Them_ChuyenSinh += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "转生生命":
					players.SinhMenh_Them_ChuyenSinh += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "个人暴率":
					players.NhanVatTyLeChiMang += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "杀人次数":
					players.SoLanGietNguoi += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "被杀次数":
					players.SoLanBiGiet += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "宝石称号":
					players.TitlePoints += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "玫瑰称号":
				players.玫瑰称号积分 += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "累计充值":
					players.NapTichLuy += int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "个人仓库金钱":
					players.SoTienTrongKhoCaNhan += long.Parse(textBoxPlayerSXValue.Text);
					break;
				case "综合仓库金钱":
					players.SoTienTrongKhoLuuChung += long.Parse(textBoxPlayerSXValue.Text);
					break;
				}
			}
			players.LuuDuLieuNhanVat();
			players.UpdateMoneyAndWeight();
			players.UpdateExperienceAndTraining();
			players.UpdateSkillsAndStatus();
			players.UpdatePlayerData(players);
			players.UpdateHealthManaSp();
			MessageBox.Show("Thêm人物数据成功");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Thêm人物数据Sửa出错：" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【buttonPlayerSub_Click】— Nút "trừ" tài nguyên của nhân vật (ngược buttonPlayerAdd).
	/// Chức năng: đọc giá trị từ form và trừ khỏi các trường tương ứng rồi lưu + cập nhật client.
	/// Liên quan: buttonPlayerAdd_Click, buttonPlayerEdit_Click.
	/// </summary>
	private void buttonPlayerSub_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players == null)
			{
				return;
			}
			if (comboBoxPlayerSXSelect.Text != null)
			{
				switch (comboBoxPlayerSXSelect.Text)
				{
				case "人物元宝":
					players.AuditGoldData(int.Parse(textBoxPlayerSXValue.Text), 0, "GM工具3");
					break;
				case "人物钻石":
					players.AuditDiamondData(int.Parse(textBoxPlayerSXValue.Text), 0, "GM工具3");
					break;
				case "人物等级":
					players.Player_Level -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "人物转职":
					players.Player_Job_leve -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "人物经验":
					players.KinhNghiemNhanVat -= long.Parse(textBoxPlayerSXValue.Text);
					break;
				case "人物武勋":
					players.AdjustMartialMerit(int.Parse(textBoxPlayerSXValue.Text), 0, "GM工具3");
					break;
				case "人物历练":
					players.Player_ExpErience -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "善恶值":
					players.NhanVatChinhTa -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "游戏币":
					players.Player_Money -= long.Parse(textBoxPlayerSXValue.Text);
					break;
				case "升天武功点":
					players.DiemVoCongThangThien -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "神女神力点":
					players.GoddessSkillPoints -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "转生次数":
					players.SoLanChuyenSinh -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "转生攻击":
					players.TanCong_Them_ChuyenSinh -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "转生防御":
					players.PhongNgu_Them_ChuyenSinh -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "转生生命":
					players.SinhMenh_Them_ChuyenSinh -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "个人暴率":
					players.NhanVatTyLeChiMang -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "杀人次数":
					players.SoLanGietNguoi -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "被杀次数":
					players.SoLanBiGiet -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "宝石称号":
					players.TitlePoints -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "玫瑰称号":
				players.玫瑰称号积分 -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "累计充值":
					players.NapTichLuy -= int.Parse(textBoxPlayerSXValue.Text);
					break;
				case "个人仓库金钱":
					players.SoTienTrongKhoCaNhan -= long.Parse(textBoxPlayerSXValue.Text);
					break;
				case "综合仓库金钱":
					players.SoTienTrongKhoLuuChung -= long.Parse(textBoxPlayerSXValue.Text);
					break;
				}
			}
			players.LuuDuLieuNhanVat();
			players.UpdateMoneyAndWeight();
			players.UpdateExperienceAndTraining();
			players.UpdateSkillsAndStatus();
			players.UpdatePlayerData(players);
			players.UpdateHealthManaSp();
			MessageBox.Show("减少人物数据成功");
		}
		catch (Exception ex)
		{
			MessageBox.Show("减少人物数据Sửa出错：" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【buttonPlayerSX (Add/Sub dùng chung)】— Thêm/cộng hoặc trừ giá trị thuộc tính chọn từ comboBoxPlayerSXSelect.
	/// Chức năng (switch loại): 人物元宝 → 检察元宝数据, 人物钻石 → 检察钻石数据, 人物等级/转职/经验/武勋(武勋加减)/历练/
	/// 善恶值/游戏币/升天武功点/神女神力点/转生次数-攻-防-血/个人暴率/杀人-被杀次数/宝石称号-玫瑰称号/累计充值/个人仓库金钱
	/// ... cộng/trừ textBoxPlayerSXValue vào trường tương ứng. Nguồn: buttonPlayerAdd_Click / buttonPlayerSub_Click.
	/// Liên quan: Players.检察元宝数据/检察钻石数据/武勋加减, các trường Player_* của PlayersBes.
	/// </summary>
	private void button3_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				int 人物全服ID = int.Parse(textBox2.Text);
				int 异常ID = int.Parse(textBox1.Text);
				World.异常状态效果(players, 人物全服ID, 异常ID, 1, 1, 10000);
				MessageBox.Show("Thêm异常数据成功");
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Thêm异常数据Sửa出错：" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【button4_Click】— Nút "查名字" (tìm theo tên): lọc/tìm người chơi theo từ khóa textBoxKey.
	/// Chức năng: tìm trong World.allConnectedChars những tên chứa từ khóa và hiển thị vào danh sách.
	/// Liên quan: button5_Click, listBoxAllPlayer, World.allConnectedChars.
	/// </summary>
	private void button4_Click(object sender, EventArgs e)
	{
		string text = textBoxKey.Text;
		if (text.Length <= 0)
		{
			return;
		}
		listBoxAllPlayer.Items.Clear();
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.UserName.IndexOf(text) != -1)
			{
				ListBoxItem item = new ListBoxItem(value.UserName, value.ID_ToanServerCuaNhanVat);
				listBoxAllPlayer.Items.Add(item);
			}
		}
	}

	/// <summary>
	/// 【button5_Click】— Nút phụ của nhóm tìm kiếm người chơi (chức năng theo label "全服或怪ID" — thao tác theo ID).
	/// Chức năng: thao tác người chơi/quái theo ID nhập vào (đi kèm button3 异常状态 trong cùng tab).
	/// Liên quan: button3_Click, button4_Click.
	/// </summary>
	private void button5_Click(object sender, EventArgs e)
	{
		string text = textBoxKey.Text;
		if (text.Length <= 0)
		{
			return;
		}
		listBoxAllPlayer.Items.Clear();
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.Userid.IndexOf(text) != -1)
			{
				ListBoxItem item = new ListBoxItem(value.UserName, value.ID_ToanServerCuaNhanVat);
				listBoxAllPlayer.Items.Add(item);
			}
		}
	}

	/// <summary>
	/// 【Dispose(bool)】— Giải phóng tài nguyên form (pattern chuẩn WinForms).
	/// Chức năng: nếu disposing và components != null thì components.Dispose(); gọi base.Dispose.
	/// Liên quan: components (IContainer), Form.Dispose.
	/// </summary>
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	/// <summary>
	/// 【InitializeComponent】— Code designer dựng toàn bộ control của form (tab, nút, textbox...).
	/// Chức năng: sinh tự động bởi VS Designer — khai báo và cấu hình ~200 control, layout, resource;
	/// KHÔNG sửa tay nếu không mở designer.
	/// Liên quan: xWSXB() (gọi), các control thành viên của form.
	/// </summary>
	private void InitializeComponent()
	{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xWSXB));
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button20 = new System.Windows.Forms.Button();
            this.button19 = new System.Windows.Forms.Button();
            this.button18 = new System.Windows.Forms.Button();
            this.button17 = new System.Windows.Forms.Button();
            this.button16 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.buttonClearPublicItem = new System.Windows.Forms.Button();
            this.buttonClearQiGong = new System.Windows.Forms.Button();
            this.buttonClearKongFu = new System.Windows.Forms.Button();
            this.buttonClearZTData = new System.Windows.Forms.Button();
            this.buttonClearQData = new System.Windows.Forms.Button();
            this.buttonCleraQItem = new System.Windows.Forms.Button();
            this.buttonClearZBItem = new System.Windows.Forms.Button();
            this.buttonClearItem = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.textBox22 = new System.Windows.Forms.TextBox();
            this.label55 = new System.Windows.Forms.Label();
            this.label54 = new System.Windows.Forms.Label();
            this.textBox21 = new System.Windows.Forms.TextBox();
            this.label53 = new System.Windows.Forms.Label();
            this.label52 = new System.Windows.Forms.Label();
            this.label51 = new System.Windows.Forms.Label();
            this.label50 = new System.Windows.Forms.Label();
            this.textBox20 = new System.Windows.Forms.TextBox();
            this.textBox19 = new System.Windows.Forms.TextBox();
            this.textBox18 = new System.Windows.Forms.TextBox();
            this.textBox17 = new System.Windows.Forms.TextBox();
            this.textBox16 = new System.Windows.Forms.TextBox();
            this.label49 = new System.Windows.Forms.Label();
            this.textBox15 = new System.Windows.Forms.TextBox();
            this.textBox14 = new System.Windows.Forms.TextBox();
            this.label48 = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.textBox13 = new System.Windows.Forms.TextBox();
            this.textBox12 = new System.Windows.Forms.TextBox();
            this.label46 = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label43 = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.textBoxShenLi = new System.Windows.Forms.TextBox();
            this.buttonPlayerSub = new System.Windows.Forms.Button();
            this.buttonPlayerAdd = new System.Windows.Forms.Button();
            this.buttonPlayerEdit = new System.Windows.Forms.Button();
            this.textBoxPlayerSXValue = new System.Windows.Forms.TextBox();
            this.label32 = new System.Windows.Forms.Label();
            this.comboBoxPlayerSXSelect = new System.Windows.Forms.ComboBox();
            this.label30 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.textBoxSE = new System.Windows.Forms.TextBox();
            this.textBoxPlayerSTWG = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxPlayerY = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxPlayerX = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxPlayerMap = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxPlayerLL = new System.Windows.Forms.TextBox();
            this.textBoxPlayerWuXun = new System.Windows.Forms.TextBox();
            this.textBoxPlayerEXP = new System.Windows.Forms.TextBox();
            this.textBoxPlayerMoney = new System.Windows.Forms.TextBox();
            this.textBoxPlayerJobLevel = new System.Windows.Forms.TextBox();
            this.textBoxPlayerJob = new System.Windows.Forms.TextBox();
            this.textBoxPlayerLevel = new System.Windows.Forms.TextBox();
            this.textBoxxXPIONT = new System.Windows.Forms.TextBox();
            this.textBoxUserID = new System.Windows.Forms.TextBox();
            this.textBoxWorldID = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.buttonITEMSelect = new System.Windows.Forms.Button();
            this.textBoxSTSX = new System.Windows.Forms.TextBox();
            this.comboBoxST = new System.Windows.Forms.ComboBox();
            this.textBoxSTDM = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.textBoxJH = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.textBoxTS = new System.Windows.Forms.TextBox();
            this.checkBoxBD = new System.Windows.Forms.CheckBox();
            this.label15 = new System.Windows.Forms.Label();
            this.textBoxZHH = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.textBoxCHH = new System.Windows.Forms.TextBox();
            this.textBoxFJ0 = new System.Windows.Forms.TextBox();
            this.comboBoxFJSX = new System.Windows.Forms.ComboBox();
            this.comboBoxFJQH = new System.Windows.Forms.ComboBox();
            this.textBoxSX4 = new System.Windows.Forms.TextBox();
            this.textBoxSX3 = new System.Windows.Forms.TextBox();
            this.textBoxSX2 = new System.Windows.Forms.TextBox();
            this.textBoxSX1 = new System.Windows.Forms.TextBox();
            this.comboBoxSX3 = new System.Windows.Forms.ComboBox();
            this.comboBoxSX2 = new System.Windows.Forms.ComboBox();
            this.comboBoxSX1 = new System.Windows.Forms.ComboBox();
            this.textBoxFJ1 = new System.Windows.Forms.TextBox();
            this.comboBoxSX4 = new System.Windows.Forms.ComboBox();
            this.textBoxPID = new System.Windows.Forms.TextBox();
            this.label40 = new System.Windows.Forms.Label();
            this.buttonSendItem = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxNUM = new System.Windows.Forms.TextBox();
            this.listBoxALLITEM = new System.Windows.Forms.ListBox();
            this.comboBoxITEMTYPE = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxSXFJDM = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.textBoxSXDM1 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBoxSXDM2 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.textBoxSXDM3 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBoxSXDM4 = new System.Windows.Forms.TextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.button14 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.buttonSeeZBItem = new System.Windows.Forms.Button();
            this.listViewItem1 = new System.Windows.Forms.ListView();
            this.columnHeader_0 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader_1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader_2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader_3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader_8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader_4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader_5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader_6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.buttonSeePackItem = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.button8 = new System.Windows.Forms.Button();
            this.textBox11 = new System.Windows.Forms.TextBox();
            this.label44 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label31 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label33 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.textBoxPack = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.buttonSendPack = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.删除数据 = new System.Windows.Forms.ToolStripMenuItem();
            this.绑定物品 = new System.Windows.Forms.ToolStripMenuItem();
            this.解绑物品 = new System.Windows.Forms.ToolStripMenuItem();
            this.listBoxAllPlayer = new System.Windows.Forms.ListBox();
            this.buttonShuaXin = new System.Windows.Forms.Button();
            this.textBoxKey = new System.Windows.Forms.TextBox();
            this.label34 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(10, 63);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(170, 21);
            this.textBoxName.TabIndex = 53;
            this.textBoxName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxName_KeyDown);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(188, 5);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1014, 490);
            this.tabControl1.TabIndex = 63;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox2);
            this.tabPage2.Controls.Add(this.groupBox3);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1006, 464);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "属性Sửa";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button20);
            this.groupBox2.Controls.Add(this.button19);
            this.groupBox2.Controls.Add(this.button18);
            this.groupBox2.Controls.Add(this.button17);
            this.groupBox2.Controls.Add(this.button16);
            this.groupBox2.Controls.Add(this.button15);
            this.groupBox2.Controls.Add(this.buttonClearPublicItem);
            this.groupBox2.Controls.Add(this.buttonClearQiGong);
            this.groupBox2.Controls.Add(this.buttonClearKongFu);
            this.groupBox2.Controls.Add(this.buttonClearZTData);
            this.groupBox2.Controls.Add(this.buttonClearQData);
            this.groupBox2.Controls.Add(this.buttonCleraQItem);
            this.groupBox2.Controls.Add(this.buttonClearZBItem);
            this.groupBox2.Controls.Add(this.buttonClearItem);
            this.groupBox2.Location = new System.Drawing.Point(692, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(308, 450);
            this.groupBox2.TabIndex = 28;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "清理操作";
            // 
            // button20
            // 
            this.button20.Location = new System.Drawing.Point(16, 384);
            this.button20.Name = "button20";
            this.button20.Size = new System.Drawing.Size(104, 23);
            this.button20.TabIndex = 88;
            this.button20.Text = "解冻装备(Tất cả)";
            this.button20.UseVisualStyleBackColor = true;
            this.button20.Click += new System.EventHandler(this.button20_Click);
            // 
            // button19
            // 
            this.button19.Location = new System.Drawing.Point(16, 355);
            this.button19.Name = "button19";
            this.button19.Size = new System.Drawing.Size(104, 23);
            this.button19.TabIndex = 87;
            this.button19.Text = "解锁装备(自己)";
            this.button19.UseVisualStyleBackColor = true;
            this.button19.Click += new System.EventHandler(this.button19_Click);
            // 
            // button18
            // 
            this.button18.Location = new System.Drawing.Point(16, 326);
            this.button18.Name = "button18";
            this.button18.Size = new System.Drawing.Size(104, 23);
            this.button18.TabIndex = 86;
            this.button18.Text = "清理英雄Vũ khí";
            this.button18.UseVisualStyleBackColor = true;
            this.button18.Click += new System.EventHandler(this.button18_Click);
            // 
            // button17
            // 
            this.button17.Location = new System.Drawing.Point(16, 297);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(104, 23);
            this.button17.TabIndex = 85;
            this.button17.Text = "清理锁定背包";
            this.button17.UseVisualStyleBackColor = true;
            this.button17.Click += new System.EventHandler(this.button17_Click);
            // 
            // button16
            // 
            this.button16.Location = new System.Drawing.Point(16, 268);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(104, 23);
            this.button16.TabIndex = 84;
            this.button16.Text = "清理绑定背包";
            this.button16.UseVisualStyleBackColor = true;
            this.button16.Click += new System.EventHandler(this.button16_Click);
            // 
            // button15
            // 
            this.button15.Location = new System.Drawing.Point(16, 240);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(104, 23);
            this.button15.TabIndex = 83;
            this.button15.Text = "清理行囊";
            this.button15.UseVisualStyleBackColor = true;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // buttonClearPublicItem
            // 
            this.buttonClearPublicItem.Location = new System.Drawing.Point(16, 185);
            this.buttonClearPublicItem.Name = "buttonClearPublicItem";
            this.buttonClearPublicItem.Size = new System.Drawing.Size(104, 23);
            this.buttonClearPublicItem.TabIndex = 82;
            this.buttonClearPublicItem.Text = "清空公有物品";
            this.buttonClearPublicItem.UseVisualStyleBackColor = true;
            this.buttonClearPublicItem.Click += new System.EventHandler(this.buttonClearPublicItem_Click);
            // 
            // buttonClearQiGong
            // 
            this.buttonClearQiGong.Location = new System.Drawing.Point(16, 211);
            this.buttonClearQiGong.Name = "buttonClearQiGong";
            this.buttonClearQiGong.Size = new System.Drawing.Size(104, 23);
            this.buttonClearQiGong.TabIndex = 81;
            this.buttonClearQiGong.Text = "清空气功数据";
            this.buttonClearQiGong.UseVisualStyleBackColor = true;
            this.buttonClearQiGong.Click += new System.EventHandler(this.buttonClearQiGong_Click);
            // 
            // buttonClearKongFu
            // 
            this.buttonClearKongFu.Location = new System.Drawing.Point(16, 157);
            this.buttonClearKongFu.Name = "buttonClearKongFu";
            this.buttonClearKongFu.Size = new System.Drawing.Size(104, 23);
            this.buttonClearKongFu.TabIndex = 80;
            this.buttonClearKongFu.Text = "清空技能数据";
            this.buttonClearKongFu.UseVisualStyleBackColor = true;
            this.buttonClearKongFu.Click += new System.EventHandler(this.buttonClearKongFu_Click);
            // 
            // buttonClearZTData
            // 
            this.buttonClearZTData.Location = new System.Drawing.Point(16, 130);
            this.buttonClearZTData.Name = "buttonClearZTData";
            this.buttonClearZTData.Size = new System.Drawing.Size(104, 23);
            this.buttonClearZTData.TabIndex = 79;
            this.buttonClearZTData.Text = "清空状态数据";
            this.buttonClearZTData.UseVisualStyleBackColor = true;
            this.buttonClearZTData.Click += new System.EventHandler(this.buttonClearZTData_Click);
            // 
            // buttonClearQData
            // 
            this.buttonClearQData.Location = new System.Drawing.Point(16, 103);
            this.buttonClearQData.Name = "buttonClearQData";
            this.buttonClearQData.Size = new System.Drawing.Size(104, 23);
            this.buttonClearQData.TabIndex = 78;
            this.buttonClearQData.Text = "清空任务数据";
            this.buttonClearQData.UseVisualStyleBackColor = true;
            this.buttonClearQData.Click += new System.EventHandler(this.buttonClearQData_Click);
            // 
            // buttonCleraQItem
            // 
            this.buttonCleraQItem.Location = new System.Drawing.Point(16, 76);
            this.buttonCleraQItem.Name = "buttonCleraQItem";
            this.buttonCleraQItem.Size = new System.Drawing.Size(104, 23);
            this.buttonCleraQItem.TabIndex = 77;
            this.buttonCleraQItem.Text = "清空任务物品";
            this.buttonCleraQItem.UseVisualStyleBackColor = true;
            this.buttonCleraQItem.Click += new System.EventHandler(this.buttonCleraQItem_Click);
            // 
            // buttonClearZBItem
            // 
            this.buttonClearZBItem.Location = new System.Drawing.Point(16, 49);
            this.buttonClearZBItem.Name = "buttonClearZBItem";
            this.buttonClearZBItem.Size = new System.Drawing.Size(104, 23);
            this.buttonClearZBItem.TabIndex = 76;
            this.buttonClearZBItem.Text = "清空已装备物品";
            this.buttonClearZBItem.UseVisualStyleBackColor = true;
            this.buttonClearZBItem.Click += new System.EventHandler(this.buttonClearZBItem_Click);
            // 
            // buttonClearItem
            // 
            this.buttonClearItem.Location = new System.Drawing.Point(16, 21);
            this.buttonClearItem.Name = "buttonClearItem";
            this.buttonClearItem.Size = new System.Drawing.Size(104, 23);
            this.buttonClearItem.TabIndex = 75;
            this.buttonClearItem.Text = "清理背包";
            this.buttonClearItem.UseVisualStyleBackColor = true;
            this.buttonClearItem.Click += new System.EventHandler(this.buttonClearItem_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.textBox22);
            this.groupBox3.Controls.Add(this.label55);
            this.groupBox3.Controls.Add(this.label54);
            this.groupBox3.Controls.Add(this.textBox21);
            this.groupBox3.Controls.Add(this.label53);
            this.groupBox3.Controls.Add(this.label52);
            this.groupBox3.Controls.Add(this.label51);
            this.groupBox3.Controls.Add(this.label50);
            this.groupBox3.Controls.Add(this.textBox20);
            this.groupBox3.Controls.Add(this.textBox19);
            this.groupBox3.Controls.Add(this.textBox18);
            this.groupBox3.Controls.Add(this.textBox17);
            this.groupBox3.Controls.Add(this.textBox16);
            this.groupBox3.Controls.Add(this.label49);
            this.groupBox3.Controls.Add(this.textBox15);
            this.groupBox3.Controls.Add(this.textBox14);
            this.groupBox3.Controls.Add(this.label48);
            this.groupBox3.Controls.Add(this.label47);
            this.groupBox3.Controls.Add(this.textBox13);
            this.groupBox3.Controls.Add(this.textBox12);
            this.groupBox3.Controls.Add(this.label46);
            this.groupBox3.Controls.Add(this.label45);
            this.groupBox3.Controls.Add(this.textBox10);
            this.groupBox3.Controls.Add(this.textBox9);
            this.groupBox3.Controls.Add(this.textBox8);
            this.groupBox3.Controls.Add(this.textBox7);
            this.groupBox3.Controls.Add(this.textBox6);
            this.groupBox3.Controls.Add(this.textBox5);
            this.groupBox3.Controls.Add(this.textBox4);
            this.groupBox3.Controls.Add(this.label43);
            this.groupBox3.Controls.Add(this.label42);
            this.groupBox3.Controls.Add(this.label41);
            this.groupBox3.Controls.Add(this.label39);
            this.groupBox3.Controls.Add(this.label38);
            this.groupBox3.Controls.Add(this.label37);
            this.groupBox3.Controls.Add(this.label36);
            this.groupBox3.Controls.Add(this.textBox3);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.label35);
            this.groupBox3.Controls.Add(this.textBoxShenLi);
            this.groupBox3.Controls.Add(this.buttonPlayerSub);
            this.groupBox3.Controls.Add(this.buttonPlayerAdd);
            this.groupBox3.Controls.Add(this.buttonPlayerEdit);
            this.groupBox3.Controls.Add(this.textBoxPlayerSXValue);
            this.groupBox3.Controls.Add(this.label32);
            this.groupBox3.Controls.Add(this.comboBoxPlayerSXSelect);
            this.groupBox3.Controls.Add(this.label30);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.textBoxSE);
            this.groupBox3.Controls.Add(this.textBoxPlayerSTWG);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.textBoxPlayerY);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.textBoxPlayerX);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.textBoxPlayerMap);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.textBoxPlayerLL);
            this.groupBox3.Controls.Add(this.textBoxPlayerWuXun);
            this.groupBox3.Controls.Add(this.textBoxPlayerEXP);
            this.groupBox3.Controls.Add(this.textBoxPlayerMoney);
            this.groupBox3.Controls.Add(this.textBoxPlayerJobLevel);
            this.groupBox3.Controls.Add(this.textBoxPlayerJob);
            this.groupBox3.Controls.Add(this.textBoxPlayerLevel);
            this.groupBox3.Controls.Add(this.textBoxxXPIONT);
            this.groupBox3.Controls.Add(this.textBoxUserID);
            this.groupBox3.Controls.Add(this.textBoxWorldID);
            this.groupBox3.Controls.Add(this.label19);
            this.groupBox3.Controls.Add(this.label20);
            this.groupBox3.Controls.Add(this.label21);
            this.groupBox3.Controls.Add(this.label22);
            this.groupBox3.Controls.Add(this.label23);
            this.groupBox3.Controls.Add(this.label24);
            this.groupBox3.Controls.Add(this.label25);
            this.groupBox3.Controls.Add(this.label26);
            this.groupBox3.Controls.Add(this.label27);
            this.groupBox3.Controls.Add(this.label28);
            this.groupBox3.Location = new System.Drawing.Point(8, 8);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(678, 450);
            this.groupBox3.TabIndex = 27;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "人物属性";
            // 
            // textBox22
            // 
            this.textBox22.Location = new System.Drawing.Point(536, 306);
            this.textBox22.Name = "textBox22";
            this.textBox22.Size = new System.Drawing.Size(136, 21);
            this.textBox22.TabIndex = 122;
            // 
            // label55
            // 
            this.label55.AutoSize = true;
            this.label55.Location = new System.Drawing.Point(464, 312);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(47, 12);
            this.label55.TabIndex = 121;
            this.label55.Text = "验证码:";
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.Location = new System.Drawing.Point(471, 222);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(59, 12);
            this.label54.TabIndex = 120;
            this.label54.Text = "累计充值:";
            // 
            // textBox21
            // 
            this.textBox21.Location = new System.Drawing.Point(536, 217);
            this.textBox21.Name = "textBox21";
            this.textBox21.Size = new System.Drawing.Size(136, 21);
            this.textBox21.TabIndex = 119;
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Location = new System.Drawing.Point(471, 195);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(59, 12);
            this.label53.TabIndex = 118;
            this.label53.Text = "临时概率:";
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.Location = new System.Drawing.Point(471, 168);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(59, 12);
            this.label52.TabIndex = 117;
            this.label52.Text = "临时伤害:";
            // 
            // label51
            // 
            this.label51.AutoSize = true;
            this.label51.Location = new System.Drawing.Point(471, 79);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(59, 12);
            this.label51.TabIndex = 116;
            this.label51.Text = "宝石Danh hiệu:";
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.Location = new System.Drawing.Point(471, 140);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(59, 12);
            this.label50.TabIndex = 115;
            this.label50.Text = "共有钻石:";
            // 
            // textBox20
            // 
            this.textBox20.Location = new System.Drawing.Point(536, 189);
            this.textBox20.Name = "textBox20";
            this.textBox20.Size = new System.Drawing.Size(136, 21);
            this.textBox20.TabIndex = 114;
            // 
            // textBox19
            // 
            this.textBox19.Location = new System.Drawing.Point(536, 162);
            this.textBox19.Name = "textBox19";
            this.textBox19.Size = new System.Drawing.Size(136, 21);
            this.textBox19.TabIndex = 113;
            // 
            // textBox18
            // 
            this.textBox18.Location = new System.Drawing.Point(536, 135);
            this.textBox18.Name = "textBox18";
            this.textBox18.Size = new System.Drawing.Size(136, 21);
            this.textBox18.TabIndex = 112;
            // 
            // textBox17
            // 
            this.textBox17.Location = new System.Drawing.Point(536, 101);
            this.textBox17.Name = "textBox17";
            this.textBox17.Size = new System.Drawing.Size(136, 21);
            this.textBox17.TabIndex = 111;
            // 
            // textBox16
            // 
            this.textBox16.Location = new System.Drawing.Point(536, 74);
            this.textBox16.Name = "textBox16";
            this.textBox16.Size = new System.Drawing.Size(136, 21);
            this.textBox16.TabIndex = 110;
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.Location = new System.Drawing.Point(471, 107);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(59, 12);
            this.label49.TabIndex = 109;
            this.label49.Text = "玫瑰Danh hiệu:";
            // 
            // textBox15
            // 
            this.textBox15.Location = new System.Drawing.Point(536, 274);
            this.textBox15.Name = "textBox15";
            this.textBox15.Size = new System.Drawing.Size(136, 21);
            this.textBox15.TabIndex = 108;
            // 
            // textBox14
            // 
            this.textBox14.Location = new System.Drawing.Point(536, 246);
            this.textBox14.Name = "textBox14";
            this.textBox14.Size = new System.Drawing.Size(136, 21);
            this.textBox14.TabIndex = 107;
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Location = new System.Drawing.Point(464, 279);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(71, 12);
            this.label48.TabIndex = 106;
            this.label48.Text = "本次登陆IP:";
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Location = new System.Drawing.Point(464, 251);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(71, 12);
            this.label47.TabIndex = 105;
            this.label47.Text = "上次登陆IP:";
            // 
            // textBox13
            // 
            this.textBox13.Location = new System.Drawing.Point(536, 47);
            this.textBox13.Name = "textBox13";
            this.textBox13.Size = new System.Drawing.Size(136, 21);
            this.textBox13.TabIndex = 104;
            // 
            // textBox12
            // 
            this.textBox12.Location = new System.Drawing.Point(536, 22);
            this.textBox12.Name = "textBox12";
            this.textBox12.Size = new System.Drawing.Size(136, 21);
            this.textBox12.TabIndex = 103;
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Location = new System.Drawing.Point(465, 53);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(71, 12);
            this.label46.TabIndex = 102;
            this.label46.Text = "综合仓库钱:";
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Location = new System.Drawing.Point(465, 27);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(71, 12);
            this.label45.TabIndex = 101;
            this.label45.Text = "个人仓库钱:";
            // 
            // textBox10
            // 
            this.textBox10.Location = new System.Drawing.Point(323, 327);
            this.textBox10.Name = "textBox10";
            this.textBox10.Size = new System.Drawing.Size(136, 21);
            this.textBox10.TabIndex = 100;
            // 
            // textBox9
            // 
            this.textBox9.Location = new System.Drawing.Point(323, 300);
            this.textBox9.Name = "textBox9";
            this.textBox9.Size = new System.Drawing.Size(136, 21);
            this.textBox9.TabIndex = 99;
            // 
            // textBox8
            // 
            this.textBox8.Location = new System.Drawing.Point(323, 273);
            this.textBox8.Name = "textBox8";
            this.textBox8.Size = new System.Drawing.Size(136, 21);
            this.textBox8.TabIndex = 98;
            // 
            // textBox7
            // 
            this.textBox7.Location = new System.Drawing.Point(323, 246);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(136, 21);
            this.textBox7.TabIndex = 97;
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(323, 219);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(136, 21);
            this.textBox6.TabIndex = 96;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(323, 192);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(136, 21);
            this.textBox5.TabIndex = 95;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(323, 165);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(136, 21);
            this.textBox4.TabIndex = 94;
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Location = new System.Drawing.Point(234, 332);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(83, 12);
            this.label43.TabIndex = 93;
            this.label43.Text = "最后在线Thời gian:";
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Location = new System.Drawing.Point(266, 303);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(47, 12);
            this.label42.TabIndex = 92;
            this.label42.Text = "被杀数:";
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Location = new System.Drawing.Point(266, 277);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(47, 12);
            this.label41.TabIndex = 91;
            this.label41.Text = "杀人数:";
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(258, 249);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(59, 12);
            this.label39.TabIndex = 90;
            this.label39.Text = "角色暴率:";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(258, 222);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(59, 12);
            this.label38.TabIndex = 89;
            this.label38.Text = "转生加SM:";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(258, 195);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(59, 12);
            this.label37.TabIndex = 88;
            this.label37.Text = "转生加防:";
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(257, 169);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(59, 12);
            this.label36.TabIndex = 87;
            this.label36.Text = "转生加攻:";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(323, 137);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(136, 21);
            this.textBox3.TabIndex = 86;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(257, 141);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 85;
            this.label1.Text = "转生次数:";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(266, 107);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(47, 12);
            this.label35.TabIndex = 84;
            this.label35.Text = "神力点:";
            // 
            // textBoxShenLi
            // 
            this.textBoxShenLi.Location = new System.Drawing.Point(323, 103);
            this.textBoxShenLi.Name = "textBoxShenLi";
            this.textBoxShenLi.Size = new System.Drawing.Size(136, 21);
            this.textBoxShenLi.TabIndex = 83;
            // 
            // buttonPlayerSub
            // 
            this.buttonPlayerSub.Location = new System.Drawing.Point(231, 421);
            this.buttonPlayerSub.Name = "buttonPlayerSub";
            this.buttonPlayerSub.Size = new System.Drawing.Size(63, 23);
            this.buttonPlayerSub.TabIndex = 82;
            this.buttonPlayerSub.Text = "减少";
            this.buttonPlayerSub.UseVisualStyleBackColor = true;
            this.buttonPlayerSub.Click += new System.EventHandler(this.buttonPlayerSub_Click);
            // 
            // buttonPlayerAdd
            // 
            this.buttonPlayerAdd.Location = new System.Drawing.Point(162, 421);
            this.buttonPlayerAdd.Name = "buttonPlayerAdd";
            this.buttonPlayerAdd.Size = new System.Drawing.Size(63, 23);
            this.buttonPlayerAdd.TabIndex = 81;
            this.buttonPlayerAdd.Text = "Thêm";
            this.buttonPlayerAdd.UseVisualStyleBackColor = true;
            this.buttonPlayerAdd.Click += new System.EventHandler(this.buttonPlayerAdd_Click);
            // 
            // buttonPlayerEdit
            // 
            this.buttonPlayerEdit.Location = new System.Drawing.Point(93, 421);
            this.buttonPlayerEdit.Name = "buttonPlayerEdit";
            this.buttonPlayerEdit.Size = new System.Drawing.Size(63, 23);
            this.buttonPlayerEdit.TabIndex = 80;
            this.buttonPlayerEdit.Text = "Sửa";
            this.buttonPlayerEdit.UseVisualStyleBackColor = true;
            this.buttonPlayerEdit.Click += new System.EventHandler(this.buttonPlayerEdit_Click);
            // 
            // textBoxPlayerSXValue
            // 
            this.textBoxPlayerSXValue.Location = new System.Drawing.Point(311, 383);
            this.textBoxPlayerSXValue.Name = "textBoxPlayerSXValue";
            this.textBoxPlayerSXValue.Size = new System.Drawing.Size(148, 21);
            this.textBoxPlayerSXValue.TabIndex = 77;
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(240, 389);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(59, 12);
            this.label32.TabIndex = 76;
            this.label32.Text = "属性的值:";
            // 
            // comboBoxPlayerSXSelect
            // 
            this.comboBoxPlayerSXSelect.FormattingEnabled = true;
            this.comboBoxPlayerSXSelect.Items.AddRange(new object[] {
            "人物元宝",
            "人物钻石",
            "人物等级",
            "人物转职",
            "人物经验",
            "人物武勋",
            "人物历练",
            "当前地图",
            "善恶值",
            "游戏币",
            "升天武功点",
            "神女神力点",
            "转生次数",
            "转生攻击",
            "转生防御",
            "转生生命",
            "个人暴率",
            "杀人次数",
            "被杀次数",
            "宝石称号",
            "玫瑰称号",
            "累计充值",
            "个人仓库金钱",
            "综合仓库金钱"});
            this.comboBoxPlayerSXSelect.Location = new System.Drawing.Point(92, 385);
            this.comboBoxPlayerSXSelect.Name = "comboBoxPlayerSXSelect";
            this.comboBoxPlayerSXSelect.Size = new System.Drawing.Size(117, 20);
            this.comboBoxPlayerSXSelect.TabIndex = 75;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(10, 390);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(59, 12);
            this.label30.TabIndex = 74;
            this.label30.Text = "选择属性:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(254, 79);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(59, 12);
            this.label12.TabIndex = 69;
            this.label12.Text = "玩家善恶:";
            // 
            // textBoxSE
            // 
            this.textBoxSE.Location = new System.Drawing.Point(323, 75);
            this.textBoxSE.Name = "textBoxSE";
            this.textBoxSE.Size = new System.Drawing.Size(136, 21);
            this.textBoxSE.TabIndex = 68;
            // 
            // textBoxPlayerSTWG
            // 
            this.textBoxPlayerSTWG.Location = new System.Drawing.Point(323, 20);
            this.textBoxPlayerSTWG.Name = "textBoxPlayerSTWG";
            this.textBoxPlayerSTWG.Size = new System.Drawing.Size(136, 21);
            this.textBoxPlayerSTWG.TabIndex = 67;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(234, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 12);
            this.label2.TabIndex = 66;
            this.label2.Text = "升天武功点数:";
            // 
            // textBoxPlayerY
            // 
            this.textBoxPlayerY.Location = new System.Drawing.Point(93, 323);
            this.textBoxPlayerY.Name = "textBoxPlayerY";
            this.textBoxPlayerY.Size = new System.Drawing.Size(136, 21);
            this.textBoxPlayerY.TabIndex = 65;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 246);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 12);
            this.label4.TabIndex = 64;
            this.label4.Text = "当前历练:";
            // 
            // textBoxPlayerX
            // 
            this.textBoxPlayerX.Location = new System.Drawing.Point(92, 294);
            this.textBoxPlayerX.Name = "textBoxPlayerX";
            this.textBoxPlayerX.Size = new System.Drawing.Size(136, 21);
            this.textBoxPlayerX.TabIndex = 63;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 217);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 12);
            this.label5.TabIndex = 62;
            this.label5.Text = "玩家武勋:";
            // 
            // textBoxPlayerMap
            // 
            this.textBoxPlayerMap.Location = new System.Drawing.Point(92, 267);
            this.textBoxPlayerMap.Name = "textBoxPlayerMap";
            this.textBoxPlayerMap.Size = new System.Drawing.Size(136, 21);
            this.textBoxPlayerMap.TabIndex = 61;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(30, 326);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 12);
            this.label7.TabIndex = 60;
            this.label7.Text = "坐标Y:";
            // 
            // textBoxPlayerLL
            // 
            this.textBoxPlayerLL.Location = new System.Drawing.Point(92, 240);
            this.textBoxPlayerLL.Name = "textBoxPlayerLL";
            this.textBoxPlayerLL.Size = new System.Drawing.Size(136, 21);
            this.textBoxPlayerLL.TabIndex = 37;
            // 
            // textBoxPlayerWuXun
            // 
            this.textBoxPlayerWuXun.Location = new System.Drawing.Point(92, 213);
            this.textBoxPlayerWuXun.Name = "textBoxPlayerWuXun";
            this.textBoxPlayerWuXun.Size = new System.Drawing.Size(136, 21);
            this.textBoxPlayerWuXun.TabIndex = 36;
            // 
            // textBoxPlayerEXP
            // 
            this.textBoxPlayerEXP.Location = new System.Drawing.Point(92, 186);
            this.textBoxPlayerEXP.Name = "textBoxPlayerEXP";
            this.textBoxPlayerEXP.Size = new System.Drawing.Size(136, 21);
            this.textBoxPlayerEXP.TabIndex = 35;
            // 
            // textBoxPlayerMoney
            // 
            this.textBoxPlayerMoney.Location = new System.Drawing.Point(323, 47);
            this.textBoxPlayerMoney.Name = "textBoxPlayerMoney";
            this.textBoxPlayerMoney.Size = new System.Drawing.Size(136, 21);
            this.textBoxPlayerMoney.TabIndex = 34;
            // 
            // textBoxPlayerJobLevel
            // 
            this.textBoxPlayerJobLevel.Location = new System.Drawing.Point(92, 158);
            this.textBoxPlayerJobLevel.Name = "textBoxPlayerJobLevel";
            this.textBoxPlayerJobLevel.Size = new System.Drawing.Size(136, 21);
            this.textBoxPlayerJobLevel.TabIndex = 33;
            // 
            // textBoxPlayerJob
            // 
            this.textBoxPlayerJob.Location = new System.Drawing.Point(92, 131);
            this.textBoxPlayerJob.Name = "textBoxPlayerJob";
            this.textBoxPlayerJob.Size = new System.Drawing.Size(136, 21);
            this.textBoxPlayerJob.TabIndex = 32;
            // 
            // textBoxPlayerLevel
            // 
            this.textBoxPlayerLevel.Location = new System.Drawing.Point(92, 104);
            this.textBoxPlayerLevel.Name = "textBoxPlayerLevel";
            this.textBoxPlayerLevel.Size = new System.Drawing.Size(136, 21);
            this.textBoxPlayerLevel.TabIndex = 31;
            // 
            // textBoxxXPIONT
            // 
            this.textBoxxXPIONT.Location = new System.Drawing.Point(92, 77);
            this.textBoxxXPIONT.Name = "textBoxxXPIONT";
            this.textBoxxXPIONT.Size = new System.Drawing.Size(136, 21);
            this.textBoxxXPIONT.TabIndex = 29;
            // 
            // textBoxUserID
            // 
            this.textBoxUserID.Enabled = false;
            this.textBoxUserID.Location = new System.Drawing.Point(92, 49);
            this.textBoxUserID.Name = "textBoxUserID";
            this.textBoxUserID.Size = new System.Drawing.Size(136, 21);
            this.textBoxUserID.TabIndex = 28;
            // 
            // textBoxWorldID
            // 
            this.textBoxWorldID.Enabled = false;
            this.textBoxWorldID.Location = new System.Drawing.Point(92, 22);
            this.textBoxWorldID.Name = "textBoxWorldID";
            this.textBoxWorldID.Size = new System.Drawing.Size(136, 21);
            this.textBoxWorldID.TabIndex = 26;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(12, 161);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(59, 12);
            this.label19.TabIndex = 11;
            this.label19.Text = "玩家转职:";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(12, 189);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(59, 12);
            this.label20.TabIndex = 10;
            this.label20.Text = "当前经验:";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(243, 50);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(71, 12);
            this.label21.TabIndex = 9;
            this.label21.Text = "包里游戏币:";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(12, 107);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(59, 12);
            this.label22.TabIndex = 7;
            this.label22.Text = "玩家等级:";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(12, 134);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(59, 12);
            this.label23.TabIndex = 6;
            this.label23.Text = "玩家职业:";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(30, 299);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(41, 12);
            this.label24.TabIndex = 5;
            this.label24.Text = "坐标X:";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(13, 272);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(59, 12);
            this.label25.TabIndex = 4;
            this.label25.Text = "当前Bản đồ:";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(13, 80);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(59, 12);
            this.label26.TabIndex = 3;
            this.label26.Text = "共有Kim nguyên bảo:";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(12, 52);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(59, 12);
            this.label27.TabIndex = 1;
            this.label27.Text = "玩家账号:";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(12, 25);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(71, 12);
            this.label28.TabIndex = 0;
            this.label28.Text = "玩家全服ID:";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1006, 464);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "发送装备";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.buttonITEMSelect);
            this.groupBox1.Controls.Add(this.textBoxSTSX);
            this.groupBox1.Controls.Add(this.comboBoxST);
            this.groupBox1.Controls.Add(this.textBoxSTDM);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.textBoxJH);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.textBoxTS);
            this.groupBox1.Controls.Add(this.checkBoxBD);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.textBoxZHH);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.textBoxCHH);
            this.groupBox1.Controls.Add(this.textBoxFJ0);
            this.groupBox1.Controls.Add(this.comboBoxFJSX);
            this.groupBox1.Controls.Add(this.comboBoxFJQH);
            this.groupBox1.Controls.Add(this.textBoxSX4);
            this.groupBox1.Controls.Add(this.textBoxSX3);
            this.groupBox1.Controls.Add(this.textBoxSX2);
            this.groupBox1.Controls.Add(this.textBoxSX1);
            this.groupBox1.Controls.Add(this.comboBoxSX3);
            this.groupBox1.Controls.Add(this.comboBoxSX2);
            this.groupBox1.Controls.Add(this.comboBoxSX1);
            this.groupBox1.Controls.Add(this.textBoxFJ1);
            this.groupBox1.Controls.Add(this.comboBoxSX4);
            this.groupBox1.Controls.Add(this.textBoxPID);
            this.groupBox1.Controls.Add(this.label40);
            this.groupBox1.Controls.Add(this.buttonSendItem);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBoxNUM);
            this.groupBox1.Controls.Add(this.listBoxALLITEM);
            this.groupBox1.Controls.Add(this.comboBoxITEMTYPE);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.textBoxSXFJDM);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.textBoxSXDM1);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.textBoxSXDM2);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.textBoxSXDM3);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.textBoxSXDM4);
            this.groupBox1.Location = new System.Drawing.Point(10, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(990, 452);
            this.groupBox1.TabIndex = 63;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "发送装备";
            // 
            // buttonITEMSelect
            // 
            this.buttonITEMSelect.Location = new System.Drawing.Point(418, 14);
            this.buttonITEMSelect.Name = "buttonITEMSelect";
            this.buttonITEMSelect.Size = new System.Drawing.Size(71, 23);
            this.buttonITEMSelect.TabIndex = 139;
            this.buttonITEMSelect.Text = "Chọn vật phẩm";
            this.buttonITEMSelect.UseVisualStyleBackColor = true;
            this.buttonITEMSelect.Click += new System.EventHandler(this.buttonITEMSelect_Click);
            // 
            // textBoxSTSX
            // 
            this.textBoxSTSX.Location = new System.Drawing.Point(438, 236);
            this.textBoxSTSX.Name = "textBoxSTSX";
            this.textBoxSTSX.Size = new System.Drawing.Size(59, 21);
            this.textBoxSTSX.TabIndex = 138;
            this.textBoxSTSX.Text = "1";
            this.textBoxSTSX.TextChanged += new System.EventHandler(this.textBoxSTSX_TextChanged);
            // 
            // comboBoxST
            // 
            this.comboBoxST.BackColor = System.Drawing.SystemColors.Window;
            this.comboBoxST.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxST.FormattingEnabled = true;
            this.comboBoxST.Items.AddRange(new object[] {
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
            "火",
            "水",
            "风",
            "内",
            "外",
            "毒"});
            this.comboBoxST.Location = new System.Drawing.Point(321, 236);
            this.comboBoxST.Name = "comboBoxST";
            this.comboBoxST.Size = new System.Drawing.Size(111, 20);
            this.comboBoxST.TabIndex = 137;
            this.comboBoxST.SelectedIndexChanged += new System.EventHandler(this.comboBoxST_SelectedIndexChanged);
            // 
            // textBoxSTDM
            // 
            this.textBoxSTDM.Location = new System.Drawing.Point(503, 236);
            this.textBoxSTDM.Name = "textBoxSTDM";
            this.textBoxSTDM.Size = new System.Drawing.Size(100, 21);
            this.textBoxSTDM.TabIndex = 135;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(264, 240);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(53, 12);
            this.label18.TabIndex = 136;
            this.label18.Text = "石头属性";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(494, 188);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(29, 12);
            this.label17.TabIndex = 133;
            this.label17.Text = "进化";
            // 
            // textBoxJH
            // 
            this.textBoxJH.Location = new System.Drawing.Point(529, 183);
            this.textBoxJH.Name = "textBoxJH";
            this.textBoxJH.Size = new System.Drawing.Size(52, 21);
            this.textBoxJH.TabIndex = 134;
            this.textBoxJH.Text = "0";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(263, 212);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(53, 12);
            this.label16.TabIndex = 131;
            this.label16.Text = "使用天数";
            // 
            // textBoxTS
            // 
            this.textBoxTS.Location = new System.Drawing.Point(321, 207);
            this.textBoxTS.Name = "textBoxTS";
            this.textBoxTS.Size = new System.Drawing.Size(52, 21);
            this.textBoxTS.TabIndex = 132;
            this.textBoxTS.Text = "0";
            // 
            // checkBoxBD
            // 
            this.checkBoxBD.AutoSize = true;
            this.checkBoxBD.Location = new System.Drawing.Point(384, 212);
            this.checkBoxBD.Name = "checkBoxBD";
            this.checkBoxBD.Size = new System.Drawing.Size(48, 16);
            this.checkBoxBD.TabIndex = 130;
            this.checkBoxBD.Text = "绑定";
            this.checkBoxBD.UseVisualStyleBackColor = true;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(376, 186);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(29, 12);
            this.label15.TabIndex = 128;
            this.label15.Text = "中魂";
            // 
            // textBoxZHH
            // 
            this.textBoxZHH.Location = new System.Drawing.Point(411, 181);
            this.textBoxZHH.Name = "textBoxZHH";
            this.textBoxZHH.Size = new System.Drawing.Size(52, 21);
            this.textBoxZHH.TabIndex = 129;
            this.textBoxZHH.Text = "0";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(276, 185);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(29, 12);
            this.label13.TabIndex = 126;
            this.label13.Text = "初魂";
            // 
            // textBoxCHH
            // 
            this.textBoxCHH.Location = new System.Drawing.Point(311, 180);
            this.textBoxCHH.Name = "textBoxCHH";
            this.textBoxCHH.Size = new System.Drawing.Size(52, 21);
            this.textBoxCHH.TabIndex = 127;
            this.textBoxCHH.Text = "0";
            // 
            // textBoxFJ0
            // 
            this.textBoxFJ0.Location = new System.Drawing.Point(393, 46);
            this.textBoxFJ0.Name = "textBoxFJ0";
            this.textBoxFJ0.Size = new System.Drawing.Size(28, 21);
            this.textBoxFJ0.TabIndex = 125;
            this.textBoxFJ0.Text = "1";
            this.textBoxFJ0.TextChanged += new System.EventHandler(this.textBoxFJ0_TextChanged);
            // 
            // comboBoxFJSX
            // 
            this.comboBoxFJSX.BackColor = System.Drawing.SystemColors.Window;
            this.comboBoxFJSX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFJSX.FormattingEnabled = true;
            this.comboBoxFJSX.Items.AddRange(new object[] {
            "无",
            "火",
            "水",
            "风",
            "内",
            "外",
            "毒"});
            this.comboBoxFJSX.Location = new System.Drawing.Point(427, 46);
            this.comboBoxFJSX.Name = "comboBoxFJSX";
            this.comboBoxFJSX.Size = new System.Drawing.Size(36, 20);
            this.comboBoxFJSX.TabIndex = 124;
            this.comboBoxFJSX.SelectedIndexChanged += new System.EventHandler(this.comboBoxFJSX_SelectedIndexChanged);
            // 
            // comboBoxFJQH
            // 
            this.comboBoxFJQH.BackColor = System.Drawing.SystemColors.Window;
            this.comboBoxFJQH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFJQH.FormattingEnabled = true;
            this.comboBoxFJQH.Items.AddRange(new object[] {
            "无",
            "武器强化",
            "防具强化",
            "耳环强化",
            "戒指强化",
            "项链强化",
            "披风强化",
            "灵宠强化",
            "药品次数"});
            this.comboBoxFJQH.Location = new System.Drawing.Point(311, 46);
            this.comboBoxFJQH.Name = "comboBoxFJQH";
            this.comboBoxFJQH.Size = new System.Drawing.Size(74, 20);
            this.comboBoxFJQH.TabIndex = 123;
            this.comboBoxFJQH.SelectedIndexChanged += new System.EventHandler(this.comboBoxFJQH_SelectedIndexChanged);
            // 
            // textBoxSX4
            // 
            this.textBoxSX4.Location = new System.Drawing.Point(438, 154);
            this.textBoxSX4.Name = "textBoxSX4";
            this.textBoxSX4.Size = new System.Drawing.Size(59, 21);
            this.textBoxSX4.TabIndex = 122;
            this.textBoxSX4.Text = "1";
            this.textBoxSX4.TextChanged += new System.EventHandler(this.textBoxSX4_TextChanged);
            // 
            // textBoxSX3
            // 
            this.textBoxSX3.Location = new System.Drawing.Point(438, 127);
            this.textBoxSX3.Name = "textBoxSX3";
            this.textBoxSX3.Size = new System.Drawing.Size(59, 21);
            this.textBoxSX3.TabIndex = 121;
            this.textBoxSX3.Text = "1";
            this.textBoxSX3.TextChanged += new System.EventHandler(this.textBoxSX3_TextChanged);
            // 
            // textBoxSX2
            // 
            this.textBoxSX2.Location = new System.Drawing.Point(438, 99);
            this.textBoxSX2.Name = "textBoxSX2";
            this.textBoxSX2.Size = new System.Drawing.Size(59, 21);
            this.textBoxSX2.TabIndex = 120;
            this.textBoxSX2.Text = "1";
            this.textBoxSX2.TextChanged += new System.EventHandler(this.textBoxSX2_TextChanged);
            // 
            // textBoxSX1
            // 
            this.textBoxSX1.Location = new System.Drawing.Point(438, 72);
            this.textBoxSX1.Name = "textBoxSX1";
            this.textBoxSX1.Size = new System.Drawing.Size(59, 21);
            this.textBoxSX1.TabIndex = 119;
            this.textBoxSX1.Text = "1";
            this.textBoxSX1.TextChanged += new System.EventHandler(this.textBoxSX1_TextChanged);
            // 
            // comboBoxSX3
            // 
            this.comboBoxSX3.BackColor = System.Drawing.SystemColors.Window;
            this.comboBoxSX3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSX3.FormattingEnabled = true;
            this.comboBoxSX3.Items.AddRange(new object[] {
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
            "武功命中%增加",
            "武功回避%增加",
            "精九药品恢复量",
            "精蓝药品恢复量",
            "精九追加生命",
            "精蓝追加内力",
            "无双恢复量",
            "耐久度"});
            this.comboBoxSX3.Location = new System.Drawing.Point(311, 128);
            this.comboBoxSX3.Name = "comboBoxSX3";
            this.comboBoxSX3.Size = new System.Drawing.Size(121, 20);
            this.comboBoxSX3.TabIndex = 118;
            this.comboBoxSX3.SelectedIndexChanged += new System.EventHandler(this.comboBoxSX3_SelectedIndexChanged);
            // 
            // comboBoxSX2
            // 
            this.comboBoxSX2.BackColor = System.Drawing.SystemColors.Window;
            this.comboBoxSX2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSX2.FormattingEnabled = true;
            this.comboBoxSX2.Items.AddRange(new object[] {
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
            "武功命中%增加",
            "武功回避%增加",
            "精九药品恢复量",
            "精蓝药品恢复量",
            "精九追加生命",
            "精蓝追加内力",
            "无双恢复量",
            "耐久度"});
            this.comboBoxSX2.Location = new System.Drawing.Point(311, 100);
            this.comboBoxSX2.Name = "comboBoxSX2";
            this.comboBoxSX2.Size = new System.Drawing.Size(121, 20);
            this.comboBoxSX2.TabIndex = 117;
            this.comboBoxSX2.SelectedIndexChanged += new System.EventHandler(this.comboBoxSX2_SelectedIndexChanged);
            // 
            // comboBoxSX1
            // 
            this.comboBoxSX1.BackColor = System.Drawing.SystemColors.Window;
            this.comboBoxSX1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSX1.FormattingEnabled = true;
            this.comboBoxSX1.Items.AddRange(new object[] {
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
            "武功命中%增加",
            "武功回避%增加",
            "精九药品恢复量",
            "精蓝药品恢复量",
            "精九追加生命",
            "精蓝追加内力",
            "无双恢复量",
            "耐久度"});
            this.comboBoxSX1.Location = new System.Drawing.Point(311, 72);
            this.comboBoxSX1.Name = "comboBoxSX1";
            this.comboBoxSX1.Size = new System.Drawing.Size(121, 20);
            this.comboBoxSX1.TabIndex = 116;
            this.comboBoxSX1.SelectedIndexChanged += new System.EventHandler(this.comboBoxSX1_SelectedIndexChanged);
            // 
            // textBoxFJ1
            // 
            this.textBoxFJ1.Location = new System.Drawing.Point(469, 46);
            this.textBoxFJ1.Name = "textBoxFJ1";
            this.textBoxFJ1.Size = new System.Drawing.Size(28, 21);
            this.textBoxFJ1.TabIndex = 115;
            this.textBoxFJ1.Text = "1";
            this.textBoxFJ1.TextChanged += new System.EventHandler(this.textBoxFJ1_TextChanged);
            // 
            // comboBoxSX4
            // 
            this.comboBoxSX4.BackColor = System.Drawing.SystemColors.Window;
            this.comboBoxSX4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSX4.FormattingEnabled = true;
            this.comboBoxSX4.Items.AddRange(new object[] {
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
            "武功命中%增加",
            "武功回避%增加",
            "精九药品恢复量",
            "精蓝药品恢复量",
            "精九追加生命",
            "精蓝追加内力",
            "无双恢复量",
            "耐久度"});
            this.comboBoxSX4.Location = new System.Drawing.Point(311, 154);
            this.comboBoxSX4.Name = "comboBoxSX4";
            this.comboBoxSX4.Size = new System.Drawing.Size(121, 20);
            this.comboBoxSX4.TabIndex = 114;
            this.comboBoxSX4.SelectedIndexChanged += new System.EventHandler(this.comboBoxSX4_SelectedIndexChanged);
            // 
            // textBoxPID
            // 
            this.textBoxPID.Location = new System.Drawing.Point(312, 15);
            this.textBoxPID.Name = "textBoxPID";
            this.textBoxPID.Size = new System.Drawing.Size(100, 21);
            this.textBoxPID.TabIndex = 68;
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Location = new System.Drawing.Point(8, 21);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(53, 12);
            this.label40.TabIndex = 39;
            this.label40.Text = "Loại vật phẩm";
            // 
            // buttonSendItem
            // 
            this.buttonSendItem.Location = new System.Drawing.Point(393, 311);
            this.buttonSendItem.Name = "buttonSendItem";
            this.buttonSendItem.Size = new System.Drawing.Size(82, 29);
            this.buttonSendItem.TabIndex = 0;
            this.buttonSendItem.Text = "发送";
            this.buttonSendItem.UseVisualStyleBackColor = true;
            this.buttonSendItem.Click += new System.EventHandler(this.buttonSendItem_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(518, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 5;
            this.label3.Text = "Số lượng";
            // 
            // textBoxNUM
            // 
            this.textBoxNUM.Location = new System.Drawing.Point(551, 16);
            this.textBoxNUM.Name = "textBoxNUM";
            this.textBoxNUM.Size = new System.Drawing.Size(52, 21);
            this.textBoxNUM.TabIndex = 6;
            // 
            // listBoxALLITEM
            // 
            this.listBoxALLITEM.FormattingEnabled = true;
            this.listBoxALLITEM.ItemHeight = 12;
            this.listBoxALLITEM.Location = new System.Drawing.Point(9, 42);
            this.listBoxALLITEM.Name = "listBoxALLITEM";
            this.listBoxALLITEM.Size = new System.Drawing.Size(248, 400);
            this.listBoxALLITEM.TabIndex = 38;
            this.listBoxALLITEM.SelectedIndexChanged += new System.EventHandler(this.listBoxALLITEM_SelectedIndexChanged);
            // 
            // comboBoxITEMTYPE
            // 
            this.comboBoxITEMTYPE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxITEMTYPE.FormattingEnabled = true;
            this.comboBoxITEMTYPE.Items.AddRange(new object[] {
            "衣服",
            "护手",
            "武器",
            "鞋子",
            "内甲",
            "项链",
            "耳环",
            "戒指",
            "披风",
            "弓箭",
            "门甲",
            "宝宝",
            "石头",
            "宝盒",
            "幸运符",
            "气功书",
            "百宝",
            "武功书",
            "其他"});
            this.comboBoxITEMTYPE.Location = new System.Drawing.Point(65, 17);
            this.comboBoxITEMTYPE.MaxDropDownItems = 20;
            this.comboBoxITEMTYPE.Name = "comboBoxITEMTYPE";
            this.comboBoxITEMTYPE.Size = new System.Drawing.Size(192, 20);
            this.comboBoxITEMTYPE.TabIndex = 40;
            this.comboBoxITEMTYPE.SelectedIndexChanged += new System.EventHandler(this.comboBoxITEMTYPE_SelectedIndexChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(270, 21);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(41, 12);
            this.label14.TabIndex = 42;
            this.label14.Text = "ID vật phẩm";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(270, 50);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 12);
            this.label6.TabIndex = 43;
            this.label6.Text = "附加";
            // 
            // textBoxSXFJDM
            // 
            this.textBoxSXFJDM.Location = new System.Drawing.Point(503, 46);
            this.textBoxSXFJDM.Name = "textBoxSXFJDM";
            this.textBoxSXFJDM.Size = new System.Drawing.Size(100, 21);
            this.textBoxSXFJDM.TabIndex = 44;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(270, 157);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(35, 12);
            this.label11.TabIndex = 52;
            this.label11.Text = "属性4";
            // 
            // textBoxSXDM1
            // 
            this.textBoxSXDM1.Location = new System.Drawing.Point(503, 72);
            this.textBoxSXDM1.Name = "textBoxSXDM1";
            this.textBoxSXDM1.Size = new System.Drawing.Size(100, 21);
            this.textBoxSXDM1.TabIndex = 45;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(270, 130);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(35, 12);
            this.label10.TabIndex = 51;
            this.label10.Text = "属性3";
            // 
            // textBoxSXDM2
            // 
            this.textBoxSXDM2.Location = new System.Drawing.Point(503, 99);
            this.textBoxSXDM2.Name = "textBoxSXDM2";
            this.textBoxSXDM2.Size = new System.Drawing.Size(100, 21);
            this.textBoxSXDM2.TabIndex = 46;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(270, 103);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(35, 12);
            this.label9.TabIndex = 50;
            this.label9.Text = "属性2";
            // 
            // textBoxSXDM3
            // 
            this.textBoxSXDM3.Location = new System.Drawing.Point(503, 127);
            this.textBoxSXDM3.Name = "textBoxSXDM3";
            this.textBoxSXDM3.Size = new System.Drawing.Size(100, 21);
            this.textBoxSXDM3.TabIndex = 47;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(270, 76);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(35, 12);
            this.label8.TabIndex = 49;
            this.label8.Text = "属性1";
            // 
            // textBoxSXDM4
            // 
            this.textBoxSXDM4.Location = new System.Drawing.Point(503, 154);
            this.textBoxSXDM4.Name = "textBoxSXDM4";
            this.textBoxSXDM4.Size = new System.Drawing.Size(100, 21);
            this.textBoxSXDM4.TabIndex = 48;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.groupBox4);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1006, 464);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "物品管理";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.button14);
            this.groupBox4.Controls.Add(this.button13);
            this.groupBox4.Controls.Add(this.button12);
            this.groupBox4.Controls.Add(this.button11);
            this.groupBox4.Controls.Add(this.button10);
            this.groupBox4.Controls.Add(this.button9);
            this.groupBox4.Controls.Add(this.button7);
            this.groupBox4.Controls.Add(this.button6);
            this.groupBox4.Controls.Add(this.buttonSeeZBItem);
            this.groupBox4.Controls.Add(this.listViewItem1);
            this.groupBox4.Controls.Add(this.buttonSeePackItem);
            this.groupBox4.Location = new System.Drawing.Point(10, 6);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(991, 456);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "groupBox4";
            // 
            // button14
            // 
            this.button14.Location = new System.Drawing.Point(740, 15);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(75, 23);
            this.button14.TabIndex = 14;
            this.button14.Text = "宝珠装备";
            this.button14.UseVisualStyleBackColor = true;
            this.button14.Click += new System.EventHandler(this.button14_Click);
            // 
            // button13
            // 
            this.button13.Location = new System.Drawing.Point(659, 15);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(75, 23);
            this.button13.TabIndex = 13;
            this.button13.Text = "辅助装备";
            this.button13.UseVisualStyleBackColor = true;
            this.button13.Click += new System.EventHandler(this.button13_Click);
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(497, 15);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(75, 23);
            this.button12.TabIndex = 12;
            this.button12.Text = "Áo choàng行囊";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // button11
            // 
            this.button11.Location = new System.Drawing.Point(416, 15);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(75, 23);
            this.button11.TabIndex = 11;
            this.button11.Text = "灵兽仓库";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // button10
            // 
            this.button10.Location = new System.Drawing.Point(335, 15);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(75, 23);
            this.button10.TabIndex = 10;
            this.button10.Text = "灵宠窝";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(254, 15);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(75, 23);
            this.button9.TabIndex = 9;
            this.button9.Text = "灵兽行囊";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(173, 15);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(75, 23);
            this.button7.TabIndex = 8;
            this.button7.Text = "综合仓库";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(92, 15);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(75, 23);
            this.button6.TabIndex = 7;
            this.button6.Text = "个人仓库";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // buttonSeeZBItem
            // 
            this.buttonSeeZBItem.Location = new System.Drawing.Point(578, 15);
            this.buttonSeeZBItem.Name = "buttonSeeZBItem";
            this.buttonSeeZBItem.Size = new System.Drawing.Size(75, 23);
            this.buttonSeeZBItem.TabIndex = 6;
            this.buttonSeeZBItem.Text = "个人装备";
            this.buttonSeeZBItem.UseVisualStyleBackColor = true;
            this.buttonSeeZBItem.Click += new System.EventHandler(this.buttonSeeZBItem_Click);
            // 
            // listViewItem1
            // 
            this.listViewItem1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewItem1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader_0,
            this.columnHeader_1,
            this.columnHeader_2,
            this.columnHeader_3,
            this.columnHeader_8,
            this.columnHeader_4,
            this.columnHeader_5,
            this.columnHeader_6,
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.listViewItem1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.listViewItem1.FullRowSelect = true;
            this.listViewItem1.GridLines = true;
            this.listViewItem1.HideSelection = false;
            this.listViewItem1.Location = new System.Drawing.Point(5, 44);
            this.listViewItem1.Name = "listViewItem1";
            this.listViewItem1.Size = new System.Drawing.Size(980, 406);
            this.listViewItem1.TabIndex = 5;
            this.listViewItem1.UseCompatibleStateImageBehavior = false;
            this.listViewItem1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader_0
            // 
            this.columnHeader_0.Text = "位置";
            this.columnHeader_0.Width = 36;
            // 
            // columnHeader_1
            // 
            this.columnHeader_1.Text = "PID";
            this.columnHeader_1.Width = 80;
            // 
            // columnHeader_2
            // 
            this.columnHeader_2.Text = "Tên";
            this.columnHeader_2.Width = 100;
            // 
            // columnHeader_3
            // 
            this.columnHeader_3.Text = "属性一";
            this.columnHeader_3.Width = 80;
            // 
            // columnHeader_8
            // 
            this.columnHeader_8.Text = "属性二";
            this.columnHeader_8.Width = 80;
            // 
            // columnHeader_4
            // 
            this.columnHeader_4.Text = "属性三";
            this.columnHeader_4.Width = 80;
            // 
            // columnHeader_5
            // 
            this.columnHeader_5.Text = "属性四";
            this.columnHeader_5.Width = 80;
            // 
            // columnHeader_6
            // 
            this.columnHeader_6.Text = "属性五";
            this.columnHeader_6.Width = 80;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Số lượng";
            this.columnHeader1.Width = 70;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "ID vật phẩm toàn cục";
            this.columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "物品来源角色Tên";
            this.columnHeader3.Width = 110;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "是否绑定";
            this.columnHeader4.Width = 70;
            // 
            // buttonSeePackItem
            // 
            this.buttonSeePackItem.Location = new System.Drawing.Point(11, 15);
            this.buttonSeePackItem.Name = "buttonSeePackItem";
            this.buttonSeePackItem.Size = new System.Drawing.Size(75, 23);
            this.buttonSeePackItem.TabIndex = 4;
            this.buttonSeePackItem.Text = "查看背包";
            this.buttonSeePackItem.UseVisualStyleBackColor = true;
            this.buttonSeePackItem.Click += new System.EventHandler(this.buttonSeePackItem_Click);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.groupBox5);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(1006, 464);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Chức năng测试";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.button8);
            this.groupBox5.Controls.Add(this.textBox11);
            this.groupBox5.Controls.Add(this.label44);
            this.groupBox5.Controls.Add(this.textBox1);
            this.groupBox5.Controls.Add(this.label31);
            this.groupBox5.Controls.Add(this.textBox2);
            this.groupBox5.Controls.Add(this.label33);
            this.groupBox5.Controls.Add(this.button3);
            this.groupBox5.Controls.Add(this.button2);
            this.groupBox5.Controls.Add(this.button1);
            this.groupBox5.Controls.Add(this.checkBox1);
            this.groupBox5.Controls.Add(this.textBoxPack);
            this.groupBox5.Controls.Add(this.label29);
            this.groupBox5.Controls.Add(this.buttonSendPack);
            this.groupBox5.Location = new System.Drawing.Point(8, 6);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(994, 453);
            this.groupBox5.TabIndex = 1;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "groupBox5";
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(144, 267);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(75, 23);
            this.button8.TabIndex = 74;
            this.button8.Text = "踢出全服ID";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // textBox11
            // 
            this.textBox11.Location = new System.Drawing.Point(74, 268);
            this.textBox11.Name = "textBox11";
            this.textBox11.Size = new System.Drawing.Size(56, 21);
            this.textBox11.TabIndex = 73;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Location = new System.Drawing.Point(23, 273);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(47, 12);
            this.label44.TabIndex = 72;
            this.label44.Text = "全服ID:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(191, 219);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(56, 21);
            this.textBox1.TabIndex = 71;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(142, 224);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(47, 12);
            this.label31.TabIndex = 70;
            this.label31.Text = "状态ID:";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(74, 219);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(58, 21);
            this.textBox2.TabIndex = 69;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(7, 224);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(71, 12);
            this.label33.TabIndex = 68;
            this.label33.Text = "全服或怪ID:";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(253, 219);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 14;
            this.button3.Text = "异常状态";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(97, 190);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(90, 23);
            this.button2.TabIndex = 13;
            this.button2.Text = "发送封包组包";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(199, 190);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 12;
            this.button1.Text = "发送横幅Thông báo";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(69, 18);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(132, 16);
            this.checkBox1.TabIndex = 11;
            this.checkBox1.Text = "替换当前人物全服ID";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // textBoxPack
            // 
            this.textBoxPack.Location = new System.Drawing.Point(10, 40);
            this.textBoxPack.Multiline = true;
            this.textBoxPack.Name = "textBoxPack";
            this.textBoxPack.Size = new System.Drawing.Size(978, 141);
            this.textBoxPack.TabIndex = 10;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(12, 19);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(41, 12);
            this.label29.TabIndex = 9;
            this.label29.Text = "数据包";
            // 
            // buttonSendPack
            // 
            this.buttonSendPack.Location = new System.Drawing.Point(10, 189);
            this.buttonSendPack.Name = "buttonSendPack";
            this.buttonSendPack.Size = new System.Drawing.Size(75, 23);
            this.buttonSendPack.TabIndex = 8;
            this.buttonSendPack.Text = "发送封包";
            this.buttonSendPack.UseVisualStyleBackColor = true;
            this.buttonSendPack.Click += new System.EventHandler(this.buttonSendPack_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.删除数据,
            this.绑定物品,
            this.解绑物品});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(125, 70);
            // 
            // 删除数据
            // 
            this.删除数据.Name = "删除数据";
            this.删除数据.Size = new System.Drawing.Size(124, 22);
            this.删除数据.Text = "Xóa物品";
            this.删除数据.Click += new System.EventHandler(this.删除物品);
            // 
            // 绑定物品
            // 
            this.绑定物品.Name = "绑定物品";
            this.绑定物品.Size = new System.Drawing.Size(124, 22);
            this.绑定物品.Text = "绑定物品";
            this.绑定物品.Click += new System.EventHandler(this.绑定人物物品);
            // 
            // 解绑物品
            // 
            this.解绑物品.Name = "解绑物品";
            this.解绑物品.Size = new System.Drawing.Size(124, 22);
            this.解绑物品.Text = "解绑物品";
            this.解绑物品.Click += new System.EventHandler(this.解绑人物物品);
            // 
            // listBoxAllPlayer
            // 
            this.listBoxAllPlayer.FormattingEnabled = true;
            this.listBoxAllPlayer.ItemHeight = 12;
            this.listBoxAllPlayer.Location = new System.Drawing.Point(10, 88);
            this.listBoxAllPlayer.Name = "listBoxAllPlayer";
            this.listBoxAllPlayer.Size = new System.Drawing.Size(170, 400);
            this.listBoxAllPlayer.TabIndex = 64;
            this.listBoxAllPlayer.SelectedIndexChanged += new System.EventHandler(this.listBoxAllPlayer_SelectedIndexChanged);
            // 
            // buttonShuaXin
            // 
            this.buttonShuaXin.Location = new System.Drawing.Point(131, 34);
            this.buttonShuaXin.Name = "buttonShuaXin";
            this.buttonShuaXin.Size = new System.Drawing.Size(49, 23);
            this.buttonShuaXin.TabIndex = 65;
            this.buttonShuaXin.Text = "Làm mới";
            this.buttonShuaXin.UseVisualStyleBackColor = true;
            this.buttonShuaXin.Click += new System.EventHandler(this.buttonShuaXin_Click);
            // 
            // textBoxKey
            // 
            this.textBoxKey.Location = new System.Drawing.Point(55, 9);
            this.textBoxKey.Name = "textBoxKey";
            this.textBoxKey.Size = new System.Drawing.Size(125, 21);
            this.textBoxKey.TabIndex = 144;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(10, 14);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(41, 12);
            this.label34.TabIndex = 143;
            this.label34.Text = "关键字";
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(70, 34);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(57, 23);
            this.button4.TabIndex = 140;
            this.button4.Text = "查Tên";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(9, 34);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(57, 23);
            this.button5.TabIndex = 145;
            this.button5.Text = "查账号";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // xWSXB
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1206, 498);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.textBoxKey);
            this.Controls.Add(this.label34);
            this.Controls.Add(this.buttonShuaXin);
            this.Controls.Add(this.listBoxAllPlayer);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.textBoxName);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "xWSXB";
            this.Text = "人物管理工具";
            this.Load += new System.EventHandler(this.GMGJ_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

	}

	/// <summary>
	/// 【button6_Click】— Xem túi đồ của người chơi (序列号 = 1).
	/// Chức năng: dọn listViewItem1 rồi liệt kê TuiOTrangBi: ô, PID, tên, MAGIC0-4, số lượng, globalID, khóa道具, 绑定.
	/// Liên quan: button7_Click (kho), 删除物品/绑定人物物品/解绑人物物品 (menu chuột phải theo 序列号).
	/// </summary>
	private void button6_Click(object sender, EventArgs e)
	{
		序列号 = 2;
		listViewItem1.Items.Clear();
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null)
		{
			return;
		}
		for (int i = 0; i < players.KhoLuuRieng.Length; i++)
		{
			LoaiVatPham 物品类2 = players.KhoLuuRieng[i];
			if (物品类2 != null)
			{
				string[] array = new string[12];
				try
				{
					array[0] = i.ToString();
					array[1] = 物品类2.ItemId.ToString();
					array[2] = 物品类2.GetItemName();
					array[3] = 物品类2.FLD_MAGIC0.ToString();
					array[4] = 物品类2.FLD_MAGIC1.ToString();
					array[5] = 物品类2.FLD_MAGIC2.ToString();
					array[6] = 物品类2.FLD_MAGIC3.ToString();
					array[7] = 物品类2.FLD_MAGIC4.ToString();
					array[8] = 物品类2.ItemQuantity.ToString();
					array[9] = 物品类2.GlobalItemId.ToString();
					array[10] = ((物品类2.FLD_道具锁时间 == 0) ? "无" : xxjhClass.GetCharacterNameByItemTimeKey(物品类2.FLD_道具锁时间));
					array[11] = ((!物品类2.物品绑定) ? "无" : "绑定中");
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "奥里给14" + ex.StackTrace);
				}
				listViewItem1.Items.Insert(listViewItem1.Items.Count, new ListViewItem(array));
			}
		}
	}

	/// <summary>
	/// 【button7_Click】— Xem kho chung (综合仓库 KhoLuuChung) của người chơi (序列号 = 2/3).
	/// Chức năng: liệt kê từng ô kho lên listViewItem1 giống button6 (PID, tên, thuộc tính, khóa,绑定).
	/// Liên quan: button6_Click, button10_Click (kho灵宠), 删除物品 (menu).
	/// </summary>
	private void button7_Click(object sender, EventArgs e)
	{
		序列号 = 3;
		listViewItem1.Items.Clear();
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null)
		{
			return;
		}
		for (int i = 0; i < players.KhoLuuChung.Length; i++)
		{
			LoaiVatPham 物品类2 = players.KhoLuuChung[i];
			if (物品类2 != null)
			{
				string[] array = new string[12];
				try
				{
					array[0] = i.ToString();
					array[1] = 物品类2.ItemId.ToString();
					array[2] = 物品类2.GetItemName();
					array[3] = 物品类2.FLD_MAGIC0.ToString();
					array[4] = 物品类2.FLD_MAGIC1.ToString();
					array[5] = 物品类2.FLD_MAGIC2.ToString();
					array[6] = 物品类2.FLD_MAGIC3.ToString();
					array[7] = 物品类2.FLD_MAGIC4.ToString();
					array[8] = 物品类2.ItemQuantity.ToString();
					array[9] = 物品类2.GlobalItemId.ToString();
					array[10] = ((物品类2.FLD_道具锁时间 == 0) ? "无" : xxjhClass.GetCharacterNameByItemTimeKey(物品类2.FLD_道具锁时间));
					array[11] = ((!物品类2.物品绑定) ? "无" : "绑定中");
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "奥里给15" + ex.StackTrace);
				}
				listViewItem1.Items.Insert(listViewItem1.Items.Count, new ListViewItem(array));
			}
		}
	}

	/// <summary>
	/// 【button8_Click】— Kick người chơi theo ID toàn server (nhập trong textBox11).
	/// Chức năng: gỡ khỏi World.list và World.allConnectedChars (chỉ xóa khỏi registry — không Dispose client).
	/// Liên quan: World.list/allConnectedChars, Players.Logout (kick chuẩn).
	/// </summary>
	private void button8_Click(object sender, EventArgs e)
	{
		try
		{
			if (World.list.TryGetValue(int.Parse(textBox11.Text), out var value))
			{
				World.list[int.Parse(textBox11.Text)] = null;
				World.list.TryRemove(int.Parse(textBox11.Text), out value);
			}
			if (World.allConnectedChars.ContainsKey(int.Parse(textBox11.Text)))
			{
				World.allConnectedChars.TryRemove(int.Parse(textBox11.Text), out var _);
			}
			MessageBox.Show("踢出全服ID数据成功");
		}
		catch (Exception ex)
		{
			MessageBox.Show("踢出全服ID数据Sửa出错：" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【button9_Click】— Xem trang bị thú (宠物装备栏) của灵兽 đang triệu hồi (序列号 = 4).
	/// Chức năng: nếu players.人物灵兽 khác null: liệt kê 宠物装备栏 lên listViewItem1; không có thú → thông báo.
	/// Liên quan: button6_Click (danh sách tương tự), Players.人物灵兽.
	/// </summary>
	private void button9_Click(object sender, EventArgs e)
	{
		序列号 = 4;
		listViewItem1.Items.Clear();
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null)
		{
			return;
		}
		if (players.人物灵兽 != null)
		{
			for (int i = 0; i < players.人物灵兽.宠物装备栏.Length; i++)
			{
				LoaiVatPham 物品类2 = players.人物灵兽.宠物装备栏[i];
				if (物品类2 != null)
				{
					string[] array = new string[12];
					try
					{
						array[0] = i.ToString();
					array[1] = 物品类2.ItemId.ToString();
						array[2] = 物品类2.GetItemName();
						array[3] = 物品类2.FLD_MAGIC0.ToString();
						array[4] = 物品类2.FLD_MAGIC1.ToString();
						array[5] = 物品类2.FLD_MAGIC2.ToString();
						array[6] = 物品类2.FLD_MAGIC3.ToString();
						array[7] = 物品类2.FLD_MAGIC4.ToString();
					array[8] = 物品类2.ItemQuantity.ToString();
					array[9] = 物品类2.GlobalItemId.ToString();
						array[10] = ((物品类2.FLD_道具锁时间 == 0) ? "无" : xxjhClass.GetCharacterNameByItemTimeKey(物品类2.FLD_道具锁时间));
						array[11] = ((!物品类2.物品绑定) ? "无" : "绑定中");
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "奥里给16" + ex.StackTrace);
					}
					listViewItem1.Items.Insert(listViewItem1.Items.Count, new ListViewItem(array));
				}
			}
		}
		else
		{
			MessageBox.Show("玩家没有召唤灵兽无法Tra cứu灵兽行囊");
		}
	}

	/// <summary>
	/// 【button10_Click】— Xem kho灵宠 (灵宠仓库) của người chơi (序列号 = 5).
	/// Chức năng: liệt kê 灵宠仓库 lên listViewItem1.
	/// Liên quan: button7_Click, button9_Click, Players.灵宠仓库.
	/// </summary>
	private void button10_Click(object sender, EventArgs e)
	{
		序列号 = 5;
		listViewItem1.Items.Clear();
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null)
		{
			return;
		}
		for (int i = 0; i < players.灵宠仓库.Length; i++)
		{
			LoaiVatPham 物品类2 = players.灵宠仓库[i];
			if (物品类2 != null)
			{
				string[] array = new string[12];
				try
				{
					array[0] = i.ToString();
					array[1] = 物品类2.ItemId.ToString();
					array[2] = 物品类2.GetItemName();
					array[3] = 物品类2.FLD_MAGIC0.ToString();
					array[4] = 物品类2.FLD_MAGIC1.ToString();
					array[5] = 物品类2.FLD_MAGIC2.ToString();
					array[6] = 物品类2.FLD_MAGIC3.ToString();
					array[7] = 物品类2.FLD_MAGIC4.ToString();
					array[8] = 物品类2.ItemQuantity.ToString();
					array[9] = 物品类2.GlobalItemId.ToString();
					array[10] = ((物品类2.FLD_道具锁时间 == 0) ? "无" : xxjhClass.GetCharacterNameByItemTimeKey(物品类2.FLD_道具锁时间));
					array[11] = ((!物品类2.物品绑定) ? "无" : "绑定中");
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "奥里给17" + ex.StackTrace);
				}
				listViewItem1.Items.Insert(listViewItem1.Items.Count, new ListViewItem(array));
			}
		}
	}

	/// <summary>
	/// 【button11_Click】— Xem nhóm kho/túi tiếp theo của người chơi (序列号 = 6; trong chuỗi nút xem 6-20).
	/// Chức năng: liệt kê nội dung một loại chứa cụ thể lên listViewItem1 (cùng pattern PID/tên/thuộc tính/số lượng).
	/// Liên quan: button6/7/9/10_Click (cùng nhóm), 删除物品 menu.
	/// </summary>
	private void button11_Click(object sender, EventArgs e)
	{
		序列号 = 6;
		listViewItem1.Items.Clear();
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null)
		{
			return;
		}
		for (int i = 0; i < players.灵兽仓库.Length; i++)
		{
			LoaiVatPham 物品类2 = players.灵兽仓库[i];
			if (物品类2 != null)
			{
				string[] array = new string[12];
				try
				{
					array[0] = i.ToString();
					array[1] = 物品类2.ItemId.ToString();
					array[2] = 物品类2.GetItemName();
					array[3] = 物品类2.FLD_MAGIC0.ToString();
					array[4] = 物品类2.FLD_MAGIC1.ToString();
					array[5] = 物品类2.FLD_MAGIC2.ToString();
					array[6] = 物品类2.FLD_MAGIC3.ToString();
					array[7] = 物品类2.FLD_MAGIC4.ToString();
					array[8] = 物品类2.ItemQuantity.ToString();
					array[9] = 物品类2.GlobalItemId.ToString();
					array[10] = ((物品类2.FLD_道具锁时间 == 0) ? "无" : xxjhClass.GetCharacterNameByItemTimeKey(物品类2.FLD_道具锁时间));
					array[11] = ((!物品类2.物品绑定) ? "无" : "绑定中");
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "奥里给18" + ex.StackTrace);
				}
				listViewItem1.Items.Insert(listViewItem1.Items.Count, new ListViewItem(array));
			}
		}
	}

	/// <summary>
	/// 【button12_Click】— Xem nhóm kho/túi (序列号 = 7) — cùng chuỗi nút xem 6-20.
	/// Chức năng: liệt kê nội dung một loại chứa cụ thể lên listViewItem1.
	/// Liên quan: button6/7/9/10/11_Click (cùng nhóm).
	/// </summary>
	private void button12_Click(object sender, EventArgs e)
	{
		序列号 = 7;
		listViewItem1.Items.Clear();
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null)
		{
			return;
		}
		if (players.CoMangTheoAoChoangTrongTuiDoHayKhong)
		{
			for (int i = 0; i < players.BaLoAoChoang.Length; i++)
			{
				LoaiVatPham 物品类2 = players.BaLoAoChoang[i];
				if (物品类2 != null)
				{
					string[] array = new string[12];
					try
					{
						array[0] = i.ToString();
					array[1] = 物品类2.ItemId.ToString();
						array[2] = 物品类2.GetItemName();
						array[3] = 物品类2.FLD_MAGIC0.ToString();
						array[4] = 物品类2.FLD_MAGIC1.ToString();
						array[5] = 物品类2.FLD_MAGIC2.ToString();
						array[6] = 物品类2.FLD_MAGIC3.ToString();
						array[7] = 物品类2.FLD_MAGIC4.ToString();
					array[8] = 物品类2.ItemQuantity.ToString();
					array[9] = 物品类2.GlobalItemId.ToString();
						array[10] = ((物品类2.FLD_道具锁时间 == 0) ? "无" : xxjhClass.GetCharacterNameByItemTimeKey(物品类2.FLD_道具锁时间));
						array[11] = ((!物品类2.物品绑定) ? "无" : "绑定中");
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "奥里给19" + ex.StackTrace);
					}
					listViewItem1.Items.Insert(listViewItem1.Items.Count, new ListViewItem(array));
				}
			}
		}
		else
		{
			MessageBox.Show("玩家没有携带Áo choàng行囊");
		}
	}

	/// <summary>
	/// 【button13_Click】— Xem nhóm kho/túi (序列号 = 8) — cùng chuỗi nút xem 6-20.
	/// Chức năng: liệt kê nội dung một loại chứa cụ thể lên listViewItem1.
	/// Liên quan: nhóm nút xem 6-20.
	/// </summary>
	private void button13_Click(object sender, EventArgs e)
	{
		序列号 = 9;
		listViewItem1.Items.Clear();
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null)
		{
			return;
		}
		for (int i = 0; i < players.TrangBiOHoTro.Length; i++)
		{
			LoaiVatPham 物品类2 = players.TrangBiOHoTro[i];
			if (物品类2 != null)
			{
				string[] array = new string[12];
				try
				{
					array[0] = i.ToString();
					array[1] = 物品类2.ItemId.ToString();
					array[2] = 物品类2.GetItemName();
					array[3] = 物品类2.FLD_MAGIC0.ToString();
					array[4] = 物品类2.FLD_MAGIC1.ToString();
					array[5] = 物品类2.FLD_MAGIC2.ToString();
					array[6] = 物品类2.FLD_MAGIC3.ToString();
					array[7] = 物品类2.FLD_MAGIC4.ToString();
					array[8] = 物品类2.ItemQuantity.ToString();
					array[9] = 物品类2.GlobalItemId.ToString();
					array[10] = ((物品类2.FLD_道具锁时间 == 0) ? "无" : xxjhClass.GetCharacterNameByItemTimeKey(物品类2.FLD_道具锁时间));
					array[11] = ((!物品类2.物品绑定) ? "无" : "绑定中");
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "奥里给20" + ex.StackTrace);
				}
				listViewItem1.Items.Insert(listViewItem1.Items.Count, new ListViewItem(array));
			}
		}
	}

	/// <summary>
	/// 【button14_Click】— Xem nhóm kho/túi (序列号 = 9) — cùng chuỗi nút xem 6-20.
	/// Chức năng: liệt kê nội dung một loại chứa cụ thể lên listViewItem1.
	/// Liên quan: nhóm nút xem 6-20.
	/// </summary>
	private void button14_Click(object sender, EventArgs e)
	{
		序列号 = 10;
		listViewItem1.Items.Clear();
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players == null)
		{
			return;
		}
		for (int i = 0; i < players.TrangBiONgoc.Length; i++)
		{
			LoaiVatPham 物品类2 = players.TrangBiONgoc[i];
			if (物品类2 != null)
			{
				string[] array = new string[12];
				try
				{
					array[0] = i.ToString();
					array[1] = 物品类2.ItemId.ToString();
					array[2] = 物品类2.GetItemName();
					array[3] = 物品类2.FLD_MAGIC0.ToString();
					array[4] = 物品类2.FLD_MAGIC1.ToString();
					array[5] = 物品类2.FLD_MAGIC2.ToString();
					array[6] = 物品类2.FLD_MAGIC3.ToString();
					array[7] = 物品类2.FLD_MAGIC4.ToString();
					array[8] = 物品类2.ItemQuantity.ToString();
					array[9] = 物品类2.GlobalItemId.ToString();
					array[10] = ((物品类2.FLD_道具锁时间 == 0) ? "无" : xxjhClass.GetCharacterNameByItemTimeKey(物品类2.FLD_道具锁时间));
					array[11] = ((!物品类2.物品绑定) ? "无" : "绑定中");
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "奥里给21" + ex.StackTrace);
				}
				listViewItem1.Items.Insert(listViewItem1.Items.Count, new ListViewItem(array));
			}
		}
	}

	private void 删除物品(object sender, EventArgs e)
	{
		if (MessageBox.Show("确定Xóa玩家物品吗..", "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return;
		}
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players != null && listViewItem1.SelectedItems.Count > 0)
		{
			string s = listViewItem1.SelectedItems[0].SubItems[0].Text;
			int num = int.Parse(s);
			switch (序列号)
			{
			case 1:
				players.TuiOTrangBi[num].物品_byte = new byte[World.数据库单个物品大小];
				players.InitializeEquipmentBag();
				break;
			case 2:
				players.KhoLuuRieng[num].物品_byte = new byte[World.数据库单个物品大小];
				players.InitializePersonalWarehouse();
				break;
			case 3:
				players.KhoLuuChung[num].物品_byte = new byte[World.数据库单个物品大小];
				players.InitializeSharedWarehouse();
				break;
			case 4:
				players.人物灵兽.宠物装备栏[num].物品_byte = new byte[World.数据库单个物品大小];
				players.UpdatePetEquipmentBag();
				break;
			case 5:
				players.灵宠仓库[num].物品_byte = new byte[World.数据库单个物品大小];
				players.InitializeCompanionWarehouse();
				break;
			case 6:
				players.灵兽仓库[num].物品_byte = new byte[World.数据库单个物品大小];
				players.InitializePetWarehouse();
				break;
			case 7:
				players.BaLoAoChoang[num].物品_byte = new byte[World.数据库单个物品大小];
				players.初始化披风行囊();
				break;
			case 8:
				players.TrangBiDaMacTrongO[num].物品_byte = new byte[World.数据库单个物品大小];
				players.InitializeEquippedItems();
				break;
			case 9:
				players.TrangBiOHoTro[num].物品_byte = new byte[World.数据库单个物品大小];
				players.InitializeEquippedItems();
				break;
			case 10:
				players.TrangBiONgoc[num].物品_byte = new byte[World.数据库单个物品大小];
				players.InitializeEquippedItems();
				break;
			}
			players.LuuDuLieuNhanVat();
			MessageBox.Show("Xóa玩家物品完成");
		}
	}

	private void 绑定人物物品(object sender, EventArgs e)
	{
		if (MessageBox.Show("确定绑定玩家物品吗..", "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return;
		}
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players != null && listViewItem1.SelectedItems.Count > 0)
		{
			string s = listViewItem1.SelectedItems[0].SubItems[0].Text;
			int num = int.Parse(s);
			switch (序列号)
			{
			case 1:
			{
				byte[] array3 = new byte[60];
				players.TuiOTrangBi[num].物品绑定 = true;
				players.TuiOTrangBi[num].锁定 = true;
				byte[] 物品ID3 = players.TuiOTrangBi[num].物品ID;
				byte[] 物品全局ID3 = players.TuiOTrangBi[num].物品全局ID;
				Buffer.BlockCopy(players.TuiOTrangBi[num].物品_byte, 16, array3, 0, 60);
				int get物品数量3 = players.TuiOTrangBi[num].ItemQuantity;
				players.TuiOTrangBi[num].物品_byte = new byte[World.数据库单个物品大小];
				players.增加物品带绑定(物品全局ID3, 物品ID3, num, BitConverter.GetBytes(get物品数量3), array3, 绑定: true);
				players.InitializeEquipmentBag();
				break;
			}
			case 2:
			{
				byte[] array2 = new byte[60];
				players.KhoLuuRieng[num].物品绑定 = true;
				players.KhoLuuRieng[num].锁定 = true;
				byte[] 物品ID2 = players.KhoLuuRieng[num].物品ID;
				byte[] 物品全局ID2 = players.KhoLuuRieng[num].物品全局ID;
				Buffer.BlockCopy(players.KhoLuuRieng[num].物品_byte, 16, array2, 0, 60);
				int get物品数量2 = players.KhoLuuRieng[num].ItemQuantity;
				players.KhoLuuRieng[num].物品_byte = new byte[World.数据库单个物品大小];
				players.增加物品带绑定个人仓库(物品全局ID2, 物品ID2, num, BitConverter.GetBytes(get物品数量2), array2, 绑定: true);
				players.InitializePersonalWarehouse();
				break;
			}
			case 3:
			{
				byte[] array = new byte[60];
				players.KhoLuuChung[num].物品绑定 = true;
				players.KhoLuuChung[num].锁定 = true;
				byte[] 物品ID = players.KhoLuuChung[num].物品ID;
				byte[] 物品全局ID = players.KhoLuuChung[num].物品全局ID;
				Buffer.BlockCopy(players.KhoLuuChung[num].物品_byte, 16, array, 0, 60);
				int get物品数量 = players.KhoLuuChung[num].ItemQuantity;
				players.KhoLuuChung[num].物品_byte = new byte[World.数据库单个物品大小];
				players.增加物品带绑定综合仓库(物品全局ID, 物品ID, num, BitConverter.GetBytes(get物品数量), array, 绑定: true);
				players.InitializeSharedWarehouse();
				break;
			}
			}
			players.LuuDuLieuNhanVat();
			MessageBox.Show("绑定玩家物品完成");
		}
	}

	private void 解绑人物物品(object sender, EventArgs e)
	{
		if (MessageBox.Show("确定解绑玩家物品吗..", "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return;
		}
		Players players = World.FindPlayerByName(textBoxName.Text);
		if (players != null && listViewItem1.SelectedItems.Count > 0)
		{
			string s = listViewItem1.SelectedItems[0].SubItems[0].Text;
			int num = int.Parse(s);
			switch (序列号)
			{
			case 1:
			{
				byte[] array3 = new byte[60];
				players.TuiOTrangBi[num].物品绑定 = false;
				players.TuiOTrangBi[num].锁定 = false;
				byte[] 物品ID3 = players.TuiOTrangBi[num].物品ID;
				byte[] 物品全局ID3 = players.TuiOTrangBi[num].物品全局ID;
				Buffer.BlockCopy(players.TuiOTrangBi[num].物品_byte, 16, array3, 0, 60);
				int get物品数量3 = players.TuiOTrangBi[num].ItemQuantity;
				players.TuiOTrangBi[num].物品_byte = new byte[World.数据库单个物品大小];
				players.增加物品带绑定(物品全局ID3, 物品ID3, num, BitConverter.GetBytes(get物品数量3), array3, 绑定: false);
				players.InitializeEquipmentBag();
				break;
			}
			case 2:
			{
				byte[] array2 = new byte[60];
				players.KhoLuuRieng[num].物品绑定 = false;
				players.KhoLuuRieng[num].锁定 = false;
				byte[] 物品ID2 = players.KhoLuuRieng[num].物品ID;
				byte[] 物品全局ID2 = players.KhoLuuRieng[num].物品全局ID;
				Buffer.BlockCopy(players.KhoLuuRieng[num].物品_byte, 16, array2, 0, 60);
				int get物品数量2 = players.KhoLuuRieng[num].ItemQuantity;
				players.KhoLuuRieng[num].物品_byte = new byte[World.数据库单个物品大小];
				players.增加物品带绑定个人仓库(物品全局ID2, 物品ID2, num, BitConverter.GetBytes(get物品数量2), array2, 绑定: false);
				players.InitializePersonalWarehouse();
				break;
			}
			case 3:
			{
				byte[] array = new byte[60];
				players.KhoLuuChung[num].物品绑定 = false;
				players.KhoLuuChung[num].锁定 = false;
				byte[] 物品ID = players.KhoLuuChung[num].物品ID;
				byte[] 物品全局ID = players.KhoLuuChung[num].物品全局ID;
				Buffer.BlockCopy(players.KhoLuuChung[num].物品_byte, 16, array, 0, 60);
				int get物品数量 = players.KhoLuuChung[num].ItemQuantity;
				players.KhoLuuChung[num].物品_byte = new byte[World.数据库单个物品大小];
				players.增加物品带绑定综合仓库(物品全局ID, 物品ID, num, BitConverter.GetBytes(get物品数量), array, 绑定: false);
				players.InitializeSharedWarehouse();
				break;
			}
			}
			players.LuuDuLieuNhanVat();
			MessageBox.Show("解绑玩家物品完成");
		}
	}

	/// <summary>
	/// 【button15_Click】— Nhóm nút chức năng phụ 15 (phía cuối form, vùng button15-20).
	/// Chức năng: thao tác nhanh trên dữ liệu đang chọn trong listViewItem1 (kết hợp menu 删除/绑定/解绑).
	/// Liên quan: 删除物品/绑定人物物品/解绑人物物品, nhóm nút 15-20.
	/// </summary>
	private void button15_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				players.清理行囊();
				MessageBox.Show("清理行囊完成");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "奥里给22" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【button16_Click】— Nhóm nút chức năng phụ 16 (cùng nhóm 15-20).
	/// Chức năng: thao tác nhanh trên dữ liệu đang chọn trong listViewItem1.
	/// Liên quan: nhóm nút 15-20.
	/// </summary>
	private void button16_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				players.清理绑定背包();
				MessageBox.Show("清理绑定背包完成");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "奥里给23" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【button17_Click】— Nhóm nút chức năng phụ 17 (cùng nhóm 15-20).
	/// Chức năng: thao tác nhanh trên dữ liệu đang chọn trong listViewItem1.
	/// Liên quan: nhóm nút 15-20.
	/// </summary>
	private void button17_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				players.清理锁定背包();
				MessageBox.Show("清理锁定背包完成");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "奥里给24" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【button18_Click】— Nhóm nút chức năng phụ 18 (cùng nhóm 15-20).
	/// Chức năng: thao tác nhanh trên dữ liệu đang chọn trong listViewItem1.
	/// Liên quan: nhóm nút 15-20.
	/// </summary>
	private void button18_Click(object sender, EventArgs e)
	{
		try
		{
			Players players = World.FindPlayerByName(textBoxName.Text);
			if (players != null)
			{
				players.清理英雄职业武器();
				MessageBox.Show("清理英雄职业Vũ khí完成");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "奥里给25" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 【button19_Click】— Nhóm nút chức năng phụ 19 (cùng nhóm 15-20).
	/// Chức năng: thao tác nhanh trên dữ liệu đang chọn trong listViewItem1.
	/// Liên quan: nhóm nút 15-20.
	/// </summary>
	private void button19_Click(object sender, EventArgs e)
	{
		if (textBoxName.Text.Length < 1)
		{
			return;
		}
		Players players = null;
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.UserName == textBoxName.Text)
			{
				players = value;
				break;
			}
		}
		if (players == null)
		{
			MessageBox.Show("对方不在同一线路，或者不在线");
			return;
		}
		bool flag = false;
		for (int i = 0; i < 96; i++)
		{
			if (players.TuiOTrangBi[i].FLD_道具锁时间 != 0 && players.TuiOTrangBi[i].FLD_道具锁时间 == players.FLD_ThoiGianKhoaDaoCu)
			{
				players.TuiOTrangBi[i].FLD_道具锁时间 = 0;
				players.SendSystemMessage("管理员给你背包解锁成功。", 3, "解锁提示");
				players.InitializeEquipmentBag();
				flag = true;
			}
		}
		for (int j = 0; j < 17; j++)
		{
			if (players.TrangBiDaMacTrongO[j].FLD_道具锁时间 != 0 && players.TuiOTrangBi[j].FLD_道具锁时间 == players.FLD_ThoiGianKhoaDaoCu)
			{
				players.TrangBiDaMacTrongO[j].FLD_道具锁时间 = 0;
				players.SendSystemMessage("管理员给你穿戴解锁成功。", 3, "解锁提示");
				players.InitializeEquippedItems();
				flag = true;
			}
		}
		if (flag)
		{
			MessageBox.Show("[" + players.UserName + "]装备解锁成功");
		}
	}

	/// <summary>
	/// 【button20_Click】— Nhóm nút chức năng phụ 20 (cùng nhóm 15-20, nút cuối).
	/// Chức năng: thao tác nhanh trên dữ liệu đang chọn trong listViewItem1.
	/// Liên quan: nhóm nút 15-20.
	/// </summary>
	private void button20_Click(object sender, EventArgs e)
	{
		if (textBoxName.Text.Length < 1)
		{
			return;
		}
		Players players = null;
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.UserName == textBoxName.Text)
			{
				players = value;
				break;
			}
		}
		if (players == null)
		{
			MessageBox.Show("对方不在同一线路，或者不在线");
			return;
		}
		bool flag = false;
		for (int i = 0; i < 96; i++)
		{
			if (players.TuiOTrangBi[i].FLD_道具锁时间 != 0)
			{
				players.TuiOTrangBi[i].FLD_道具锁时间 = 0;
				players.SendSystemMessage("GM给你背包解冻成功，可再次交易", 3, "解冻提示");
				players.InitializeEquipmentBag();
				flag = true;
			}
		}
		for (int j = 0; j < 17; j++)
		{
			if (players.TrangBiDaMacTrongO[j].FLD_道具锁时间 != 0)
			{
				players.TrangBiDaMacTrongO[j].FLD_道具锁时间 = 0;
				players.SendSystemMessage("GM给你穿戴解冻成功，可再次交易", 3, "解冻提示");
				players.InitializeEquippedItems();
				flag = true;
			}
		}
		if (flag)
		{
			MessageBox.Show("[" + players.UserName + "]装备解冻成功");
		}
	}
}
