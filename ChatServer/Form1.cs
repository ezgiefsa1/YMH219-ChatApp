using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        private TcpListener _listener;                                   // gelen bağlantıları dinler
        private readonly List<ClientConnection> _clients = new List<ClientConnection>();
        private bool _isRunning = false;

        public Form1()
        {
            InitializeComponent();

            // Buton ve form olaylarını metotlara bağla
            btnStart.Click += btnStart_Click;
            btnStop.Click += btnStop_Click;
            this.FormClosing += Form1_FormClosing;
        }

        // ---------- Sunucuyu başlat / durdur ----------

        private void btnStart_Click(object sender, EventArgs e)
        {
            int port;
            if (!int.TryParse(txtPort.Text, out port) || port < 1024 || port > 65535)
            {
                MessageBox.Show("Port 1024 ile 65535 arasında bir sayı olmalı.", "Hatalı port",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _listener = new TcpListener(IPAddress.Any, port);
                _listener.Start();
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Sunucu başlatılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _isRunning = true;
            SetRunningUI(true);
            AddLog("Sunucu " + port + " portunda başlatıldı.");

            _ = AcceptClientsAsync();   // bağlantıları beklemeye başla (formu dondurmadan)
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            StopServer();
        }

        private void StopServer()
        {
            if (!_isRunning) return;
            _isRunning = false;

            _listener.Stop();
            foreach (ClientConnection client in _clients.ToArray())
            {
                client.Close();
            }
            _clients.Clear();
            lstClients.Items.Clear();

            SetRunningUI(false);
            AddLog("Sunucu durduruldu.");
        }

        // ---------- Yeni istemcileri kabul et ----------

        private async Task AcceptClientsAsync()
        {
            while (_isRunning)
            {
                TcpClient tcpClient;
                try
                {
                    tcpClient = await _listener.AcceptTcpClientAsync();
                }
                catch (Exception)
                {
                    break;   // sunucu durdurulunca buraya düşer
                }

                _ = HandleClientAsync(tcpClient);   // her istemciyi ayrı ayrı dinle
            }
        }

        // ---------- Tek bir istemciyle konuş ----------

        private async Task HandleClientAsync(TcpClient tcpClient)
        {
            ClientConnection client = new ClientConnection(tcpClient);
            try
            {
                // Kural: istemcinin gönderdiği ilk satır kullanıcı adıdır
                string userName = await client.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(userName))
                {
                    client.Close();
                    return;
                }
                client.UserName = userName.Trim();

                _clients.Add(client);
                lstClients.Items.Add(client);
                await BroadcastAsync("*** " + client.UserName + " sohbete katıldı ***");

                // Bağlantı açık olduğu sürece mesajları oku
                string message;
                while ((message = await client.ReadLineAsync()) != null)
                {
                    await BroadcastAsync(client.UserName + ": " + message);
                }
            }
            catch (Exception ex)
            {
                if (_isRunning) AddLog("Bağlantı hatası (" + client.UserName + "): " + ex.Message);
            }

            // Buraya gelindiyse istemci ayrılmıştır
            if (_clients.Remove(client))
            {
                lstClients.Items.Remove(client);
                client.Close();
                await BroadcastAsync("*** " + client.UserName + " sohbetten ayrıldı ***");
            }
        }

        // ---------- Mesajı herkese gönder ----------

        private async Task BroadcastAsync(string message)
        {
            string line = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message;
            AddLog(line);

            foreach (ClientConnection client in _clients.ToArray())
            {
                try
                {
                    await client.SendAsync(line);
                }
                catch (Exception)
                {
                    // Bu istemciye ulaşılamadı; kendi HandleClientAsync'i onu listeden çıkaracak
                }
            }
        }

        // ---------- Yardımcı metotlar ----------

        private void AddLog(string text)
        {
            if (!text.StartsWith("[")) text = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + text;
            lstLog.Items.Add(text);
            lstLog.TopIndex = lstLog.Items.Count - 1;   // en alta kaydır
        }

        private void SetRunningUI(bool running)
        {
            btnStart.Enabled = !running;
            btnStop.Enabled = running;
            txtPort.Enabled = !running;
            lblStatus.Text = running ? "Durum: Çalışıyor" : "Durum: Kapalı";
            lblStatus.ForeColor = running ? System.Drawing.Color.Green : System.Drawing.Color.Firebrick;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopServer();
        }
    }
}
