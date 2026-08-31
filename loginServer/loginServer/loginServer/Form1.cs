using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using loginServer.DbClss;
using loginServer.HelperTools;

namespace loginServer
{
	public class Form1 : Form
	{
		private static List<TxtClass> txt = new List<TxtClass>();

		private bool runn;

		private Thread thThreadRead;

		private Thread thThreadRead2;

		private World world;

		private System.Timers.Timer automaticConnectionTimer;

		private System.Timers.Timer automaticBanQueryTimer;

		private System.Timers.Timer multiInstanceQueryTimer;

		private Listener l;

		private BbcServer T;

		private WGServer W;

		private IContainer components;

		private MenuStrip menuStrip1;

		private ToolStripMenuItem usersMenuItem;

		private ToolStripMenuItem userListMenuItem;

		private FlickerFreePanel GraphPanel;

		private System.Windows.Forms.Timer timer1;

		private ToolStripMenuItem reloadConfigMenuItem;

		private StatusStrip statusStrip1;

		private RichTextBox logTextBox;

		private ToolStripStatusLabel connectionStatusLabel;

		private string lastRenderedLogText = string.Empty;

		private ToolStripMenuItem sendAnnouncementMenuItem;

		private ToolStripMenuItem bannedIpListMenuItem;

		private ToolStripMenuItem ipListMenuItem;

		private ToolStrip toolStrip1;

		private ToolStripTextBox toolStripTextBox1;

		private ToolStripButton toolStripButton1;

		private System.Windows.Forms.Timer timer2;

		private ToolStripMenuItem toolStripMenuItem1;

		private ToolStripMenuItem toolStripMenuItem2;

		private ToolStripMenuItem errorPromptEnabledMenuItem;

		private ToolStripMenuItem kickAllUsersMenuItem;

		public Form1()
		{
			InitializeComponent();
		}

		private void GraphPanel_Paint(object sender, PaintEventArgs e)
		{
			try
			{
				Graphics graphics = e.Graphics;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.None;
				string s = "连接:" + World.ConnectLst.Count + "  主Socket:" + World.MainSocketEnabled + "  服务器数量:" + World.ServerLst.Count + "  在线玩家:" + World.Players.Count + "  登陆列队:" + World.Connect.Count + "  狮子列队:" + World.LionRoarQueue.Count;
				graphics.DrawString(s, Control.DefaultFont, Brushes.Black, new Point(50, 5));
				int num = 0;
				foreach (TxtClass item in txt)
				{
					switch (item.MessageType)
					{
					case 0:
						graphics.DrawString(item.MessageText, Control.DefaultFont, Brushes.Black, new Point(5, num += 17));
						break;
					case 1:
						graphics.DrawString(item.MessageText, Control.DefaultFont, Brushes.Red, new Point(5, num += 17));
						break;
					case 2:
						graphics.DrawString(item.MessageText, Control.DefaultFont, Brushes.Black, new Point(5, num += 17));
						break;
					case 3:
						graphics.DrawString(item.MessageText, Control.DefaultFont, Brushes.Green, new Point(5, num += 17));
						break;
					case 4:
						graphics.DrawString(item.MessageText, Control.DefaultFont, Brushes.Teal, new Point(5, num += 17));
						break;
					case 5:
						graphics.DrawString(item.MessageText, Control.DefaultFont, Brushes.DodgerBlue, new Point(5, num += 17));
						break;
					case 6:
						graphics.DrawString(item.MessageText, Control.DefaultFont, Brushes.Blue, new Point(5, num += 17));
						break;
					default:
						graphics.DrawString(item.MessageText, Control.DefaultFont, Brushes.Black, new Point(5, num += 17));
						break;
					}
				}
			}
			catch
			{
			}
		}

