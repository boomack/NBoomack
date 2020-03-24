using Boomack.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Tests
{
    class TestBase
    {
        protected readonly BoomackClient boomack;

        public TestBase(BoomackClient boomack)
        {
            this.boomack = boomack;
        }

        private void PrintStats(ResponseStats stats)
        {
            Console.WriteLine($"   Serialization: {stats.SerializationTime.TotalMilliseconds:0000}ms");
            Console.WriteLine($"   Response:      {stats.ResponseTime.TotalMilliseconds:0000}ms");
            Console.WriteLine($"   Transmission:  {stats.TransmissionTime.TotalMilliseconds:0000}ms");
        }

        protected void Print(string itemName, IdListResponse response)
        {
            if (response.Success)
            {
                Console.WriteLine($"# IDs of {itemName}s [{(int)response.StatusCode}]:");
                PrintStats(response.Stats);
                foreach (var id in response) Console.WriteLine($" - {id}");
            }
            else
            {
                Console.WriteLine($"# Getting IDs of {itemName}s failed [{(int)response.StatusCode}]:");
                PrintStats(response.Stats);
                Console.WriteLine(response.Content);
            }
        }

        protected void Print(string action, ApiResponse response)
        {
            if (response.Success)
                Console.WriteLine($"# {action} [{(int)response.StatusCode}]:");
            else
                Console.WriteLine($"# {action} failed [{(int)response.StatusCode}]:");
            PrintStats(response.Stats);
            if (response.StatusCode != System.Net.HttpStatusCode.NoContent)
                Console.WriteLine(response.Content);
        }
    }
}
