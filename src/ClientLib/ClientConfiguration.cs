using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client
{
    public partial class ClientConfiguration
    {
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

        public static BoomackClientBuilder Builder { get => new BoomackClientBuilder(); }
    }
}