		public static void WriteLine(int type, string txtt)
		{
			switch (type)
			{
			case 1:
				logo.FileTxtLog(txtt);
				break;
			case 5:
				logo.FileTxtLog3(txtt);
				break;
			case 6:
				logo.FileTxtLog2(txtt);
				break;
			case 99:
				logo.FileTxtLog1(txtt);
				return;
			}
			int num = 20;
			lock (txt)
			{
				txt.Add(new TxtClass(type, txtt));
				int count = txt.Count;
				if (num <= 0)
				{
					num = 20;
				}
				if (count > num)
				{
					for (int i = 0; i < count - num; i++)
					{
						txt.RemoveAt(0);
					}
				}
			}
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			world = new World();
			world.SetConfig();
			l = new Listener((ushort)World.GameLoginPort);
			T = new BbcServer("127.0.0.1", World.AccountValidationPort);
			new BbdServer("127.0.0.1", World.AtPort).Start();
			World.SecondaryGameLoginPort = World.GameLoginPort;
			W = new WGServer("127.0.0.1", World.GatewayPort);
			W.Start();
			thThreadRead = new Thread(FlushAll);
			thThreadRead.Name = "FlushAll";
			thThreadRead.Start();
			thThreadRead2 = new Thread(FlushSERAll);
			thThreadRead2.Name = "FlushSERAll";
			thThreadRead2.Start();
			automaticConnectionTimer = new System.Timers.Timer(10000.0);
			automaticConnectionTimer.Elapsed += HandleAutomaticGameLoginConnection;
			automaticConnectionTimer.AutoReset = true;
			automaticConnectionTimer.Enabled = true;
			automaticBanQueryTimer = new System.Timers.Timer(3600000.0);
			automaticBanQueryTimer.Elapsed += HandleAutomaticBannedAccountQuery;
			automaticBanQueryTimer.AutoReset = true;
			automaticBanQueryTimer.Enabled = true;
			multiInstanceQueryTimer = new System.Timers.Timer(180000.0);
			multiInstanceQueryTimer.Elapsed += HandleMultiLoginCheckTimerElapsed;
			multiInstanceQueryTimer.AutoReset = true;
			multiInstanceQueryTimer.Enabled = true;
				Text = Text + "_" + World.ServerName + "_" + Assembly.GetExecutingAssembly().GetName().Version.ToString();
		}

		// Định kỳ tạo lại listener và đồng bộ cổng đăng nhập game khi cấu hình yêu cầu.
		private void HandleAutomaticGameLoginConnection(object source, ElapsedEventArgs e)
		{
			automaticConnectionTimer.Interval = World.ConnectionInterval * 1000;
			if (toolStripMenuItem1.Checked)
			{
				if (l != null)
				{
					l.Dispose();
				}
				Random random = new Random();
				World.SecondaryGameLoginPort = World.GameLoginPort + random.Next(1, 101);
				l = new Listener((ushort)World.SecondaryGameLoginPort);
				World.NotifyPortChanged();
			}
			if (!World.MainSocketEnabled)
			{
				if (l != null)
				{
					l.Dispose();
				}
				l = new Listener((ushort)World.SecondaryGameLoginPort);
				World.NotifyPortChanged();
			}
		}

