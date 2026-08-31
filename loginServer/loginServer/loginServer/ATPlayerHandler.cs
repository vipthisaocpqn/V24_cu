using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace loginServer
{
	public class ATPlayerHandler : ATSockClient
	{
		private AtServerConnect atServerSender;

		// Nghiệp vụ: khởi tạo handler AT và gắn socket với cơ chế loại bỏ client.
		public ATPlayerHandler(Socket from, ATRemoveClientDelegate rftsl)
			: base(from, rftsl)
		{
		}

		// Xử lý packet vật lý tấn công người chơi theo độ trễ chiến đấu.
		// Nghiệp vụ: Xử lý packet đòn đánh vật lý lên người chơi.
		// wrapper tương thích được giữ ngay trên API delegate legacy.
	// Nghiệp vụ: xử lý packet tấn công vật lý của người chơi tại LoginServer.
	// Nghiệp vụ: xử lý packet đòn đánh vật lý nhằm vào người chơi.
	// Nghiệp vụ: xử lý packet đòn đánh vật lý lên người chơi qua kênh AT.
	// Nghiệp vụ: xử lý packet tấn công vật lý của người chơi lên người chơi.
	public void ProcessPhysicalPlayerAttack(object attackContext)
		{
			object physicalPlayerContext = attackContext;
			try
			{
				byte[] physicalPlayerPacket = ((ThreadParameter)physicalPlayerContext).Databyte;
				Thread.Sleep(BitConverter.ToInt16(physicalPlayerPacket, 18));
				SendBinaryPayload(physicalPlayerPacket, 36);
			}
			catch (Exception)
			{
			}
		}

		// Xử lý packet vật lý tấn công quái vật theo độ trễ chiến đấu.
		// Nghiệp vụ: Xử lý packet đòn đánh vật lý lên quái vật.
		// wrapper tương thích được giữ ngay trên API delegate legacy.
	// Nghiệp vụ: xử lý packet tấn công vật lý lên quái vật.
	// Nghiệp vụ: xử lý packet đòn đánh vật lý nhằm vào quái vật.
	// Nghiệp vụ: xử lý packet đòn đánh vật lý lên quái vật qua kênh AT.
	// Nghiệp vụ: xử lý packet tấn công vật lý của người chơi lên quái vật.
	public void ProcessPhysicalMonsterAttack(object attackContext)
		{
			object physicalMonsterContext = attackContext;
			try
			{
				byte[] physicalMonsterPacket = ((ThreadParameter)physicalMonsterContext).Databyte;
				Thread.Sleep(BitConverter.ToInt16(physicalMonsterPacket, 18));
				SendBinaryPayload(physicalMonsterPacket, 36);
			}
			catch (Exception)
			{
			}
		}

		// Xử lý biến thể packet vật lý tấn công quái vật thứ nhất.
		// Nghiệp vụ: Xử lý biến thể packet đòn đánh vật lý lên quái vật.
		// wrapper tương thích được giữ ngay trên API delegate legacy.
	// Nghiệp vụ: xử lý biến thể thứ nhất của packet tấn công vật lý lên quái vật.
	// Nghiệp vụ: xử lý biến thể thứ nhất của packet đòn đánh vật lý lên quái vật.
	// Nghiệp vụ: xử lý biến thể thứ nhất của đòn đánh vật lý lên quái vật.
	// Nghiệp vụ: xử lý biến thể thứ nhất của packet tấn công vật lý lên quái vật.
	public void ProcessPhysicalMonsterAttackVariant1(object attackContext)
		{
			object physicalMonsterVariant1Context = attackContext;
			try
			{
				byte[] physicalMonsterVariant1Packet = ((ThreadParameter)physicalMonsterVariant1Context).Databyte;
				Thread.Sleep(BitConverter.ToInt16(physicalMonsterVariant1Packet, 18));
				SendBinaryPayload(physicalMonsterVariant1Packet, 36);
			}
			catch (Exception)
			{
			}
		}

		// Xử lý packet phép tấn công quái vật theo độ trễ chiến đấu.
		// Nghiệp vụ: Xử lý packet đòn đánh phép lên quái vật.
		// wrapper tương thích được giữ ngay trên API delegate legacy.
	// Nghiệp vụ: xử lý packet tấn công khí công lên quái vật.
	// Nghiệp vụ: xử lý packet đòn đánh phép nhằm vào quái vật.
	// Nghiệp vụ: xử lý packet đòn đánh phép lên quái vật qua kênh AT.
	// Nghiệp vụ: xử lý packet tấn công phép lên quái vật.
	public void ProcessMagicMonsterAttack(object attackContext)
		{
			object magicMonsterContext = attackContext;
			try
			{
				byte[] magicMonsterPacket = ((ThreadParameter)magicMonsterContext).Databyte;
				Thread.Sleep(BitConverter.ToInt16(magicMonsterPacket, 18));
				SendBinaryPayload(magicMonsterPacket, 36);
			}
			catch (Exception)
			{
			}
		}

		// Xử lý biến thể packet phép tấn công quái vật thứ nhất.
		// Nghiệp vụ: Xử lý biến thể phép thứ nhất lên quái vật.
		// wrapper tương thích được giữ ngay trên API delegate legacy.
	// Nghiệp vụ: xử lý biến thể thứ nhất của packet tấn công khí công lên quái vật.
	// Nghiệp vụ: xử lý biến thể phép thứ nhất nhằm vào quái vật.
	// Nghiệp vụ: xử lý biến thể phép thứ nhất lên quái vật.
	// Nghiệp vụ: xử lý biến thể thứ nhất của packet tấn công phép lên quái vật.
	public void ProcessMagicMonsterAttackVariant1(object attackContext)
		{
			object magicMonsterVariant1Context = attackContext;
			try
			{
				byte[] magicMonsterVariant1Packet = ((ThreadParameter)magicMonsterVariant1Context).Databyte;
				Thread.Sleep(BitConverter.ToInt16(magicMonsterVariant1Packet, 18));
				SendBinaryPayload(magicMonsterVariant1Packet, 36);
			}
			catch (Exception)
			{
			}
		}

		// Xử lý biến thể packet phép tấn công quái vật thứ hai.
		// Nghiệp vụ: Xử lý biến thể phép thứ hai lên quái vật.
		// wrapper tương thích được giữ ngay trên API delegate legacy.
		// Nghiệp vụ: xử lý biến thể thứ hai của packet tấn công khí công lên quái vật.
		// Nghiệp vụ: xử lý biến thể phép thứ hai nhằm vào quái vật.
		// Nghiệp vụ: xử lý biến thể phép thứ hai lên quái vật.
		// Nghiệp vụ: xử lý biến thể thứ hai của packet tấn công phép lên quái vật.
		public void ProcessMagicMonsterAttackVariant2(object attackContext)
		{
			object magicMonsterVariant2Context = attackContext;
			try
			{
				byte[] magicMonsterVariant2Packet = ((ThreadParameter)magicMonsterVariant2Context).Databyte;
				Thread.Sleep(BitConverter.ToInt16(magicMonsterVariant2Packet, 18));
				SendBinaryPayload(magicMonsterVariant2Packet, 36);
			}
			catch (Exception)
			{
			}
		}

		// Xử lý biến thể packet phép tấn công quái vật thứ ba.
		// Nghiệp vụ: Xử lý biến thể phép thứ ba lên quái vật.
		// wrapper tương thích được giữ ngay trên API delegate legacy.
		// Nghiệp vụ: xử lý biến thể thứ ba của packet tấn công khí công lên quái vật.
		// Nghiệp vụ: xử lý biến thể phép thứ ba nhằm vào quái vật.
		// Nghiệp vụ: xử lý biến thể phép thứ ba lên quái vật.
		// Nghiệp vụ: xử lý biến thể thứ ba của packet tấn công phép lên quái vật.
		public void ProcessMagicMonsterAttackVariant3(object attackContext)
		{
			object magicMonsterVariant3Context = attackContext;
			try
			{
				byte[] magicMonsterVariant3Packet = ((ThreadParameter)magicMonsterVariant3Context).Databyte;
				Thread.Sleep(BitConverter.ToInt16(magicMonsterVariant3Packet, 18));
				SendBinaryPayload(magicMonsterVariant3Packet, 36);
			}
			catch (Exception)
			{
			}
		}

		// Xử lý biến thể packet phép tấn công quái vật thứ tư.
		// Nghiệp vụ: Xử lý biến thể phép thứ tư lên quái vật.
		// wrapper tương thích được giữ ngay trên API delegate legacy.
		// Nghiệp vụ: xử lý biến thể thứ tư của packet tấn công khí công lên quái vật.
		// Nghiệp vụ: xử lý biến thể phép thứ tư nhằm vào quái vật.
		// Nghiệp vụ: xử lý biến thể phép thứ tư lên quái vật.
		// Nghiệp vụ: xử lý biến thể thứ tư của packet tấn công phép lên quái vật.
		public void ProcessMagicMonsterAttackVariant4(object attackContext)
		{
			object magicMonsterVariant4Context = attackContext;
			try
			{
				byte[] magicMonsterVariant4Packet = ((ThreadParameter)magicMonsterVariant4Context).Databyte;
				Thread.Sleep(BitConverter.ToInt16(magicMonsterVariant4Packet, 18));
				SendBinaryPayload(magicMonsterVariant4Packet, 36);
			}
			catch (Exception)
			{
			}
		}

		// Xử lý biến thể packet phép tấn công quái vật thứ năm.
		// Nghiệp vụ: Xử lý biến thể phép thứ năm lên quái vật.
		// wrapper tương thích được giữ ngay trên API delegate legacy.
		// Nghiệp vụ: xử lý biến thể thứ năm của packet tấn công khí công lên quái vật.
		// Nghiệp vụ: xử lý biến thể phép thứ năm nhằm vào quái vật.
		// Nghiệp vụ: xử lý biến thể phép thứ năm lên quái vật.
		// Nghiệp vụ: xử lý biến thể thứ năm của packet tấn công phép lên quái vật.
		public void ProcessMagicMonsterAttackVariant5(object attackContext)
		{
			object magicMonsterVariant5Context = attackContext;
			try
			{
				byte[] magicMonsterVariant5Packet = ((ThreadParameter)magicMonsterVariant5Context).Databyte;
				Thread.Sleep(BitConverter.ToInt16(magicMonsterVariant5Packet, 18));
				SendBinaryPayload(magicMonsterVariant5Packet, 36);
			}
			catch (Exception)
			{
			}
		}

		// Xử lý packet phép tấn công người chơi và cập nhật thread chiến đấu.
		// Nghiệp vụ: Xử lý packet đòn đánh phép lên người chơi.
		// wrapper tương thích được giữ ngay trên API delegate legacy.
		// Nghiệp vụ: xử lý packet tấn công khí công của người chơi.
		// Nghiệp vụ: xử lý packet đòn đánh phép nhằm vào người chơi.
	// Nghiệp vụ: xử lý packet đòn đánh phép lên người chơi qua kênh AT.
	// Nghiệp vụ: xử lý packet tấn công phép của người chơi lên người chơi.
	public void ProcessMagicPlayerAttack(object attackContext)
		{
			object magicPlayerContext = attackContext;
			try
			{
				ThreadParameter threadParameter = (ThreadParameter)magicPlayerContext;
				byte[] magicPlayerPacket = threadParameter.Databyte;
				playerS playerS2 = threadParameter.players;
				int attackCount = BitConverter.ToInt16(magicPlayerPacket, 18);
				for (int i = 0; i < attackCount / 6; i++)
				{
					Thread.Sleep(5);
					if (playerS2.SkillExecutionBlocked)
					{
						return;
					}
				}
				SendBinaryPayload(magicPlayerPacket, 36);
			}
			catch (Exception)
			{
			}
		}

		// Nghiệp vụ: phân tích dữ liệu nhận từ AT server và tách các frame packet.
		public override byte[] ProcessDataReceived(byte[] packetData, int packetLength)
		{
			byte[] receivedFrameBytes = packetData; int receivedFrameLength = packetLength;
			try
			{
				int frameOffset = 0;
				if (170 == receivedFrameBytes[0] && 102 == receivedFrameBytes[1])
				{
					byte[] frameLengthBytes = new byte[4];
					Buffer.BlockCopy(receivedFrameBytes, 2, frameLengthBytes, 0, 4);
					int currentFrameLength = BitConverter.ToInt32(frameLengthBytes, 0);
					if (receivedFrameLength < currentFrameLength + 6)
					{
						return null;
					}
					while (true)
					{
						byte[] currentFramePayload = new byte[currentFrameLength];
						Buffer.BlockCopy(receivedFrameBytes, frameOffset + 6, currentFramePayload, 0, currentFrameLength);
						frameOffset += currentFrameLength + 6;
						DataReceived(currentFramePayload, currentFrameLength);
						if (frameOffset >= receivedFrameLength || receivedFrameBytes[frameOffset] != 170 || receivedFrameBytes[frameOffset + 1] != 102)
						{
							break;
						}
						Buffer.BlockCopy(receivedFrameBytes, frameOffset + 2, frameLengthBytes, 0, 4);
						currentFrameLength = BitConverter.ToInt16(frameLengthBytes, 0);
					}
				}
				return null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "ATServer出错：" + ex.Message);
				return null;
			}
		}

		// Nghiệp vụ: dispatch packet AT tới handler chiến đấu tương ứng.
		public byte[] DataReceived(byte[] packetData, int packetLength)
		{
			byte[] data = packetData; int length = packetLength;
			try
			{
				if (length != 20 && length != 19)
				{
					int attackType = data[20];
					playerS playerS2 = FindPlayerFromPacket(data, 36);
					if (playerS2 != null)
					{
						switch (attackType)
						{
						case 0:
							if (playerS2.PhysicalPlayerAttackThread != null)
							{
								if ((playerS2.PhysicalPlayerAttackThread.ThreadState.ToString() == "Stopped" || playerS2.PhysicalPlayerAttackThread.ThreadState.ToString() == "Unstarted") && !playerS2.PhysicalPlayerAttackThread.ThreadState.ToString().Contains("StopRequested"))
								{
									ThreadParameter physicalPlayerThreadParameter = new ThreadParameter(data);
									playerS2.StartPhysicalPlayerAttack = ProcessPhysicalPlayerAttack;
									playerS2.PhysicalPlayerAttackThread = new Thread(playerS2.StartPhysicalPlayerAttack);
									playerS2.PhysicalPlayerAttackThread.Start(physicalPlayerThreadParameter);
								}
								else
								{
									Task.Factory.StartNew(ProcessPhysicalPlayerAttack, new ThreadParameter(data));
								}
							}
							else
							{
								ThreadParameter physicalPlayerFallbackParameter = new ThreadParameter(data);
									playerS2.StartPhysicalPlayerAttack = ProcessPhysicalPlayerAttack;
								playerS2.PhysicalPlayerAttackThread = new Thread(playerS2.StartPhysicalPlayerAttack);
								playerS2.PhysicalPlayerAttackThread.IsBackground = true;
								playerS2.PhysicalPlayerAttackThread.Start(physicalPlayerFallbackParameter);
							}
							break;
						case 1:
							if (playerS2.PhysicalMonsterAttackThread != null)
							{
								if ((playerS2.PhysicalMonsterAttackThread.ThreadState.ToString() == "Stopped" || playerS2.PhysicalMonsterAttackThread.ThreadState.ToString() == "Unstarted") && !playerS2.PhysicalMonsterAttackThread.ThreadState.ToString().Contains("StopRequested"))
								{
									ThreadParameter physicalMonsterThreadParameter = new ThreadParameter(data);
									playerS2.StartPhysicalMonsterAttack = ProcessPhysicalMonsterAttack;
									playerS2.PhysicalMonsterAttackThread = new Thread(playerS2.StartPhysicalMonsterAttack);
									playerS2.PhysicalMonsterAttackThread.Start(physicalMonsterThreadParameter);
								}
								else if (playerS2.PhysicalMonsterAttackThread1 == null)
								{
									ThreadParameter physicalMonsterVariant1InitialParameter = new ThreadParameter(data);
									playerS2.StartPhysicalMonsterAttack1 = ProcessPhysicalMonsterAttackVariant1;
									playerS2.PhysicalMonsterAttackThread1 = new Thread(playerS2.StartPhysicalMonsterAttack1);
									playerS2.PhysicalMonsterAttackThread1.IsBackground = true;
									playerS2.PhysicalMonsterAttackThread1.Start(physicalMonsterVariant1InitialParameter);
								}
								else if ((playerS2.PhysicalMonsterAttackThread1.ThreadState.ToString() == "Stopped" || playerS2.PhysicalMonsterAttackThread1.ThreadState.ToString() == "Unstarted") && !playerS2.PhysicalMonsterAttackThread1.ThreadState.ToString().Contains("StopRequested"))
								{
									ThreadParameter physicalMonsterVariant1ThreadParameter = new ThreadParameter(data);
									playerS2.StartPhysicalMonsterAttack1 = ProcessPhysicalMonsterAttackVariant1;
									playerS2.PhysicalMonsterAttackThread1 = new Thread(playerS2.StartPhysicalMonsterAttack1);
									playerS2.PhysicalMonsterAttackThread1.Start(physicalMonsterVariant1ThreadParameter);
								}
								else
								{
									Task.Factory.StartNew(ProcessPhysicalMonsterAttack, new ThreadParameter(data));
								}
							}
							else
							{
								ThreadParameter physicalMonsterFallbackParameter = new ThreadParameter(data);
									playerS2.StartPhysicalMonsterAttack = ProcessPhysicalMonsterAttack;
								playerS2.PhysicalMonsterAttackThread = new Thread(playerS2.StartPhysicalMonsterAttack);
								playerS2.PhysicalMonsterAttackThread.IsBackground = true;
								playerS2.PhysicalMonsterAttackThread.Start(physicalMonsterFallbackParameter);
							}
							break;
						case 2:
							if (playerS2.MagicPlayerAttackThread != null)
							{
								if ((playerS2.MagicPlayerAttackThread.ThreadState.ToString() == "Stopped" || playerS2.MagicPlayerAttackThread.ThreadState.ToString() == "Unstarted") && !playerS2.MagicPlayerAttackThread.ThreadState.ToString().Contains("StopRequested"))
								{
								ThreadParameter magicPlayerThreadParameter = new ThreadParameter(data, playerS2);
									playerS2.StartMagicPlayerAttack = ProcessMagicPlayerAttack;
									playerS2.MagicPlayerAttackThread = new Thread(playerS2.StartMagicPlayerAttack);
								playerS2.MagicPlayerAttackThread.Start(magicPlayerThreadParameter);
								}
								else
								{
									Task.Factory.StartNew(ProcessMagicPlayerAttack, new ThreadParameter(data, playerS2));
								}
							}
							else
							{
							ThreadParameter magicPlayerFallbackParameter = new ThreadParameter(data, playerS2);
									playerS2.StartMagicPlayerAttack = ProcessMagicPlayerAttack;
								playerS2.MagicPlayerAttackThread = new Thread(playerS2.StartMagicPlayerAttack);
								playerS2.MagicPlayerAttackThread.IsBackground = true;
							playerS2.MagicPlayerAttackThread.Start(magicPlayerFallbackParameter);
							}
							break;
						case 3:
							if (playerS2.MagicMonsterAttackThread != null)
							{
								if ((playerS2.MagicMonsterAttackThread.ThreadState.ToString() == "Stopped" || playerS2.MagicMonsterAttackThread.ThreadState.ToString() == "Unstarted") && !playerS2.MagicMonsterAttackThread.ThreadState.ToString().Contains("StopRequested"))
								{
									ThreadParameter parameter = new ThreadParameter(data);
									playerS2.StartMagicMonsterAttack = ProcessMagicMonsterAttack;
									playerS2.MagicMonsterAttackThread = new Thread(playerS2.StartMagicMonsterAttack);
									playerS2.MagicMonsterAttackThread.Start(parameter);
								}
								else if (playerS2.MagicMonsterAttackThread1 == null)
								{
								ThreadParameter magicMonsterVariant1InitialParameter = new ThreadParameter(data);
									playerS2.StartMagicMonsterAttack1 = ProcessMagicMonsterAttackVariant1;
									playerS2.MagicMonsterAttackThread1 = new Thread(playerS2.StartMagicMonsterAttack1);
									playerS2.MagicMonsterAttackThread1.IsBackground = true;
								playerS2.MagicMonsterAttackThread1.Start(magicMonsterVariant1InitialParameter);
								}
								else if ((playerS2.MagicMonsterAttackThread1.ThreadState.ToString() == "Stopped" || playerS2.MagicMonsterAttackThread1.ThreadState.ToString() == "Unstarted") && !playerS2.MagicMonsterAttackThread1.ThreadState.ToString().Contains("StopRequested"))
								{
								ThreadParameter magicMonsterVariant1ThreadParameter = new ThreadParameter(data);
									playerS2.StartMagicMonsterAttack1 = ProcessMagicMonsterAttackVariant1;
									playerS2.MagicMonsterAttackThread1 = new Thread(playerS2.StartMagicMonsterAttack1);
								playerS2.MagicMonsterAttackThread1.Start(magicMonsterVariant1ThreadParameter);
								}
								else if (playerS2.MagicMonsterAttackThread2 == null)
								{
								ThreadParameter magicMonsterVariant2InitialParameter = new ThreadParameter(data);
									playerS2.StartMagicMonsterAttack2 = ProcessMagicMonsterAttackVariant2;
									playerS2.MagicMonsterAttackThread2 = new Thread(playerS2.StartMagicMonsterAttack2);
									playerS2.MagicMonsterAttackThread2.IsBackground = true;
								playerS2.MagicMonsterAttackThread2.Start(magicMonsterVariant2InitialParameter);
								}
								else if ((playerS2.MagicMonsterAttackThread2.ThreadState.ToString() == "Stopped" || playerS2.MagicMonsterAttackThread2.ThreadState.ToString() == "Unstarted") && !playerS2.MagicMonsterAttackThread2.ThreadState.ToString().Contains("StopRequested"))
								{
								ThreadParameter magicMonsterVariant2ThreadParameter = new ThreadParameter(data);
									playerS2.StartMagicMonsterAttack2 = ProcessMagicMonsterAttackVariant2;
									playerS2.MagicMonsterAttackThread2 = new Thread(playerS2.StartMagicMonsterAttack2);
								playerS2.MagicMonsterAttackThread2.Start(magicMonsterVariant2ThreadParameter);
								}
								else if (playerS2.MagicMonsterAttackThread3 == null)
								{
								ThreadParameter magicMonsterVariant3InitialParameter = new ThreadParameter(data);
									playerS2.StartMagicMonsterAttack3 = ProcessMagicMonsterAttackVariant3;
									playerS2.MagicMonsterAttackThread3 = new Thread(playerS2.StartMagicMonsterAttack3);
									playerS2.MagicMonsterAttackThread3.IsBackground = true;
								playerS2.MagicMonsterAttackThread3.Start(magicMonsterVariant3InitialParameter);
								}
								else if ((playerS2.MagicMonsterAttackThread3.ThreadState.ToString() == "Stopped" || playerS2.MagicMonsterAttackThread3.ThreadState.ToString() == "Unstarted") && !playerS2.MagicMonsterAttackThread3.ThreadState.ToString().Contains("StopRequested"))
								{
								ThreadParameter magicMonsterVariant3ThreadParameter = new ThreadParameter(data);
									playerS2.StartMagicMonsterAttack3 = ProcessMagicMonsterAttackVariant3;
									playerS2.MagicMonsterAttackThread3 = new Thread(playerS2.StartMagicMonsterAttack3);
								playerS2.MagicMonsterAttackThread3.Start(magicMonsterVariant3ThreadParameter);
								}
								else if (playerS2.MagicMonsterAttackThread4 == null)
								{
								ThreadParameter magicMonsterVariant4InitialParameter = new ThreadParameter(data);
									playerS2.StartMagicMonsterAttack4 = ProcessMagicMonsterAttackVariant4;
									playerS2.MagicMonsterAttackThread4 = new Thread(playerS2.StartMagicMonsterAttack4);
									playerS2.MagicMonsterAttackThread4.IsBackground = true;
								playerS2.MagicMonsterAttackThread4.Start(magicMonsterVariant4InitialParameter);
								}
								else if ((playerS2.MagicMonsterAttackThread4.ThreadState.ToString() == "Stopped" || playerS2.MagicMonsterAttackThread4.ThreadState.ToString() == "Unstarted") && !playerS2.MagicMonsterAttackThread4.ThreadState.ToString().Contains("StopRequested"))
								{
								ThreadParameter magicMonsterVariant4ThreadParameter = new ThreadParameter(data);
									playerS2.StartMagicMonsterAttack4 = ProcessMagicMonsterAttackVariant4;
									playerS2.MagicMonsterAttackThread4 = new Thread(playerS2.StartMagicMonsterAttack4);
								playerS2.MagicMonsterAttackThread4.Start(magicMonsterVariant4ThreadParameter);
								}
								else
								{
									Task.Factory.StartNew(ProcessMagicMonsterAttackVariant5, new ThreadParameter(data));
								}
							}
							else
							{
							ThreadParameter magicMonsterFallbackParameter = new ThreadParameter(data);
									playerS2.StartMagicMonsterAttack = ProcessMagicMonsterAttack;
								playerS2.MagicMonsterAttackThread = new Thread(playerS2.StartMagicMonsterAttack);
								playerS2.MagicMonsterAttackThread.IsBackground = true;
							playerS2.MagicMonsterAttackThread.Start(magicMonsterFallbackParameter);
							}
							break;
						case 4:
							playerS2.SkillExecutionBlocked = true;
							break;
						case 5:
							playerS2.SkillExecutionBlocked = false;
							break;
						default:
							return null;
						}
					}
					return null;
				}
				try
				{
					string[] array = Encoding.Default.GetString(data).Split('|');
					atServerSender = new AtServerConnect(int.Parse(array[1]));
					atServerSender.Setup(int.Parse(array[1]));
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "ATServer 出错1：" + ex.Message);
				}
				return null;
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "攻击伺服器包出错：" + ex2.Message);
				return null;
			}
		}

		// Tra cứu người chơi từ user ID nằm trong packet tấn công AT.
		// Nghiệp vụ: tìm phiên player tương ứng từ định danh trong packet AT.
		private playerS FindPlayerFromPacket(byte[] packetData, int packetLength)
		{
			byte[] playerLookupPacket = packetData; int playerLookupLength = packetLength;
			try
			{
				int playerIdLength = 12;
				for (int i = 0; i < 12; i++)
				{
					if (playerLookupPacket[22 + i] == 0)
					{
						playerIdLength = i;
						break;
					}
				}
				byte[] playerIdBytes = new byte[playerIdLength];
				Buffer.BlockCopy(playerLookupPacket, 22, playerIdBytes, 0, playerIdBytes.Length);
				string playerId = Encoding.Default.GetString(playerIdBytes);
				playerS value;
				return World.Players.TryGetValue(playerId, out value) ? value : null;
			}
			catch
			{
				return null;
			}
		}

		// wrapper tương thích cho caller legacy tra cứu player trong packet.
		// Nghiệp vụ: tra cứu player từ định danh nằm trong packet chiến đấu.
		// Nghiệp vụ: tra cứu phiên người chơi từ định danh trong packet AT.
		public playerS players(byte[] packetData, int packetLength)
		{
			byte[] lookupPacket = packetData; int lookupPacketLength = packetLength;
			return FindPlayerFromPacket(lookupPacket, lookupPacketLength);
		}
		// wrapper tương thích cho delegate legacy tấn công vật lý người chơi.
