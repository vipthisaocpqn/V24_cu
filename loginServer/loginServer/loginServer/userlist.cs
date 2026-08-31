using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using loginServer.DbClss;

namespace loginServer
{
	public class userlist : Form
	{
		private Dictionary<string, playerS> Players = new Dictionary<string, playerS>(4000);

		private IContainer components;

		private SplitContainer splitContainer1;

		private ListView listView1;

		private ColumnHeader columnHeader5;

		private ColumnHeader columnHeader1;

		private ColumnHeader columnHeader2;

		private ColumnHeader columnHeader3;

		private ColumnHeader columnHeader4;

		private Button button1;

		private TextBox textBox1;

		private ContextMenuStrip contextMenuStrip1;

		private ToolStripMenuItem 踢IDToolStripMenuItem;

		private ColumnHeader columnHeader6;

		private ColumnHeader columnHeader7;

		private ToolStripMenuItem 封号ToolStripMenuItem;

		private ToolStripMenuItem 天ToolStripMenuItem;

		private ToolStripMenuItem 天ToolStripMenuItem1;

		private ToolStripMenuItem 天ToolStripMenuItem2;

		private ToolStripMenuItem 月ToolStripMenuItem;

		private ToolStripMenuItem 永久ToolStripMenuItem;

		private ColumnHeader columnHeader8;

		private TextBox textBox2;

		private Button button2;

		private ToolStripMenuItem 封IPToolStripMenuItem;

		private ToolStripMenuItem 封绑定帐号ToolStripMenuItem;

		private ColumnHeader columnHeader9;

		private ToolStripMenuItem 加入限制ToolStripMenuItem;

		private ToolStripMenuItem 降低爆率ToolStripMenuItem;

		private ToolStripMenuItem toolStripMenuItem32;

		private ToolStripMenuItem toolStripMenuItem33;

		private ToolStripMenuItem toolStripMenuItem34;

		private ToolStripMenuItem toolStripMenuItem35;

		private ToolStripMenuItem toolStripMenuItem36;

		private ToolStripMenuItem toolStripMenuItem37;

		private ToolStripMenuItem toolStripMenuItem38;

		private ToolStripMenuItem toolStripMenuItem39;

		private ToolStripMenuItem toolStripMenuItem40;

		private ToolStripMenuItem toolStripMenuItem41;

		private ToolStripMenuItem 降低经验ToolStripMenuItem;

		private ToolStripMenuItem toolStripMenuItem22;

		private ToolStripMenuItem toolStripMenuItem23;

		private ToolStripMenuItem toolStripMenuItem24;

		private ToolStripMenuItem toolStripMenuItem25;

		private ToolStripMenuItem toolStripMenuItem26;

		private ToolStripMenuItem toolStripMenuItem27;

		private ToolStripMenuItem toolStripMenuItem28;

		private ToolStripMenuItem toolStripMenuItem29;

		private ToolStripMenuItem toolStripMenuItem30;

		private ToolStripMenuItem toolStripMenuItem31;

		private ToolStripMenuItem 降低金钱ToolStripMenuItem;

		private ToolStripMenuItem toolStripMenuItem12;

		private ToolStripMenuItem toolStripMenuItem13;

		private ToolStripMenuItem toolStripMenuItem14;

		private ToolStripMenuItem toolStripMenuItem15;

		private ToolStripMenuItem toolStripMenuItem16;

		private ToolStripMenuItem toolStripMenuItem17;

		private ToolStripMenuItem toolStripMenuItem18;

		private ToolStripMenuItem toolStripMenuItem19;

		private ToolStripMenuItem toolStripMenuItem20;

		private ToolStripMenuItem toolStripMenuItem21;

		private ToolStripMenuItem 降低历练ToolStripMenuItem;

		private ToolStripMenuItem toolStripMenuItem2;

		private ToolStripMenuItem toolStripMenuItem3;

		private ToolStripMenuItem toolStripMenuItem4;

		private ToolStripMenuItem toolStripMenuItem5;

		private ToolStripMenuItem toolStripMenuItem6;

		private ToolStripMenuItem toolStripMenuItem7;

		private ToolStripMenuItem toolStripMenuItem8;

		private ToolStripMenuItem toolStripMenuItem9;

		private ToolStripMenuItem toolStripMenuItem10;

		private ToolStripMenuItem toolStripMenuItem11;

		private ColumnHeader columnHeader10;

		private ColumnHeader columnHeader11;

		private ToolStripMenuItem 启动teamViewerToolStripMenuItem;

		private ToolStripMenuItem 关闭登陆器ToolStripMenuItem;

		private ToolStripMenuItem 关闭客户端ToolStripMenuItem;

		private ToolStripMenuItem 禁用自动登陆ToolStripMenuItem;

		private ToolStripMenuItem 关机ToolStripMenuItem;

		private ToolStripMenuItem 重启ToolStripMenuItem;

		private ToolStripMenuItem 停止挂机ToolStripMenuItem;

