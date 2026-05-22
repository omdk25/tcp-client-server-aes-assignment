using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace TcpServerApp.Utils
{
    public static class ResponseHelper
    {
        public static void Send(NetworkStream stream, object result)
        {
            try
            {
                if (stream == null || !stream.CanWrite)
                    return;

                // Handling null / empty result
                if (result == null)
                {
                    SendMessage(stream, "EMPTY");
                    return;
                }

                // If result is string
                if (result is string str)
                {
                    SendMessage(stream, string.IsNullOrWhiteSpace(str) ? "EMPTY" : str);
                    return;
                }

                // Safe int handling
                if (result is int count)
                {
                    for (int i = 0; i < count; i++)
                    {
                        string time = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                        SendMessage(stream, time);
                        Thread.Sleep(1000);
                    }
                    return;
                }

                // Unknown type fallback
                SendMessage(stream, "EMPTY");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ResponseHelper error: " + ex.Message);
            }
        }

        private static void SendMessage(NetworkStream stream, string message)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(message);
                stream.Write(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine("SendMessage error: " + ex.Message);
            }
        }
    }
}