// Nghiệp vụ: Xử lý packet đòn đánh vật lý lên người chơi.
		public void 物理攻击人物包(object attackContext) { ProcessPhysicalPlayerAttack(attackContext); }
		// wrapper tương thích cho delegate legacy tấn công vật lý quái vật.
// Nghiệp vụ: Xử lý packet đòn đánh vật lý lên quái vật.
		public void 物理攻击怪物包(object attackContext) { ProcessPhysicalMonsterAttack(attackContext); }
		// wrapper tương thích cho delegate legacy tấn công vật lý biến thể 1.
// Nghiệp vụ: Xử lý biến thể packet đòn đánh vật lý lên quái vật.
		public void 物理攻击怪物包1(object attackContext) { ProcessPhysicalMonsterAttackVariant1(attackContext); }
		// wrapper tương thích cho delegate legacy tấn công phép quái vật.
// Nghiệp vụ: Xử lý packet đòn đánh phép lên quái vật.
		public void 魔法攻击怪物包(object attackContext) { ProcessMagicMonsterAttack(attackContext); }
		// wrapper tương thích cho delegate legacy tấn công phép biến thể 1.
// Nghiệp vụ: Xử lý biến thể phép thứ nhất lên quái vật.
		public void 魔法攻击怪物包1(object attackContext) { ProcessMagicMonsterAttackVariant1(attackContext); }
		// wrapper tương thích cho delegate legacy tấn công phép biến thể 2.
