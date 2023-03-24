using System;
using System.Collections.Generic;

namespace Boomack.Client
{
    public class ClientConfiguration
    {
        private static ClientConfiguration defaultInstance;

        public static ClientConfiguration Default
        {
            get
            {
                if (defaultInstance == null)
                {
                    defaultInstance = new ClientConfiguration()
                    {
                        ServerUrl = new Uri("http://localhost:3000"),
                        RequestTimeout = TimeSpan.FromSeconds(20),
                        ResponseFormat = ResponseFormat.Text,
                        Token = null,
                        TypeMapping = DefaultMediaTypeMapping.LoadMapping(),
                    };
                }
                return defaultInstance;
            }
        }

        public Uri ServerUrl { get; set; }

        public ResponseFormat ResponseFormat { get; set; }

        public string ResponseMimeType
        {
            get
            {
                switch (ResponseFormat)
                {
                    case ResponseFormat.JSON: return "application/json";
                    case ResponseFormat.Text: return "text/plain";
                    case ResponseFormat.HTML: return "text/html";
                    default: return null;
                }
            }
        }

        public TimeSpan RequestTimeout { get; set; }

        public string Token { get; set; }

        public IDictionary<string, string> TypeMapping { get; set; } 
            = new Dictionary<string, string>(DefaultMediaTypeMapping.LoadMapping());

        public static BoomackClientBuilder Builder { get => new BoomackClientBuilder(); }
    }
}
