using Boomack.Client;
using Boomack.Client.Responses;
using Newtonsoft.Json;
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
                PrintContent(response);
        }

        private void PrintContent(ApiResponse response)
        {
            if (response is PanelLayoutResponse panelResponse)
                PrintObject(panelResponse.PanelLayout);
            else if (response is DisplayOptionsResponse optionsResponse)
                PrintObject(optionsResponse.DisplayOptions);
            else if (response is BoomackActionResponse actionResponse)
                PrintObject(actionResponse.Action);
            else
                Console.WriteLine(response.Content);
        }

        private void PrintObject(object o)
        {
            if (o == null)
            {
                Console.WriteLine("NULL");
            }
            else
            {
                var jsonSettings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                };
                Console.WriteLine($"==== BEGIN OBJECT <{o.GetType().Name}> ====");
                Console.WriteLine(JsonConvert.SerializeObject(o, jsonSettings));
                Console.WriteLine("==== END OBJECT ====");
            }
        }
    }
}