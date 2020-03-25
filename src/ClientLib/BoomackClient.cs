using Boomack.Client.Model;
using Boomack.Client.Responses;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Boomack.Client
{
    public class BoomackClient
    {
        private static readonly MediaTypeWithQualityHeaderValue JSON_MIME_TYPE
            = new MediaTypeWithQualityHeaderValue("application/json");

        private Uri ApiUrl { get; set; }

        private readonly HttpClient httpClient;

        private readonly JsonSerializerSettings jsonSettings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore,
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

        public string SerializeToJson(object o) => JsonConvert.SerializeObject(o, jsonSettings);

        public T DeserializeFromJson<T>(string json) => JsonConvert.DeserializeObject<T>(json, jsonSettings);

        private HttpContent Serialize(object payload)
        {
            var json = JsonConvert.SerializeObject(payload, jsonSettings);
            var encoding = new UTF8Encoding(false);
            var data = encoding.GetBytes(json);
            var content = new ByteArrayContent(data);
            content.Headers.ContentType = JSON_MIME_TYPE;
            return content;
        }

        private void AcceptOverride(MediaTypeWithQualityHeaderValue mimeType)
        {
            var acceptedTypes = httpClient.DefaultRequestHeaders.Accept;
            acceptedTypes.Clear();
            if (mimeType != null) acceptedTypes.Add(mimeType);
        }

        public async Task<ApiResponse> GetRequest(string route, MediaTypeWithQualityHeaderValue accept = null)
        {
            var clock = new Stopwatch();
            clock.Start();
            AcceptOverride(accept);
            var response = await httpClient.GetAsync(BuildUrl(route), HttpCompletionOption.ResponseHeadersRead);
            clock.Stop();
            var responseTime = clock.Elapsed;
            clock.Restart();
            var body = await response.Content.ReadAsStringAsync();
            clock.Stop();
            var transmissionTime = clock.Elapsed;
            return new ApiResponse(response.StatusCode, body,
                new ResponseStats(TimeSpan.Zero, responseTime, transmissionTime));
        }

        public async Task<ApiResponse> PostJsonRequest(string route, object payload)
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

        public async Task<ApiResponse> DeleteRequest(string route)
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

        public async Task<ApiResponse> Display(DisplayRequest request)
            => await PostJsonRequest("display", request);

        public async Task<IdListResponse> GetPanelIds()
            => new IdListResponse(await GetRequest("panels"));

        public async Task<ApiResponse> GetPanelRaw(string id)
            => await GetRequest($"panels/{id}/layout");

        public async Task<PanelLayoutResponse> GetPanel(string id)
            => new PanelLayoutResponse(await GetRequest($"panels/{id}/layout", JSON_MIME_TYPE), jsonSettings);

        public async Task<ApiResponse> AddPanel(string id, PanelLayout layout)
            => await PostJsonRequest($"panels/{id}/layout", layout);

        public async Task<ApiResponse> SwitchLayout(string id, PanelLayout layout)
            => await PostJsonRequest($"panels/{id}/layout", layout);

        public async Task<ApiResponse> DeletePanel(string id)
            => await DeleteRequest($"panels/{id}");

        public async Task<IdListResponse> GetOptionSetIds()
            => new IdListResponse(await GetRequest("option-sets"));

        public async Task<ApiResponse> GetOptionSetRaw(string id)
            => await GetRequest($"option-sets/{id}");

        public async Task<DisplayOptionsResponse> GetOptionSet(string id)
            => new DisplayOptionsResponse(await GetRequest($"option-sets/{id}", JSON_MIME_TYPE), jsonSettings);

        public async Task<ApiResponse> AddOptionSet(string id, IDictionary<string, object> options)
            => await PostJsonRequest($"option-sets/{id}", options);

        public async Task<ApiResponse> UpdateOptionSet(string id, IDictionary<string, object> options)
            => await PostJsonRequest($"option-sets/{id}", options);

        public async Task<ApiResponse> DeleteOptionSet(string id)
            => await DeleteRequest($"option-sets/{id}");

        public async Task<IdListResponse> GetActionIds()
            => new IdListResponse(await GetRequest("actions"));

        public async Task<ApiResponse> GetActionRaw(string id)
            => await GetRequest($"actions/{id}");

        public async Task<BoomActionResponse> GetAction(string id)
            => new BoomActionResponse(await GetRequest($"actions/{id}", JSON_MIME_TYPE), jsonSettings);

        public async Task<ApiResponse> AddAction(string id, BoomAction action)
            => await PostJsonRequest($"actions/{id}", action);

        public async Task<ApiResponse> UpdateAction(string id, BoomAction action)
            => await PostJsonRequest($"actions/{id}", action);

        public async Task<ApiResponse> DeleteAction(string id)
            => await DeleteRequest($"actions/{id}");
    }
}
