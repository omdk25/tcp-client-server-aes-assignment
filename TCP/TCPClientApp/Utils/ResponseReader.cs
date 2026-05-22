using System;
using System.Net.Sockets;
using System.Text;
using TCPClientApp.Utils;

namespace TcpClientApp.Utils
{
    public static class ResponseReader
    {
        public static void Read(NetworkStream stream)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                byte[] buffer = new byte[1024];

                int bytesRead;

                do
                {
                    bytesRead = stream.Read(buffer, 0, buffer.Length);

                    if (bytesRead > 0)
                    {
                        string chunk = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                        Console.WriteLine("Encrypted Response Chunk: " + chunk);

                        sb.Append(chunk);
                    }

                } while (stream.DataAvailable);

                string encryptedResponse = sb.ToString();

                if (string.IsNullOrWhiteSpace(encryptedResponse))
                {
                    Console.WriteLine("Server: EMPTY");
                    return;
                }

                string decrypted = AesEncryptionHelper.Decrypt(encryptedResponse);

                Console.WriteLine("\n--- RESPONSE DETAILS ---");
                Console.WriteLine("Encrypted Response (Full):");
                Console.WriteLine(encryptedResponse);

                Console.WriteLine("\nDecrypted Response:");
                Console.WriteLine(decrypted);
                Console.WriteLine("------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading response: " + ex.Message);
            }
        }
    }
}