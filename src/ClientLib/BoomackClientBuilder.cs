using System;
using System.Collections.Generic;

namespace Boomack.Client
{
    public class BoomackClientBuilder : IBoomackClientBuilder
    {
        private const ResponseFormat DEFAULT_RESPONSE_FORMAT = ResponseFormat.JSON;

        private static readonly TimeSpan DEFAULT_REQUEST_TIMEOUT = new TimeSpan(0, 0, 10);

        private string host = "127.0.0.1";
        private ushort port = 3000;

        private readonly ClientConfiguration config = new ClientConfiguration
        {
            ResponseFormat = DEFAULT_RESPONSE_FORMAT,
            RequestTimeout = DEFAULT_REQUEST_TIMEOUT,
        };

        public IBoomackClientBuilder ForHost(string host)
        {
            if (host == null)
                throw new ArgumentNullException(nameof(host));
            if (string.IsNullOrWhiteSpace(host))
                throw new ArgumentOutOfRangeException("The host must not be emtpy.", nameof(host));
            this.host = host;
            return this;
        }

        public IBoomackClientBuilder ForPort(ushort port)
        {
            if (port == 0)
                throw new ArgumentOutOfRangeException("The port must be greater then 0.", nameof(port));
            this.port = port;
            return this;
        }

        public IBoomackClientBuilder For(Uri serverUrl)
        {
            if (serverUrl == null)
                throw new ArgumentNullException(nameof(serverUrl));
            if (!serverUrl.IsAbsoluteUri)
                throw new ArgumentException("The server URL must be absolute.", nameof(serverUrl));
            if (serverUrl.Scheme != "http" && serverUrl.Scheme != "https")
                throw new ArgumentException("The server URL must use the HTTP or HTTPS protocol.", nameof(serverUrl));
            config.ServerUrl = serverUrl;
            return this;
        }

        public IBoomackClientBuilder WithResponseFormat(ResponseFormat responseFormat)
        {
            config.ResponseFormat = responseFormat;
            return this;
        }

        public IBoomackClientBuilder WithRequestTimeout(TimeSpan timeout)
        {
            if (timeout < TimeSpan.Zero) throw new ArgumentOutOfRangeException("The timeout must be greater or equal zero.");
            config.RequestTimeout = timeout;
            return this;
        }

        public IBoomackClientBuilder WithToken(string token)
        {
            if (token != null && string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("You need to provide a non-empty token string");
            config.Token = token;
            return this;
        }

        public IBoomackClientBuilder WithTypeMapping(string filenamePattern, string mediaType)
        {
            if (string.IsNullOrWhiteSpace(filenamePattern))
                throw new ArgumentException("The filename pattern must not be empty");
            if (string.IsNullOrWhiteSpace(mediaType))
                throw new ArgumentException("The media type must not be empty");
            config.TypeMapping[filenamePattern] = mediaType;
            return this;
        }

        public ClientConfiguration BuildConfiguration()
        {
            return new ClientConfiguration
            {
                ServerUrl = config.ServerUrl ?? new Uri($"http://{host}:{port}/"),
                ResponseFormat = config.ResponseFormat,
                RequestTimeout = config.RequestTimeout,
                Token = config.Token,
                TypeMapping = new Dictionary<string, string>(config.TypeMapping),
            };
        }
    }
}