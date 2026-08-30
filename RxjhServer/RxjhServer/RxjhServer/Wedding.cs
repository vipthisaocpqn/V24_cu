using System;
using System.Timers;
using xxjhServer.DbClss;

namespace xxjhServer;

public class Wedding : IDisposable
{
	private readonly string 婚宴厅名 = string.Empty;

	private readonly Players 新郎;

	private readonly Players 新娘;

	private readonly DateTime kssj;

	private DateTime kssjgj;

	private readonly DateTime 整场结束时间;

	private int kssjint;

	// Nghiệp vụ: tên địa điểm lễ cưới dùng cho log và thông báo vận hành.
	private string VenueName => 婚宴厅名;
	// Nghiệp vụ: thời điểm bắt đầu phiên cưới để tính thời lượng chuẩn bị.
	private DateTime CeremonyStartTime { get => kssj; }
	// Nghiệp vụ: thời điểm kết thúc giai đoạn chuẩn bị nghi lễ.
	private DateTime PreparationDeadline { get => kssjgj; set => kssjgj = value; }
	// Nghiệp vụ: lưu giá trị đếm ngược hiện tại của giai đoạn chuẩn bị.
	private int PreparationStageValue { get => kssjint; set => kssjint = value; }
	// Nghiệp vụ: thời điểm kết thúc toàn bộ phiên cưới.
	private DateTime CeremonyEndTime { get => 整场结束时间; }

	public int FLD_MAP;

	public int 婚礼模式;

	public int 婚礼进程;

	// Nghiệp vụ: chế độ nghi lễ được chọn cho phiên cưới.
	public int CeremonyMode { get => 婚礼模式; set => 婚礼模式 = value; }
	// Nghiệp vụ: bước hiện tại trong tiến trình điều phối lễ cưới.
	public int CeremonyStage { get => 婚礼进程; set => 婚礼进程 = value; }

	private readonly System.Timers.Timer 准备计时器;

	private System.Timers.Timer 开始计时器;

	private System.Timers.Timer 新娘入场计时器;

	private System.Timers.Timer 致辞计时器;

	private System.Timers.Timer 提问新娘计时器;

	private System.Timers.Timer 提问新郎计时器;

	private System.Timers.Timer 回答结果计时器;

	private System.Timers.Timer 交换戒指计时器;

	private System.Timers.Timer 酬谢嘉宾计时器;

	private System.Timers.Timer 结束计时器1;

	private System.Timers.Timer 结束计时器2;

	private System.Timers.Timer 结束计时器3;

	private readonly System.Timers.Timer 结束计时器4;

	// Nghiệp vụ: timer chuẩn bị cho người chơi đăng ký nghi lễ.
	public System.Timers.Timer PreparationTimer => 准备计时器;
	// Nghiệp vụ: timer bắt đầu nghi lễ cưới.
	public System.Timers.Timer StartCeremonyTimer { get => 开始计时器; set => 开始计时器 = value; }
	// Nghiệp vụ: timer điều phối cô dâu tiến vào lễ đường.
	public System.Timers.Timer BrideEntranceTimer { get => 新娘入场计时器; set => 新娘入场计时器 = value; }
	// Nghiệp vụ: timer điều phối phần phát biểu trong nghi lễ.
	public System.Timers.Timer SpeechTimer { get => 致辞计时器; set => 致辞计时器 = value; }
	// Nghiệp vụ: timer đặt câu hỏi cho cô dâu.
	public System.Timers.Timer BrideQuestionTimer { get => 提问新娘计时器; set => 提问新娘计时器 = value; }
	// Nghiệp vụ: timer đặt câu hỏi cho chú rể.
	public System.Timers.Timer GroomQuestionTimer { get => 提问新郎计时器; set => 提问新郎计时器 = value; }
	// Nghiệp vụ: timer xử lý kết quả trả lời trong nghi lễ.
	public System.Timers.Timer AnswerResultTimer { get => 回答结果计时器; set => 回答结果计时器 = value; }
	// Nghiệp vụ: timer điều phối nghi thức trao nhẫn.
	public System.Timers.Timer RingExchangeTimer { get => 交换戒指计时器; set => 交换戒指计时器 = value; }
	// Nghiệp vụ: timer điều phối phần cảm ơn khách mời.
	public System.Timers.Timer GuestThankYouTimer { get => 酬谢嘉宾计时器; set => 酬谢嘉宾计时器 = value; }
	// Nghiệp vụ: timer kết thúc giai đoạn đầu của nghi lễ.
	public System.Timers.Timer CeremonyEndTimer1 { get => 结束计时器1; set => 结束计时器1 = value; }
	// Nghiệp vụ: timer kết thúc giai đoạn giữa của nghi lễ.
	public System.Timers.Timer CeremonyEndTimer2 { get => 结束计时器2; set => 结束计时器2 = value; }
	// Nghiệp vụ: timer kết thúc giai đoạn cuối của nghi lễ.
	public System.Timers.Timer CeremonyEndTimer3 { get => 结束计时器3; set => 结束计时器3 = value; }
	// Nghiệp vụ: timer theo dõi toàn bộ thời lượng phiên cưới.
	public System.Timers.Timer FullCeremonyTimer => 结束计时器4;

