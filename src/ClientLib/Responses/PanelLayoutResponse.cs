using Boomack.Client.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Boomack.Client.Responses
{
    public class PanelLayoutResponse : ApiResponse
    {
        public PanelLayout PanelLayout { get; }

        internal PanelLayoutResponse(ApiResponse response, JsonSerializerSettings jsonSettings)
            : base(response.StatusCode, response.Content, response.Stats)
        {
            if (response.Success)
            {
                PanelLayout = Deserialize(response.Content, jsonSettings);
            }
        }

        private static PanelLayout Deserialize(string json, JsonSerializerSettings jsonSettings)
        {
            var layoutType = DetectLayoutType(json);
            switch (layoutType)
            {
                case "grid":
                    return JsonConvert.DeserializeObject<GridPanelLayout>(json, jsonSettings);
                case "document":
                    return JsonConvert.DeserializeObject<DocumentPanelLayout>(json, jsonSettings);
                default:
                    return null;
            }
        }

        private static string DetectLayoutType(string json)
        {
            using (var r = new JsonTextReader(new StringReader(json)))
            {
                if (!r.Read()) return null;
                if (r.TokenType != JsonToken.StartObject) return null;
                while (r.Read())
                {
                    if (r.TokenType == JsonToken.PropertyName)
                    {
                        var key = r.Value as string;
                        if (key == "grid" || key == "document") return key;
                    }
                    else if (r.TokenType == JsonToken.StartObject || r.TokenType == JsonToken.StartArray)
                    {
                        r.Skip();
                    }
                }
                return null;
            }
        }
    }
}
