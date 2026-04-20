namespace Server
{
    partial class ServerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblPort = new Label();
            txtPort = new TextBox();
            btnStart = new Button();
            rtbChat = new RichTextBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblPort
            // 
            lblPort.Location = new Point(12, 15);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(35, 20);
            lblPort.TabIndex = 0;
            lblPort.Text = "Port:";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(53, 12);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(80, 27);
            txtPort.TabIndex = 1;
            txtPort.Text = "1308";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(145, 11);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(100, 25);
            btnStart.TabIndex = 2;
            btnStart.Text = "Start Server";
            btnStart.Click += btnStart_Click;
            // 
            // rtbChat
            // 
            rtbChat.BackColor = Color.White;
            rtbChat.Font = new Font("Segoe UI", 10F);
            rtbChat.Location = new Point(12, 45);
            rtbChat.Name = "rtbChat";
            rtbChat.ReadOnly = true;
            rtbChat.Size = new Size(560, 330);
            rtbChat.TabIndex = 4;
            rtbChat.Text = "";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(12, 385);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(470, 27);
            txtMessage.TabIndex = 5;
            txtMessage.KeyDown += txtMessage_KeyDown;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(490, 384);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(82, 25);
            btnSend.TabIndex = 6;
            btnSend.Text = "Send";
            btnSend.Click += btnSend_Click;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(255, 15);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(300, 20);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Trạng thái: Chưa khởi động";
            // 
            // ServerForm
            // 
            ClientSize = new Size(584, 421);
            Controls.Add(lblPort);
            Controls.Add(txtPort);
            Controls.Add(btnStart);
            Controls.Add(lblStatus);
            Controls.Add(rtbChat);
            Controls.Add(txtMessage);
            Controls.Add(btnSend);
            Text = "TCP Chat - Server";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblPort;
        private TextBox txtPort;
        private Button btnStart;
        private RichTextBox rtbChat;
        private TextBox txtMessage;
        private Button btnSend;
        private Label lblStatus;
    }
}
