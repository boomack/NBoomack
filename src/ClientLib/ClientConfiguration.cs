using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client
{
    public class ClientConfiguration
    {
        private static readonly Uri DEFAULT_SERVER_URL = new Uri("http://127.0.0.1:3000/");

        private const ResponseFormat DEFAULT_RESPONSE_FORMAT = ResponseFormat.JSON;

        private static readonly TimeSpan DEFAULT_REQUEST_TIMEOUT = new TimeSpan(0, 0, 10);

        private const string DEFAULT_TOKEN = null;

        public Uri ServerUrl { get; }

        public ResponseFormat ResponseFormat { get; }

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

        public TimeSpan RequestTimeout { get; }

        public string Token { get; }

        public ClientConfiguration(Uri serverUrl,
            ResponseFormat responseFormat,
            TimeSpan requestTimeout, string token)
        {
            ServerUrl = serverUrl;
            ResponseFormat = responseFormat;
            RequestTimeout = requestTimeout;
            Token = token;
        }

        public static ClientConfigurationBuilder Builder { get => new ClientConfigurationBuilder(); }

        public class ClientConfigurationBuilder
        {
            private Uri serverUrl;

            private ResponseFormat? responseFormat;

            private TimeSpan? requestTimeout;

            private string token;

            public ClientConfigurationBuilder For(string host, ushort port) => For($"http://{host}:{port}");

            public ClientConfigurationBuilder For(string serverUrl) => For(new Uri(serverUrl));

            public ClientConfigurationBuilder For(Uri serverUrl)
            {
                if (serverUrl == null)
                    throw new ArgumentNullException(nameof(serverUrl));
                if (serverUrl.Scheme != "http" && serverUrl.Scheme != "https")
                    throw new ArgumentException("The server URL must use the HTTP or HTTPS protocol.", nameof(serverUrl));
                this.serverUrl = serverUrl;
                return this;
            }

            public ClientConfigurationBuilder With(ResponseFormat responseFormat)
            {
                this.responseFormat = responseFormat;
                return this;
            }

            public ClientConfigurationBuilder WithRequestTimeout(TimeSpan timeout)
            {
                if (timeout < TimeSpan.Zero) throw new ArgumentOutOfRangeException("The timeout must be greater or equal zero.");
                this.requestTimeout = timeout;
                return this;
            }

            public ClientConfigurationBuilder WithToken(string token)
            {
                if (token != null && string.IsNullOrWhiteSpace(token))
                    throw new ArgumentException("You need to provide a non-empty token string");
                this.token = token;
                return this;
            }

            public ClientConfiguration Build()
            {
                return new ClientConfiguration(
                    serverUrl ?? DEFAULT_SERVER_URL,
                    responseFormat ?? DEFAULT_RESPONSE_FORMAT,
                    requestTimeout ?? DEFAULT_REQUEST_TIMEOUT,
                    token ?? DEFAULT_TOKEN);
            }
        }
    }
}
