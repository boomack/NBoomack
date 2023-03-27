using Boomack.Client.Model;
using Boomack.Client.Model.Actions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client.Responses
{
    public class BoomackActionResponse : ApiResponse
    {
        public BoomackAction Action { get; }

        public BoomackActionResponse(ApiResponse response, JsonSerializerSettings jsonSettings)
            : base(response.StatusCode, response.Content, response.Stats)
        {
            if (response.Success)
            {
                Action = Deserialize(response.Content, jsonSettings);
            }
        }

        private static BoomackAction Deserialize(string json, JsonSerializerSettings jsonSettings)
        {
            var type = DetectType(json, jsonSettings);
            switch (type)
            {
                case "shell":
                    return JsonConvert.DeserializeObject<ShellAction>(json, jsonSettings);
                case "udp":
                    return JsonConvert.DeserializeObject<UdpAction>(json, jsonSettings);
                case "udp6":
                    return JsonConvert.DeserializeObject<Udp6Action>(json, jsonSettings);
                case "tcp":
                    return JsonConvert.DeserializeObject<TcpAction>(json, jsonSettings);
                case "http":
                    return JsonConvert.DeserializeObject<HttpAction>(json, jsonSettings);
                default:
                    return JsonConvert.DeserializeObject<BoomackAction>(json, jsonSettings);
            }
        }

        private static string DetectType(string json, JsonSerializerSettings jsonSettings)
        {
            try
            {
                return JsonConvert.DeserializeObject<TypeDetection>(json, jsonSettings).Type;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private class TypeDetection
        {
            public string Type { get; set; }
        }
    }
}
