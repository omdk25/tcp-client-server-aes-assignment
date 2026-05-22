using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using TcpServerApp.Business;
using TcpServerApp.Utils;

namespace TcpServerApp.Services
{
    public class ClientHandler
    {
        public void Handle(TcpClient client)
        {
            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] buffer = new byte[1024];

                    int bytesRead = stream.Read(buffer, 0, buffer.Length);

                    if (bytesRead <= 0)
                    {
                        Console.WriteLine("No data received from client.");
                        return;
                    }

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead)?.Trim();

                    if (string.IsNullOrWhiteSpace(message))
                    {
                        Console.WriteLine("Empty request received.");
                        Send(stream, "EMPTY");
                        return;
                    }

                    Console.WriteLine($"Received: {message}");

                    var processor = new DataProcessor();
                    var result = processor.Process(message);

                    string response = FormatResponse(result);

                    // encrypting before sending
                    string encryptedResponse = AesEncryptionHelper.Encrypt(response);

                    byte[] responseData = Encoding.UTF8.GetBytes(encryptedResponse);
                    stream.Write(responseData, 0, responseData.Length);

                    Send(stream, response);
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Network error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }
        }

        private void Send(NetworkStream stream, string message)
        {
            if (stream == null || !stream.CanWrite)
                return;

            byte[] data = Encoding.UTF8.GetBytes(message ?? "EMPTY");
            stream.Write(data, 0, data.Length);
        }

        private string FormatResponse(object result)
        {
            if (result == null)
                return "EMPTY";

            if (result is string str)
                return string.IsNullOrWhiteSpace(str) ? "EMPTY" : str;

            if (result is IEnumerable<string> list)
            {
                var output = string.Join(Environment.NewLine, list);
                return string.IsNullOrWhiteSpace(output) ? "EMPTY" : output;
            }

            return "EMPTY";
        }
    }
}