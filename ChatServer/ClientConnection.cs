using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ChatServer
{
    /// <summary>
    /// Sunucuya bağlanan tek bir istemciyi temsil eder.
    /// Her istemci için bir tane ClientConnection nesnesi oluşturulur.
    /// </summary>
    public class ClientConnection
    {
        private readonly TcpClient _tcpClient;
        private readonly StreamReader _reader;
        private readonly StreamWriter _writer;

        public string UserName { get; set; }
        public string Address { get; private set; }
        public DateTime ConnectedAt { get; private set; }

        public ClientConnection(TcpClient tcpClient)
        {
            _tcpClient = tcpClient;
            NetworkStream stream = tcpClient.GetStream();
            _reader = new StreamReader(stream, Encoding.UTF8);
            _writer = new StreamWriter(stream, new UTF8Encoding(false));
            _writer.AutoFlush = true;   // her yazılan satır hemen gönderilsin

            Address = tcpClient.Client.RemoteEndPoint.ToString();
            ConnectedAt = DateTime.Now;
            UserName = "?";
        }

        /// <summary>İstemciden bir satır okur. Bağlantı kapandıysa null döner.</summary>
        public Task<string> ReadLineAsync()
        {
            return _reader.ReadLineAsync();
        }

        /// <summary>İstemciye bir satır gönderir.</summary>
        public async Task SendAsync(string message)
        {
            await _writer.WriteLineAsync(message);
        }

        public void Close()
        {
            _tcpClient.Close();
        }

        // ListBox'ta bu yazı görünür
        public override string ToString()
        {
            return UserName + "  (" + Address + ", " + ConnectedAt.ToString("HH:mm:ss") + ")";
        }
    }
}
