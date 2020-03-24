using Boomack.Client.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Boomack.Client
{
    public class BoomackClient
    {
        private Uri ApiUrl { get; set; }

        private readonly HttpClient httpClient;

        private readonly JsonSerializerSettings jsonSettings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore,
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CamelCaseNamingStrategy
                {
                    OverrideSpecifiedNames = true,
                },
            },
        };

        public BoomackClient(ClientConfiguration config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));

            // prepare server base URL
            var builder = new UriBuilder(config.ServerUrl);
            if (!builder.Path.EndsWith("/")) builder.Path += "/";
            builder.Path += "v1/";
            ApiUrl = builder.Uri;

            // setup HTTP client
            httpClient = new HttpClient(new ApiRequestHandler(config));
            httpClient.Timeout = config.RequestTimeout;
        }

        private Uri BuildUrl(string route)
        {
            var builder = new UriBuilder(ApiUrl);
            builder.Path += route;
            return builder.Uri;
        }

        private HttpContent Serialize(object payload)
        {
            var json = JsonConvert.SerializeObject(payload, jsonSettings);
            var encoding = new UTF8Encoding(false);
            var data = encoding.GetBytes(json);
            return new ByteArrayContent(data);
        }

        private async Task<ApiResponse> GetRequest(string route)
        {
            var clock = new Stopwatch();
            clock.Start();
            var response = await httpClient.GetAsync(BuildUrl(route));
            clock.Stop();
            var responseTime = clock.Elapsed;
            clock.Restart();
            var body = await response.Content.ReadAsStringAsync();
            clock.Stop();
            var transmissionTime = clock.Elapsed;
            return new ApiResponse(response.StatusCode, body,
                new ResponseStats(TimeSpan.Zero, responseTime, transmissionTime));
        }

        private async Task<ApiResponse> PostRequest(string route, object payload)
        {
            var clock = new Stopwatch();
            clock.Start();
            var content = Serialize(payload);
            var serializationTime = clock.Elapsed;
            clock.Restart();
            var response = await httpClient.PostAsync(BuildUrl(route), content);
            clock.Stop();
            var responseTime = clock.Elapsed;
            clock.Restart();
            var body = await response.Content.ReadAsStringAsync();
            clock.Stop();
            var transmissionTime = clock.Elapsed;
            return new ApiResponse(response.StatusCode, body,
                new ResponseStats(serializationTime, responseTime, transmissionTime));
        }

        private async Task<ApiResponse> DeleteRequest(string route)
        {
            var clock = new Stopwatch();
            clock.Start();
            var response = await httpClient.DeleteAsync(BuildUrl(route));
            clock.Stop();
            var responseTime = clock.Elapsed;
            clock.Restart();
            var body = await response.Content.ReadAsStringAsync();
            clock.Stop();
            var transmissionTime = clock.Elapsed;
            return new ApiResponse(response.StatusCode, body,
                new ResponseStats(TimeSpan.Zero, responseTime, transmissionTime));
        }

        public async Task<IdListResponse> GetPanelIds()
            => new IdListResponse(await GetRequest("panels"));

        public async Task<ApiResponse> GetPanel(string id)
            => await GetRequest($"panels/{id}/layout");

        public async Task<ApiResponse> AddPanel(string id, PanelLayout layout)
            => await PostRequest($"panels/{id}/layout", layout);

        public async Task<ApiResponse> SwitchLayout(string id, PanelLayout layout)
            => await PostRequest($"panels/{id}/layout", layout);

        public async Task<ApiResponse> DeletePanel(string id)
            => await DeleteRequest($"panels/{id}");

        public async Task<IdListResponse> GetOptionSetIds()
            => new IdListResponse(await GetRequest("options-sets"));

        public async Task<ApiResponse> GetOptionSet(string id)
            => await GetRequest($"option-sets/{id}");

        public async Task<ApiResponse> AddOptionSet(string id, IDictionary<string, object> options)
            => await PostRequest($"option-sets/{id}", options);

        public async Task<ApiResponse> UpdateOptionSet(string id, IDictionary<string, object> options)
            => await PostRequest($"option-sets/{id}", options);

        public async Task<ApiResponse> DeleteOptionSet(string id)
            => await DeleteRequest($"options-sets/{id}");

        public async Task<IdListResponse> GetActionIds()
            => new IdListResponse(await GetRequest("actions"));

        public async Task<ApiResponse> GetAction(string id)
            => await GetRequest($"actions/{id}");

        public async Task<ApiResponse> AddAction(string id, Action action)
            => await PostRequest($"actions/{id}", action);

        public async Task<ApiResponse> UpdateAction(string id, Action action)
            => await PostRequest($"actions/{id}", action);

        public async Task<ApiResponse> DeleteAction(string id)
            => await DeleteRequest($"actions/{id}");
    }
}