// Nghiệp vụ: Xử lý biến thể phép thứ hai lên quái vật.
		public void 魔法攻击怪物包2(object attackContext) { ProcessMagicMonsterAttackVariant2(attackContext); }
		// wrapper tương thích cho delegate legacy tấn công phép biến thể 3.
// Nghiệp vụ: Xử lý biến thể phép thứ ba lên quái vật.
		public void 魔法攻击怪物包3(object attackContext) { ProcessMagicMonsterAttackVariant3(attackContext); }
		// wrapper tương thích cho delegate legacy tấn công phép biến thể 4.
// Nghiệp vụ: Xử lý biến thể phép thứ tư lên quái vật.
		public void 魔法攻击怪物包4(object attackContext) { ProcessMagicMonsterAttackVariant4(attackContext); }
		// wrapper tương thích cho delegate legacy tấn công phép biến thể 5.
// Nghiệp vụ: Xử lý biến thể phép thứ năm lên quái vật.
		public void 魔法攻击怪物包5(object attackContext) { ProcessMagicMonsterAttackVariant5(attackContext); }
		// wrapper tương thích cho delegate legacy tấn công phép người chơi.
// Nghiệp vụ: Xử lý packet đòn đánh phép lên người chơi.
		public void 魔法攻击人物包(object attackContext) { ProcessMagicPlayerAttack(attackContext); }
	}
}
