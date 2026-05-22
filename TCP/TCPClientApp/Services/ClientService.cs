using System;
using System.Net.Sockets;
using System.Text;
using TcpClientApp.Utils;
using TCPClientApp.Config;
using TCPClientApp.Utils;

namespace TcpClientApp.Services
{
    public class ClientService
    {
        public void Start()
        {
            try
            {
                Console.WriteLine("Client started...");

                while (true)
                {
                    Console.Write("Enter message (or EXIT): ");
                    string message = Console.ReadLine();

                    if (message.Equals("EXIT", StringComparison.OrdinalIgnoreCase))
                        break;

                    if (string.IsNullOrWhiteSpace(message))
                    {
                        Console.WriteLine("Empty input not allowed.");
                        continue;
                    }

                    // Encrypting before sending
                    string encryptedMessage = AesEncryptionHelper.Encrypt(message);

                    string ip = ConfigReader.Get("ServerIP");
                    int port = ConfigReader.GetInt("ServerPort");

                    if (string.IsNullOrWhiteSpace(ip))
                    {
                        Console.WriteLine("ServerIP is missing in App.config");
                        return;
                    }

                    using (TcpClient client = new TcpClient(ip, port))
                    using (NetworkStream stream = client.GetStream())
                    {
                        byte[] data = Encoding.UTF8.GetBytes(encryptedMessage.Trim());
                        stream.Write(data, 0, data.Length);
                        stream.Flush();

                        ResponseReader.Read(stream);
                    }
                }

                Console.WriteLine("Disconnected.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.WriteLine("Press Enter to close...");
            Console.ReadLine();
        }
    }
}