	public Wedding(Players 新郎, Players 新娘, int 地图, int 模式)
	{
		this.新郎 = 新郎;
		this.新娘 = 新娘;
		FLD_MAP = 地图;
		CeremonyMode = 模式;
		CeremonyStage = 0;
		switch (地图)
		{
		case 9001:
			婚宴厅名 = "华婚殿";
			break;
		case 9101:
			婚宴厅名 = "龙赡殿";
			break;
		case 9201:
			婚宴厅名 = "圣礼殿";
			break;
		}
		kssj = DateTime.Now.AddMinutes(10.0);
		准备计时器 = new System.Timers.Timer(60000.0);
		准备计时器.Elapsed += HandlePreparationTimeout;
		准备计时器.Enabled = true;
		准备计时器.AutoReset = true;
		HandlePreparationTimeout(null, null);
		整场结束时间 = DateTime.Now.AddMinutes(30.0);
		结束计时器4 = new System.Timers.Timer(60000.0);
		FullCeremonyTimer.Elapsed += EndWedding;
		FullCeremonyTimer.Enabled = true;
		FullCeremonyTimer.AutoReset = true;
		if (this.新郎.预备申请仪式计时器 != null)
		{
			this.新郎.预备申请仪式计时器.Enabled = false;
			this.新郎.预备申请仪式计时器.Close();
			this.新郎.预备申请仪式计时器.Dispose();
		}
	}

	// Kiểm tra người chơi còn trực tuyến trong phiên lễ cưới.
	// Nghiệp vụ: kiểm tra chú rể và cô dâu còn trực tuyến trong phiên lễ cưới.
	public bool IsOnline()
	{
		return 新郎.Client != null && 新郎.Client.xunning && 新娘.Client != null && 新娘.Client.xunning;
	}

	// Kết thúc toàn bộ phiên lễ cưới và dọn trạng thái liên quan.
	// Nghiệp vụ: kết thúc phiên lễ cưới khi hết thời gian và giải phóng trạng thái.
	public void EndWedding(object source, ElapsedEventArgs e)
	{
		if ((int)整场结束时间.Subtract(DateTime.Now).TotalSeconds > 0)
		{
			return;
		}
		Wedding value;
		Wedding value2;
		try
		{
			if (FLD_MAP == 9101)
			{
				World.龙赡殿是否在使用中 = false;
			}
			else if (FLD_MAP == 9001)
			{
				World.华婚殿是否在使用中 = false;
			}
			else if (FLD_MAP == 9201)
			{
				World.圣礼殿是否在使用中 = false;
			}
			if (FullCeremonyTimer != null)
			{
				FullCeremonyTimer.Enabled = false;
				FullCeremonyTimer.Close();
				FullCeremonyTimer.Dispose();
			}
			if (World.婚礼list.TryGetValue(FLD_MAP, out value))
			{
				World.婚礼list.TryRemove(FLD_MAP, out value2);
			}
			Form1.WriteLine(1, "[" + VenueName + "]婚礼全部结束[" + 新郎.UserName + "][ " + 新娘.UserName + "]");
			Dispose();
		}
		catch
		{
			if (FLD_MAP == 9101)
			{
				World.龙赡殿是否在使用中 = false;
			}
			else if (FLD_MAP == 9001)
			{
				World.华婚殿是否在使用中 = false;
			}
			else if (FLD_MAP == 9201)
			{
				World.圣礼殿是否在使用中 = false;
			}
			if (FullCeremonyTimer != null)
			{
				FullCeremonyTimer.Enabled = false;
				FullCeremonyTimer.Close();
				FullCeremonyTimer.Dispose();
			}
			if (World.婚礼list.TryGetValue(FLD_MAP, out value))
			{
				World.婚礼list.TryRemove(FLD_MAP, out value2);
			}
			Dispose();
		}
		finally
		{
			if (FLD_MAP == 9101)
			{
				World.龙赡殿是否在使用中 = false;
			}
			else if (FLD_MAP == 9001)
			{
				World.华婚殿是否在使用中 = false;
			}
			else if (FLD_MAP == 9201)
			{
				World.圣礼殿是否在使用中 = false;
			}
			if (FullCeremonyTimer != null)
			{
				FullCeremonyTimer.Enabled = false;
				FullCeremonyTimer.Close();
				FullCeremonyTimer.Dispose();
			}
			if (World.婚礼list.TryGetValue(FLD_MAP, out value))
			{
				World.婚礼list.TryRemove(FLD_MAP, out value2);
			}
			Dispose();
		}
	}

	private void 清空行走状态(Players play)
	{
		try
		{
			if (play.GetAddState(601101))
			{
				play.DanhSachTrangThaiThem[601101].ClearAdditionalStatus();
			}
			if (play.GetAddState(601102))
			{
				play.DanhSachTrangThaiThem[601102].ClearAdditionalStatus();
			}
			if (play.GetAddState(601103))
			{
				play.DanhSachTrangThaiThem[601103].ClearAdditionalStatus();
			}
			if (play.GetAddState(1001101))
			{
				play.DanhSachTrangThaiThem[1001101].ClearAdditionalStatus();
			}
			if (play.GetAddState(1001102))
			{
				play.DanhSachTrangThaiThem[1001102].ClearAdditionalStatus();
			}
			if (play.GetAddState(1001201))
			{
				play.DanhSachTrangThaiThem[1001201].ClearAdditionalStatus();
			}
			if (play.GetAddState(1001202))
			{
				play.DanhSachTrangThaiThem[1001202].ClearAdditionalStatus();
			}
			if (play.GetAddState(1001202))
			{
				play.DanhSachTrangThaiThem[1001202].ClearAdditionalStatus();
			}
			play.行走状态id = 1;
		}
		catch
		{
		}
	}

