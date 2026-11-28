using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ChatClient
{
    /// <summary>
    /// İstemcinin sunucuyla olan bağlantısını yönetir.
    /// Form, ağ ayrıntılarıyla uğraşmaz; sadece bu sınıfın metotlarını çağırır.
    /// </summary>
    public class ChatConnection
    {
        private TcpClient _tcpClient;
        private StreamReader _reader;
        private StreamWriter _writer;

        public string UserName { get; private set; }
        public bool IsConnected { get; private set; }

        /// <summary>Sunucudan yeni bir satır gelince tetiklenir.</summary>
        public event Action<string> MessageReceived;

        /// <summary>Bağlantı kapanınca tetiklenir.</summary>
        public event Action Disconnected;

        public async Task ConnectAsync(string host, int port, string userName)
        {
            _tcpClient = new TcpClient();
            await _tcpClient.ConnectAsync(host, port);   // sunucu yoksa burada hata fırlatır

            NetworkStream stream = _tcpClient.GetStream();
            _reader = new StreamReader(stream, Encoding.UTF8);
            _writer = new StreamWriter(stream, new UTF8Encoding(false));
            _writer.AutoFlush = true;

            UserName = userName;
            IsConnected = true;

            // Kural: ilk satır kullanıcı adı
            await _writer.WriteLineAsync(userName);

            _ = ListenAsync();   // gelen mesajları arka planda dinlemeye başla
        }

        private async Task ListenAsync()
        {
            try
            {
                string line;
                while ((line = await _reader.ReadLineAsync()) != null)
                {
                    MessageReceived?.Invoke(line);
                }
            }
            catch (Exception)
            {
                // bağlantı koptu; aşağıda Disconnect çağrılacak
            }
            Disconnect();
        }

        public async Task SendAsync(string message)
        {
            if (!IsConnected) throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");
            await _writer.WriteLineAsync(message);
        }

        public void Disconnect()
        {
            if (!IsConnected) return;
            IsConnected = false;
            _tcpClient.Close();
            Disconnected?.Invoke();
        }
    }
}
