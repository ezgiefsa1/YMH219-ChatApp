using System;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        private ChatConnection _connection;

        public Form1()
        {
            InitializeComponent();

            // Buton ve form olaylarını metotlara bağla
            btnConnect.Click += btnConnect_Click;
            btnDisconnect.Click += btnDisconnect_Click;
            btnSend.Click += btnSend_Click;
            this.FormClosing += Form1_FormClosing;
        }

        // ---------- Bağlan ----------

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            if (userName == "")
            {
                MessageBox.Show("Lütfen bir kullanıcı adı yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int port;
            if (!int.TryParse(txtPort.Text, out port))
            {
                MessageBox.Show("Port bir sayı olmalı.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnConnect.Enabled = false;
            lblStatus.Text = "Durum: Bağlanıyor...";

            _connection = new ChatConnection();
            _connection.MessageReceived += Connection_MessageReceived;
            _connection.Disconnected += Connection_Disconnected;

            try
            {
                await _connection.ConnectAsync(txtServer.Text.Trim(), port, userName);
                SetConnectedUI(true);
                AddMessage("Sunucuya bağlanıldı.");
            }
            catch (Exception ex)
            {
                // Sunucu kapalıysa veya adres yanlışsa uygulama kapanmaz, kullanıcıya bildirilir
                SetConnectedUI(false);
                MessageBox.Show("Sunucuya bağlanılamadı:\n" + ex.Message, "Bağlantı hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Gönder ----------

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text.Trim();
            if (message == "") return;

            try
            {
                await _connection.SendAsync(message);
                txtMessage.Clear();
                txtMessage.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _connection.Disconnect();
            }
        }

        // ---------- Bağlantıyı kes ----------

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            _connection?.Disconnect();
        }

        // ---------- ChatConnection olayları ----------

        private void Connection_MessageReceived(string line)
        {
            // Sunucu zaten [saat] ekleyerek gönderiyor
            AddMessage(line);
        }

        private void Connection_Disconnected()
        {
            SetConnectedUI(false);
            AddMessage("Bağlantı kapandı.");
        }

        // ---------- Yardımcı metotlar ----------

        private void AddMessage(string text)
        {
            if (!text.StartsWith("[")) text = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + text;
            lstMessages.Items.Add(text);
            lstMessages.TopIndex = lstMessages.Items.Count - 1;
        }

        private void SetConnectedUI(bool connected)
        {
            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            txtServer.Enabled = !connected;
            txtPort.Enabled = !connected;
            txtUserName.Enabled = !connected;
            txtMessage.Enabled = connected;
            btnSend.Enabled = connected;

            lblStatus.Text = connected ? "Durum: Bağlı (" + _connection.UserName + ")" : "Durum: Bağlı değil";
            lblStatus.ForeColor = connected ? System.Drawing.Color.Green : System.Drawing.Color.Firebrick;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _connection?.Disconnect();
        }
    }
}
