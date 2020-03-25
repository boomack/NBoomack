using Boomack.Client.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client.Responses
{
    public class BoomActionResponse : ApiResponse
    {
        public BoomAction Action { get; }

        public BoomActionResponse(ApiResponse response, JsonSerializerSettings jsonSettings)
            : base(response.StatusCode, response.Content, response.Stats)
        {
            if (response.Success)
            {
                Action = Deserialize(response.Content, jsonSettings);
            }
        }

        private static BoomAction Deserialize(string json, JsonSerializerSettings jsonSettings)
        {
            var type = DetectType(json, jsonSettings);
            switch (type)
            {
                case "shell":
                    return JsonConvert.DeserializeObject<BoomShellAction>(json, jsonSettings);
                default:
                    return null;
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
