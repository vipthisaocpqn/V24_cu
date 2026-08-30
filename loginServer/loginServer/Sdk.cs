using System;
using System.Runtime.InteropServices;
using System.Text;
using loginServer;

public class Sdk
{
	// Nghiệp vụ: nhận callback khi thư viện native gửi dữ liệu mạng.
	public delegate HandleResult OnSend(IntPtr senderHandle, IntPtr connectionId, IntPtr dataPointer, int dataLength);

	// Nghiệp vụ: nhận callback khi thư viện native nhận dữ liệu mạng.
	public delegate HandleResult OnReceive(IntPtr senderHandle, IntPtr connectionId, IntPtr dataPointer, int dataLength);

	// Nghiệp vụ: nhận callback khi có độ dài dữ liệu chờ đọc từ socket.
	public delegate HandleResult OnPullReceive(IntPtr senderHandle, IntPtr connectionId, int dataLength);

	// Nghiệp vụ: nhận callback khi connection đóng và ghi nhận nguyên nhân.
	public delegate HandleResult OnClose(IntPtr senderHandle, IntPtr connectionId, SocketOperation operation, int errorCode);

	// Nghiệp vụ: nhận callback hoàn tất bắt tay socket.
	public delegate HandleResult OnHandShake(IntPtr senderHandle, IntPtr connectionId);

	// Nghiệp vụ: nhận callback khi listener native shutdown.
	public delegate HandleResult OnShutdown(IntPtr senderHandle);

	// Nghiệp vụ: nhận callback trước khi tạo connection outbound.
	public delegate HandleResult OnPrepareConnect(IntPtr senderHandle, IntPtr connectionId, IntPtr socketHandle);

	// Nghiệp vụ: nhận callback khi connection outbound thành công.
	public delegate HandleResult OnConnect(IntPtr senderHandle, IntPtr connectionId);

	// Nghiệp vụ: nhận callback trước khi listener bắt đầu listen.
	public delegate HandleResult OnPrepareListen(IntPtr senderHandle, IntPtr listenerSocket);

	// Nghiệp vụ: nhận callback khi listener chấp nhận client mới.
	public delegate HandleResult OnAccept(IntPtr senderHandle, IntPtr connectionId, IntPtr clientSocket);

