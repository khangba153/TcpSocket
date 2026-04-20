namespace Client
{
    partial class ClientForm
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
            this.lblServerIP = new Label();
            this.txtServerIP = new TextBox();
            this.lblPort = new Label();
            this.txtPort = new TextBox();
            this.btnConnect = new Button();
            this.rtbChat = new RichTextBox();
            this.txtMessage = new TextBox();
            this.btnSend = new Button();
            this.lblStatus = new Label();
            this.SuspendLayout();

            // lblServerIP
            this.lblServerIP.Location = new System.Drawing.Point(12, 15);
            this.lblServerIP.Size = new System.Drawing.Size(22, 20);
            this.lblServerIP.Text = "IP:";

            // txtServerIP
            this.txtServerIP.Location = new System.Drawing.Point(36, 12);
            this.txtServerIP.Size = new System.Drawing.Size(110, 23);
            this.txtServerIP.Text = "127.0.0.1";

            // lblPort
            this.lblPort.Location = new System.Drawing.Point(155, 15);
            this.lblPort.Size = new System.Drawing.Size(35, 20);
            this.lblPort.Text = "Port:";

            // txtPort
            this.txtPort.Location = new System.Drawing.Point(192, 12);
            this.txtPort.Size = new System.Drawing.Size(60, 23);
            this.txtPort.Text = "1308";

            // btnConnect
            this.btnConnect.Location = new System.Drawing.Point(262, 11);
            this.btnConnect.Size = new System.Drawing.Size(80, 25);
            this.btnConnect.Text = "Connect";
            this.btnConnect.Click += new EventHandler(this.btnConnect_Click);

            // lblStatus
            this.lblStatus.Location = new System.Drawing.Point(350, 15);
            this.lblStatus.Size = new System.Drawing.Size(230, 20);
            this.lblStatus.Text = "Trạng thái: Chưa kết nối";

            // rtbChat
            this.rtbChat.Location = new System.Drawing.Point(12, 45);
            this.rtbChat.Size = new System.Drawing.Size(560, 330);
            this.rtbChat.ReadOnly = true;
            this.rtbChat.BackColor = System.Drawing.Color.White;
            this.rtbChat.Font = new System.Drawing.Font("Segoe UI", 10F);

            // txtMessage
            this.txtMessage.Location = new System.Drawing.Point(12, 385);
            this.txtMessage.Size = new System.Drawing.Size(470, 23);
            this.txtMessage.KeyDown += new KeyEventHandler(this.txtMessage_KeyDown);

            // btnSend
            this.btnSend.Location = new System.Drawing.Point(490, 384);
            this.btnSend.Size = new System.Drawing.Size(82, 25);
            this.btnSend.Text = "Send";
            this.btnSend.Click += new EventHandler(this.btnSend_Click);

            // ClientForm
            this.ClientSize = new System.Drawing.Size(584, 421);
            this.Controls.Add(this.lblServerIP);
            this.Controls.Add(this.txtServerIP);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.rtbChat);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.btnSend);
            this.Text = "TCP Chat - Client";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblServerIP;
        private TextBox txtServerIP;
        private Label lblPort;
        private TextBox txtPort;
        private Button btnConnect;
        private RichTextBox rtbChat;
        private TextBox txtMessage;
        private Button btnSend;
        private Label lblStatus;
    }
}
