using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Boomack.Client
{
    internal class ApiRequestHandler : HttpClientHandler
    {
        private readonly ClientConfiguration config;

        public ApiRequestHandler(ClientConfiguration config)
        {
            this.config = config;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Headers.Accept.Count == 0)
            {
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(config.ResponseMimeType));
            }
            if (config.Token != null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Token", config.Token);
            }
            return base.SendAsync(request, cancellationToken);
        }
    }
}
