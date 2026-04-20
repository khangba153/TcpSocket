using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Client
{
    public partial class ClientForm : Form
    {
        // Socket kết nối tới server
        private Socket? socket;
        // Thread nhận tin nhắn
        private Thread? receiveThread;
        // Trạng thái kết nối
        private bool isConnected = false;

        public ClientForm()
        {
            InitializeComponent();
        }

        // Nút Connect
        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (isConnected)
            {
                MessageBox.Show("Đã kết nối rồi!", "Thông báo");
                return;
            }

            try
            {
                string serverIp = txtServerIP.Text.Trim();
                int port = int.Parse(txtPort.Text);

                // Tạo socket và kết nối tới server
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                var endPoint = new IPEndPoint(IPAddress.Parse(serverIp), port);
                socket.Connect(endPoint);

                isConnected = true;
                btnConnect.Enabled = false;
                lblStatus.Text = "Trạng thái: Đã kết nối tới server";
                AppendChat("[Client] Kết nối thành công tới " + endPoint);

                // Bắt đầu nhận tin nhắn từ server
                receiveThread = new Thread(ReceiveMessages);
                receiveThread.IsBackground = true;
                receiveThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi");
            }
        }

        // Nhận tin nhắn liên tục từ server (chạy trên thread riêng)
        private void ReceiveMessages()
        {
            var buffer = new byte[1024];
            while (isConnected && socket != null && socket.Connected)
            {
                try
                {
                    int length = socket.Receive(buffer);
                    if (length == 0)
                    {
                        this.Invoke(() =>
                        {
                            AppendChat("[Client] Server đã ngắt kết nối.");
                            lblStatus.Text = "Trạng thái: Server đã ngắt kết nối";
                            isConnected = false;
                            btnConnect.Enabled = true;
                        });
                        break;
                    }

                    string message = Encoding.UTF8.GetString(buffer, 0, length);
                    string time = DateTime.Now.ToString("HH:mm:ss");
                    this.Invoke(() =>
                    {
                        AppendChat($"[{time}] Server: {message}");
                    });
                }
                catch (Exception)
                {
                    this.Invoke(() =>
                    {
                        AppendChat("[Client] Mất kết nối với server.");
                        lblStatus.Text = "Trạng thái: Mất kết nối";
                        isConnected = false;
                        btnConnect.Enabled = true;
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
                e.SuppressKeyPress = true;
                SendMessage();
            }
        }

        // Gửi tin nhắn tới server
        private void SendMessage()
        {
            if (!isConnected || socket == null)
            {
                MessageBox.Show("Chưa kết nối tới server!", "Thông báo");
                return;
            }

            string message = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(message)) return;

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(message);
                socket.Send(data);

                string time = DateTime.Now.ToString("HH:mm:ss");
                AppendChat($"[{time}] Client: {message}");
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
            isConnected = false;
            try { socket?.Close(); } catch { }
            base.OnFormClosing(e);
        }
    }
}