		private ToolStripMenuItem 开始挂机ToolStripMenuItem;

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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginServer.userlist));
			this.splitContainer1 = new System.Windows.Forms.SplitContainer();
			this.listView1 = new System.Windows.Forms.ListView();
			this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader9 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader7 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader8 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader6 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader10 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader11 = new System.Windows.Forms.ColumnHeader();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.踢IDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.封号ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.天ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.天ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
			this.天ToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
			this.月ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.永久ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.封IPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.封绑定帐号ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.加入限制ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.降低爆率ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem32 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem33 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem34 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem35 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem36 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem37 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem38 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem39 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem40 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem41 = new System.Windows.Forms.ToolStripMenuItem();
			this.降低经验ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem22 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem23 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem24 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem25 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem26 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem27 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem28 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem29 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem30 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem31 = new System.Windows.Forms.ToolStripMenuItem();
			this.降低金钱ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem12 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem13 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem14 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem15 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem16 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem17 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem18 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem19 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem20 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem21 = new System.Windows.Forms.ToolStripMenuItem();
			this.降低历练ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem9 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem10 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem11 = new System.Windows.Forms.ToolStripMenuItem();
			this.启动teamViewerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.关闭登陆器ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.关闭客户端ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.禁用自动登陆ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.关机ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.重启ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.停止挂机ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.开始挂机ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.textBox1 = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.listView1);
			this.splitContainer1.Panel2.Controls.Add(this.textBox2);
			this.splitContainer1.Panel2.Controls.Add(this.button2);
			this.splitContainer1.Panel2.Controls.Add(this.button1);
			this.splitContainer1.Panel2.Controls.Add(this.textBox1);
			this.splitContainer1.Size = new System.Drawing.Size(1352, 410);
			this.splitContainer1.SplitterDistance = 1130;
			this.splitContainer1.TabIndex = 4;
			this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[11]
			{
				this.columnHeader5, this.columnHeader9, this.columnHeader1, this.columnHeader7, this.columnHeader8, this.columnHeader6, this.columnHeader2, this.columnHeader3, this.columnHeader4, this.columnHeader10,
				this.columnHeader11
			});
			this.listView1.ContextMenuStrip = this.contextMenuStrip1;
			this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.listView1.FullRowSelect = true;
			this.listView1.GridLines = true;
			this.listView1.HideSelection = false;
			this.listView1.Location = new System.Drawing.Point(0, 0);
			this.listView1.Name = "listView1";
			this.listView1.Size = new System.Drawing.Size(1130, 410);
			this.listView1.TabIndex = 2;
			this.listView1.UseCompatibleStateImageBehavior = false;
			this.listView1.View = System.Windows.Forms.View.Details;
			this.columnHeader5.Text = "id";
			this.columnHeader5.Width = 95;
			this.columnHeader9.Text = "Nhân vật";
			this.columnHeader9.Width = 139;
			this.columnHeader1.Text = "IP người dùng";
			this.columnHeader1.Width = 124;
			this.columnHeader7.Text = "Tài khoản liên kết";
			this.columnHeader7.Width = 124;
			this.columnHeader8.Text = "Trạng thái nhân vật";
			this.columnHeader8.Width = 72;
			this.columnHeader6.Text = "Khu vực";
			this.columnHeader6.Width = 104;
			this.columnHeader2.Text = "Máy chủ";
			this.columnHeader2.Width = 72;
			this.columnHeader3.Text = "Thời gian online";
			this.columnHeader3.Width = 75;
			this.columnHeader4.Text = "conn";
			this.columnHeader10.Text = "VIP";
			this.columnHeader11.Text = "Nghề nghiệp";
			this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[13]
			{
				this.踢IDToolStripMenuItem, this.封号ToolStripMenuItem, this.封IPToolStripMenuItem, this.封绑定帐号ToolStripMenuItem, this.加入限制ToolStripMenuItem, this.启动teamViewerToolStripMenuItem, this.关闭登陆器ToolStripMenuItem, this.关闭客户端ToolStripMenuItem, this.禁用自动登陆ToolStripMenuItem, this.关机ToolStripMenuItem,
				this.重启ToolStripMenuItem, this.停止挂机ToolStripMenuItem, this.开始挂机ToolStripMenuItem
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(149, 290);
			this.踢IDToolStripMenuItem.Name = "踢IDToolStripMenuItem";
			this.踢IDToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.踢IDToolStripMenuItem.Text = "Ngắt ID";
			this.踢IDToolStripMenuItem.Click += new System.EventHandler(HandleKickSelectedUserById);
			this.封号ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.天ToolStripMenuItem, this.天ToolStripMenuItem1, this.天ToolStripMenuItem2, this.月ToolStripMenuItem, this.永久ToolStripMenuItem });
			this.封号ToolStripMenuItem.Name = "封号ToolStripMenuItem";
			this.封号ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.封号ToolStripMenuItem.Text = "Khóa ID";
			this.天ToolStripMenuItem.Name = "天ToolStripMenuItem";
			this.天ToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
			this.天ToolStripMenuItem.Text = "1 ngày";
			this.天ToolStripMenuItem.Click += new System.EventHandler(HandleBanSelectedUserForShortTerm);
			this.天ToolStripMenuItem1.Name = "天ToolStripMenuItem1";
			this.天ToolStripMenuItem1.Size = new System.Drawing.Size(100, 22);
			this.天ToolStripMenuItem1.Text = "3 ngày";
			this.天ToolStripMenuItem1.Click += new System.EventHandler(HandleBanSelectedUserForMediumTerm);
			this.天ToolStripMenuItem2.Name = "天ToolStripMenuItem2";
			this.天ToolStripMenuItem2.Size = new System.Drawing.Size(100, 22);
			this.天ToolStripMenuItem2.Text = "7 ngày";
			this.天ToolStripMenuItem2.Click += new System.EventHandler(HandleBanSelectedUserForLongTerm);
			this.月ToolStripMenuItem.Name = "月ToolStripMenuItem";
			this.月ToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
			this.月ToolStripMenuItem.Text = "1 tháng";
			this.月ToolStripMenuItem.Click += new System.EventHandler(HandleBanSelectedUserForOneMonth);
			this.永久ToolStripMenuItem.Name = "永久ToolStripMenuItem";
			this.永久ToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
			this.永久ToolStripMenuItem.Text = "Vĩnh viễn";
			this.永久ToolStripMenuItem.Click += new System.EventHandler(HandleBanSelectedUserPermanently);
			this.封IPToolStripMenuItem.Name = "封IPToolStripMenuItem";
			this.封IPToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.封IPToolStripMenuItem.Text = "Khóa IP";
			this.封IPToolStripMenuItem.Click += new System.EventHandler(HandleBanSelectedUserIpAddress);
			this.封绑定帐号ToolStripMenuItem.Name = "封绑定帐号ToolStripMenuItem";
			this.封绑定帐号ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.封绑定帐号ToolStripMenuItem.Text = "Khóa tài khoản liên kết";
			this.封绑定帐号ToolStripMenuItem.Click += new System.EventHandler(HandleBanSelectedBoundAccount);
			this.加入限制ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.降低爆率ToolStripMenuItem, this.降低经验ToolStripMenuItem, this.降低金钱ToolStripMenuItem, this.降低历练ToolStripMenuItem });
			this.加入限制ToolStripMenuItem.Name = "加入限制ToolStripMenuItem";
			this.加入限制ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.加入限制ToolStripMenuItem.Text = "Thêm hạn chế";
			this.降低爆率ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.toolStripMenuItem32, this.toolStripMenuItem33, this.toolStripMenuItem34, this.toolStripMenuItem35, this.toolStripMenuItem36, this.toolStripMenuItem37, this.toolStripMenuItem38, this.toolStripMenuItem39, this.toolStripMenuItem40, this.toolStripMenuItem41 });
			this.降低爆率ToolStripMenuItem.Name = "降低爆率ToolStripMenuItem";
			this.降低爆率ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
			this.降低爆率ToolStripMenuItem.Text = "Giảm tỷ lệ rơi";
			this.toolStripMenuItem32.Name = "toolStripMenuItem32";
			this.toolStripMenuItem32.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem32.Text = "Gỡ hạn chế";
			this.toolStripMenuItem32.Click += new System.EventHandler(toolStripMenuItem32_Click);
			this.toolStripMenuItem33.Name = "toolStripMenuItem33";
			this.toolStripMenuItem33.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem33.Text = "10%";
			this.toolStripMenuItem33.Click += new System.EventHandler(toolStripMenuItem33_Click);
			this.toolStripMenuItem34.Name = "toolStripMenuItem34";
			this.toolStripMenuItem34.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem34.Text = "20%";
			this.toolStripMenuItem34.Click += new System.EventHandler(toolStripMenuItem34_Click);
			this.toolStripMenuItem35.Name = "toolStripMenuItem35";
			this.toolStripMenuItem35.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem35.Text = "30%";
			this.toolStripMenuItem35.Click += new System.EventHandler(toolStripMenuItem35_Click);
			this.toolStripMenuItem36.Name = "toolStripMenuItem36";
			this.toolStripMenuItem36.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem36.Text = "40%";
			this.toolStripMenuItem36.Click += new System.EventHandler(toolStripMenuItem36_Click);
			this.toolStripMenuItem37.Name = "toolStripMenuItem37";
			this.toolStripMenuItem37.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem37.Text = "50%";
			this.toolStripMenuItem37.Click += new System.EventHandler(toolStripMenuItem37_Click);
			this.toolStripMenuItem38.Name = "toolStripMenuItem38";
			this.toolStripMenuItem38.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem38.Text = "60%";
			this.toolStripMenuItem38.Click += new System.EventHandler(toolStripMenuItem38_Click);
			this.toolStripMenuItem39.Name = "toolStripMenuItem39";
			this.toolStripMenuItem39.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem39.Text = "70%";
			this.toolStripMenuItem39.Click += new System.EventHandler(toolStripMenuItem39_Click);
			this.toolStripMenuItem40.Name = "toolStripMenuItem40";
			this.toolStripMenuItem40.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem40.Text = "80%";
			this.toolStripMenuItem40.Click += new System.EventHandler(toolStripMenuItem40_Click);
			this.toolStripMenuItem41.Name = "toolStripMenuItem41";
			this.toolStripMenuItem41.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem41.Text = "90%";
			this.toolStripMenuItem41.Click += new System.EventHandler(toolStripMenuItem41_Click);
			this.降低经验ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.toolStripMenuItem22, this.toolStripMenuItem23, this.toolStripMenuItem24, this.toolStripMenuItem25, this.toolStripMenuItem26, this.toolStripMenuItem27, this.toolStripMenuItem28, this.toolStripMenuItem29, this.toolStripMenuItem30, this.toolStripMenuItem31 });
			this.降低经验ToolStripMenuItem.Name = "降低经验ToolStripMenuItem";
			this.降低经验ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
			this.降低经验ToolStripMenuItem.Text = "Giảm kinh nghiệm";
			this.toolStripMenuItem22.Name = "toolStripMenuItem22";
			this.toolStripMenuItem22.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem22.Text = "Gỡ hạn chế";
			this.toolStripMenuItem22.Click += new System.EventHandler(toolStripMenuItem22_Click);
			this.toolStripMenuItem23.Name = "toolStripMenuItem23";
			this.toolStripMenuItem23.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem23.Text = "10%";
			this.toolStripMenuItem23.Click += new System.EventHandler(toolStripMenuItem23_Click);
			this.toolStripMenuItem24.Name = "toolStripMenuItem24";
			this.toolStripMenuItem24.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem24.Text = "20%";
			this.toolStripMenuItem24.Click += new System.EventHandler(toolStripMenuItem24_Click);
			this.toolStripMenuItem25.Name = "toolStripMenuItem25";
			this.toolStripMenuItem25.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem25.Text = "30%";
			this.toolStripMenuItem25.Click += new System.EventHandler(toolStripMenuItem25_Click);
			this.toolStripMenuItem26.Name = "toolStripMenuItem26";
			this.toolStripMenuItem26.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem26.Text = "40%";
			this.toolStripMenuItem26.Click += new System.EventHandler(toolStripMenuItem26_Click);
			this.toolStripMenuItem27.Name = "toolStripMenuItem27";
			this.toolStripMenuItem27.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem27.Text = "50%";
			this.toolStripMenuItem27.Click += new System.EventHandler(toolStripMenuItem27_Click);
			this.toolStripMenuItem28.Name = "toolStripMenuItem28";
			this.toolStripMenuItem28.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem28.Text = "60%";
			this.toolStripMenuItem28.Click += new System.EventHandler(toolStripMenuItem28_Click);
			this.toolStripMenuItem29.Name = "toolStripMenuItem29";
			this.toolStripMenuItem29.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem29.Text = "70%";
			this.toolStripMenuItem29.Click += new System.EventHandler(toolStripMenuItem29_Click);
			this.toolStripMenuItem30.Name = "toolStripMenuItem30";
			this.toolStripMenuItem30.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem30.Text = "80%";
			this.toolStripMenuItem30.Click += new System.EventHandler(toolStripMenuItem30_Click);
			this.toolStripMenuItem31.Name = "toolStripMenuItem31";
			this.toolStripMenuItem31.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem31.Text = "90%";
			this.toolStripMenuItem31.Click += new System.EventHandler(toolStripMenuItem31_Click);
			this.降低金钱ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.toolStripMenuItem12, this.toolStripMenuItem13, this.toolStripMenuItem14, this.toolStripMenuItem15, this.toolStripMenuItem16, this.toolStripMenuItem17, this.toolStripMenuItem18, this.toolStripMenuItem19, this.toolStripMenuItem20, this.toolStripMenuItem21 });
			this.降低金钱ToolStripMenuItem.Name = "降低金钱ToolStripMenuItem";
			this.降低金钱ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
			this.降低金钱ToolStripMenuItem.Text = "Giảm tiền";
			this.toolStripMenuItem12.Name = "toolStripMenuItem12";
			this.toolStripMenuItem12.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem12.Text = "Gỡ hạn chế";
			this.toolStripMenuItem12.Click += new System.EventHandler(toolStripMenuItem12_Click);
			this.toolStripMenuItem13.Name = "toolStripMenuItem13";
			this.toolStripMenuItem13.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem13.Text = "10%";
			this.toolStripMenuItem13.Click += new System.EventHandler(toolStripMenuItem13_Click);
			this.toolStripMenuItem14.Name = "toolStripMenuItem14";
			this.toolStripMenuItem14.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem14.Text = "20%";
			this.toolStripMenuItem14.Click += new System.EventHandler(toolStripMenuItem14_Click);
			this.toolStripMenuItem15.Name = "toolStripMenuItem15";
			this.toolStripMenuItem15.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem15.Text = "30%";
			this.toolStripMenuItem15.Click += new System.EventHandler(toolStripMenuItem15_Click);
			this.toolStripMenuItem16.Name = "toolStripMenuItem16";
			this.toolStripMenuItem16.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem16.Text = "40%";
			this.toolStripMenuItem16.Click += new System.EventHandler(toolStripMenuItem16_Click);
			this.toolStripMenuItem17.Name = "toolStripMenuItem17";
			this.toolStripMenuItem17.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem17.Text = "50%";
			this.toolStripMenuItem17.Click += new System.EventHandler(toolStripMenuItem17_Click);
			this.toolStripMenuItem18.Name = "toolStripMenuItem18";
			this.toolStripMenuItem18.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem18.Text = "60%";
			this.toolStripMenuItem18.Click += new System.EventHandler(toolStripMenuItem18_Click);
			this.toolStripMenuItem19.Name = "toolStripMenuItem19";
			this.toolStripMenuItem19.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem19.Text = "70%";
			this.toolStripMenuItem19.Click += new System.EventHandler(toolStripMenuItem19_Click);
			this.toolStripMenuItem20.Name = "toolStripMenuItem20";
			this.toolStripMenuItem20.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem20.Text = "80%";
			this.toolStripMenuItem20.Click += new System.EventHandler(toolStripMenuItem20_Click);
			this.toolStripMenuItem21.Name = "toolStripMenuItem21";
			this.toolStripMenuItem21.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem21.Text = "90%";
			this.toolStripMenuItem21.Click += new System.EventHandler(toolStripMenuItem21_Click);
			this.降低历练ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.toolStripMenuItem2, this.toolStripMenuItem3, this.toolStripMenuItem4, this.toolStripMenuItem5, this.toolStripMenuItem6, this.toolStripMenuItem7, this.toolStripMenuItem8, this.toolStripMenuItem9, this.toolStripMenuItem10, this.toolStripMenuItem11 });
			this.降低历练ToolStripMenuItem.Name = "降低历练ToolStripMenuItem";
			this.降低历练ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
			this.降低历练ToolStripMenuItem.Text = "Giảm lịch luyện";
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem2.Text = "Gỡ hạn chế";
			this.toolStripMenuItem2.Click += new System.EventHandler(toolStripMenuItem2_Click);
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			this.toolStripMenuItem3.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem3.Text = "10%";
			this.toolStripMenuItem3.Click += new System.EventHandler(toolStripMenuItem3_Click);
			this.toolStripMenuItem4.Name = "toolStripMenuItem4";
			this.toolStripMenuItem4.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem4.Text = "20%";
			this.toolStripMenuItem4.Click += new System.EventHandler(toolStripMenuItem4_Click);
			this.toolStripMenuItem5.Name = "toolStripMenuItem5";
			this.toolStripMenuItem5.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem5.Text = "30%";
			this.toolStripMenuItem5.Click += new System.EventHandler(toolStripMenuItem5_Click);
			this.toolStripMenuItem6.Name = "toolStripMenuItem6";
			this.toolStripMenuItem6.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem6.Text = "40%";
			this.toolStripMenuItem6.Click += new System.EventHandler(toolStripMenuItem6_Click);
			this.toolStripMenuItem7.Name = "toolStripMenuItem7";
			this.toolStripMenuItem7.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem7.Text = "50%";
			this.toolStripMenuItem7.Click += new System.EventHandler(toolStripMenuItem7_Click);
			this.toolStripMenuItem8.Name = "toolStripMenuItem8";
			this.toolStripMenuItem8.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem8.Text = "60%";
			this.toolStripMenuItem8.Click += new System.EventHandler(toolStripMenuItem8_Click);
			this.toolStripMenuItem9.Name = "toolStripMenuItem9";
			this.toolStripMenuItem9.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem9.Text = "70%";
			this.toolStripMenuItem9.Click += new System.EventHandler(toolStripMenuItem9_Click);
			this.toolStripMenuItem10.Name = "toolStripMenuItem10";
			this.toolStripMenuItem10.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem10.Text = "80%";
			this.toolStripMenuItem10.Click += new System.EventHandler(toolStripMenuItem10_Click);
			this.toolStripMenuItem11.Name = "toolStripMenuItem11";
			this.toolStripMenuItem11.Size = new System.Drawing.Size(101, 22);
			this.toolStripMenuItem11.Text = "90%";
			this.toolStripMenuItem11.Click += new System.EventHandler(toolStripMenuItem11_Click);
			this.启动teamViewerToolStripMenuItem.Name = "启动teamViewerToolStripMenuItem";
			this.启动teamViewerToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.启动teamViewerToolStripMenuItem.Text = "Mở TeamViewer";
			this.启动teamViewerToolStripMenuItem.Click += new System.EventHandler(HandleStartRemoteSupportTool);
			this.关闭登陆器ToolStripMenuItem.Name = "关闭登陆器ToolStripMenuItem";
			this.关闭登陆器ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.关闭登陆器ToolStripMenuItem.Text = "Đóng launcher";
			this.关闭登陆器ToolStripMenuItem.Click += new System.EventHandler(HandleCloseSelectedLauncher);
			this.关闭客户端ToolStripMenuItem.Name = "关闭客户端ToolStripMenuItem";
			this.关闭客户端ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.关闭客户端ToolStripMenuItem.Text = "Đóng client";
			this.关闭客户端ToolStripMenuItem.Click += new System.EventHandler(HandleCloseSelectedGameClient);
			this.禁用自动登陆ToolStripMenuItem.Name = "禁用自动登陆ToolStripMenuItem";
			this.禁用自动登陆ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.禁用自动登陆ToolStripMenuItem.Text = "Tắt tự động đăng nhập";
			this.禁用自动登陆ToolStripMenuItem.Click += new System.EventHandler(HandleDisableSelectedAutoLogin);
			this.关机ToolStripMenuItem.Name = "关机ToolStripMenuItem";
			this.关机ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.关机ToolStripMenuItem.Text = "Tắt máy";
			this.关机ToolStripMenuItem.Click += new System.EventHandler(HandleShutdownSelectedClientMachine);
			this.重启ToolStripMenuItem.Name = "重启ToolStripMenuItem";
			this.重启ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.重启ToolStripMenuItem.Text = "Khởi động lại";
			this.重启ToolStripMenuItem.Click += new System.EventHandler(HandleRestartSelectedClientMachine);
			this.停止挂机ToolStripMenuItem.Name = "停止挂机ToolStripMenuItem";
			this.停止挂机ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.停止挂机ToolStripMenuItem.Text = "Dừng treo máy";
			this.停止挂机ToolStripMenuItem.Click += new System.EventHandler(HandleStopSelectedAfkTask);
			this.开始挂机ToolStripMenuItem.Name = "开始挂机ToolStripMenuItem";
			this.开始挂机ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
			this.开始挂机ToolStripMenuItem.Text = "Bắt đầu treo máy";
			this.开始挂机ToolStripMenuItem.Click += new System.EventHandler(HandleStartSelectedAfkTask);
			this.textBox2.Location = new System.Drawing.Point(11, 64);
			this.textBox2.MaxLength = 1;
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(112, 21);
			this.textBox2.TabIndex = 3;
			this.textBox2.Text = "3";
			this.button2.Location = new System.Drawing.Point(129, 62);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(74, 23);
			this.button2.TabIndex = 2;
			this.button2.Text = "Kiểm tra số liên kết";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button1.Location = new System.Drawing.Point(129, 33);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(74, 23);
			this.button1.TabIndex = 1;
			this.button1.Text = "Tra cứu tài khoản";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.textBox1.Location = new System.Drawing.Point(11, 35);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(112, 21);
			this.textBox1.TabIndex = 0;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(1352, 410);
			base.Controls.Add(this.splitContainer1);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Name = "userlist";
			this.Text = "userlist";
			base.Load += new System.EventHandler(userlist_Load);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			this.splitContainer1.Panel2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		public userlist()
		{
			InitializeComponent();
		}

		private void userlist_Load(object sender, EventArgs e)
		{
			try
			{
				listView1.ListViewItemSorter = new ListViewColumnSorter();
				listView1.ColumnClick += ListViewHelper.ListView_ColumnClick;
				foreach (playerS item in (IEnumerable<playerS>)World.Players.Values)
				{
					string text = string.Empty;
					if (item.OfflineTraining == "0")
					{
						text = "Online";
					}
					else if (item.OfflineTraining == "1")
					{
						text = "Mở cửa hàng";
					}
					else if (item.OfflineTraining == "2")
					{
						text = "Nhân vật máy";
					}
					else if (item.OfflineTraining == "3")
					{
						text = "Treo máy đám mây";
					}
					if (item != null)
					{
						string[] array = new string[13]
						{
							item.UserId.ToString(),
							item.UserName,
							item.PlayerIp,
							item.BoundAccount,
							text,
							RxjhClass.GetUserIpadds(item.PlayerIp),
							item.ServerId + "线",
							item.OnlineTime.ToString().Remove(item.OnlineTime.ToString().Length - 8, 8),
							item.ConnectionState.ToString(),
							(!(item.GoldTalisman == "0")) ? "有" : "无",
							null,
							null,
							null
						};
				if (item.Profession == "0")
						{
							array[10] = "0";
						}
				else if (item.Profession == "1")
						{
							array[10] = "刀";
						}
						else if (item.Profession == "2")
						{
							array[10] = "剑";
						}
						else if (item.Profession == "3")
						{
							array[10] = "枪";
						}
						else if (item.Profession == "4")
						{
							array[10] = "弓";
						}
						else if (item.Profession == "5")
						{
							array[10] = "医";
						}
						else if (item.Profession == "6")
						{
							array[10] = "刺";
						}
						else if (item.Profession == "7")
						{
							array[10] = "琴";
						}
						else if (item.Profession == "8")
						{
							array[10] = "韩";
						}
						else if (item.Profession == "9")
						{
							array[10] = "谭";
						}
						else if (item.Profession == "10")
						{
							array[10] = "拳";
						}
						else if (item.Profession == "11")
						{
							array[10] = "梅";
						}
						else if (item.Profession == "12")
						{
							array[10] = "卢";
						}
						else if (item.Profession == "13")
						{
							array[10] = "神";
						}
						listView1.Items.Insert(listView1.Items.Count, new ListViewItem(array));
					}
				}
			}
			catch (Exception)
			{
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			listView1.Items.Clear();
			if (World.Players.TryGetValue(textBox1.Text, out var value))
			{
				string text = string.Empty;
				if (value.OfflineTraining == "0")
				{
					text = "Online";
				}
				else if (value.OfflineTraining == "1")
				{
					text = "Mở cửa hàng";
				}
				else if (value.OfflineTraining == "2")
				{
					text = "Nhân vật máy";
				}
				else if (value.OfflineTraining == "3")
				{
					text = "Treo máy đám mây";
				}
				string text2 = string.Empty;
				if (value.Profession == "0")
				{
					text2 = "0";
				}
				else if (value.Profession == "1")
				{
					text2 = "刀";
				}
				else if (value.Profession == "2")
				{
					text2 = "剑";
				}
				else if (value.Profession == "3")
				{
					text2 = "枪";
				}
				else if (value.Profession == "4")
				{
					text2 = "弓";
				}
				else if (value.Profession == "5")
				{
					text2 = "医";
				}
				else if (value.Profession == "6")
				{
					text2 = "刺";
				}
				else if (value.Profession == "7")
				{
					text2 = "琴";
				}
				else if (value.Profession == "8")
				{
					text2 = "韩";
				}
				else if (value.Profession == "9")
				{
					text2 = "谭";
				}
				else if (value.Profession == "10")
				{
					text2 = "拳";
				}
				else if (value.Profession == "11")
				{
					text2 = "梅";
				}
				else if (value.Profession == "12")
				{
					text2 = "卢";
				}
				else if (value.Profession == "13")
				{
					text2 = "神";
				}
				string text3 = string.Empty;
				if (value.GoldTalisman == "0")
				{
					text3 = "无";
				}
				else if (value.GoldTalisman == "1")
				{
					text3 = "有";
				}
				string[] array = new string[11]
				{
					value.UserId.ToString(),
				value.UserName,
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
				NetState netState = World.GetAccountNetworkState(int.Parse(value.WorldId));
				array[2] = ((netState == null) ? value.PlayerIp : netState.ToString());
				array[3] = value.BoundAccount;
				array[4] = text;
				array[5] = RxjhClass.GetUserIpadds(value.PlayerIp);
				array[6] = value.ServerId + "线";
				string text4 = value.OnlineTime.ToString();
				int startIndex = value.OnlineTime.ToString().Length - 8;
				array[7] = text4.Remove(startIndex, 8);
				array[8] = value.ConnectionState.ToString();
				array[9] = text3;
				array[10] = text2;
				listView1.Items.Insert(listView1.Items.Count, new ListViewItem(array));
			}
		}

		// Ngắt kết nối người chơi được quản trị viên chọn theo mã định danh.
		private void HandleKickSelectedUserById(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				string text = listView1.SelectedItems[0].SubItems[0].Text;
				playerS playerS2 = World.QueryPlayer(text);
				if (playerS2 != null)
				{
					World.LogoutPlayer(text);
					World.KickPlayerOnServer(playerS2.ServerId, playerS2.WorldId);
					playerS2.SessionActivityTimer.Dispose();
					RxjhClass.SetUserIdONLINE(text);
				}
			}
		}

		// Áp dụng thời hạn khóa tài khoản ngắn nhất cho người chơi được chọn.
		private void HandleBanSelectedUserForShortTerm(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count <= 0)
			{
				return;
			}
			string text = listView1.SelectedItems[0].SubItems[0].Text;
			playerS playerS2 = World.QueryPlayer(text);
			if (playerS2 != null)
			{
				lock (World.Players)
				{
					World.Players.Remove(text);
				}
				World.KickPlayerOnServer(playerS2.ServerId, playerS2.WorldId);
					playerS2.SessionActivityTimer.Dispose();
			}
			DBA.ExeSqlCommand("UPDATE TBL_ACCOUNT SET FLD_ZT=24 WHERE FLD_ID='" + text + "'", "rxjhaccount");
		}

		// Áp dụng thời hạn khóa tài khoản trung bình cho người chơi được chọn.
		private void HandleBanSelectedUserForMediumTerm(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count <= 0)
			{
				return;
			}
			string text = listView1.SelectedItems[0].SubItems[0].Text;
			playerS playerS2 = World.QueryPlayer(text);
			if (playerS2 != null)
			{
				lock (World.Players)
				{
					World.Players.Remove(text);
				}
				World.KickPlayerOnServer(playerS2.ServerId, playerS2.WorldId);
					playerS2.SessionActivityTimer.Dispose();
			}
			DBA.ExeSqlCommand("UPDATE TBL_ACCOUNT SET FLD_ZT=72 WHERE FLD_ID='" + text + "'", "rxjhaccount");
		}

		// Áp dụng thời hạn khóa tài khoản dài hạn cho người chơi được chọn.
		private void HandleBanSelectedUserForLongTerm(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count <= 0)
			{
				return;
			}
			string text = listView1.SelectedItems[0].SubItems[0].Text;
			playerS playerS2 = World.QueryPlayer(text);
			if (playerS2 != null)
			{
				lock (World.Players)
				{
					World.Players.Remove(text);
				}
				World.KickPlayerOnServer(playerS2.ServerId, playerS2.WorldId);
					playerS2.SessionActivityTimer.Dispose();
			}
			DBA.ExeSqlCommand("UPDATE TBL_ACCOUNT SET FLD_ZT=168 WHERE FLD_ID='" + text + "'", "rxjhaccount");
		}

		// Khóa tài khoản người chơi được chọn trong thời hạn một tháng.
		private void HandleBanSelectedUserForOneMonth(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count <= 0)
			{
				return;
			}
			string text = listView1.SelectedItems[0].SubItems[0].Text;
			playerS playerS2 = World.QueryPlayer(text);
			if (playerS2 != null)
			{
				lock (World.Players)
				{
					World.Players.Remove(text);
				}
				World.KickPlayerOnServer(playerS2.ServerId, playerS2.WorldId);
					playerS2.SessionActivityTimer.Dispose();
			}
			DBA.ExeSqlCommand("UPDATE TBL_ACCOUNT SET FLD_ZT=720 WHERE FLD_ID='" + text + "'", "rxjhaccount");
		}

		// Khóa vĩnh viễn tài khoản người chơi được chọn theo quyết định quản trị.
		private void HandleBanSelectedUserPermanently(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count <= 0)
			{
				return;
			}
			string text = listView1.SelectedItems[0].SubItems[0].Text;
			playerS playerS2 = World.QueryPlayer(text);
			if (playerS2 != null)
			{
				lock (World.Players)
				{
					World.Players.Remove(text);
				}
				World.KickPlayerOnServer(playerS2.ServerId, playerS2.WorldId);
					playerS2.SessionActivityTimer.Dispose();
			}
			DBA.ExeSqlCommand("UPDATE TBL_ACCOUNT SET FLD_ZT=99999 WHERE FLD_ID='" + text + "'", "rxjhaccount");
		}

		private void button2_Click(object sender, EventArgs e)
		{
			try
			{
				int num = int.Parse(textBox2.Text);
				listView1.Items.Clear();
				Players.Clear();
				foreach (playerS item in (IEnumerable<playerS>)World.Players.Values)
				{
					if (CountBoundAccountSessions(item.BoundAccount) >= num)
					{
						Players.Add(item.UserId, item);
					}
				}
				if (Players.Count <= 0)
				{
					return;
				}
				foreach (playerS value in Players.Values)
				{
					string text = string.Empty;
				if (value.OfflineTraining == "0")
					{
					text = "Online";
					}
				else if (value.OfflineTraining == "1")
					{
					text = "Mở cửa hàng";
					}
				else if (value.OfflineTraining == "2")
					{
					text = "Nhân vật máy";
					}
				else if (value.OfflineTraining == "3")
					{
					text = "Treo máy đám mây";
					}
					string text2 = string.Empty;
				if (value.Profession == "0")
					{
						text2 = "0";
					}
				else if (value.Profession == "1")
					{
						text2 = "刀";
					}
				else if (value.Profession == "2")
					{
						text2 = "剑";
					}
				else if (value.Profession == "3")
					{
						text2 = "枪";
					}
					else if (value.Profession == "4")
					{
						text2 = "弓";
					}
					else if (value.Profession == "5")
					{
						text2 = "医";
					}
					else if (value.Profession == "6")
					{
						text2 = "刺";
					}
					else if (value.Profession == "7")
					{
						text2 = "琴";
					}
					else if (value.Profession == "8")
					{
						text2 = "韩";
					}
					else if (value.Profession == "9")
					{
						text2 = "谭";
					}
					else if (value.Profession == "10")
					{
						text2 = "拳";
					}
					else if (value.Profession == "11")
					{
						text2 = "梅";
					}
					else if (value.Profession == "12")
					{
						text2 = "卢";
					}
					else if (value.Profession == "13")
					{
						text2 = "神";
					}
					string text3 = string.Empty;
					if (value.GoldTalisman == "0")
					{
						text3 = "无";
					}
					else if (value.GoldTalisman == "1")
					{
						text3 = "有";
					}
					string[] array = new string[11]
					{
						value.UserId.ToString(),
						value.UserName,
						value.PlayerIp,
						value.BoundAccount,
						text,
						RxjhClass.GetUserIpadds(value.PlayerIp),
						value.ServerId + "线",
						null,
						null,
						null,
						null
					};
					string text4 = value.OnlineTime.ToString();
					int startIndex = value.OnlineTime.ToString().Length - 8;
					array[7] = text4.Remove(startIndex, 8);
					array[8] = value.ConnectionState.ToString();
					array[9] = text3;
					array[10] = text2;
					string[] items = array;
					listView1.Items.Insert(listView1.Items.Count, new ListViewItem(items));
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Tra cứuLỗi " + ex.Message);
			}
		}

		// Đếm số phiên đang dùng cùng tài khoản liên kết để kiểm tra giới hạn đăng nhập đồng thời.
		private int CountBoundAccountSessions(string boundAccount)
		{
			int num = 0;
			foreach (playerS item in (IEnumerable<playerS>)World.Players.Values)
			{
				if (RxjhClass.IsEquals(item.BoundAccount, boundAccount))
				{
					num++;
				}
			}
			return num;
		}

		// Khóa địa chỉ IP đang gắn với người chơi được chọn.
		private void HandleBanSelectedUserIpAddress(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count <= 0)
			{
				return;
			}
			string text = listView1.SelectedItems[0].SubItems[0].Text;
			playerS playerS2 = World.QueryPlayer(text);
			if (playerS2 != null)
			{
				if (RxjhClass.GetUserIP(playerS2.PlayerIp) == 0)
				{
					DBA.ExeSqlCommand("INSERT INTO 封IP表 (FLD_BANEDIP) VALUES ('" + playerS2.PlayerIp + "')", "rxjhaccount");
				}
				lock (World.Players)
				{
					World.Players.Remove(text);
				}
				World.KickPlayerOnServer(playerS2.ServerId, playerS2.WorldId);
					playerS2.SessionActivityTimer.Dispose();
			}
		}

		// Khóa tài khoản liên kết với người chơi được chọn.
		private void HandleBanSelectedBoundAccount(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count <= 0)
			{
				return;
			}
			string text = listView1.SelectedItems[0].SubItems[0].Text;
			playerS playerS2 = World.QueryPlayer(text);
			if (playerS2 != null)
			{
				if (RxjhClass.GetUserNIP(playerS2.BoundAccount) == 0)
				{
					DBA.ExeSqlCommand("INSERT INTO 封IP表 (FLD_BANEDNIP) VALUES ('" + playerS2.BoundAccount + "')", "rxjhaccount");
				}
				lock (World.Players)
				{
					World.Players.Remove(text);
				}
				World.KickPlayerOnServer(playerS2.ServerId, playerS2.WorldId);
					playerS2.SessionActivityTimer.Dispose();
			}
		}

		private void toolStripMenuItem32_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 0, 0);
				}
			}
		}

		private void toolStripMenuItem33_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 0, 10);
				}
			}
		}

		private void toolStripMenuItem34_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 0, 20);
				}
			}
		}

		private void toolStripMenuItem35_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 0, 30);
				}
			}
		}

		private void toolStripMenuItem36_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 0, 40);
				}
			}
		}

		private void toolStripMenuItem37_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 0, 50);
				}
			}
		}

		private void toolStripMenuItem38_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 0, 60);
				}
			}
		}

		private void toolStripMenuItem39_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 0, 70);
				}
			}
		}

		private void toolStripMenuItem40_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 0, 80);
				}
			}
		}

		private void toolStripMenuItem41_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 0, 90);
				}
			}
		}

		private void toolStripMenuItem22_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 1, 0);
				}
			}
		}

		private void toolStripMenuItem23_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 1, 10);
				}
			}
		}

		private void toolStripMenuItem24_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 1, 20);
				}
			}
		}

		private void toolStripMenuItem25_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 1, 30);
				}
			}
		}

		private void toolStripMenuItem26_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 1, 40);
				}
			}
		}

		private void toolStripMenuItem27_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 1, 50);
				}
			}
		}

		private void toolStripMenuItem28_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 1, 60);
				}
			}
		}

		private void toolStripMenuItem29_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 1, 70);
				}
			}
		}

		private void toolStripMenuItem30_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 1, 80);
				}
			}
		}

		private void toolStripMenuItem31_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 1, 90);
				}
			}
		}

		private void toolStripMenuItem12_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 2, 0);
				}
			}
		}

		private void toolStripMenuItem13_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 2, 10);
				}
			}
		}

		private void toolStripMenuItem14_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 2, 20);
				}
			}
		}

		private void toolStripMenuItem15_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 2, 30);
				}
			}
		}

		private void toolStripMenuItem16_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 2, 40);
				}
			}
		}

		private void toolStripMenuItem17_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 2, 50);
				}
			}
		}

		private void toolStripMenuItem18_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 2, 60);
				}
			}
		}

		private void toolStripMenuItem19_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 2, 70);
				}
			}
		}

		private void toolStripMenuItem20_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 2, 80);
				}
			}
		}

		private void toolStripMenuItem21_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 2, 90);
				}
			}
		}

		private void toolStripMenuItem2_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 3, 0);
				}
			}
		}

		private void toolStripMenuItem3_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 3, 10);
				}
			}
		}

		private void toolStripMenuItem4_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 3, 20);
				}
			}
		}

		private void toolStripMenuItem5_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 3, 30);
				}
			}
		}

		private void toolStripMenuItem6_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 3, 40);
				}
			}
		}

		private void toolStripMenuItem7_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 3, 50);
				}
			}
		}

		private void toolStripMenuItem8_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 3, 60);
				}
			}
		}

		private void toolStripMenuItem9_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 3, 70);
				}
			}
		}

		private void toolStripMenuItem10_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 3, 80);
				}
			}
		}

		private void toolStripMenuItem11_Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					World.AddRestrictedUser(playerS2.ServerId, playerS2.WorldId, 3, 90);
				}
			}
		}

		// Khởi động công cụ hỗ trợ từ xa cho máy người chơi được chọn.
		private void HandleStartRemoteSupportTool(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					SendClientOperation(playerS2.ServerId, playerS2.WorldId, "6");
				}
			}
		}

		// Chuyển lệnh quản trị từ giao diện LoginServer tới game client.
		private void SendClientOperation(string serverId, string worldId, string operationCode)
		{
			World.SendClientOperation(serverId, worldId, operationCode);
		}

		// Yêu cầu đóng launcher của người chơi được chọn.
		private void HandleCloseSelectedLauncher(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					SendClientOperation(playerS2.ServerId, playerS2.WorldId, "2");
				}
			}
		}

		// Yêu cầu đóng game client của người chơi được chọn.
		private void HandleCloseSelectedGameClient(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					SendClientOperation(playerS2.ServerId, playerS2.WorldId, "0");
				}
			}
		}

		// Tắt chế độ tự động đăng nhập của người chơi được chọn.
		private void HandleDisableSelectedAutoLogin(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					SendClientOperation(playerS2.ServerId, playerS2.WorldId, "1");
				}
			}
		}

		// Gửi yêu cầu tắt máy tới thiết bị của người chơi được chọn.
		private void HandleShutdownSelectedClientMachine(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					SendClientOperation(playerS2.ServerId, playerS2.WorldId, "4");
				}
			}
		}

		// Gửi yêu cầu khởi động lại thiết bị của người chơi được chọn.
		private void HandleRestartSelectedClientMachine(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					SendClientOperation(playerS2.ServerId, playerS2.WorldId, "5");
				}
			}
		}

		// Dừng tác vụ treo máy đang chạy trên client được chọn.
		private void HandleStopSelectedAfkTask(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					SendClientOperation(playerS2.ServerId, playerS2.WorldId, "3");
				}
			}
		}

		// Bắt đầu tác vụ treo máy cho client được chọn.
		private void HandleStartSelectedAfkTask(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				playerS playerS2 = World.QueryPlayer(listView1.SelectedItems[0].SubItems[0].Text);
				if (playerS2 != null)
				{
					SendClientOperation(playerS2.ServerId, playerS2.WorldId, "7");
				}
			}
		}
	}
}
