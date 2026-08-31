using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using xxjhServer.DbClss;

namespace xxjhServer;

public class FormCreateCdk : Form
{
	private IContainer components = null;

	private Button btnCopyNotUsed;

	private Button btnRefresh;

	private Button btnAddCdkey;

	private ListView listView2;

	private ColumnHeader columnHeader7;

	private ColumnHeader columnHeader8;

	private ColumnHeader columnHeader9;

	private ColumnHeader columnHeader15;

	private ColumnHeader columnHeader16;

	private ColumnHeader columnHeader10;

	private ColumnHeader columnHeader11;

	private ColumnHeader columnHeader12;

	private ColumnHeader columnHeader13;

	private ListView listView1;

	private ColumnHeader columnHeader1;

	private ColumnHeader columnHeader5;

	private ColumnHeader columnHeader6;

	private ColumnHeader columnHeader2;

	private ColumnHeader columnHeader3;

	private ColumnHeader columnHeader4;

	private Button btnQuery;

	private ComboBox cbbUsed;

	private ColumnHeader columnHeader17;

	private ColumnHeader columnHeader18;

	private ColumnHeader columnHeader19;

	private ColumnHeader columnHeader20;

	private ColumnHeader columnHeader21;

	private Label label3;

	private TextBox txtFQ;

	private Label label2;

	private TextBox textBox1;

	private TextBox textBox2;

	private Label label4;

	private TextBox txtRegenerateRobotSum;

	private Label label1;

	private Label label5;

	private TextBox textBox3;

	private Label label6;

	private TextBox textBox4;

	private ColumnHeader columnHeader14;

	private ComboBox cbbCdkeyName;

	public FormCreateCdk()
	{
		InitializeComponent();
	}

