using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace loginServer
{
	public class TcpServer
	{
		protected IntPtr _pServer = IntPtr.Zero;

		protected IntPtr pListener = IntPtr.Zero;

		protected bool IsCreate;

		protected Sdk.OnPrepareListen _OnPrepareListen;

		protected Sdk.OnAccept _OnAccept;

		protected Sdk.OnReceive _OnReceive;

		protected Sdk.OnSend _OnSend;

		protected Sdk.OnClose _OnClose;

		protected Sdk.OnShutdown _OnShutdown;

		protected Sdk.OnHandShake _OnHandShake;

		protected IntPtr pServer
		{
			get
			{
				return _pServer;
			}
			set
			{
				_pServer = value;
			}
		}

		public string IpAddress { get; set; }

		public ushort Port { get; set; }

		public bool IsStarted
		{
			get
			{
				if (!(pServer == IntPtr.Zero))
				{
					return Sdk.HP_Server_HasStarted(pServer);
				}
				return false;
			}
		}

		// Nghiệp vụ: đọc trạng thái hiện tại của TCP server native.
		public ServiceState State => Sdk.HP_Server_GetState(pServer);

		// Nghiệp vụ: đếm số connection đang được TCP server native quản lý.
		public uint ConnectionCount => Sdk.HP_Server_GetConnectionCount(pServer);

		public bool IsSecure => Sdk.HP_Server_IsSecure(pServer);

		public uint MaxConnectionCount
		{
			get
			{
				return Sdk.HP_Server_GetMaxConnectionCount(pServer);
			}
			set
			{
				Sdk.HP_Server_SetMaxConnectionCount(pServer, value);
			}
		}

		public uint WorkerThreadCount
		{
			get
			{
				return Sdk.HP_Server_GetWorkerThreadCount(pServer);
			}
			set
			{
				Sdk.HP_Server_SetWorkerThreadCount(pServer, value);
			}
		}

		public uint AcceptSocketCount
		{
			get
			{
				return Sdk.HP_TcpServer_GetAcceptSocketCount(pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetAcceptSocketCount(pServer, value);
			}
		}

		public uint SocketBufferSize
		{
			get
			{
				return Sdk.HP_TcpServer_GetSocketBufferSize(pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetSocketBufferSize(pServer, value);
			}
		}

		public uint SocketListenQueue
		{
			get
			{
				return Sdk.HP_TcpServer_GetSocketListenQueue(pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetSocketListenQueue(pServer, value);
			}
		}

		public uint FreeSocketObjLockTime
		{
			get
			{
				return Sdk.HP_Server_GetFreeSocketObjLockTime(pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeSocketObjLockTime(pServer, value);
			}
		}

		public uint FreeSocketObjPool
		{
			get
			{
				return Sdk.HP_Server_GetFreeSocketObjPool(pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeSocketObjPool(pServer, value);
			}
		}

		public uint FreeBufferObjPool
		{
			get
			{
				return Sdk.HP_Server_GetFreeBufferObjPool(pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeBufferObjPool(pServer, value);
			}
		}

		public uint FreeSocketObjHold
		{
			get
			{
				return Sdk.HP_Server_GetFreeSocketObjHold(pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeSocketObjHold(pServer, value);
			}
		}

		public uint FreeBufferObjHold
		{
			get
			{
				return Sdk.HP_Server_GetFreeBufferObjHold(pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeBufferObjHold(pServer, value);
			}
		}

		public uint KeepAliveTime
		{
			get
			{
				return Sdk.HP_TcpServer_GetKeepAliveTime(pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetKeepAliveTime(pServer, value);
			}
		}

		public uint KeepAliveInterval
		{
			get
			{
				return Sdk.HP_TcpServer_GetKeepAliveInterval(pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetKeepAliveInterval(pServer, value);
			}
		}

		public bool MarkSilence
		{
			get
			{
				return Sdk.HP_Server_IsMarkSilence(pServer);
			}
			set
			{
				Sdk.HP_Server_SetMarkSilence(pServer, value);
			}
		}

		public SendPolicy SendPolicy
		{
			get
			{
				return Sdk.HP_Server_GetSendPolicy(pServer);
			}
			set
			{
				Sdk.HP_Server_SetSendPolicy(pServer, value);
			}
		}

		public SocketError ErrorCode => Sdk.HP_Server_GetLastError(pServer);

		public string Version => Sdk.GetHPSocketVersion();

		public string ErrorMessage => Marshal.PtrToStringUni(Sdk.HP_Server_GetLastErrorDesc(pServer));

		public event TcpServerEvent.OnAcceptEventHandler OnAccept;

		public event TcpServerEvent.OnSendEventHandler OnSend;

		public event TcpServerEvent.OnPrepareListenEventHandler OnPrepareListen;

		public event TcpServerEvent.OnReceiveEventHandler OnReceive;

		public event TcpServerEvent.OnPointerDataReceiveEventHandler OnPointerDataReceive;

		public event TcpServerEvent.OnCloseEventHandler OnClose;

		public event TcpServerEvent.OnShutdownEventHandler OnShutdown;

		public event TcpServerEvent.OnHandShakeEventHandler OnHandShake;

		// Nghiệp vụ: khởi tạo wrapper quản lý listener TCP của LoginServer.
		public TcpServer()
		{
			CreateListener();
		}

		~TcpServer()
		{
			Destroy();
		}

	// Nghiệp vụ: tạo listener socket để nhận các kết nối server/client.
	// Nghiệp vụ: tạo listener native để tiếp nhận kết nối LoginServer.
	protected virtual bool CreateListener()
		{
			if (IsCreate || pListener != IntPtr.Zero || pServer != IntPtr.Zero)
			{
				return false;
			}
			pListener = Sdk.Create_HP_TcpServerListener();
			if (pListener == IntPtr.Zero)
			{
				return false;
			}
			pServer = Sdk.Create_HP_TcpServer(pListener);
			if (pServer == IntPtr.Zero)
			{
				return false;
			}
			IsCreate = true;
			return true;
		}

	// Nghiệp vụ: hủy listener và giải phóng toàn bộ tài nguyên TCP.
	public virtual void Destroy()
		{
			DestroyingTcpServer();
			if (pServer != IntPtr.Zero)
			{
				Sdk.Destroy_HP_TcpServer(pServer);
				pServer = IntPtr.Zero;
			}
			if (pListener != IntPtr.Zero)
			{
				Sdk.Destroy_HP_TcpServerListener(pListener);
				pListener = IntPtr.Zero;
			}
			IsCreate = false;
		}

	// Nghiệp vụ: khởi động TCP server với định danh listener được chỉ định.
	// Nghiệp vụ: khởi động socket listener của LoginServer theo định danh server.
	public bool StartTcpServer(int StartID)
		{
			if (!IsCreate || IsStarted)
			{
				return false;
			}
			ushort usServerID = (ushort)StartID;
			SetCallback();
			World.ServerIDStart++;
			return Sdk.HP_Server_Start(pServer, IpAddress, Port, usServerID);
		}

	// Nghiệp vụ: dừng nhận kết nối mới và ngắt listener TCP.
	// Nghiệp vụ: dừng listener và ngăn các kết nối mới vào LoginServer.
	public bool StopTcpServer()
		{
			if (IsStarted)
			{
				return Sdk.HP_Server_Stop(pServer);
			}
			return false;
		}

	// Nghiệp vụ: kiểm tra listener đang trong trạng thái hủy tài nguyên hay không.
	// Nghiệp vụ: giải phóng toàn bộ tài nguyên socket của LoginServer.
	public bool DestroyingTcpServer()
		{
			if (IsStarted)
			{
				return Sdk.HP_Server_Destroying(pServer);
			}
			return false;
		}

	// wrapper tương thích cho caller legacy khởi động TCP server.
	// Nghiệp vụ: compatibility entry point khởi động TCP server.
	public bool Start(int StartID) => StartTcpServer(StartID);

	// wrapper tương thích cho caller legacy dừng TCP server.
	// Nghiệp vụ: compatibility entry point dừng TCP server.
	public bool Stop() => StopTcpServer();

	// wrapper tương thích cho caller legacy hủy TCP server.
	// Nghiệp vụ: compatibility entry point giải phóng TCP server.
	public bool Destroying() => DestroyingTcpServer();

	// Nghiệp vụ: gửi mảng byte tới connection ID với kích thước xác định.
	// Nghiệp vụ: gửi vùng byte tới một kết nối client cụ thể.
	public bool Send(IntPtr connId, byte[] bytes, int size)
		{
			return Sdk.HP_Server_Send(pServer, connId, bytes, size);
		}

	// Nghiệp vụ: gửi buffer native tới connection ID qua socket TCP.
	// Nghiệp vụ: gửi buffer native tới một kết nối client cụ thể.
	public bool Send(IntPtr connId, IntPtr bufferPtr, int size)
		{
			return Sdk.HP_Server_Send(pServer, connId, bufferPtr, size);
		}

	// Nghiệp vụ: gửi một đoạn mảng byte từ offset tới connection ID.
	// Nghiệp vụ: gửi một đoạn byte có offset tới kết nối client.
	public bool Send(IntPtr connId, byte[] bytes, int offset, int size)
		{
			return Sdk.HP_Server_SendPart(pServer, connId, bytes, size, offset);
		}

	// Nghiệp vụ: gửi một đoạn buffer native với offset và kích thước chỉ định.
	// Nghiệp vụ: gửi một đoạn buffer native có offset tới kết nối client.
	public bool Send(IntPtr connId, IntPtr bufferPtr, int offset, int size)
		{
			return Sdk.HP_Server_SendPart(pServer, connId, bufferPtr, size, offset);
		}

		// Nghiệp vụ: tuần tự hóa object generic rồi gửi qua connection TCP.
		// Nghiệp vụ: tuần tự hóa object generic và gửi qua kết nối client.
		public bool Send<T>(IntPtr connId, T obj)
		{
			byte[] array = StructureToByte(obj);
			return Send(connId, array, array.Length);
		}

	// Nghiệp vụ: tuần tự hóa object rồi gửi tới connection ID.
	// Nghiệp vụ: tuần tự hóa object theo serializer hiện hành rồi gửi tới client.
	public bool SendBySerializable(IntPtr connId, object obj)
		{
			byte[] array = ObjectToBytes(obj);
			return Send(connId, array, array.Length);
		}

	// Nghiệp vụ: gửi nhiều buffer WSABUF trong một thao tác socket.
	// Nghiệp vụ: gửi nhiều buffer WSABUF trong một lượt truyền socket.
	public bool SendPackets(IntPtr connId, WSABUF[] pBuffers, int count)
		{
			return Sdk.HP_Server_SendPackets(pServer, connId, pBuffers, count);
		}

		// Nghiệp vụ: chuyển mảng object generic thành nhiều buffer và gửi theo batch.
		// Nghiệp vụ: tuần tự hóa nhiều object generic thành các buffer gửi liên tiếp.
		public bool SendPackets<T>(IntPtr connId, T[] objects)
		{
			WSABUF[] array = new WSABUF[objects.Length];
			IntPtr[] array2 = new IntPtr[array.Length];
			try
			{
				for (int i = 0; i < objects.Length; i++)
				{
					array[i].Length = Marshal.SizeOf(typeof(T));
					array2[i] = Marshal.AllocHGlobal(array[i].Length);
					Marshal.StructureToPtr((object)objects[i], array2[i], fDeleteOld: true);
					array[i].Buffer = array2[i];
				}
				return SendPackets(connId, array, array.Length);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				for (int j = 0; j < array2.Length; j++)
				{
					if (array2[j] != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(array2[j]);
					}
				}
			}
		}

	// Nghiệp vụ: gửi file nhỏ kèm buffer đầu và cuối tới connection.
	// Nghiệp vụ: gửi file nhỏ kèm buffer đầu và cuối tới client.
	public bool SendSmallFile(IntPtr connId, string filePath, ref WSABUF head, ref WSABUF tail)
		{
			return Sdk.HP_TcpServer_SendSmallFile(pServer, connId, filePath, ref head, ref tail);
		}

	// Nghiệp vụ: gửi file nhỏ kèm mảng byte header và trailer.
	// Nghiệp vụ: gửi file nhỏ kèm byte header và trailer tới client.
	public bool SendSmallFile(IntPtr connId, string filePath, byte[] head, byte[] tail)
		{
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			WSABUF wSABUF = default(WSABUF);
			wSABUF.Length = 0;
			wSABUF.Buffer = zero;
			WSABUF head2 = wSABUF;
			wSABUF = default(WSABUF);
			wSABUF.Length = 0;
			wSABUF.Buffer = zero2;
			WSABUF tail2 = wSABUF;
			if (head != null)
			{
				head2.Length = head.Length;
				head2.Buffer = Marshal.UnsafeAddrOfPinnedArrayElement((Array)head, 0);
			}
			if (tail != null)
			{
				head2.Length = tail.Length;
				head2.Buffer = Marshal.UnsafeAddrOfPinnedArrayElement((Array)tail, 0);
			}
			return SendSmallFile(connId, filePath, ref head2, ref tail2);
		}

		// Nghiệp vụ: tuần tự hóa header/trailer generic và gửi file nhỏ qua connection.
		// Nghiệp vụ: tuần tự hóa header/trailer generic và gửi cùng file nhỏ.
		public bool SendSmallFile<T1, T2>(IntPtr connId, string filePath, T1 head, T2 tail)
		{
			byte[] head2 = null;
			if (head != null)
			{
				head2 = StructureToByte(head);
			}
			byte[] tail2 = null;
			if (tail != null)
			{
				tail2 = StructureToByte(tail);
			}
			return SendSmallFile(connId, filePath, head2, tail2);
		}

	// Nghiệp vụ: ngắt một connection TCP theo ID và tùy chọn cưỡng chế.
	// Nghiệp vụ: đóng một kết nối client theo handle native.
	public bool Disconnect(IntPtr connId, bool force = true)
		{
			return Sdk.HP_Server_Disconnect(pServer, connId, force);
		}

	// Nghiệp vụ: ngắt các connection TCP đã tồn tại quá thời gian quy định.
	// Nghiệp vụ: đóng các kết nối đã hoạt động vượt quá thời gian cho phép.
	public bool DisconnectLongConnections(uint period, bool force = true)
		{
			return Sdk.HP_Server_DisconnectLongConnections(pServer, period, force);
		}

	// Nghiệp vụ: ngắt các connection TCP không phát sinh dữ liệu trong thời gian quy định.
	// Nghiệp vụ: đóng các kết nối im lặng quá thời gian cho phép.
	public bool DisconnectSilenceConnections(uint period, bool force = true)
		{
			return Sdk.HP_Server_DisconnectSilenceConnections(pServer, period, force);
		}

	// Nghiệp vụ: lấy địa chỉ và cổng local của connection native theo ID.
	// Nghiệp vụ: lấy địa chỉ IP và port cục bộ của kết nối socket.
	public bool GetLocalAddress(IntPtr connId, ref string ip, ref ushort port)
		{
			int piAddressLen = 40;
			StringBuilder stringBuilder = new StringBuilder(piAddressLen);
			int num;
			if (Sdk.HP_Server_GetLocalAddress(pServer, connId, stringBuilder, ref piAddressLen, ref port))
			{
				num = ((piAddressLen > 0) ? 1 : 0);
				if (num != 0)
				{
					ip = stringBuilder.ToString();
				}
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

	// Lấy địa chỉ và cổng remote của connection native theo ID.
	// Nghiệp vụ: lấy địa chỉ và cổng remote của connection native theo ID.
	// Nghiệp vụ: lấy địa chỉ IP và port phía đối tác của kết nối socket.
	public bool GetRemoteAddress(IntPtr connId, ref string ip, ref ushort port)
		{
			int piAddressLen = 40;
			StringBuilder stringBuilder = new StringBuilder(piAddressLen);
			int num;
			if (Sdk.HP_Server_GetRemoteAddress(pServer, connId, stringBuilder, ref piAddressLen, ref port))
			{
				num = ((piAddressLen > 0) ? 1 : 0);
				if (num != 0)
				{
					ip = stringBuilder.ToString();
				}
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

	// Nghiệp vụ: đọc số byte đang chờ xử lý trong bộ đệm nhận của connection.
	// Nghiệp vụ: truy vấn số byte đang chờ đọc trên kết nối socket.
	public bool GetPendingDataLength(IntPtr connId, ref int length)
		{
			return Sdk.HP_Server_GetPendingDataLength(pServer, connId, ref length);
		}

	// Nghiệp vụ: lấy địa chỉ và cổng listener đang lắng nghe.
	// Nghiệp vụ: lấy địa chỉ mà listener LoginServer đang bind.
	public bool GetListenAddress(ref string ip, ref ushort port)
		{
			int piAddressLen = 40;
			StringBuilder stringBuilder = new StringBuilder(piAddressLen);
			bool flag = Sdk.HP_Server_GetListenAddress(pServer, stringBuilder, ref piAddressLen, ref port);
			if (flag)
			{
				ip = stringBuilder.ToString();
			}
			return flag;
		}

	// Nghiệp vụ: lấy thời gian tồn tại của connection theo ID.
	// Nghiệp vụ: lấy thời lượng kết nối đã tồn tại của client.
	public bool GetConnectPeriod(IntPtr connId, ref uint period)
		{
			return Sdk.HP_Server_GetConnectPeriod(pServer, connId, ref period);
		}

	// Nghiệp vụ: lấy thời gian im lặng của connection theo ID.
	// Nghiệp vụ: lấy thời lượng client không phát sinh dữ liệu.
	public bool GetSilencePeriod(IntPtr connId, ref uint period)
		{
			return Sdk.HP_Server_GetSilencePeriod(pServer, connId, ref period);
		}

	// Nghiệp vụ: đọc mã lỗi native cuối cùng của thư viện socket.
	// Nghiệp vụ: lấy mã lỗi native gần nhất từ lớp TCP.
	public int SYSGetLastError()
		{
			return Sdk.SYS_GetLastError();
		}

	// Nghiệp vụ: đọc mã lỗi WSA cuối cùng của thao tác socket.
	// Nghiệp vụ: lấy mã lỗi Winsock gần nhất từ lớp TCP.
	public int SYSWSAGetLastError()
		{
			return Sdk.SYS_WSAGetLastError();
		}

	// Nghiệp vụ: đăng ký các callback native cho vòng đời TCP server.
	// Nghiệp vụ: đăng ký callback native cho vòng đời kết nối TCP.
	protected virtual void SetCallback()
		{
			_OnPrepareListen = SDK_OnPrepareListen;
			_OnAccept = SDK_OnAccept;
			_OnSend = SDK_OnSend;
			_OnReceive = SDK_OnReceive;
			_OnClose = SDK_OnClose;
			_OnShutdown = SDK_OnShutdown;
			_OnHandShake = SDK_OnHandShake;
			Sdk.HP_Set_FN_Server_OnPrepareListen(pListener, _OnPrepareListen);
			Sdk.HP_Set_FN_Server_OnAccept(pListener, _OnAccept);
			Sdk.HP_Set_FN_Server_OnSend(pListener, _OnSend);
			Sdk.HP_Set_FN_Server_OnReceive(pListener, _OnReceive);
			Sdk.HP_Set_FN_Server_OnClose(pListener, _OnClose);
			Sdk.HP_Set_FN_Server_OnShutdown(pListener, _OnShutdown);
			Sdk.HP_Set_FN_Server_OnHandShake(pListener, _OnHandShake);
		}

	// Nghiệp vụ: xử lý callback handshake từ thư viện socket native.
	// Nghiệp vụ: xử lý callback bắt tay của kết nối native.
	protected HandleResult SDK_OnHandShake(IntPtr pSender, IntPtr connId)
		{
			if (this.OnHandShake == null)
			{
				return HandleResult.Ignore;
			}
			return this.OnHandShake(connId);
		}

	// Nghiệp vụ: xử lý callback chuẩn bị listener trước khi nhận kết nối.
	// Nghiệp vụ: xử lý callback listener chuẩn bị nhận kết nối.
	protected HandleResult SDK_OnPrepareListen(IntPtr pSender, IntPtr soListen)
		{
			if (this.OnPrepareListen == null)
			{
				return HandleResult.Ignore;
			}
			return this.OnPrepareListen(soListen);
		}

	// Nghiệp vụ: xử lý callback khi listener chấp nhận connection mới.
	// Nghiệp vụ: xử lý callback khi listener chấp nhận client mới.
	protected HandleResult SDK_OnAccept(IntPtr pSender, IntPtr connId, IntPtr pClient)
		{
			if (this.OnAccept == null)
			{
				return HandleResult.Ignore;
			}
			return this.OnAccept(connId, pClient);
		}

	// Nghiệp vụ: xử lý callback hoàn tất gửi dữ liệu native.
	// Nghiệp vụ: xử lý callback hoàn tất gửi dữ liệu socket.
	protected HandleResult SDK_OnSend(IntPtr pSender, IntPtr connId, IntPtr pData, int length)
		{
			if (this.OnSend == null)
			{
				return HandleResult.Ignore;
			}
			byte[] array = new byte[length];
			Marshal.Copy(pData, array, 0, length);
			return this.OnSend(connId, array);
		}

	// Nghiệp vụ: xử lý callback nhận dữ liệu native từ connection.
	// Nghiệp vụ: xử lý callback nhận dữ liệu từ client qua socket.
	protected HandleResult SDK_OnReceive(IntPtr pSender, IntPtr connId, IntPtr pData, int length)
		{
			if (this.OnPointerDataReceive != null)
			{
				return this.OnPointerDataReceive(connId, pData, length);
			}
			if (this.OnReceive == null)
			{
				return HandleResult.Ignore;
			}
			byte[] array = new byte[length];
			Marshal.Copy(pData, array, 0, length);
			return this.OnReceive(connId, array);
		}

	// Nghiệp vụ: xử lý callback đóng connection và mã lỗi socket.
	// Nghiệp vụ: xử lý callback đóng kết nối và ghi nhận lỗi socket.
	protected HandleResult SDK_OnClose(IntPtr pSender, IntPtr connId, SocketOperation enOperation, int errorCode)
		{
			if (this.OnClose == null)
			{
				return HandleResult.Ignore;
			}
			return this.OnClose(connId, enOperation, errorCode);
		}

	// Nghiệp vụ: xử lý callback shutdown của TCP server native.
	// Nghiệp vụ: xử lý callback native khi listener TCP shutdown.
	protected HandleResult SDK_OnShutdown(IntPtr pSender)
		{
			if (this.OnShutdown == null)
			{
				return HandleResult.Ignore;
			}
			return this.OnShutdown();
		}

		// Nghiệp vụ: chuyển cấu trúc generic thành byte để truyền qua socket.
		// Nghiệp vụ: chuyển cấu trúc native thành byte để truyền liên server.
		public byte[] StructureToByte<T>(T structure)
		{
			int num = Marshal.SizeOf(typeof(T));
			byte[] array = new byte[num];
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			try
			{
				Marshal.StructureToPtr((object)structure, intPtr, fDeleteOld: true);
				Marshal.Copy(intPtr, array, 0, num);
				return array;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

	// Nghiệp vụ: tuần tự hóa object thành mảng byte để truyền qua socket.
	// Nghiệp vụ: chuyển object thành mảng byte để truyền qua socket.
	public byte[] ObjectToBytes(object obj)
		{
			using MemoryStream memoryStream = new MemoryStream();
			new BinaryFormatter().Serialize(memoryStream, obj);
			return memoryStream.GetBuffer();
		}
	}
}