	// Kết thúc giai đoạn chuẩn bị và chuyển lễ cưới sang bước bắt đầu.
	// Nghiệp vụ: xử lý hết thời gian chuẩn bị và chuyển tiến trình lễ cưới.
	public void HandlePreparationTimeout(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = (int)CeremonyStartTime.Subtract(DateTime.Now).TotalSeconds;
			if (num <= 0)
			{
				CeremonyStage = 1;
			}
			PreparationStageValue = num;
			World.BroadcastSystemNotice((num + 59) / 60 + "分钟后," + 新郎.UserName + "和" + 新娘.UserName + "将举行隆重婚礼仪式。参加可用命令 !移动 " + VenueName, 6, "公告");
			if (PreparationStageValue > 0)
			{
				return;
			}
			if (!是否在线())
			{
				准备计时器.Enabled = false;
				准备计时器.Close();
				准备计时器.Dispose();
				kssjgj = DateTime.Now.AddSeconds(9.0);
				CeremonyEndTimer1 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer1.Elapsed += HandleWeddingTimer1;
				CeremonyEndTimer1.Enabled = true;
				CeremonyEndTimer1.AutoReset = true;
				return;
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == FLD_MAP)
				{
					清空行走状态(value);
					value.SendCouplePrompt(74, 新郎.UserName, 新娘.UserName);
				}
			}
			if (FLD_MAP == 9201)
			{
				新郎.移动(-59f, 53f, 15f, 9201);
				新娘.移动(-48f, -104f, 15f, 9201);
			}
			else if (FLD_MAP == 9101)
			{
				新郎.移动(5f, -170f, 15f, 9101);
				新娘.移动(-5f, 137f, 15f, 9101);
			}
			else if (FLD_MAP == 9001)
			{
				新郎.移动(-10f, 33f, 15f, 9001);
				新娘.移动(10f, -101f, 15f, 9001);
			}
			int num2 = 100;
			if (FLD_MAP == 9001 || FLD_MAP == 9101)
			{
				num2 = 80;
			}
			新郎.SendSystemMessage("仪式正式开始 婚礼进行期间请停止外挂，切勿操作鼠标和键盘。", 6, "月下老人");
			新娘.SendSystemMessage("仪式正式开始 婚礼进行期间请停止外挂，切勿操作鼠标和键盘。", 6, "月下老人");
			CeremonyStage = 1;
			准备计时器.Enabled = false;
			准备计时器.Close();
			准备计时器.Dispose();
			kssjgj = DateTime.Now.AddSeconds(num2);
			StartCeremonyTimer = new System.Timers.Timer(5000.0);
			StartCeremonyTimer.Elapsed += HandleStartTimeout;
			StartCeremonyTimer.Enabled = true;
			StartCeremonyTimer.AutoReset = true;
		}
		catch
		{
		}
	}

	// Xử lý hết thời gian bắt đầu để chuyển sang nghi thức tiếp theo.
	// Nghiệp vụ: xử lý thời điểm bắt đầu nghi lễ và cập nhật trạng thái người chơi.
	public void HandleStartTimeout(object source, ElapsedEventArgs e)
	{
		try
		{
			if ((int)PreparationDeadline.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			if (!是否在线())
			{
				StartCeremonyTimer.Enabled = false;
				StartCeremonyTimer.Close();
				StartCeremonyTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(9.0);
				CeremonyEndTimer1 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer1.Elapsed += HandleWeddingTimer1;
				CeremonyEndTimer1.Enabled = true;
				CeremonyEndTimer1.AutoReset = true;
				return;
			}
			CeremonyStage = 2;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == FLD_MAP)
				{
					清空行走状态(value);
					value.SendCouplePrompt(75, 新郎.UserName, 新娘.UserName);
				}
			}
			int num = 30;
			if (FLD_MAP == 9101)
			{
				num = 35;
			}
			else if (FLD_MAP == 9001)
			{
				num = 30;
			}
			StartCeremonyTimer.Enabled = false;
			StartCeremonyTimer.Close();
			StartCeremonyTimer.Dispose();
			kssjgj = DateTime.Now.AddSeconds(num);
			BrideEntranceTimer = new System.Timers.Timer(3000.0);
			BrideEntranceTimer.Elapsed += HandleBrideEntranceTimeout;
			BrideEntranceTimer.Enabled = true;
			BrideEntranceTimer.AutoReset = true;
		}
		catch
		{
		}
	}

	// Xử lý kết thúc thời gian cô dâu tiến vào lễ đường.
	// Nghiệp vụ: điều phối cô dâu tiến vào lễ đường khi timer tương ứng hết hạn.
	public void HandleBrideEntranceTimeout(object source, ElapsedEventArgs e)
	{
		try
		{
			if ((int)PreparationDeadline.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			if (!是否在线())
			{
				BrideEntranceTimer.Enabled = false;
				BrideEntranceTimer.Close();
				BrideEntranceTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(9.0);
				CeremonyEndTimer1 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer1.Elapsed += HandleWeddingTimer1;
				CeremonyEndTimer1.Enabled = true;
				CeremonyEndTimer1.AutoReset = true;
				return;
			}
			CeremonyStage = 3;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == FLD_MAP)
				{
					清空行走状态(value);
					value.SendCouplePrompt(76, 新郎.UserName, 新娘.UserName);
				}
			}
			BrideEntranceTimer.Enabled = false;
			BrideEntranceTimer.Close();
			BrideEntranceTimer.Dispose();
			kssjgj = DateTime.Now.AddSeconds(60.0);
			SpeechTimer = new System.Timers.Timer(3000.0);
			SpeechTimer.Elapsed += HandleSpeechTimeout;
			SpeechTimer.Enabled = true;
			SpeechTimer.AutoReset = true;
		}
		catch
		{
		}
	}

	// Xử lý hết thời gian phát biểu trong lễ cưới.
	// Nghiệp vụ: chuyển bước sau phần phát biểu trong tiến trình lễ cưới.
	public void HandleSpeechTimeout(object source, ElapsedEventArgs e)
	{
		try
		{
			if ((int)PreparationDeadline.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			if (!是否在线())
			{
				SpeechTimer.Enabled = false;
				SpeechTimer.Close();
				SpeechTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(9.0);
				CeremonyEndTimer1 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer1.Elapsed += HandleWeddingTimer1;
				CeremonyEndTimer1.Enabled = true;
				CeremonyEndTimer1.AutoReset = true;
				return;
			}
			CeremonyStage = 4;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == FLD_MAP)
				{
					清空行走状态(value);
					value.SendCouplePrompt(77, 新郎.UserName, 新娘.UserName, 1);
				}
			}
			SpeechTimer.Enabled = false;
			SpeechTimer.Close();
			SpeechTimer.Dispose();
			kssjgj = DateTime.Now.AddSeconds(60.0);
			GroomQuestionTimer = new System.Timers.Timer(1000.0);
			GroomQuestionTimer.Elapsed += HandleGroomQuestionTimeout;
			GroomQuestionTimer.Enabled = true;
			GroomQuestionTimer.AutoReset = true;
		}
		catch
		{
		}
	}

	// Xử lý hết thời gian đặt câu hỏi cho chú rể.
	// Nghiệp vụ: xử lý hết thời gian trả lời câu hỏi của chú rể.
	public void HandleGroomQuestionTimeout(object source, ElapsedEventArgs e)
	{
		try
		{
			if (!是否在线())
			{
				GroomQuestionTimer.Enabled = false;
				GroomQuestionTimer.Close();
				GroomQuestionTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(9.0);
				CeremonyEndTimer1 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer1.Elapsed += HandleWeddingTimer1;
				CeremonyEndTimer1.Enabled = true;
				CeremonyEndTimer1.AutoReset = true;
			}
			else if (新郎.CauTraLoiChoCauHoiCuaNguoiChungHon == 1)
			{
				CeremonyStage = 5;
				foreach (Players value in World.allConnectedChars.Values)
				{
					if (value.NhanVatToaDo_BanDo == FLD_MAP)
					{
						清空行走状态(value);
						value.SendCouplePrompt(77, 新郎.UserName, 新娘.UserName, 2);
					}
				}
				GroomQuestionTimer.Enabled = false;
				GroomQuestionTimer.Close();
				GroomQuestionTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(60.0);
				BrideQuestionTimer = new System.Timers.Timer(1000.0);
				BrideQuestionTimer.Elapsed += HandleBrideQuestionTimeout;
				BrideQuestionTimer.Enabled = true;
				BrideQuestionTimer.AutoReset = true;
			}
			else if (新郎.CauTraLoiChoCauHoiCuaNguoiChungHon == 0)
			{
				CeremonyStage = 11;
				foreach (Players value2 in World.allConnectedChars.Values)
				{
					if (value2.NhanVatToaDo_BanDo == FLD_MAP)
					{
						清空行走状态(value2);
						value2.SendCouplePrompt(83, 新郎.UserName, 新娘.UserName);
					}
				}
				GroomQuestionTimer.Enabled = false;
				GroomQuestionTimer.Close();
				GroomQuestionTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(60.0);
				CeremonyEndTimer3 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer3.Elapsed += HandleWeddingTimer3;
				CeremonyEndTimer3.Enabled = true;
				CeremonyEndTimer3.AutoReset = true;
			}
			else
			{
				if ((int)PreparationDeadline.Subtract(DateTime.Now).TotalSeconds > 0)
				{
					return;
				}
				if (新郎.CauTraLoiChoCauHoiCuaNguoiChungHon == 2)
				{
					foreach (Players value3 in World.allConnectedChars.Values)
					{
						if (value3.NhanVatToaDo_BanDo == FLD_MAP)
						{
							清空行走状态(value3);
							value3.SendCouplePrompt(77, 新郎.UserName, 新娘.UserName, 2);
						}
					}
					GroomQuestionTimer.Enabled = false;
					GroomQuestionTimer.Close();
					GroomQuestionTimer.Dispose();
					kssjgj = DateTime.Now.AddSeconds(60.0);
					BrideQuestionTimer = new System.Timers.Timer(1000.0);
					BrideQuestionTimer.Elapsed += HandleBrideQuestionTimeout;
					BrideQuestionTimer.Enabled = true;
					BrideQuestionTimer.AutoReset = true;
					return;
				}
				CeremonyStage = 11;
				foreach (Players value4 in World.allConnectedChars.Values)
				{
					if (value4.NhanVatToaDo_BanDo == FLD_MAP)
					{
						清空行走状态(value4);
						value4.SendCouplePrompt(83, 新郎.UserName, 新娘.UserName);
					}
				}
				BrideQuestionTimer.Enabled = false;
				BrideQuestionTimer.Close();
				BrideQuestionTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(60.0);
				CeremonyEndTimer3 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer3.Elapsed += HandleWeddingTimer3;
				CeremonyEndTimer3.Enabled = true;
				CeremonyEndTimer3.AutoReset = true;
			}
		}
		catch
		{
		}
	}

	// Xử lý hết thời gian đặt câu hỏi cho cô dâu.
	// Nghiệp vụ: xử lý hết thời gian trả lời câu hỏi của cô dâu.
	public void HandleBrideQuestionTimeout(object source, ElapsedEventArgs e)
	{
		try
		{
			if (!是否在线())
			{
				BrideQuestionTimer.Enabled = false;
				BrideQuestionTimer.Close();
				BrideQuestionTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(9.0);
				CeremonyEndTimer1 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer1.Elapsed += HandleWeddingTimer1;
				CeremonyEndTimer1.Enabled = true;
				CeremonyEndTimer1.AutoReset = true;
			}
			else if (新娘.CauTraLoiChoCauHoiCuaNguoiChungHon == 1)
			{
				CeremonyStage = 6;
				foreach (Players value2 in World.allConnectedChars.Values)
				{
					if (value2.NhanVatToaDo_BanDo == FLD_MAP)
					{
						清空行走状态(value2);
						value2.SendCouplePrompt(78, 新郎.UserName, 新娘.UserName);
						if (value2.TrangThaiBatThuongCuaThanNu.ContainsKey(242))
						{
				value2.TrangThaiBatThuongCuaThanNu[242].ClearGoddessStatus();
						}
						LoaiTrangThaiBatThuongCuaThanNu value = new LoaiTrangThaiBatThuongCuaThanNu(value2, 604800000, 242, 0.0, 0.0);
						value2.TrangThaiBatThuongCuaThanNu.TryAdd(242, value);
						value2.FLD_NhanVat_Them_TanCong += 15;
						value2.FLD_NhanVat_Them_PhongThu += 15;
						value2.NhanVatThemToiDa_HP += 300;
						value2.NhanVatThemToiDa_MP += 300;
						value2.FLD_NhanVat_Them_KinhNghiemTheoPhanTram += 0.2;
						value2.FLD_QuaCuoi_Them_DaThuocTinh = 1;
						value2.UpdateSkillsAndStatus();
						value2.UpdateHealthManaSp();
					}
				}
				颁发婚礼奖励();
				新郎.UpdatePlayerData(新郎);
				新娘.UpdatePlayerData(新娘);
				新娘.BroadcastPlayerData();
				新郎.BroadcastPlayerData();
				BrideQuestionTimer.Enabled = false;
				BrideQuestionTimer.Close();
				BrideQuestionTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(25.0);
				AnswerResultTimer = new System.Timers.Timer(3000.0);
				AnswerResultTimer.Elapsed += HandleAnswerTimeout;
				AnswerResultTimer.Enabled = true;
				AnswerResultTimer.AutoReset = true;
			}
			else if (新娘.CauTraLoiChoCauHoiCuaNguoiChungHon == 0)
			{
				CeremonyStage = 11;
				foreach (Players value3 in World.allConnectedChars.Values)
				{
					if (value3.NhanVatToaDo_BanDo == FLD_MAP)
					{
						清空行走状态(value3);
						value3.SendCouplePrompt(83, 新郎.UserName, 新娘.UserName);
					}
				}
				BrideQuestionTimer.Enabled = false;
				BrideQuestionTimer.Close();
				BrideQuestionTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(60.0);
				CeremonyEndTimer3 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer3.Elapsed += HandleWeddingTimer3;
				CeremonyEndTimer3.Enabled = true;
				CeremonyEndTimer3.AutoReset = true;
			}
			else
			{
				if ((int)PreparationDeadline.Subtract(DateTime.Now).TotalSeconds > 0)
				{
					return;
				}
				if (新娘.CauTraLoiChoCauHoiCuaNguoiChungHon == 2)
				{
					foreach (Players value4 in World.allConnectedChars.Values)
					{
						if (value4.NhanVatToaDo_BanDo == FLD_MAP)
						{
							清空行走状态(value4);
							value4.SendCouplePrompt(78, 新郎.UserName, 新娘.UserName);
						}
					}
					颁发婚礼奖励();
					BrideQuestionTimer.Enabled = false;
					BrideQuestionTimer.Close();
					BrideQuestionTimer.Dispose();
					kssjgj = DateTime.Now.AddSeconds(25.0);
					AnswerResultTimer = new System.Timers.Timer(3000.0);
					AnswerResultTimer.Elapsed += HandleAnswerTimeout;
					AnswerResultTimer.Enabled = true;
					AnswerResultTimer.AutoReset = true;
					return;
				}
				CeremonyStage = 11;
				foreach (Players value5 in World.allConnectedChars.Values)
				{
					if (value5.NhanVatToaDo_BanDo == FLD_MAP)
					{
						清空行走状态(value5);
						value5.SendCouplePrompt(83, 新郎.UserName, 新娘.UserName);
					}
				}
				BrideQuestionTimer.Enabled = false;
				BrideQuestionTimer.Close();
				BrideQuestionTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(60.0);
				CeremonyEndTimer3 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer3.Elapsed += HandleWeddingTimer3;
				CeremonyEndTimer3.Enabled = true;
				CeremonyEndTimer3.AutoReset = true;
			}
		}
		catch
		{
		}
	}

	// Xử lý hết thời gian trả lời câu hỏi trong nghi lễ.
	// Nghiệp vụ: chốt kết quả phần trả lời và chuyển sang nghi thức kế tiếp.
	public void HandleAnswerTimeout(object source, ElapsedEventArgs e)
	{
		try
		{
			if ((int)PreparationDeadline.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			if (!是否在线())
			{
				AnswerResultTimer.Enabled = false;
				AnswerResultTimer.Close();
				AnswerResultTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(9.0);
				CeremonyEndTimer1 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer1.Elapsed += HandleWeddingTimer1;
				CeremonyEndTimer1.Enabled = true;
				CeremonyEndTimer1.AutoReset = true;
				return;
			}
			CeremonyStage = 7;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == FLD_MAP)
				{
					清空行走状态(value);
					value.SendCouplePrompt(79, 新郎.UserName, 新娘.UserName);
				}
			}
			AnswerResultTimer.Enabled = false;
			AnswerResultTimer.Close();
			AnswerResultTimer.Dispose();
			kssjgj = DateTime.Now.AddSeconds(10.0);
			RingExchangeTimer = new System.Timers.Timer(1000.0);
			RingExchangeTimer.Elapsed += HandleRingExchangeTimeout;
			RingExchangeTimer.Enabled = true;
			RingExchangeTimer.AutoReset = true;
		}
		catch
		{
		}
	}

	// Xử lý kết thúc nghi thức trao nhẫn.
	// Nghiệp vụ: điều phối nghi thức trao nhẫn khi timer hết hạn.
	public void HandleRingExchangeTimeout(object source, ElapsedEventArgs e)
	{
		try
		{
			if ((int)PreparationDeadline.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			if (!是否在线())
			{
				RingExchangeTimer.Enabled = false;
				RingExchangeTimer.Close();
				RingExchangeTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(9.0);
				CeremonyEndTimer1 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer1.Elapsed += HandleWeddingTimer1;
				CeremonyEndTimer1.Enabled = true;
				CeremonyEndTimer1.AutoReset = true;
				return;
			}
			CeremonyStage = 8;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == FLD_MAP)
				{
					清空行走状态(value);
					value.SendCouplePrompt(80, 新郎.UserName, 新娘.UserName);
				}
			}
			RingExchangeTimer.Enabled = false;
			RingExchangeTimer.Close();
			RingExchangeTimer.Dispose();
			kssjgj = DateTime.Now.AddSeconds(10.0);
			GuestThankYouTimer = new System.Timers.Timer(1000.0);
			GuestThankYouTimer.Elapsed += HandleGuestThankYouTimeout;
			GuestThankYouTimer.Enabled = true;
			GuestThankYouTimer.AutoReset = true;
		}
		catch
		{
		}
	}

	// Xử lý kết thúc giai đoạn cảm ơn khách mời.
	// Nghiệp vụ: xử lý phần cảm ơn khách mời và tiến tới kết thúc nghi lễ.
	public void HandleGuestThankYouTimeout(object source, ElapsedEventArgs e)
	{
		try
		{
			if ((int)PreparationDeadline.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			if (!是否在线())
			{
				GuestThankYouTimer.Enabled = false;
				GuestThankYouTimer.Close();
				GuestThankYouTimer.Dispose();
				kssjgj = DateTime.Now.AddSeconds(9.0);
				CeremonyEndTimer1 = new System.Timers.Timer(3000.0);
				CeremonyEndTimer1.Elapsed += HandleWeddingTimer1;
				CeremonyEndTimer1.Enabled = true;
				CeremonyEndTimer1.AutoReset = true;
				return;
			}
			CeremonyStage = 9;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == FLD_MAP)
				{
					清空行走状态(value);
					value.SendCouplePrompt(81, 新郎.UserName, 新娘.UserName);
				}
			}
			int num = 30;
			if (FLD_MAP == 9101)
			{
				num = 35;
			}
			GuestThankYouTimer.Enabled = false;
			GuestThankYouTimer.Close();
			GuestThankYouTimer.Dispose();
			kssjgj = DateTime.Now.AddSeconds(num);
			CeremonyEndTimer1 = new System.Timers.Timer(3000.0);
			CeremonyEndTimer1.Elapsed += HandleWeddingTimer1;
			CeremonyEndTimer1.Enabled = true;
			CeremonyEndTimer1.AutoReset = true;
		}
		catch
		{
		}
	}

	// Xử lý timer phụ thứ nhất của phiên lễ cưới.
	// Điều phối giai đoạn đầu của sự kiện hôn lễ theo timer.
	// Nghiệp vụ: xử lý mốc timer phụ thứ nhất của tiến trình lễ cưới.
	public void HandleWeddingTimer1(object source, ElapsedEventArgs e)
	{
		try
		{
			if ((int)PreparationDeadline.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			CeremonyStage = 10;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == FLD_MAP)
				{
					清空行走状态(value);
					value.SendCouplePrompt(82, 新郎.UserName, 新娘.UserName);
				}
			}
			CeremonyEndTimer1.Enabled = false;
			CeremonyEndTimer1.Close();
			CeremonyEndTimer1.Dispose();
			kssjgj = DateTime.Now.AddMinutes(2.0);
			CeremonyEndTimer2 = new System.Timers.Timer(5000.0);
			CeremonyEndTimer2.Elapsed += HandleWeddingTimer2;
			CeremonyEndTimer2.Enabled = true;
			CeremonyEndTimer2.AutoReset = true;
		}
		catch
		{
		}
	}

	// Xử lý timer phụ thứ hai của phiên lễ cưới.
	// Chuyển sự kiện hôn lễ sang giai đoạn giữa và cập nhật người tham gia.
	// Nghiệp vụ: xử lý mốc timer phụ thứ hai của tiến trình lễ cưới.
	public void HandleWeddingTimer2(object source, ElapsedEventArgs e)
	{
		try
		{
			if ((int)PreparationDeadline.Subtract(DateTime.Now).TotalSeconds <= 0)
			{
				CeremonyStage = 11;
				CeremonyEndTimer2.Enabled = false;
				CeremonyEndTimer2.Close();
				CeremonyEndTimer2.Dispose();
				Dispose();
			}
		}
		catch
		{
		}
	}

	// Xử lý timer phụ thứ ba của phiên lễ cưới.
	// Hoàn tất sự kiện hôn lễ và giải phóng các timer liên quan.
	// Nghiệp vụ: xử lý mốc timer phụ thứ ba của tiến trình lễ cưới.
	public void HandleWeddingTimer3(object source, ElapsedEventArgs e)
	{
		try
		{
			CeremonyEndTimer3.Enabled = false;
			CeremonyEndTimer3.Close();
			CeremonyEndTimer3.Dispose();
			Dispose();
		}
		catch
		{
		}
	}

	// Trao phần thưởng lễ cưới cho các nhân vật đủ điều kiện.
	// Nghiệp vụ: trao phần thưởng hoàn tất lễ cưới cho các nhân vật tham gia.
	public void GrantWeddingRewards()
	{
		try
		{
			LoaiVatPham 物品类2 = 新郎.GetInventoryItem(1000000416);
			if (物品类2 != null)
			{
				新郎.xemoveItem(物品类2.物品位置, 1);
			}
			LoaiVatPham 物品类3 = 新娘.GetInventoryItem(1000000416);
			if (物品类3 != null)
			{
				新娘.xemoveItem(物品类3.物品位置, 1);
			}
			int num = 新郎.GetInventoryEmptySlot(新郎);
			if (num != -1)
			{
				新郎.AddItem(BitConverter.GetBytes(xxjhClass.GetDBItmeId()), BitConverter.GetBytes(1000000415), num, BitConverter.GetBytes(1), new byte[60]);
			}
			int num2 = 新郎.GetInventoryEmptySlot(新郎);
			if (num2 != -1)
			{
				新郎.AddItem(BitConverter.GetBytes(xxjhClass.GetDBItmeId()), BitConverter.GetBytes(1000000200), num2, BitConverter.GetBytes(1), new byte[60]);
			}
			int num3 = 新郎.GetInventoryEmptySlot(新郎);
			if (num3 != -1)
			{
				新郎.AddItem(BitConverter.GetBytes(xxjhClass.GetDBItmeId()), BitConverter.GetBytes(1000000213), num3, BitConverter.GetBytes(1), new byte[60]);
			}
			int num4 = 新娘.GetInventoryEmptySlot(新娘);
			if (num4 != -1)
			{
				新娘.AddItem(BitConverter.GetBytes(xxjhClass.GetDBItmeId()), BitConverter.GetBytes(1000000415), num4, BitConverter.GetBytes(1), new byte[60]);
			}
			int num5 = 新娘.GetInventoryEmptySlot(新娘);
			if (num5 != -1)
			{
				新娘.AddItem(BitConverter.GetBytes(xxjhClass.GetDBItmeId()), BitConverter.GetBytes(1000000200), num5, BitConverter.GetBytes(1), new byte[60]);
			}
			int num6 = 新娘.GetInventoryEmptySlot(新娘);
			if (num6 != -1)
			{
				新娘.AddItem(BitConverter.GetBytes(xxjhClass.GetDBItmeId()), BitConverter.GetBytes(1000000213), num6, BitConverter.GetBytes(1), new byte[60]);
			}
			DateTime now = DateTime.Now;
			新郎.FLD_NgayKyNiemKetHon = now;
			新娘.FLD_NgayKyNiemKetHon = now;
			新郎.DaKetHonHayChua = 1;
			新娘.DaKetHonHayChua = 1;
			新郎.KhacChuTrenNhan = 新娘.UserName + ",我爱你一生一世!!!";
			新娘.KhacChuTrenNhan = 新郎.UserName + ",我爱你一生一世!!!";
		}
		catch
		{
		}
	}

	// Chinese wrapper tương thích cho kiểm tra trạng thái online.
	public bool 是否在线() => IsOnline();
	// Chinese wrapper tương thích cho kết thúc toàn bộ lễ cưới.
	public void 整场时间结束事件(object source, ElapsedEventArgs e) => EndWedding(source, e);
	// Chinese wrapper tương thích cho timer chuẩn bị lễ cưới.
	public void 准备时间结束事件(object source, ElapsedEventArgs e) => HandlePreparationTimeout(source, e);
	// Chinese wrapper tương thích cho timer bắt đầu lễ cưới.
	public void 开始时间结束事件(object source, ElapsedEventArgs e) => HandleStartTimeout(source, e);
	// Chinese wrapper tương thích cho timer cô dâu tiến vào.
	public void 新娘入场时间结束事件(object source, ElapsedEventArgs e) => HandleBrideEntranceTimeout(source, e);
	// Chinese wrapper tương thích cho timer phát biểu.
	public void 致辞时间结束事件(object source, ElapsedEventArgs e) => HandleSpeechTimeout(source, e);
	// Chinese wrapper tương thích cho timer hỏi chú rể.
	public void 提问新郎时间结束事件(object source, ElapsedEventArgs e) => HandleGroomQuestionTimeout(source, e);
	// Chinese wrapper tương thích cho timer hỏi cô dâu.
	public void 提问新娘时间结束事件(object source, ElapsedEventArgs e) => HandleBrideQuestionTimeout(source, e);
	// Chinese wrapper tương thích cho timer trả lời.
	public void 回答时间结束事件(object source, ElapsedEventArgs e) => HandleAnswerTimeout(source, e);
	// Chinese wrapper tương thích cho nghi thức trao nhẫn.
	public void 交换戒指时间结束事件(object source, ElapsedEventArgs e) => HandleRingExchangeTimeout(source, e);
	// Chinese wrapper tương thích cho giai đoạn cảm ơn khách mời.
	public void 酬谢嘉宾时间结束事件(object source, ElapsedEventArgs e) => HandleGuestThankYouTimeout(source, e);
	// Chinese wrapper tương thích cho timer phụ thứ nhất.
	public void 时间结束事件1(object source, ElapsedEventArgs e) => HandleWeddingTimer1(source, e);
	// Chinese wrapper tương thích cho timer phụ thứ hai.
	public void 时间结束事件2(object source, ElapsedEventArgs e) => HandleWeddingTimer2(source, e);
	// Chinese wrapper tương thích cho timer phụ thứ ba.
	public void 时间结束事件3(object source, ElapsedEventArgs e) => HandleWeddingTimer3(source, e);
	// Chinese wrapper tương thích cho việc trao phần thưởng lễ cưới.
	public void 颁发婚礼奖励() => GrantWeddingRewards();

	// Nghiệp vụ: dừng toàn bộ timer và giải phóng tài nguyên phiên lễ cưới.
	public void Dispose()
	{
		try
		{
			CeremonyStage = 0;
			新郎.婚礼地图 = 0;
			新郎.婚礼入场券 = 0;
			新郎.WeddingMode = 0;
			新娘.婚礼地图 = 0;
			新娘.婚礼入场券 = 0;
			新娘.WeddingMode = 0;
			if (准备计时器 != null)
			{
				准备计时器.Enabled = false;
				准备计时器.Close();
				准备计时器.Dispose();
			}
			if (StartCeremonyTimer != null)
			{
				StartCeremonyTimer.Enabled = false;
				StartCeremonyTimer.Close();
				StartCeremonyTimer.Dispose();
			}
			if (BrideEntranceTimer != null)
			{
				BrideEntranceTimer.Enabled = false;
				BrideEntranceTimer.Close();
				BrideEntranceTimer.Dispose();
			}
			if (SpeechTimer != null)
			{
				SpeechTimer.Enabled = false;
				SpeechTimer.Close();
				SpeechTimer.Dispose();
			}
			if (BrideQuestionTimer != null)
			{
				BrideQuestionTimer.Enabled = false;
				BrideQuestionTimer.Close();
				BrideQuestionTimer.Dispose();
			}
			if (GroomQuestionTimer != null)
			{
				GroomQuestionTimer.Enabled = false;
				GroomQuestionTimer.Close();
				GroomQuestionTimer.Dispose();
			}
			if (AnswerResultTimer != null)
			{
				AnswerResultTimer.Enabled = false;
				AnswerResultTimer.Close();
				AnswerResultTimer.Dispose();
			}
			if (RingExchangeTimer != null)
			{
				RingExchangeTimer.Enabled = false;
				RingExchangeTimer.Close();
				RingExchangeTimer.Dispose();
			}
			if (GuestThankYouTimer != null)
			{
				GuestThankYouTimer.Enabled = false;
				GuestThankYouTimer.Close();
				GuestThankYouTimer.Dispose();
			}
			if (CeremonyEndTimer1 != null)
			{
				CeremonyEndTimer1.Enabled = false;
				CeremonyEndTimer1.Close();
				CeremonyEndTimer1.Dispose();
			}
			if (CeremonyEndTimer2 != null)
			{
				CeremonyEndTimer2.Enabled = false;
				CeremonyEndTimer2.Close();
				CeremonyEndTimer2.Dispose();
			}
			if (CeremonyEndTimer3 != null)
			{
				CeremonyEndTimer3.Enabled = false;
				CeremonyEndTimer3.Close();
				CeremonyEndTimer3.Dispose();
			}
			if (World.婚礼list.TryGetValue(FLD_MAP, out var value))
			{
				World.婚礼list.TryRemove(FLD_MAP, out value);
			}
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (value2.NhanVatToaDo_BanDo == FLD_MAP)
				{
					value2.移动(524f, 1830f, 15f, 101);
				}
			}
		}
		catch
		{
		}
	}
}