		// Định kỳ kiểm tra và xử lý các tài khoản đăng nhập đồng thời bất thường.
		private void HandleMultiLoginCheckTimerElapsed(object source, ElapsedEventArgs e)
		{
			int num = 0;
			ThreadSafeDictionary<string, playerS> threadSafeDictionary = new ThreadSafeDictionary<string, playerS>();
			ThreadSafeDictionary<string, playerS> threadSafeDictionary2 = new ThreadSafeDictionary<string, playerS>();
			Queue queue = Queue.Synchronized(new Queue());
			Queue queue2 = Queue.Synchronized(new Queue());
			List<string> list = new List<string>();
			try
			{
				world.LoadMultiLoginUsers();
				if (World.RecheckMultiLoginEnabled == 0)
				{
					return;
				}
				playerS value;
				foreach (playerS item in (IEnumerable<playerS>)World.Players.Values)
				{
					if (item == null)
					{
						continue;
					}
					num = 1;
					if (item.BoundAccount.Length > 0 && int.Parse(item.OfflineTraining) == 0 && item.UserId.Length > 0)
					{
						num = 2;
						queue2.Enqueue(item);
						num = 3;
						if (!threadSafeDictionary2.TryGetValue(item.UserId, out value))
						{
							num = 4;
							threadSafeDictionary2.Add(item.UserId, item);
							num = 5;
						}
					}
				}
				num = 6;
				while (queue2.Count > 0)
				{
					playerS playerS2 = (playerS)queue2.Dequeue();
					if (!list.Contains(playerS2.BoundAccount))
					{
						list.Add(playerS2.BoundAccount);
						foreach (playerS value3 in threadSafeDictionary2.Values)
						{
							if (RxjhClass.IsEquals(playerS2.BoundAccount, value3.BoundAccount) && !threadSafeDictionary.TryGetValue(value3.UserId, out value))
							{
								num = 11;
								threadSafeDictionary.Add(value3.UserId, value3);
							}
						}
						foreach (playerS value4 in threadSafeDictionary.Values)
						{
							queue.Enqueue(value4);
						}
						while (queue.Count > World.RecheckMultiLoginCount)
						{
							playerS playerS3 = (playerS)queue.Dequeue();
							bool flag = false;
							if (World.RunMoreClass.TryGetValue(playerS3.BoundAccount, out var value2) && DateTime.Now < value2.ExpirationTime && queue.Count <= value2.AllowedConcurrentSessions)
							{
								flag = true;
							}
							if (flag)
							{
								continue;
							}
							switch (World.RecheckMultiLoginAction)
							{
							case 1:
							{
								num = 16;
								WriteLine(99, "多开被踢号  数量：" + threadSafeDictionary.Count + "  帐号：" + playerS3.UserId + "  绑定帐号：" + playerS3.BoundAccount);
								num = 17;
								playerS playerS5 = World.QueryPlayer(playerS3.UserId);
								num = 17;
								if (playerS5 != null)
								{
									num = 19;
									World.Players.Remove(playerS3.UserId);
									num = 20;
									World.KickPlayerOnServer(playerS5.ServerId, playerS5.WorldId);
									num = 20;
									playerS5.SessionActivityTimer.Dispose();
									num = 21;
								}
								Thread.Sleep(5);
								break;
							}
							case 2:
							{
								WriteLine(99, "多开被封号  数量：" + threadSafeDictionary.Count + "  帐号：" + playerS3.UserId + "  绑定帐号：" + playerS3.BoundAccount);
								playerS playerS4 = World.QueryPlayer(playerS3.UserId);
								if (playerS4 != null)
								{
									World.Players.Remove(playerS3.UserId);
									World.KickPlayerOnServer(playerS4.ServerId, playerS4.WorldId);
								playerS4.SessionActivityTimer.Dispose();
								}
								DBA.ExeSqlCommand("UPDATE  TBL_ACCOUNT  SET  FLD_ZT=24  WHERE  FLD_ID='" + playerS3.UserId + "'", "rxjhaccount");
								Thread.Sleep(5);
								break;
							}
							}
						}
						Thread.Sleep(5);
					}
					Thread.Sleep(5);
				}
			}
			catch (Exception ex)
			{
				WriteLine(1, num + "  查询多开出错  ：" + ex.Message);
			}
			finally
			{
				queue.Clear();
				list.Clear();
				threadSafeDictionary.Clear();
				threadSafeDictionary2.Clear();
				queue2.Clear();
			}
		}

		// Định kỳ tải và cập nhật trạng thái khóa tài khoản từ dữ liệu máy chủ.
		private void HandleAutomaticBannedAccountQuery(object source, ElapsedEventArgs e)
		{
			try
			{
				World.QueryBannedAccounts();
			}
			catch
			{
			}
		}

		private void toolStripMenuItem1_Click(object sender, EventArgs e)
		{
			if (toolStripMenuItem1.Checked)
			{
				toolStripMenuItem1.Checked = false;
			}
			else
			{
				toolStripMenuItem1.Checked = true;
			}
		}

		private void toolStripMenuItem2_Click(object sender, EventArgs e)
		{
			if (l != null)
			{
				l.Dispose();
				l = null;
				return;
			}
			Random random = new Random();
				World.SecondaryGameLoginPort = World.GameLoginPort + random.Next(1, 101);
				l = new Listener((ushort)World.SecondaryGameLoginPort);
			World.NotifyPortChanged();
		}

		private void FlushAll()
		{
			try
			{
				while (true)
				{
					if (!toolStripMenuItem1.Checked && World.ConnectLst.Count > World.GameLoginMaxConnections)
					{
						if (l != null)
						{
							l.Dispose();
						}
						Random random = new Random();
						World.SecondaryGameLoginPort = World.GameLoginPort + random.Next(1, 101);
						l = new Listener((ushort)World.SecondaryGameLoginPort);
						World.NotifyPortChanged();
					}
					Thread.Sleep(1);
					World.ProcessDisposedQueue();
				}
			}
			catch (Exception ex)
			{
				WriteLine(1, "FlushAll  错误" + ex.Message);
				if (!runn)
				{
					thThreadRead = new Thread(FlushAll);
					thThreadRead.Name = "FlushAll";
					thThreadRead.Start();
				}
			}
		}

