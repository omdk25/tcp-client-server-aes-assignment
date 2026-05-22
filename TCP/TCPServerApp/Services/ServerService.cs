using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using TcpServerApp.Business;
using TcpServerApp.Utils;
using TCPServerApp.Config;

namespace TcpServerApp.Services
{
    public class ServerService
    {
        public async Task StartAsync()
        {
            string ipString = ConfigReader.Get("ServerIP");
            int port = ConfigReader.GetInt("ServerPort");

            IPAddress ip;

            if (!IPAddress.TryParse(ipString, out ip))
            {
                Console.WriteLine("Invalid ServerIP in config. Falling back to IPAddress.Any");
                ip = IPAddress.Any;
            }

            TcpListener listener = new TcpListener(ip, port);

            listener.Start();
            Console.WriteLine($"Server started on port {port}");

            while (true)
            {
                try
                {
                    TcpClient client = await listener.AcceptTcpClientAsync();

                    Console.WriteLine("Client connected");

                    Task _ = HandleClientAsync(client);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error accepting client: " + ex.Message);
                }
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] buffer = new byte[1024];

                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                    if (bytesRead <= 0)
                    {
                        Console.WriteLine("Empty request received.");
                        return;
                    }

                    string encryptedMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    // decrypting first
                    string message = AesEncryptionHelper.Decrypt(encryptedMessage);

                    Console.WriteLine($"Received (decrypted): {message}");

                    var processor = new DataProcessor();
                    var result = processor.Process(message);

                    string response = FormatResponse(result);

                    Console.WriteLine("Sending response:");
                    Console.WriteLine(response);

                    string encryptedResponse = AesEncryptionHelper.Encrypt(response);

                    byte[] responseBytes = Encoding.UTF8.GetBytes(encryptedResponse);
                    await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Client handling error: " + ex.Message);
            }
        }

        private string FormatResponse(object result)
        {
            if (result == null)
                return "EMPTY";

            if (result is string str)
                return string.IsNullOrWhiteSpace(str) ? "EMPTY" : str;

            if (result is System.Collections.Generic.IEnumerable<string> list)
                return string.Join(Environment.NewLine, list);

            return "EMPTY";
        }
    }
}