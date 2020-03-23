using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Boomack
{
    public class BoomackClient
    {
        private readonly ClientConfiguration config;

        private Uri ApiUrl { get; set; }

        public BoomackClient(ClientConfiguration config)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));

            // prepare server base URL
            var builder = new UriBuilder(config.ServerUrl);
            if (!builder.Path.EndsWith("/")) builder.Path += "/";
            builder.Path += "v1/";
            ApiUrl = builder.Uri;
        }

        private Uri BuildUrl(string route)
        {
            var builder = new UriBuilder(ApiUrl);
            builder.Path += route;
            return builder.Uri;
        }

        private WebRequest PrepareWebRequest(string method, string route)
        {
            var request = WebRequest.CreateHttp(BuildUrl(route));
            request.Method = method;
            request.Timeout = config.RequestTimeout;
            request.Headers.Set(HttpRequestHeader.Accept, config.ResponseMimeType);
            if (config.Token != null)
                request.Headers.Set(HttpRequestHeader.Authorization, "Token " + config.Token);
            return request;
        }

        private async Task<ApiResponse> GetRequest(string route)
        {
            var request = PrepareWebRequest("GET", route);
            var response = (HttpWebResponse) await request.GetResponseAsync();
            var s = response.GetResponseStream();
            var r = new StreamReader(s, Encoding.UTF8);
            var body = await r.ReadToEndAsync();
            return new ApiResponse(response.StatusCode, body);
        }
    }
}