		private void FlushSERAll()
		{
			try
			{
				while (true)
				{
					Thread.Sleep(1);
					World.ProcessSerQueue();
				}
			}
			catch (Exception ex)
			{
				WriteLine(1, "FlushSERAll  错误" + ex.Message);
				if (!runn)
				{
					thThreadRead2 = new Thread(FlushSERAll);
					thThreadRead2.Name = "FlushSERAll";
					thThreadRead2.Start();
				}
			}
		}

		private void timer2_Tick(object sender, EventArgs e)
		{
			World.ProcessServerShoutQueue();
		}

		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				runn = true;
				Thread.Sleep(10);
				thThreadRead.Abort();
				thThreadRead = null;
				thThreadRead2.Abort();
				thThreadRead2 = null;
				if (l != null)
				{
					l.Dispose();
					l = null;
				}
				if (T != null)
				{
					T.Dispose();
					T = null;
				}
				if (W != null)
				{
					W.Dispose();
					W = null;
				}
				if (automaticConnectionTimer != null)
				{
					automaticConnectionTimer.Enabled = false;
					automaticConnectionTimer.Close();
					automaticConnectionTimer.Dispose();
					automaticConnectionTimer = null;
				}
				if (automaticBanQueryTimer != null)
				{
					automaticBanQueryTimer.Enabled = false;
					automaticBanQueryTimer.Close();
					automaticBanQueryTimer.Dispose();
					automaticBanQueryTimer = null;
				}
				if (multiInstanceQueryTimer != null)
				{
					multiInstanceQueryTimer.Enabled = false;
					multiInstanceQueryTimer.Close();
					multiInstanceQueryTimer.Dispose();
					multiInstanceQueryTimer = null;
				}
			}
			catch
			{
			}
		}

		private void Form1_FormClosed(object sender, FormClosedEventArgs e)
		{
		}

		// Mở màn hình quản lý danh sách người chơi đang được LoginServer theo dõi.
		private void HandleOpenUserList(object sender, EventArgs e)
		{
			new userlist().ShowDialog();
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			RefreshCopyableLogView();
			connectionStatusLabel.Text = "Kết nối: " + World.ConnectLst.Count + "  Socket chính: " + World.MainSocketEnabled + "  Số máy chủ: " + World.ServerLst.Count + "  Người chơi online: " + World.Players.Count + "  Hàng đợi đăng nhập: " + World.Connect.Count + "  Hàng đợi thông báo: " + World.LionRoarQueue.Count;
		}

		// Hiển thị log LoginServer dưới dạng văn bản có thể chọn và sao chép.
		private void RefreshCopyableLogView()
		{
			List<TxtClass> snapshot;
			lock (txt)
			{
				snapshot = new List<TxtClass>(txt);
			}

			StringBuilder builder = new StringBuilder();
			foreach (TxtClass item in snapshot)
			{
				builder.AppendLine(item.MessageText);
			}

			string renderedText = builder.ToString();
			if (renderedText == lastRenderedLogText || logTextBox.SelectionLength > 0)
			{
				return;
			}

			logTextBox.Clear();
			foreach (TxtClass item in snapshot)
			{
				logTextBox.SelectionColor = GetLogMessageColor(item.MessageType);
				logTextBox.AppendText(item.MessageText + Environment.NewLine);
			}
			lastRenderedLogText = renderedText;
			logTextBox.SelectionStart = logTextBox.TextLength;
			logTextBox.ScrollToCaret();
		}

		// Chọn màu hiển thị theo mức độ của thông báo LoginServer.
		private static Color GetLogMessageColor(int messageType)
		{
			switch (messageType)
			{
			case 1:
				return Color.Red;
			case 3:
				return Color.Green;
			case 4:
				return Color.Teal;
			case 5:
				return Color.DodgerBlue;
			case 6:
				return Color.Blue;
			default:
				return Color.Black;
			}
		}

		// Nạp lại cấu hình LoginServer mà không thay đổi dữ liệu giao thức.
		private void HandleReloadServerConfiguration(object sender, EventArgs e)
		{
			world.SetConfig();
		}

		// Mở chức năng gửi thông báo quản trị tới các máy chủ đang kết nối.
		private void HandleOpenAnnouncementSender(object sender, EventArgs e)
		{
			new FormGg().ShowDialog();
		}

		// Mở danh sách địa chỉ IP đang bị chặn truy cập LoginServer.
		private void HandleOpenBannedIpList(object sender, EventArgs e)
		{
			new BinIP().ShowDialog();
		}

		private void ipListMenuItem_Click(object sender, EventArgs e)
		{
			new FormIpList().ShowDialog();
		}

		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			try
			{
				byte[] array = Converter.hexStringToByte(toolStripTextBox1.Text);
				foreach (NetState value in World.ConnectLst.Values)
				{
					value?.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		// Ngắt toàn bộ phiên người chơi theo yêu cầu quản trị viên.
		private void HandleKickAllUsers(object sender, EventArgs e)
		{
			try
			{
				lock (World.Players)
				{
					foreach (playerS item in (IEnumerable<playerS>)World.Players.Values)
					{
						if (item != null)
						{
							World.Players.Remove(item.UserId);
							World.KickPlayerOnServer(item.ServerId, item.WorldId);
							item.SessionActivityTimer.Dispose();
							Thread.Sleep(5);
						}
					}
				}
			}
			catch
			{
			}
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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginServer.Form1));
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.usersMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
			this.userListMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.reloadConfigMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.sendAnnouncementMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.bannedIpListMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ipListMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.kickAllUsersMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.errorPromptEnabledMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
			this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
			this.timer2 = new System.Windows.Forms.Timer(this.components);
			this.GraphPanel = new loginServer.FlickerFreePanel();
			this.statusStrip1 = new System.Windows.Forms.StatusStrip();
			this.logTextBox = new System.Windows.Forms.RichTextBox();
			this.connectionStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
			this.menuStrip1.SuspendLayout();
			this.toolStrip1.SuspendLayout();
			this.GraphPanel.SuspendLayout();
			base.SuspendLayout();
			this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.usersMenuItem });
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
			this.menuStrip1.Size = new System.Drawing.Size(671, 25);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			this.usersMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.toolStripMenuItem1, this.toolStripMenuItem2, this.userListMenuItem, this.reloadConfigMenuItem, this.sendAnnouncementMenuItem, this.bannedIpListMenuItem, this.ipListMenuItem, this.kickAllUsersMenuItem, this.errorPromptEnabledMenuItem });
			this.usersMenuItem.Name = "usersMenuItem";
			this.usersMenuItem.Size = new System.Drawing.Size(44, 21);
		this.usersMenuItem.Text = "Quản trị";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new System.Drawing.Size(172, 22);
			this.toolStripMenuItem1.Text = "automaticConnectionTimer";
			this.toolStripMenuItem1.Click += new System.EventHandler(toolStripMenuItem1_Click);
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new System.Drawing.Size(172, 22);
		this.toolStripMenuItem2.Text = "Bắt đầu";
			this.toolStripMenuItem2.Click += new System.EventHandler(toolStripMenuItem2_Click);
			this.userListMenuItem.Name = "userListMenuItem";
			this.userListMenuItem.Size = new System.Drawing.Size(172, 22);
		this.userListMenuItem.Text = "Danh sách người dùng";
			this.userListMenuItem.Click += new System.EventHandler(HandleOpenUserList);
			this.reloadConfigMenuItem.Name = "reloadConfigMenuItem";
			this.reloadConfigMenuItem.Size = new System.Drawing.Size(172, 22);
		this.reloadConfigMenuItem.Text = "Đọc lại cấu hình";
			this.reloadConfigMenuItem.Click += new System.EventHandler(HandleReloadServerConfiguration);
			this.sendAnnouncementMenuItem.Name = "sendAnnouncementMenuItem";
			this.sendAnnouncementMenuItem.Size = new System.Drawing.Size(172, 22);
		this.sendAnnouncementMenuItem.Text = "Gửi thông báo";
			this.sendAnnouncementMenuItem.Click += new System.EventHandler(HandleOpenAnnouncementSender);
			this.bannedIpListMenuItem.Name = "bannedIpListMenuItem";
			this.bannedIpListMenuItem.Size = new System.Drawing.Size(172, 22);
		this.bannedIpListMenuItem.Text = "Danh sách IP bị khóa";
			this.bannedIpListMenuItem.Click += new System.EventHandler(HandleOpenBannedIpList);
			this.ipListMenuItem.Name = "ipListMenuItem";
			this.ipListMenuItem.Size = new System.Drawing.Size(172, 22);
		this.ipListMenuItem.Text = "Danh sách IP";
			this.ipListMenuItem.Click += new System.EventHandler(ipListMenuItem_Click);
			this.kickAllUsersMenuItem.Name = "kickAllUsersMenuItem";
			this.kickAllUsersMenuItem.Size = new System.Drawing.Size(172, 22);
		this.kickAllUsersMenuItem.Text = "Ngắt tất cả người dùng";
			this.kickAllUsersMenuItem.Click += new System.EventHandler(HandleKickAllUsers);
			this.errorPromptEnabledMenuItem.Name = "errorPromptEnabledMenuItem";
			this.errorPromptEnabledMenuItem.Size = new System.Drawing.Size(172, 22);
		this.errorPromptEnabledMenuItem.Text = "Bật thông báo lỗi";
			this.errorPromptEnabledMenuItem.Click += new System.EventHandler(HandleToggleErrorNotifications);
			this.timer1.Enabled = true;
			this.timer1.Interval = 500;
			this.timer1.Tick += new System.EventHandler(timer1_Tick);
			this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.toolStripTextBox1, this.toolStripButton1 });
			this.toolStrip1.Location = new System.Drawing.Point(0, 25);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(671, 25);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			this.toolStripTextBox1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
			this.toolStripTextBox1.Name = "toolStripTextBox1";
			this.toolStripTextBox1.Size = new System.Drawing.Size(200, 25);
			this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new System.Drawing.Size(36, 22);
		this.toolStripButton1.Text = "Gửi";
			this.toolStripButton1.Click += new System.EventHandler(toolStripButton1_Click);
			this.timer2.Enabled = true;
			this.timer2.Interval = 21000;
			this.timer2.Tick += new System.EventHandler(timer2_Tick);
			this.GraphPanel.BackColor = System.Drawing.Color.GhostWhite;
			this.GraphPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.GraphPanel.Controls.Add(this.statusStrip1);
			this.GraphPanel.Controls.Add(this.logTextBox);
			this.GraphPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.GraphPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.GraphPanel.Location = new System.Drawing.Point(0, 50);
			this.GraphPanel.Name = "GraphPanel";
			this.GraphPanel.Size = new System.Drawing.Size(671, 394);
			this.GraphPanel.TabIndex = 0;
			this.logTextBox.BackColor = System.Drawing.Color.GhostWhite;
			this.logTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.logTextBox.DetectUrls = false;
			this.logTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
			this.logTextBox.HideSelection = false;
			this.logTextBox.Location = new System.Drawing.Point(0, 0);
			this.logTextBox.Name = "logTextBox";
			this.logTextBox.ReadOnly = true;
			this.logTextBox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Both;
			this.logTextBox.Size = new System.Drawing.Size(667, 368);
			this.logTextBox.TabIndex = 1;
			this.logTextBox.WordWrap = false;
			System.Windows.Forms.ContextMenuStrip logMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
			logMenu.Items.Add("Sao chép", null, delegate { if (this.logTextBox.SelectionLength > 0) this.logTextBox.Copy(); });
			logMenu.Items.Add("Chọn tất cả", null, delegate { this.logTextBox.SelectAll(); });
			this.logTextBox.ContextMenuStrip = logMenu;
			this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.connectionStatusLabel });
			this.statusStrip1.Location = new System.Drawing.Point(0, 368);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new System.Drawing.Size(667, 22);
			this.statusStrip1.TabIndex = 0;
			this.statusStrip1.Text = "statusStrip1";
			this.connectionStatusLabel.Name = "connectionStatusLabel";
			this.connectionStatusLabel.Size = new System.Drawing.Size(0, 17);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(671, 444);
			base.Controls.Add(this.GraphPanel);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.menuStrip1);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MainMenuStrip = this.menuStrip1;
			base.Name = "Form1";
			this.Text = "LoginServer";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(Form1_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(Form1_FormClosed);
			base.Load += new System.EventHandler(Form1_Load);
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.GraphPanel.ResumeLayout(false);
			this.GraphPanel.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Bật hoặc tắt hiển thị thông báo lỗi nội bộ trên giao diện quản trị.
		private void HandleToggleErrorNotifications(object sender, EventArgs e)
		{
			if (errorPromptEnabledMenuItem.Checked)
			{
				errorPromptEnabledMenuItem.Checked = false;
				World.TicketRedTextEnabled = 0;
			}
			else
			{
				errorPromptEnabledMenuItem.Checked = true;
				World.TicketRedTextEnabled = 1;
			}
		}
	}
}
