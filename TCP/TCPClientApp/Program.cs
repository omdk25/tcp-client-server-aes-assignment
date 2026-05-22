using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TcpClientApp.Services;

namespace TCPClientApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var clientService = new ClientService();
            clientService.Start();
        }
    }
}
