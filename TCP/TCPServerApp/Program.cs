using System;
using System.Threading.Tasks;
using TcpServerApp.Services;

namespace TCPServerApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            try
            {
                Console.WriteLine("Server starting...");

                var server = new ServerService();

                await server.StartAsync();

                Console.WriteLine("Server stopped.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error while running server:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}