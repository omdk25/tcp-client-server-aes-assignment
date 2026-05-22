using System;
using System.Collections.Generic;

namespace TcpServerApp.Business
{
    public class DataProcessor
    {
        private readonly Dictionary<string, Dictionary<string, int>> _data;

        public DataProcessor()
        {
            _data = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase)
            {
                { "SetA", new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "One", 1 }, { "Two", 2 } } },
                { "SetB", new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "Three", 3 }, { "Four", 4 } } },
                { "SetC", new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "Five", 5 }, { "Six", 6 } } },
                { "SetD", new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "Seven", 7 }, { "Eight", 8 } } },
                { "SetE", new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "Nine", 9 }, { "Ten", 10 } } }
            };
        }

        public List<string> Process(string message)
        {
            var result = new List<string>();

            // 1. Validating input
            if (string.IsNullOrWhiteSpace(message))
                return new List<string> { "EMPTY" };

            var parts = message.Split('-');

            // 2. Validating format
            if (parts.Length != 2)
                return new List<string> { "EMPTY" };

            string setName = parts[0].Trim();
            string keyName = parts[1].Trim();

            // 3. Validating set
            if (!_data.ContainsKey(setName))
                return new List<string> { "EMPTY" };

            var subset = _data[setName];

            // 4. Validating key
            if (!subset.ContainsKey(keyName))
                return new List<string> { "EMPTY" };

            int count = subset[keyName];

            // 5. Generating timestamps
            for (int i = 0; i < count; i++)
            {
                result.Add(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
                System.Threading.Thread.Sleep(1000);
            }

            return result;
        }
    }
}