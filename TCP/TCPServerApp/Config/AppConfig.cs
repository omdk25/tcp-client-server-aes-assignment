using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCPServerApp.Config
{
    public static class ConfigReader
    {
        public static string Get(string key)
        {
            var value = ConfigurationManager.AppSettings[key];

            if (string.IsNullOrWhiteSpace(value))
                throw new Exception($"Missing config key: {key}");

            return value;
        }

        public static int GetInt(string key)
        {
            return int.Parse(ConfigurationManager.AppSettings[key]);
        }
    }
}
