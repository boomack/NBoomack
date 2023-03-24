using System;
using System.Collections.Generic;

namespace Boomack.Client
{
    /// <summary>
    /// This class represents the configuration for the <see cref="BoomackClient"/>.
    /// It contains information about how to reach the Boomack Server,
    /// what timeout to use for HTTP API requests, and which response format is accepted.
    /// 
    /// Additionally, it contains a dictionary with the media type mapping.
    /// The media type mapping maps filename patterns to media types,
    /// when using the fluent API.
    /// </summary>
    public class ClientConfiguration
    {
        private static ClientConfiguration defaultInstance;

        /// <summary>
        /// The default configuration for a local Boomack Server
        /// without API authentication on the standard port 3000.
        /// The timeout is 20 seconds, the accepted response format is plain text
        /// and the type mapping is the hardcoded mapping from the library.
        /// </summary>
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

        /// <summary>
        /// The entry point to the fluent API for building a client configuration.
        /// 
        /// Call <see cref="IBoomackClientBuilder.BuildConfiguration"/> to complete
        /// the build of the configuration.
        /// </summary>
        public static IBoomackClientBuilder Builder { get => new BoomackClientBuilder(); }

        /// <summary>
        /// The URL of the Boomack Server.
        /// </summary>
        /// <example>`new Uri("http://127.0.0.1:3000")`</example>
        /// <example>`new Uri("https://dashboard.my-domain.com")`</example>
        public Uri ServerUrl { get; set; }

        /// <summary>
        /// The accepted response format for HTTP API requests.
        /// </summary>
        public ResponseFormat ResponseFormat { get; set; }

        /// <summary>
        /// A read-only property to get the actual media type from
        /// <see cref="ResponseFormat"/>.
        /// </summary>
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

        /// <summary>
        /// The timeout for HTTP API requests.
        /// </summary>
        public TimeSpan RequestTimeout { get; set; }

        /// <summary>
        /// The authentication token for HTTP API requests.
        /// Is only required, if the API authentication is
        /// configured on the Boomack Server.
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// The media type mapping from filename patterns to media types.
        /// Is used by the fluent API for display requests.
        /// 
        /// The keys in the dictionary are patterns for filenames
        /// with the following placeholders:
        /// 
        /// * `*` for none or any number of characters
        /// * `?` for exactly one character
        /// 
        /// The values in the dictionary are media types.
        /// </summary>
        /// <example><code>
        /// new Dictionary&lt;string, string&gt;()
        /// {
        ///     { "*.log", "text/plain" },
        ///     { ".gitignore", "text/x-ignore" },
        ///     { "*.xyz", "application/x-y-z" },
        /// }
        /// </code></example>
        public IDictionary<string, string> TypeMapping { get; set; } 
            = new Dictionary<string, string>(DefaultMediaTypeMapping.LoadMapping());
    }
}