	private void FormCreateCdk_Load(object sender, EventArgs e)
	{
		try
		{
			listView1.Items.Clear();
			string text = "SELECT * FROM 兑换记录 WHERE 是否使用=0 AND 说明='动态称号' AND 分区='" + World.MaPhanKhu + "'";
			text += "  order by 是否使用,时间 desc";
			DataTable dBToDataTable = DBA.GetDBToDataTable(text, "GameLog");
			if (dBToDataTable != null && dBToDataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dBToDataTable.Rows.Count; i++)
				{
					DataRow dataRow = dBToDataTable.Rows[i];
					string[] array = new string[10]
					{
						dataRow["ID"]?.ToString() ?? "",
						dataRow["FLD_CDK"]?.ToString() ?? "",
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null
					};
					int key = (int)dataRow["ID"];
					兑换码Class 兑换码Class2 = World.兑换码[key];
					array[2] = 兑换码Class2.玩家名字;
					array[3] = 称号名字(兑换码Class2.称号).ToString();
					array[4] = 兑换码Class2.物品编号.ToString();
					array[5] = 兑换码Class2.元宝.ToString();
					array[6] = 兑换码Class2.IP地址.ToString();
					array[7] = (((int)dataRow["是否使用"] == 1) ? "已使用" : "未使用");
					array[8] = dataRow["时间"]?.ToString() ?? "";
					array[9] = dataRow["说明"]?.ToString();
					listView1.Items.Add(new ListViewItem(array));
				}
				dBToDataTable.Dispose();
			}
			else
			{
				listView1.Items.Clear();
			}
			cbbCdkeyName.SelectedIndex = 0;
			cbbUsed.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			MessageBox.Show("加载cdkey模板报错:" + ex.Message);
		}
	}

	private void btnRefresh_Click(object sender, EventArgs e)
	{
		FormCreateCdk_Load(sender, e);
	}

	private void btnAddCdkey_Click(object sender, EventArgs e)
	{
		try
		{
			string lowercaseLetters = "qwertyuiopasdfghjklzxcvbnm";
			int regScueessQty = 0;
			int regFailQty = 0;
			string regionCode = textBox4.Text;
			if (textBox4.Text != World.MaPhanKhu)
			{
				regionCode = World.MaPhanKhu;
			}
			Invoke((Action)delegate
			{
				int num = int.Parse(txtRegenerateRobotSum.Text);
				for (int i = 1; i <= num; i++)
				{
					string text = Get10RandomStr(out lowercaseLetters);
					string sqlCommand = "select * from 兑换记录 where FLD_CDK = '" + text + "'";
					DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "GameLog");
					if (dBToDataTable != null && dBToDataTable.Rows.Count == 0)
					{
						sqlCommand = "INSERT [兑换记录] (FLD_CDK,玩家名字,称号,物品编号,元宝,IP地址,是否使用,时间,说明,分区) VALUES ('" + text + "','" + string.Empty + "'," + int.Parse(txtFQ.Text) + "," + int.Parse(textBox3.Text) + " ," + int.Parse(textBox1.Text) + ",'" + string.Empty + "',0 ,'" + DateTime.Now.ToString() + "','" + textBox2.Text + "','" + regionCode + "')";
						if (DBA.ExeSqlCommand(sqlCommand, "GameLog") > 0)
						{
							regScueessQty++;
						}
						else
						{
							regFailQty++;
						}
					}
				}
			});
			World.LoadRedemptionCodes();
			MessageBox.Show("写入成功" + regScueessQty + "个，失败" + regFailQty + "个");
		}
		catch (Exception ex)
		{
			MessageBox.Show("生成CdKLỗi", ex.Message);
		}
	}

	// Nghiệp vụ: tạo chuỗi ngẫu nhiên dùng làm mã và khóa CDK.
	private static string Get10RandomStr(out string key)
	{
		string text = Guid.NewGuid().ToString().Replace("-", "")
			.ToLower();
		key = text.Substring(0, 10);
		return key;
	}

	private void btnCopyNotUsed_Click(object sender, EventArgs e)
	{
		try
		{
			string sqlCommand = "SELECT [ID],[FLD_CDK] FROM 兑换记录 WHERE 是否使用=0 AND 说明='动态称号'";
			DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "GameLog");
			Dictionary<int, List<string>> dictionary = new Dictionary<int, List<string>>();
			if (dBToDataTable != null && dBToDataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dBToDataTable.Rows.Count; i++)
				{
					DataRow dataRow = dBToDataTable.Rows[i];
					int key = (int)dataRow["ID"];
					兑换码Class 兑换码Class2 = World.兑换码[key];
					string text = dataRow["FLD_CDK"].ToString();
					string item = "称号: " + 称号名字(兑换码Class2.称号) + " 说明: " + 兑换码Class2.说明 + " 卡号: " + text + " 分区: " + 分区名字(兑换码Class2.分区) + "  状态: " + 是否使用(兑换码Class2.是否使用);
					if (dictionary.ContainsKey(key))
					{
						dictionary[key].Add(item);
						continue;
					}
					dictionary.Add(key, new List<string> { item });
				}
			}
			FormCdkeyShow formCdkeyShow = new FormCdkeyShow(dictionary);
			formCdkeyShow.ShowDialog();
		}
		catch (Exception ex)
		{
			MessageBox.Show("查看未使用CdKeyLỗi", ex.Message);
		}
	}

	// Tra cứu tên danh hiệu theo mã bản đồ hoặc cấu hình CDK.
	public static string GetTitleName(int mapid)
	{
		if (1 == 0)
		{
		}
		string result = mapid switch
		{
			300 => "傲视群雄", 
			500 => "势不可挡", 
			800 => "举世无双", 
			1100 => "横行天下", 
			1500 => "壮志凌云", 
			2000 => "纵横天下", 
			3000 => "君临天下", 
			5000 => "剑指苍穹", 
			_ => string.Empty, 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	// Kiểm tra trạng thái sử dụng của mã CDK theo mã cấu hình.
	public static string GetCdkUsageState(int mapid)
	{
		if (1 == 0)
		{
		}
		string result = mapid switch
		{
			0 => "未使用", 
			1 => "使用", 
			_ => string.Empty, 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	private void btnQuery_Click(object sender, EventArgs e)
	{
		try
		{
			listView2.Items.Clear();
			string text = "SELECT * FROM 兑换记录 WHERE 1=1";
			if (cbbUsed.SelectedIndex != 0)
			{
				text += $"AND 是否使用={cbbUsed.SelectedIndex - 1}";
			}
			if (cbbCdkeyName.SelectedIndex != 0)
			{
				text = text + "AND 说明='" + cbbCdkeyName.Text + "'";
			}
			text += "order by 是否使用,时间 desc";
			DataTable dBToDataTable = DBA.GetDBToDataTable(text, "GameLog");
			if (dBToDataTable != null && dBToDataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dBToDataTable.Rows.Count; i++)
				{
					DataRow dataRow = dBToDataTable.Rows[i];
					string[] array = new string[11]
					{
						dataRow["ID"]?.ToString() ?? "",
						dataRow["FLD_CDK"]?.ToString() ?? "",
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null
					};
					int key = (int)dataRow["ID"];
					兑换码Class 兑换码Class2 = World.兑换码[key];
					array[2] = 兑换码Class2.玩家名字;
					array[3] = 兑换码Class2.称号.ToString();
					array[4] = 兑换码Class2.物品编号.ToString();
					array[5] = 兑换码Class2.元宝.ToString();
					array[6] = xxjhClass.GetUserIpadds(兑换码Class2.IP地址.ToString()).ToString();
					array[7] = (((int)dataRow["是否使用"] == 1) ? "已使用" : "未使用");
					array[8] = dataRow["时间"]?.ToString() ?? "";
					array[9] = dataRow["说明"]?.ToString();
					array[10] = 分区名字(dataRow["分区"]?.ToString()).ToString();
					listView2.Items.Add(new ListViewItem(array));
				}
				dBToDataTable.Dispose();
			}
			else
			{
				listView2.Items.Clear();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Tra cứucdkey使用记录Lỗi", ex.Message);
		}
	}

	// Tra cứu tên phân khu server từ mã phân khu.
	public static string GetRegionName(string region)
	{
		string regionCode = region;
		if (1 == 0)
		{
		}
		string result = regionCode switch
		{
			"d1" => "一区", 
			"d2" => "二区", 
			"d3" => "三区", 
			"d4" => "四区", 
			"d5" => "五区", 
			"d6" => "六区", 
			"d7" => "七区", 
			"d8" => "八区", 
			_ => string.Empty, 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCreateCdk));
            this.btnCopyNotUsed = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnAddCdkey = new System.Windows.Forms.Button();
            this.listView2 = new System.Windows.Forms.ListView();
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader21 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader14 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader17 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader18 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader19 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader20 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnQuery = new System.Windows.Forms.Button();
            this.cbbUsed = new System.Windows.Forms.ComboBox();
            this.cbbCdkeyName = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFQ = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtRegenerateRobotSum = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnCopyNotUsed
            // 
            this.btnCopyNotUsed.Location = new System.Drawing.Point(998, 68);
            this.btnCopyNotUsed.Name = "btnCopyNotUsed";
            this.btnCopyNotUsed.Size = new System.Drawing.Size(89, 48);
            this.btnCopyNotUsed.TabIndex = 10;
            this.btnCopyNotUsed.Text = "复制未使用cdkey";
            this.btnCopyNotUsed.UseVisualStyleBackColor = true;
            this.btnCopyNotUsed.Click += new System.EventHandler(this.btnCopyNotUsed_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(998, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(89, 50);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnAddCdkey
            // 
            this.btnAddCdkey.ForeColor = System.Drawing.Color.Blue;
            this.btnAddCdkey.Location = new System.Drawing.Point(1010, 243);
            this.btnAddCdkey.Name = "btnAddCdkey";
            this.btnAddCdkey.Size = new System.Drawing.Size(89, 30);
            this.btnAddCdkey.TabIndex = 9;
            this.btnAddCdkey.Text = "Tạo hàng loạt";
            this.btnAddCdkey.UseVisualStyleBackColor = true;
            this.btnAddCdkey.Click += new System.EventHandler(this.btnAddCdkey_Click);
            // 
            // listView2
            // 
            this.listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader15,
            this.columnHeader16,
            this.columnHeader10,
            this.columnHeader11,
            this.columnHeader12,
            this.columnHeader13,
            this.columnHeader21,
            this.columnHeader14});
            this.listView2.FullRowSelect = true;
            this.listView2.GridLines = true;
            this.listView2.HideSelection = false;
            this.listView2.Location = new System.Drawing.Point(14, 275);
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(1085, 281);
            this.listView2.TabIndex = 7;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Mã số";
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "FLD_CDK";
            this.columnHeader8.Width = 120;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Tên người chơi";
            this.columnHeader9.Width = 120;
            // 
            // columnHeader15
            // 
            this.columnHeader15.Text = "Danh hiệu";
            // 
            // columnHeader16
            // 
            this.columnHeader16.Text = "Mã vật phẩm";
            this.columnHeader16.Width = 120;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "Kim nguyên bảo";
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "Địa chỉ IP";
            this.columnHeader11.Width = 120;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "Đã sử dụng";
            this.columnHeader12.Width = 120;
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "Thời gian";
            this.columnHeader13.Width = 120;
            // 
            // columnHeader21
            // 
            this.columnHeader21.Text = "Mô tả";
            this.columnHeader21.Width = 120;
            // 
            // columnHeader14
            // 
            this.columnHeader14.Text = "Khu vực";
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader17,
            this.columnHeader18,
            this.columnHeader19,
            this.columnHeader20});
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 12);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(967, 230);
            this.listView1.TabIndex = 6;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Mã số";
            this.columnHeader1.Width = 80;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "FLD_CDK";
            this.columnHeader5.Width = 120;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Tên người chơi";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Danh hiệu";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Mã vật phẩm";
            this.columnHeader3.Width = 120;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Kim nguyên bảo";
            // 
            // columnHeader17
            // 
            this.columnHeader17.Text = "Địa chỉ IP";
            this.columnHeader17.Width = 120;
            // 
            // columnHeader18
            // 
            this.columnHeader18.Text = "Đã sử dụng";
            this.columnHeader18.Width = 120;
            // 
            // columnHeader19
            // 
            this.columnHeader19.Text = "Thời gian";
            this.columnHeader19.Width = 120;
            // 
            // columnHeader20
            // 
            this.columnHeader20.Text = "Mô tả";
            this.columnHeader20.Width = 120;
            // 
            // btnQuery
            // 
            this.btnQuery.Location = new System.Drawing.Point(329, 248);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(75, 23);
            this.btnQuery.TabIndex = 13;
            this.btnQuery.Text = "Tra cứu";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            // 
            // cbbUsed
            // 
            this.cbbUsed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbUsed.FormattingEnabled = true;
            this.cbbUsed.Items.AddRange(new object[] {
            "全部",
            "未使用",
            "已使用"});
            this.cbbUsed.Location = new System.Drawing.Point(202, 250);
            this.cbbUsed.Name = "cbbUsed";
            this.cbbUsed.Size = new System.Drawing.Size(121, 20);
            this.cbbUsed.TabIndex = 12;
            // 
            // cbbCdkeyName
            // 
            this.cbbCdkeyName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCdkeyName.FormattingEnabled = true;
            this.cbbCdkeyName.Items.AddRange(new object[] {
            "全部",
            "动态称号",
            "新人路费",
            "新人礼包"});
            this.cbbCdkeyName.Location = new System.Drawing.Point(14, 250);
            this.cbbCdkeyName.Name = "cbbCdkeyName";
            this.cbbCdkeyName.Size = new System.Drawing.Size(182, 20);
            this.cbbCdkeyName.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(420, 254);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 14;
            this.label3.Text = "Danh hiệu";
            // 
            // txtFQ
            // 
            this.txtFQ.Location = new System.Drawing.Point(454, 249);
            this.txtFQ.Name = "txtFQ";
            this.txtFQ.Size = new System.Drawing.Size(101, 21);
            this.txtFQ.TabIndex = 15;
            this.txtFQ.Text = "300";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(572, 254);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 17;
            this.label2.Text = "Kim nguyên bảo";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(606, 250);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(101, 21);
            this.textBox1.TabIndex = 18;
            this.textBox1.Text = "1000";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(903, 250);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(101, 21);
            this.textBox2.TabIndex = 19;
            this.textBox2.Text = "Danh hiệu động";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(868, 256);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 12);
            this.label4.TabIndex = 20;
            this.label4.Text = "Mô tả";
            // 
            // txtRegenerateRobotSum
            // 
            this.txtRegenerateRobotSum.Location = new System.Drawing.Point(754, 250);
            this.txtRegenerateRobotSum.Name = "txtRegenerateRobotSum";
            this.txtRegenerateRobotSum.Size = new System.Drawing.Size(103, 21);
            this.txtRegenerateRobotSum.TabIndex = 21;
            this.txtRegenerateRobotSum.Text = "20";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(722, 255);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 22;
            this.label1.Text = "Số lượng";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(983, 138);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 23;
            this.label5.Text = "Mã vật phẩm";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(985, 157);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(101, 21);
            this.textBox3.TabIndex = 24;
            this.textBox3.Text = "1008000530";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Blue;
            this.label6.Location = new System.Drawing.Point(983, 191);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 12);
            this.label6.TabIndex = 25;
            this.label6.Text = "Khu vực";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(985, 210);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(101, 21);
            this.textBox4.TabIndex = 26;
            this.textBox4.Text = "d1";
            this.textBox4.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // FormCreateCdk
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1111, 570);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtRegenerateRobotSum);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtFQ);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnQuery);
            this.Controls.Add(this.cbbUsed);
            this.Controls.Add(this.cbbCdkeyName);
            this.Controls.Add(this.btnCopyNotUsed);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnAddCdkey);
            this.Controls.Add(this.listView2);
            this.Controls.Add(this.listView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormCreateCdk";
            this.Text = "FormCreateCdk";
            this.Load += new System.EventHandler(this.FormCreateCdk_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

	}

	private void label6_Click(object sender, EventArgs e)
	{
	}

	private void textBox4_TextChanged(object sender, EventArgs e)
	{
	}

	// wrapper tương thích cho tra cứu tên danh hiệu.
	public static string 称号名字(int mapid) => GetTitleName(mapid);
	// wrapper tương thích cho kiểm tra trạng thái CDK.
	public static string 是否使用(int mapid) => GetCdkUsageState(mapid);
	// wrapper tương thích cho tra cứu tên phân khu.
	public static string 分区名字(string 分区) => GetRegionName(分区);
}