	public const string HPSOCKET_DLL_PATH = "HPSocket4C_U.dll";

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo đối tượng TCP server native cho LoginServer/GS.
	public static extern IntPtr Create_HP_TcpServer(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo đối tượng TCP client native để kết nối server.
	public static extern IntPtr Create_HP_TcpClient(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo đối tượng TCP agent native cho kết nối trung gian.
	public static extern IntPtr Create_HP_TcpAgent(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo TCP pull server native từ listener.
	public static extern IntPtr Create_HP_TcpPullServer(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo TCP pull client native từ listener.
	public static extern IntPtr Create_HP_TcpPullClient(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo TCP pull agent native từ listener.
	public static extern IntPtr Create_HP_TcpPullAgent(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo TCP pack server native từ listener.
	public static extern IntPtr Create_HP_TcpPackServer(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo TCP pack agent native từ listener.
	public static extern IntPtr Create_HP_TcpPackAgent(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo TCP pack client native từ listener.
	public static extern IntPtr Create_HP_TcpPackClient(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo đối tượng UDP server native.
	public static extern IntPtr Create_HP_UdpServer(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo đối tượng UDP client native.
	public static extern IntPtr Create_HP_UdpClient(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng đối tượng TCP server native.
	public static extern void Destroy_HP_TcpServer(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng đối tượng TCP client native.
	public static extern void Destroy_HP_TcpClient(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng đối tượng TCP agent native.
	public static extern void Destroy_HP_TcpAgent(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng TCP pull server native.
	public static extern void Destroy_HP_TcpPullServer(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng TCP pull client native.
	public static extern void Destroy_HP_TcpPullClient(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng TCP pull agent native.
	public static extern void Destroy_HP_TcpPullAgent(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng TCP pack server native.
	public static extern void Destroy_HP_TcpPackServer(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng TCP pack agent native.
	public static extern void Destroy_HP_TcpPackAgent(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng TCP pack client native.
	public static extern void Destroy_HP_TcpPackClient(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng UDP server native.
	public static extern void Destroy_HP_UdpServer(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng UDP client native.
	public static extern void Destroy_HP_UdpClient(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo listener TCP server native.
	public static extern IntPtr Create_HP_TcpServerListener();

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo listener TCP client native.
	public static extern IntPtr Create_HP_TcpClientListener();

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo listener TCP agent native.
	public static extern IntPtr Create_HP_TcpAgentListener();

	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPullServerListener();

	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPullClientListener();

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo listener TCP pull agent native.
	public static extern IntPtr Create_HP_TcpPullAgentListener();

	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPackServerListener();

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo listener TCP pack client native.
	public static extern IntPtr Create_HP_TcpPackClientListener();

	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr Create_HP_TcpPackAgentListener();

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo listener UDP server native.
	public static extern IntPtr Create_HP_UdpServerListener();

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: tạo listener UDP client native.
	public static extern IntPtr Create_HP_UdpClientListener();

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng listener TCP server native.
	public static extern void Destroy_HP_TcpServerListener(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng listener TCP client native.
	public static extern void Destroy_HP_TcpClientListener(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng listener TCP agent native.
	public static extern void Destroy_HP_TcpAgentListener(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng listener TCP pull server native.
	public static extern void Destroy_HP_TcpPullServerListener(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng listener TCP pull client native.
	public static extern void Destroy_HP_TcpPullClientListener(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng listener TCP pull agent native.
	public static extern void Destroy_HP_TcpPullAgentListener(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng listener TCP pack server native.
	public static extern void Destroy_HP_TcpPackServerListener(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng listener TCP pack client native.
	public static extern void Destroy_HP_TcpPackClientListener(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng listener TCP pack agent native.
	public static extern void Destroy_HP_TcpPackAgentListener(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng listener UDP server native.
	public static extern void Destroy_HP_UdpServerListener(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng listener UDP client native.
	public static extern void Destroy_HP_UdpClientListener(IntPtr listenerHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback khi server chuẩn bị listen.
	public static extern void HP_Set_FN_Server_OnPrepareListen(IntPtr listenerHandle, OnPrepareListen callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback khi server chấp nhận kết nối mới.
	public static extern void HP_Set_FN_Server_OnAccept(IntPtr listenerHandle, OnAccept callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback bắt tay server.
	public static extern void HP_Set_FN_Server_OnHandShake(IntPtr listenerHandle, OnHandShake callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback gửi dữ liệu của server.
	public static extern void HP_Set_FN_Server_OnSend(IntPtr listenerHandle, OnSend callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback nhận dữ liệu của server.
	public static extern void HP_Set_FN_Server_OnReceive(IntPtr listenerHandle, OnReceive callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback pull receive của server.
	public static extern void HP_Set_FN_Server_OnPullReceive(IntPtr listenerHandle, OnPullReceive callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback đóng connection của server.
	public static extern void HP_Set_FN_Server_OnClose(IntPtr listenerHandle, OnClose callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback shutdown của server.
	public static extern void HP_Set_FN_Server_OnShutdown(IntPtr listenerHandle, OnShutdown callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback chuẩn bị kết nối của client.
	public static extern void HP_Set_FN_Client_OnPrepareConnect(IntPtr listenerHandle, OnPrepareConnect callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback client kết nối thành công.
	public static extern void HP_Set_FN_Client_OnConnect(IntPtr listenerHandle, OnConnect callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback bắt tay của client.
	public static extern void HP_Set_FN_Client_OnHandShake(IntPtr listenerHandle, OnHandShake callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback gửi dữ liệu của client.
	public static extern void HP_Set_FN_Client_OnSend(IntPtr listenerHandle, OnSend callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback nhận dữ liệu của client.
	public static extern void HP_Set_FN_Client_OnReceive(IntPtr listenerHandle, OnReceive callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback pull receive của client.
	public static extern void HP_Set_FN_Client_OnPullReceive(IntPtr listenerHandle, OnPullReceive callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback đóng connection của client.
	public static extern void HP_Set_FN_Client_OnClose(IntPtr listenerHandle, OnClose callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback chuẩn bị kết nối của agent.
	public static extern void HP_Set_FN_Agent_OnPrepareConnect(IntPtr listenerHandle, OnPrepareConnect callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback agent kết nối thành công.
	public static extern void HP_Set_FN_Agent_OnConnect(IntPtr listenerHandle, OnConnect callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback bắt tay của agent.
	public static extern void HP_Set_FN_Agent_OnHandShake(IntPtr listenerHandle, OnHandShake callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback gửi dữ liệu của agent.
	public static extern void HP_Set_FN_Agent_OnSend(IntPtr listenerHandle, OnSend callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback nhận dữ liệu của agent.
	public static extern void HP_Set_FN_Agent_OnReceive(IntPtr listenerHandle, OnReceive callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback pull receive của agent.
	public static extern void HP_Set_FN_Agent_OnPullReceive(IntPtr listenerHandle, OnPullReceive callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback đóng connection của agent.
	public static extern void HP_Set_FN_Agent_OnClose(IntPtr listenerHandle, OnClose callback);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đăng ký callback shutdown của agent.
	public static extern void HP_Set_FN_Agent_OnShutdown(IntPtr listenerHandle, OnShutdown callback);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	// Nghiệp vụ: khởi động server native trên địa chỉ và cổng được cấu hình.
	public static extern bool HP_Server_Start(IntPtr serverHandle, string bindAddress, ushort port, ushort serverId);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: dừng server native và ngắt vòng listen.
	public static extern bool HP_Server_Stop(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: giải phóng tài nguyên server native sau khi dừng.
	public static extern bool HP_Server_Destroying(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	// Nghiệp vụ: gửi buffer byte tới một kết nối GS qua server native.
	public static extern bool HP_Server_Send(IntPtr serverHandle, IntPtr connectionId, byte[] buffer, int bufferLength);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	// Nghiệp vụ: gửi vùng nhớ native tới một kết nối GS.
	public static extern bool HP_Server_Send(IntPtr serverHandle, IntPtr connectionId, IntPtr bufferPointer, int bufferLength);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	// Nghiệp vụ: gửi một phần buffer byte tới kết nối GS theo offset.
	public static extern bool HP_Server_SendPart(IntPtr serverHandle, IntPtr connectionId, byte[] buffer, int bufferLength, int bufferOffset);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	// Nghiệp vụ: gửi một phần vùng nhớ native tới kết nối GS theo offset.
	public static extern bool HP_Server_SendPart(IntPtr serverHandle, IntPtr connectionId, IntPtr bufferPointer, int bufferLength, int bufferOffset);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	// Nghiệp vụ: gửi tập hợp buffer đã đóng gói tới kết nối GS.
	public static extern bool HP_Server_SendPackets(IntPtr serverHandle, IntPtr connectionId, WSABUF[] buffers, int bufferCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: ngắt kết nối client khỏi server native.
	public static extern bool HP_Server_Disconnect(IntPtr serverHandle, IntPtr connectionId, bool forceDisconnect);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: ngắt các kết nối server đã tồn tại quá thời gian quy định.
	public static extern bool HP_Server_DisconnectLongConnections(IntPtr serverHandle, uint period, bool forceDisconnect);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: ngắt các kết nối server không hoạt động.
	public static extern bool HP_Server_DisconnectSilenceConnections(IntPtr serverHandle, uint period, bool forceDisconnect);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình chính sách gửi dữ liệu của server native.
	public static extern void HP_Server_SetSendPolicy(IntPtr serverHandle, SendPolicy sendPolicy);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc chính sách gửi dữ liệu hiện tại của server native.
	public static extern SendPolicy HP_Server_GetSendPolicy(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: gắn dữ liệu phụ vào một kết nối server.
	public static extern bool HP_Server_SetConnectionExtra(IntPtr serverHandle, IntPtr connectionId, IntPtr extraData);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc dữ liệu phụ đã gắn vào một kết nối server.
	public static extern bool HP_Server_GetConnectionExtra(IntPtr serverHandle, IntPtr connectionId, ref IntPtr extraData);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: kiểm tra server có đang dùng kết nối bảo mật hay không.
	public static extern bool HP_Server_IsSecure(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: kiểm tra server native đã khởi động hay chưa.
	public static extern bool HP_Server_HasStarted(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc trạng thái vòng đời của server native.
	public static extern ServiceState HP_Server_GetState(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy mã lỗi cuối của server native.
	public static extern SocketError HP_Server_GetLastError(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy mô tả lỗi cuối của server native.
	public static extern IntPtr HP_Server_GetLastErrorDesc(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy độ dài dữ liệu đang chờ trên một kết nối server.
	public static extern bool HP_Server_GetPendingDataLength(IntPtr serverHandle, IntPtr connectionId, ref int pendingLength);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đếm số kết nối hiện tại của server native.
	public static extern uint HP_Server_GetConnectionCount(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy danh sách định danh các kết nối server hiện tại.
	public static extern bool HP_Server_GetAllConnectionIDs(IntPtr serverHandle, IntPtr[] connectionIds, ref uint connectionCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy thời gian kết nối của một connection server.
	public static extern bool HP_Server_GetConnectPeriod(IntPtr serverHandle, IntPtr connectionId, ref uint connectionPeriod);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy thời gian không hoạt động của một connection server.
	public static extern bool HP_Server_GetSilencePeriod(IntPtr serverHandle, IntPtr connectionId, ref uint silencePeriod);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc địa chỉ và cổng listener của server native.
	public static extern bool HP_Server_GetListenAddress(IntPtr serverHandle, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder address, ref int addressLength, ref ushort port);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc địa chỉ local của một connection server.
	public static extern bool HP_Server_GetLocalAddress(IntPtr serverHandle, IntPtr connectionId, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder address, ref int addressLength, ref ushort port);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc địa chỉ remote của một connection server.
	public static extern bool HP_Server_GetRemoteAddress(IntPtr serverHandle, IntPtr connectionId, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder address, ref int addressLength, ref ushort port);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình thời gian khóa object socket rảnh của server.
	public static extern void HP_Server_SetFreeSocketObjLockTime(IntPtr serverHandle, uint freeSocketLockTime);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình pool object socket rảnh của server.
	public static extern void HP_Server_SetFreeSocketObjPool(IntPtr serverHandle, uint freeSocketPoolSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình pool object buffer rảnh của server.
	public static extern void HP_Server_SetFreeBufferObjPool(IntPtr serverHandle, uint freeBufferPoolSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình số object socket rảnh được giữ lại.
	public static extern void HP_Server_SetFreeSocketObjHold(IntPtr serverHandle, uint freeSocketHoldCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình số object buffer rảnh được giữ lại.
	public static extern void HP_Server_SetFreeBufferObjHold(IntPtr serverHandle, uint freeBufferHoldCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình giới hạn kết nối tối đa của server.
	public static extern void HP_Server_SetMaxConnectionCount(IntPtr serverHandle, uint maxConnectionCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình số worker thread của server.
	public static extern void HP_Server_SetWorkerThreadCount(IntPtr serverHandle, uint workerThreadCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: bật hoặc tắt đánh dấu kết nối im lặng của server.
	public static extern void HP_Server_SetMarkSilence(IntPtr serverHandle, bool markSilence);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc thời gian khóa object socket rảnh.
	public static extern uint HP_Server_GetFreeSocketObjLockTime(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc kích thước pool object socket rảnh.
	public static extern uint HP_Server_GetFreeSocketObjPool(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc kích thước pool object buffer rảnh.
	public static extern uint HP_Server_GetFreeBufferObjPool(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc số object socket rảnh được giữ lại.
	public static extern uint HP_Server_GetFreeSocketObjHold(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc số object buffer rảnh được giữ lại.
	public static extern uint HP_Server_GetFreeBufferObjHold(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc giới hạn kết nối tối đa của server.
	public static extern uint HP_Server_GetMaxConnectionCount(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc số worker thread của server.
	public static extern uint HP_Server_GetWorkerThreadCount(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc trạng thái đánh dấu kết nối im lặng.
	public static extern bool HP_Server_IsMarkSilence(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	// Nghiệp vụ: gửi file nhỏ qua TCP server native tới một connection.
	public static extern bool HP_TcpServer_SendSmallFile(IntPtr serverHandle, IntPtr connectionId, string fileName, ref WSABUF headerBuffer, ref WSABUF tailBuffer);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình số socket chấp nhận đồng thời của TCP server.
	public static extern void HP_TcpServer_SetAcceptSocketCount(IntPtr serverHandle, uint acceptSocketCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình kích thước buffer socket TCP server.
	public static extern void HP_TcpServer_SetSocketBufferSize(IntPtr serverHandle, uint socketBufferSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình độ dài hàng đợi listen của TCP server.
	public static extern void HP_TcpServer_SetSocketListenQueue(IntPtr serverHandle, uint socketListenQueue);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình thời gian keep-alive TCP server.
	public static extern void HP_TcpServer_SetKeepAliveTime(IntPtr serverHandle, uint keepAliveTime);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình chu kỳ keep-alive TCP server.
	public static extern void HP_TcpServer_SetKeepAliveInterval(IntPtr serverHandle, uint keepAliveInterval);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc số socket chấp nhận của TCP server.
	public static extern uint HP_TcpServer_GetAcceptSocketCount(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc kích thước buffer socket TCP server.
	public static extern uint HP_TcpServer_GetSocketBufferSize(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc độ dài hàng đợi listen TCP server.
	public static extern uint HP_TcpServer_GetSocketListenQueue(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cung cấp thời gian keep-alive đang áp dụng cho TCP server.
	public static extern uint HP_TcpServer_GetKeepAliveTime(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cung cấp chu kỳ keep-alive đang áp dụng cho TCP server.
	public static extern uint HP_TcpServer_GetKeepAliveInterval(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình kích thước datagram tối đa của UDP server.
	public static extern void HP_UdpServer_SetMaxDatagramSize(IntPtr serverHandle, uint maxDatagramSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cung cấp kích thước datagram tối đa cho bộ điều phối UDP server.
	public static extern uint HP_UdpServer_GetMaxDatagramSize(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình số lần post receive của UDP server.
	public static extern void HP_UdpServer_SetPostReceiveCount(IntPtr serverHandle, uint postReceiveCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cung cấp số lượt post receive đang cấu hình cho UDP server.
	public static extern uint HP_UdpServer_GetPostReceiveCount(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình số lần phát hiện lỗi datagram UDP server.
	public static extern void HP_UdpServer_SetDetectAttempts(IntPtr serverHandle, uint detectAttempts);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình chu kỳ phát hiện lỗi datagram UDP server.
	public static extern void HP_UdpServer_SetDetectInterval(IntPtr serverHandle, uint detectInterval);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc số lần phát hiện lỗi datagram UDP server.
	public static extern uint HP_UdpServer_GetDetectAttempts(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc chu kỳ phát hiện lỗi datagram UDP server.
	public static extern uint HP_UdpServer_GetDetectInterval(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	// Nghiệp vụ: khởi động client native và kết nối tới server đích.
	public static extern bool HP_Client_Start(IntPtr clientHandle, string remoteAddress, ushort port, bool asyncConnect);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	// Nghiệp vụ: khởi động client native với địa chỉ bind cục bộ.
	public static extern bool HP_Client_StartWithBindAddress(IntPtr clientHandle, string remoteAddress, ushort port, bool asyncConnect, string bindAddress);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: dừng client native và kết thúc kết nối hiện tại.
	public static extern bool HP_Client_Stop(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	// Nghiệp vụ: gửi buffer byte từ client native tới GS/LoginServer.
	public static extern bool HP_Client_Send(IntPtr clientHandle, byte[] buffer, int bufferLength);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	// Nghiệp vụ: gửi vùng nhớ native từ client tới GS/LoginServer.
	public static extern bool HP_Client_Send(IntPtr clientHandle, IntPtr bufferPointer, int bufferLength);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	// Nghiệp vụ: gửi một phần buffer client theo offset.
	public static extern bool HP_Client_SendPart(IntPtr clientHandle, byte[] buffer, int bufferLength, int bufferOffset);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	// Nghiệp vụ: gửi một phần vùng nhớ client theo offset.
	public static extern bool HP_Client_SendPart(IntPtr clientHandle, IntPtr bufferPointer, int bufferLength, int bufferOffset);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	// Nghiệp vụ: gửi tập hợp buffer từ client native.
	public static extern bool HP_Client_SendPackets(IntPtr clientHandle, WSABUF[] buffers, int bufferCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: gắn dữ liệu phụ vào client native.
	public static extern void HP_Client_SetExtra(IntPtr clientHandle, IntPtr extraData);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc dữ liệu phụ của client native.
	public static extern IntPtr HP_Client_GetExtra(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: kiểm tra client native có kết nối bảo mật hay không.
	public static extern bool HP_Client_IsSecure(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: kiểm tra client native đã khởi động hay chưa.
	public static extern bool HP_Client_HasStarted(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc trạng thái vòng đời của client native.
	public static extern ServiceState HP_Client_GetState(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy mã lỗi cuối của client native.
	public static extern SocketError HP_Client_GetLastError(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy mô tả lỗi cuối của client native.
	public static extern IntPtr HP_Client_GetLastErrorDesc(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy định danh connection của client native.
	public static extern IntPtr HP_Client_GetConnectionID(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc địa chỉ local và cổng của client native.
	public static extern bool HP_Client_GetLocalAddress(IntPtr clientHandle, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder address, ref int addressLength, ref ushort port);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc host remote và cổng đích của client native.
	public static extern bool HP_Client_GetRemoteHost(IntPtr clientHandle, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder host, ref int hostLength, ref ushort port);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy độ dài dữ liệu đang chờ trên client native.
	public static extern bool HP_Client_GetPendingDataLength(IntPtr clientHandle, ref int pendingLength);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình dung lượng pool buffer rảnh của client.
	public static extern void HP_Client_SetFreeBufferPoolSize(IntPtr clientHandle, uint freeBufferPoolSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình số buffer rảnh được giữ lại của client.
	public static extern void HP_Client_SetFreeBufferPoolHold(IntPtr clientHandle, uint freeBufferPoolHold);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc dung lượng pool buffer rảnh của client.
	public static extern uint HP_Client_GetFreeBufferPoolSize(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc số buffer rảnh được giữ lại của client.
	public static extern uint HP_Client_GetFreeBufferPoolHold(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	// Nghiệp vụ: gửi file nhỏ qua TCP client native.
	public static extern bool HP_TcpClient_SendSmallFile(IntPtr clientHandle, string fileName, ref WSABUF headerBuffer, ref WSABUF tailBuffer);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình kích thước buffer socket TCP client.
	public static extern void HP_TcpClient_SetSocketBufferSize(IntPtr clientHandle, uint socketBufferSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình thời gian keep-alive TCP client.
	public static extern void HP_TcpClient_SetKeepAliveTime(IntPtr clientHandle, uint keepAliveTime);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình chu kỳ keep-alive TCP client.
	public static extern void HP_TcpClient_SetKeepAliveInterval(IntPtr clientHandle, uint keepAliveInterval);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc kích thước buffer socket TCP client.
	public static extern uint HP_TcpClient_GetSocketBufferSize(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc thời gian keep-alive TCP client.
	public static extern uint HP_TcpClient_GetKeepAliveTime(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc chu kỳ keep-alive TCP client.
	public static extern uint HP_TcpClient_GetKeepAliveInterval(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình kích thước datagram tối đa của UDP client.
	public static extern void HP_UdpClient_SetMaxDatagramSize(IntPtr clientHandle, uint maxDatagramSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc kích thước datagram tối đa của UDP client.
	public static extern uint HP_UdpClient_GetMaxDatagramSize(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình số lần phát hiện lỗi của UDP client.
	public static extern void HP_UdpClient_SetDetectAttempts(IntPtr clientHandle, uint detectAttempts);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình chu kỳ phát hiện lỗi của UDP client.
	public static extern void HP_UdpClient_SetDetectInterval(IntPtr clientHandle, uint detectInterval);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc số lần phát hiện lỗi của UDP client.
	public static extern uint HP_UdpClient_GetDetectAttempts(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc chu kỳ phát hiện lỗi của UDP client.
	public static extern uint HP_UdpClient_GetDetectInterval(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	// Nghiệp vụ: khởi động agent native và lắng nghe địa chỉ bind.
	public static extern bool HP_Agent_Start(IntPtr agentHandle, string bindAddress, bool asyncConnect);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: dừng agent native và giải phóng hoạt động kết nối.
	public static extern bool HP_Agent_Stop(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	// Nghiệp vụ: tạo kết nối agent tới server đích và trả về connection handle.
	public static extern bool HP_Agent_Connect(IntPtr agentHandle, string bindAddress, ushort port, ref IntPtr connectionId);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	// Nghiệp vụ: gửi buffer byte qua agent native tới kết nối server.
	public static extern bool HP_Agent_Send(IntPtr agentHandle, IntPtr connectionId, byte[] buffer, int bufferLength);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	// Nghiệp vụ: gửi vùng nhớ native qua agent tới kết nối server.
	public static extern bool HP_Agent_Send(IntPtr agentHandle, IntPtr connectionId, IntPtr bufferPointer, int bufferLength);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	// Nghiệp vụ: gửi một phần buffer agent theo offset.
	public static extern bool HP_Agent_SendPart(IntPtr agentHandle, IntPtr connectionId, byte[] buffer, int bufferLength, int bufferOffset);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	// Nghiệp vụ: gửi một phần vùng nhớ agent theo offset.
	public static extern bool HP_Agent_SendPart(IntPtr agentHandle, IntPtr connectionId, IntPtr bufferPointer, int bufferLength, int bufferOffset);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	// Nghiệp vụ: gửi tập hợp buffer agent tới kết nối server.
	public static extern bool HP_Agent_SendPackets(IntPtr agentHandle, IntPtr connectionId, WSABUF[] buffers, int bufferCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: ngắt một kết nối đang được agent quản lý.
	public static extern bool HP_Agent_Disconnect(IntPtr agentHandle, IntPtr connectionId, bool forceDisconnect);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: ngắt các kết nối agent tồn tại quá thời gian quy định.
	public static extern bool HP_Agent_DisconnectLongConnections(IntPtr agentHandle, uint period, bool forceDisconnect);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: ngắt các kết nối agent không hoạt động.
	public static extern bool HP_Agent_DisconnectSilenceConnections(IntPtr agentHandle, uint period, bool forceDisconnect);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	// Nghiệp vụ: gửi file nhỏ qua TCP agent native.
	public static extern bool HP_TcpAgent_SendSmallFile(IntPtr agentHandle, IntPtr connectionId, string fileName, ref WSABUF headerBuffer, ref WSABUF tailBuffer);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình chính sách gửi dữ liệu của agent.
	public static extern void HP_Agent_SetSendPolicy(IntPtr agentHandle, SendPolicy sendPolicy);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc chính sách gửi dữ liệu của agent.
	public static extern SendPolicy HP_Agent_GetSendPolicy(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: gắn dữ liệu phụ vào kết nối agent.
	public static extern bool HP_Agent_SetConnectionExtra(IntPtr agentHandle, IntPtr connectionId, IntPtr extraData);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc dữ liệu phụ của kết nối agent.
	public static extern bool HP_Agent_GetConnectionExtra(IntPtr agentHandle, IntPtr connectionId, ref IntPtr extraData);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: kiểm tra agent có kết nối bảo mật hay không.
	public static extern bool HP_Agent_IsSecure(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: kiểm tra agent native đã khởi động hay chưa.
	public static extern bool HP_Agent_HasStarted(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc trạng thái vòng đời của agent native.
	public static extern ServiceState HP_Agent_GetState(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đếm số kết nối agent hiện tại.
	public static extern uint HP_Agent_GetConnectionCount(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy danh sách định danh kết nối agent.
	public static extern bool HP_Agent_GetAllConnectionIDs(IntPtr agentHandle, IntPtr[] connectionIds, ref uint connectionCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy thời gian tồn tại của một kết nối agent.
	public static extern bool HP_Agent_GetConnectPeriod(IntPtr agentHandle, IntPtr connectionId, ref uint connectionPeriod);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy thời gian không hoạt động của một kết nối agent.
	public static extern bool HP_Agent_GetSilencePeriod(IntPtr agentHandle, IntPtr connectionId, ref uint silencePeriod);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc địa chỉ local và cổng của kết nối agent.
	public static extern bool HP_Agent_GetLocalAddress(IntPtr agentHandle, IntPtr connectionId, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder address, ref int addressLength, ref ushort port);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc địa chỉ remote và cổng của kết nối agent.
	public static extern bool HP_Agent_GetRemoteAddress(IntPtr agentHandle, IntPtr connectionId, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder address, ref int addressLength, ref ushort port);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc host remote và cổng đích của kết nối agent.
	public static extern bool HP_Agent_GetRemoteHost(IntPtr agentHandle, IntPtr connectionId, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder host, ref int hostLength, ref ushort port);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy mã lỗi cuối của agent native.
	public static extern SocketError HP_Agent_GetLastError(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy mô tả lỗi cuối của agent native.
	public static extern IntPtr HP_Agent_GetLastErrorDesc(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy độ dài dữ liệu đang chờ trên kết nối agent.
	public static extern bool HP_Agent_GetPendingDataLength(IntPtr agentHandle, IntPtr connectionId, ref int pendingLength);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình thời gian khóa socket object rảnh của agent.
	public static extern void HP_Agent_SetFreeSocketObjLockTime(IntPtr agentHandle, uint freeSocketLockTime);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình pool socket object rảnh của agent.
	public static extern void HP_Agent_SetFreeSocketObjPool(IntPtr agentHandle, uint freeSocketPoolSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình pool buffer object rảnh của agent.
	public static extern void HP_Agent_SetFreeBufferObjPool(IntPtr agentHandle, uint freeBufferPoolSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình số socket object rảnh được giữ lại của agent.
	public static extern void HP_Agent_SetFreeSocketObjHold(IntPtr agentHandle, uint freeSocketHoldCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình số buffer object rảnh được giữ lại của agent.
	public static extern void HP_Agent_SetFreeBufferObjHold(IntPtr agentHandle, uint freeBufferHoldCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình giới hạn kết nối tối đa của agent.
	public static extern void HP_Agent_SetMaxConnectionCount(IntPtr agentHandle, uint maxConnectionCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình số worker thread của agent.
	public static extern void HP_Agent_SetWorkerThreadCount(IntPtr agentHandle, uint workerThreadCount);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: bật hoặc tắt đánh dấu kết nối im lặng của agent.
	public static extern void HP_Agent_SetMarkSilence(IntPtr agentHandle, bool markSilence);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc thời gian khóa socket object rảnh của agent.
	public static extern uint HP_Agent_GetFreeSocketObjLockTime(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc kích thước pool socket object rảnh của agent.
	public static extern uint HP_Agent_GetFreeSocketObjPool(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc kích thước pool buffer object rảnh của agent.
	public static extern uint HP_Agent_GetFreeBufferObjPool(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc số socket object rảnh được giữ lại của agent.
	public static extern uint HP_Agent_GetFreeSocketObjHold(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc số buffer object rảnh được giữ lại của agent.
	public static extern uint HP_Agent_GetFreeBufferObjHold(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc giới hạn kết nối tối đa của agent.
	public static extern uint HP_Agent_GetMaxConnectionCount(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc số worker thread của agent.
	public static extern uint HP_Agent_GetWorkerThreadCount(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc trạng thái đánh dấu connection im lặng của agent.
	public static extern bool HP_Agent_IsMarkSilence(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: bật hoặc tắt tùy chọn tái sử dụng địa chỉ TCP agent.
	public static extern void HP_TcpAgent_SetReuseAddress(IntPtr agentHandle, bool reuseAddress);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc trạng thái tái sử dụng địa chỉ TCP agent.
	public static extern bool HP_TcpAgent_IsReuseAddress(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình kích thước buffer socket TCP agent.
	public static extern void HP_TcpAgent_SetSocketBufferSize(IntPtr agentHandle, uint socketBufferSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình thời gian keep-alive TCP agent.
	public static extern void HP_TcpAgent_SetKeepAliveTime(IntPtr agentHandle, uint keepAliveTime);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình chu kỳ keep-alive TCP agent.
	public static extern void HP_TcpAgent_SetKeepAliveInterval(IntPtr agentHandle, uint keepAliveInterval);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc kích thước buffer socket TCP agent.
	public static extern uint HP_TcpAgent_GetSocketBufferSize(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc thời gian keep-alive TCP agent.
	public static extern uint HP_TcpAgent_GetKeepAliveTime(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc chu kỳ keep-alive TCP agent.
	public static extern uint HP_TcpAgent_GetKeepAliveInterval(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy dữ liệu đang chờ từ TCP pull server theo buffer đích.
	public static extern FetchResult HP_TcpPullServer_Fetch(IntPtr serverHandle, IntPtr connectionId, IntPtr bufferPointer, int bufferLength);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: xem trước dữ liệu từ TCP pull server mà chưa tiêu thụ buffer.
	public static extern FetchResult HP_TcpPullServer_Peek(IntPtr serverHandle, IntPtr connectionId, IntPtr bufferPointer, int bufferLength);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy dữ liệu đang chờ từ TCP pull client.
	public static extern FetchResult HP_TcpPullClient_Fetch(IntPtr clientHandle, IntPtr bufferPointer, int bufferLength);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: xem trước dữ liệu chờ đọc từ TCP pull client.
	public static extern FetchResult HP_TcpPullClient_Peek(IntPtr clientHandle, IntPtr bufferPointer, int bufferLength);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: lấy dữ liệu đang chờ từ TCP pull agent.
	public static extern FetchResult HP_TcpPullAgent_Fetch(IntPtr agentHandle, IntPtr connectionId, IntPtr bufferPointer, int bufferLength);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: xem trước dữ liệu chờ đọc từ TCP pull agent.
	public static extern FetchResult HP_TcpPullAgent_Peek(IntPtr agentHandle, IntPtr connectionId, IntPtr bufferPointer, int bufferLength);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình kích thước packet tối đa của TCP pack server.
	public static extern void HP_TcpPackServer_SetMaxPackSize(IntPtr serverHandle, uint maxPacketSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình cờ header packet của TCP pack server.
	public static extern void HP_TcpPackServer_SetPackHeaderFlag(IntPtr serverHandle, ushort packetHeaderFlag);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc kích thước packet tối đa của TCP pack server.
	public static extern uint HP_TcpPackServer_GetMaxPackSize(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc cờ header packet của TCP pack server.
	public static extern ushort HP_TcpPackServer_GetPackHeaderFlag(IntPtr serverHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình kích thước packet tối đa của TCP pack agent.
	public static extern void HP_TcpPackAgent_SetMaxPackSize(IntPtr agentHandle, uint maxPacketSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình cờ header packet của TCP pack agent.
	public static extern void HP_TcpPackAgent_SetPackHeaderFlag(IntPtr agentHandle, ushort packetHeaderFlag);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc kích thước packet tối đa của TCP pack agent.
	public static extern uint HP_TcpPackAgent_GetMaxPackSize(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc cờ header packet của TCP pack agent.
	public static extern ushort HP_TcpPackAgent_GetPackHeaderFlag(IntPtr agentHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình kích thước packet tối đa của TCP pack client.
	public static extern void HP_TcpPackClient_SetMaxPackSize(IntPtr clientHandle, uint maxPacketSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình cờ header packet của TCP pack client.
	public static extern void HP_TcpPackClient_SetPackHeaderFlag(IntPtr clientHandle, ushort packetHeaderFlag);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc kích thước packet tối đa của TCP pack client.
	public static extern uint HP_TcpPackClient_GetMaxPackSize(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc cờ header packet của TCP pack client.
	public static extern ushort HP_TcpPackClient_GetPackHeaderFlag(IntPtr clientHandle);

	[DllImport("HPSocket4C_U.dll")]
	public static extern uint HP_GetHPSocketVersion();

	public static string GetHPSocketVersion()
	{
		uint num = HP_GetHPSocketVersion();
		return $"{num >> 24}.{num << 8 >> 24}.{num << 16 >> 24}_{num << 24 >> 24}";
	}

	[DllImport("HPSocket4C_U.dll")]
	public static extern IntPtr HP_GetSocketErrorDesc(SocketError enCode);

	public static int SYS_GetLastError()
	{
		return Marshal.GetLastWin32Error();
	}

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern int SYS_WSAGetLastError();

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern int SYS_SetSocketOption(IntPtr sock, int level, int name, IntPtr val, int len);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern int SYS_GetSocketOption(IntPtr sock, int level, int name, IntPtr val, ref int len);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	public static extern int SYS_IoctlSocket(IntPtr sock, long cmd, IntPtr arg);

	[DllImport("HPSocket4C_U.dll", SetLastError = true)]
	// Nghiệp vụ: thực hiện ioctl native để cấu hình socket Windows.
	public static extern int SYS_WSAIoctl(IntPtr socketHandle, uint ioControlCode, IntPtr inputBuffer, uint inputLength, IntPtr outputBuffer, uint outputLength, uint bytesReturned);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: bật hoặc tắt TCP no-delay cho socket.
	public static extern int SYS_SSO_NoDelay(IntPtr socketHandle, bool noDelay);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình không giữ socket khi đóng.
	public static extern int SYS_SSO_DontLinger(IntPtr socketHandle, bool disableLinger);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình thời gian linger khi đóng socket.
	public static extern int SYS_SSO_Linger(IntPtr socketHandle, ushort lingerEnabled, ushort lingerSeconds);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình kích thước buffer nhận socket.
	public static extern int SYS_SSO_RecvBuffSize(IntPtr socketHandle, int bufferSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: cấu hình kích thước buffer gửi socket.
	public static extern int SYS_SSO_SendBuffSize(IntPtr socketHandle, int bufferSize);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: bật hoặc tắt tái sử dụng địa chỉ socket.
	public static extern int SYS_SSO_ReuseAddress(IntPtr socketHandle, bool reuseAddress);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc địa chỉ local và cổng của socket.
	public static extern bool SYS_GetSocketLocalAddress(IntPtr socketHandle, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder address, ref int addressLength, ref ushort port);

	[DllImport("HPSocket4C_U.dll")]
	// Nghiệp vụ: đọc địa chỉ remote và cổng của socket server.
	public static extern bool HP_Server_GetRemoteAddress(IntPtr socketHandle, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder address, ref int addressLength, ref ushort port);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	// Nghiệp vụ: chuyển địa chỉ IPv4 dạng chuỗi sang giá trị native.
	public static extern uint SYS_GetIPv4InAddr(string address);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	public static extern bool SYS_IsIPAddress(string lpszAddress);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	public static extern bool SYS_GetIPAddress(string lpszHost, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder lpszIP, ref int piIPLenth);

	[DllImport("HPSocket4C_U.dll", CharSet = CharSet.Unicode)]
	public static extern bool SYS_GetOptimalIPByHostName(string lpszHost, ref uint pulAddr);

	[DllImport("HPSocket4C_U.dll")]
	public static extern ulong SYS_NToH64(ulong value);

	[DllImport("HPSocket4C_U.dll")]
	public static extern ulong SYS_HToN64(ulong value);
}
