using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Server
{
    public partial class ServerForm : Form
    {
        // Socket lắng nghe kết nối
        private Socket? listener;
        // Socket giao tiếp với client
        private Socket? clientSocket;
        // Thread chờ kết nối và nhận tin nhắn
        private Thread? listenThread;
        private Thread? receiveThread;
        // Trạng thái server
        private bool isRunning = false;

        public ServerForm()
        {
            InitializeComponent();
        }

        // Nút Start Server
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                MessageBox.Show("Server đang chạy rồi!", "Thông báo");
                return;
            }

            try
            {
                int port = int.Parse(txtPort.Text);

                // Tạo socket listener
                listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                var endPoint = new IPEndPoint(IPAddress.Any, port);
                listener.Bind(endPoint);
                listener.Listen(10);

                isRunning = true;
                lblStatus.Text = "Trạng thái: Đang chờ kết nối...";
                btnStart.Enabled = false;
                AppendChat("[Server] Đã khởi động trên cổng " + port);

                // Chạy thread chờ client kết nối (không block UI)
                listenThread = new Thread(WaitForClient);
                listenThread.IsBackground = true;
                listenThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi động server: " + ex.Message, "Lỗi");
            }
        }

        // Chờ client kết nối (chạy trên thread riêng)
        private void WaitForClient()
        {
            try
            {
                clientSocket = listener!.Accept();
                // Cập nhật giao diện từ thread khác phải dùng Invoke
                this.Invoke(() =>
                {
                    lblStatus.Text = "Trạng thái: Client đã kết nối - " + clientSocket.RemoteEndPoint;
                    AppendChat("[Server] Client kết nối từ " + clientSocket.RemoteEndPoint);
                });

                // Bắt đầu nhận tin nhắn từ client
                receiveThread = new Thread(ReceiveMessages);
                receiveThread.IsBackground = true;
                receiveThread.Start();
            }
            catch (Exception)
            {
                // Server đã đóng
            }
        }

        // Nhận tin nhắn liên tục từ client (chạy trên thread riêng)
        private void ReceiveMessages()
        {
            var buffer = new byte[1024];
            while (isRunning && clientSocket != null && clientSocket.Connected)
            {
                try
                {
                    int length = clientSocket.Receive(buffer);
                    if (length == 0)
                    {
                        // Client đã ngắt kết nối
                        this.Invoke(() =>
                        {
                            AppendChat("[Server] Client đã ngắt kết nối.");
                            lblStatus.Text = "Trạng thái: Client đã ngắt kết nối";
                        });
                        break;
                    }

                    string message = Encoding.UTF8.GetString(buffer, 0, length);
                    string time = DateTime.Now.ToString("HH:mm:ss");
                    this.Invoke(() =>
                    {
                        AppendChat($"[{time}] Client: {message}");
                    });
                }
                catch (Exception)
                {
                    this.Invoke(() =>
                    {
                        AppendChat("[Server] Mất kết nối với client.");
                        lblStatus.Text = "Trạng thái: Mất kết nối";
                    });
                    break;
                }
            }
        }

        // Nút Send
        private void btnSend_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        // Nhấn Enter trong ô tin nhắn để gửi
        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // không phát tiếng "ding"
                SendMessage();
            }
        }

        // Gửi tin nhắn tới client
        private void SendMessage()
        {
            if (clientSocket == null || !clientSocket.Connected)
            {
                MessageBox.Show("Chưa có client kết nối!", "Thông báo");
                return;
            }

            string message = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(message)) return;

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(message);
                clientSocket.Send(data);

                string time = DateTime.Now.ToString("HH:mm:ss");
                AppendChat($"[{time}] Server: {message}");
                txtMessage.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi tin nhắn: " + ex.Message, "Lỗi");
            }
        }

        // Hiển thị tin nhắn lên khung chat và tự cuộn xuống
        private void AppendChat(string text)
        {
            rtbChat.AppendText(text + Environment.NewLine);
            rtbChat.SelectionStart = rtbChat.Text.Length;
            rtbChat.ScrollToCaret();
        }

        // Đóng socket khi thoát form
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isRunning = false;
            try { clientSocket?.Close(); } catch { }
            try { listener?.Close(); } catch { }
            base.OnFormClosing(e);
        }
    }
}
