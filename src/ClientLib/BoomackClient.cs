using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Boomack.Client.Model;
using Boomack.Client.Responses;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Boomack.Client
{
    public class BoomackClient : IDisposable
    {

        public static IBoomackClientBuilder Builder => new BoomackClientBuilder();

        private static readonly MediaTypeWithQualityHeaderValue JSON_MIME_TYPE
            = new MediaTypeWithQualityHeaderValue("application/json");

        private static readonly MediaTypeWithQualityHeaderValue PLAIN_TEXT_MIME_TYPE
            = new MediaTypeWithQualityHeaderValue("text/plain");

        private readonly Uri _apiUrl;

        private readonly MediaTypeMapping _typeMapping;

        private readonly HttpClient _httpClient;

        private static readonly JsonSerializerSettings jsonSettings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore,
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CamelCaseNamingStrategy
                {
                    OverrideSpecifiedNames = false,
                },
            },
        };

        private static readonly JsonSerializerSettings compactJsonSettings = new JsonSerializerSettings
        {
            Formatting = Formatting.None,
            NullValueHandling = NullValueHandling.Ignore,
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CamelCaseNamingStrategy
                {
                    OverrideSpecifiedNames = false,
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
            _apiUrl = builder.Uri;

            // setup type mapping
            _typeMapping = new MediaTypeMapping(config.TypeMapping);

            // setup HTTP client
            _httpClient = new HttpClient(new ApiRequestHandler(config));
            _httpClient.Timeout = config.RequestTimeout;
        }

        public BoomackClient()
            : this(ClientConfiguration.Default)
        {
        }

        private bool isDisposed;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (isDisposed) return;
            if (disposing)
            {
                _httpClient.Dispose();
            }
            isDisposed = true;
        }

        private Uri BuildUrl(string route)
        {
            var builder = new UriBuilder(_apiUrl);
            builder.Path += route;
            return builder.Uri;
        }

        public string LookupMediaType(string filename, string mainType = null)
            => mainType == null
                ? _typeMapping.LookupMediaType(filename)
                : _typeMapping.LookupMediaType(filename, mainType);

        public static string SerializeToJson(object o, bool compact = false)
            => JsonConvert.SerializeObject(o, compact ? compactJsonSettings : jsonSettings);

        private static readonly UTF8Encoding utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        public static string EncodeUtf8StringToBase64(string s) => Convert.ToBase64String(utf8.GetBytes(s));

        public static T DeserializeFromJson<T>(string json) => JsonConvert.DeserializeObject<T>(json, jsonSettings);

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
            var acceptedTypes = _httpClient.DefaultRequestHeaders.Accept;
            acceptedTypes.Clear();
            if (mimeType != null) acceptedTypes.Add(mimeType);
        }

        public async Task<ApiResponse> GetRequest(string route, MediaTypeWithQualityHeaderValue accept)
        {
            AcceptOverride(accept);
            var clock = new Stopwatch();
            clock.Start();
            var response = await _httpClient.GetAsync(BuildUrl(route), HttpCompletionOption.ResponseHeadersRead);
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
            AcceptOverride(PLAIN_TEXT_MIME_TYPE);
            var clock = new Stopwatch();
            clock.Start();
            var content = Serialize(payload);
            var serializationTime = clock.Elapsed;
            clock.Restart();
            var response = await _httpClient.PostAsync(BuildUrl(route), content);
            var responseTime = clock.Elapsed;
            clock.Restart();
            var body = await response.Content.ReadAsStringAsync();
            clock.Stop();
            var transmissionTime = clock.Elapsed;
            return new ApiResponse(response.StatusCode, body,
                new ResponseStats(serializationTime, responseTime, transmissionTime));
        }

        public async Task<ApiResponse> PostStreamRequest(string route, Stream stream, IDictionary<string, string> headers)
        {
            AcceptOverride(PLAIN_TEXT_MIME_TYPE);
            var clock = new Stopwatch();
            var content = new StreamContent(stream);
            foreach (var header in headers) content.Headers.Add(header.Key, header.Value);
            clock.Start();
            var response = await _httpClient.PostAsync(BuildUrl(route), content);
            var responseTime = clock.Elapsed;
            stream.Dispose();
            clock.Restart();
            var body = await response.Content.ReadAsStringAsync();
            clock.Stop();
            var transmissionTime = clock.Elapsed;
            return new ApiResponse(response.StatusCode, body,
                new ResponseStats(TimeSpan.Zero, responseTime, transmissionTime));
        }

        public async Task<ApiResponse> PostEmptyRequest(string route)
        {
            AcceptOverride(PLAIN_TEXT_MIME_TYPE);
            var clock = new Stopwatch();
            var content = new ByteArrayContent(Array.Empty<byte>());
            clock.Start();
            var response = await _httpClient.PostAsync(BuildUrl(route), content);
            var responseTime = clock.Elapsed;
            clock.Restart();
            var body = await response.Content.ReadAsStringAsync();
            clock.Stop();
            var transmissionTime = clock.Elapsed;
            return new ApiResponse(response.StatusCode, body,
                new ResponseStats(TimeSpan.Zero, responseTime, transmissionTime));
        }

        public async Task<ApiResponse> PutJsonRequest(string route, object payload)
        {
            AcceptOverride(PLAIN_TEXT_MIME_TYPE);
            var clock = new Stopwatch();
            clock.Start();
            var content = Serialize(payload);
            var serializationTime = clock.Elapsed;
            clock.Restart();
            var response = await _httpClient.PutAsync(BuildUrl(route), content);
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
            AcceptOverride(PLAIN_TEXT_MIME_TYPE);
            var clock = new Stopwatch();
            clock.Start();
            var response = await _httpClient.DeleteAsync(BuildUrl(route));
            var responseTime = clock.Elapsed;
            clock.Restart();
            var body = await response.Content.ReadAsStringAsync();
            clock.Stop();
            var transmissionTime = clock.Elapsed;
            return new ApiResponse(response.StatusCode, body,
                new ResponseStats(TimeSpan.Zero, responseTime, transmissionTime));
        }

        public async Task<ApiResponse> Display(DisplayRequest request)
        {
            AcceptOverride(PLAIN_TEXT_MIME_TYPE);
            if (request.Stream != null)
            {
                var headers = new Dictionary<string, string>();
                var contentType = request.Type ?? "application/octet-stream";
                headers.Add("Content-Type", contentType);
                if (!string.IsNullOrWhiteSpace(request.Title))
                {
                    headers.Add("X-Boomack-Title", Uri.EscapeDataString(request.Title));
                }
                if (request.Presets != null && request.Presets.Count > 0)
                {
                    headers.Add("X-Boomack-Presets", string.Join(",", request.Presets));
                }

                if (request.Options != null)
                {
                    headers.Add("X-Boomack-Options", EncodeUtf8StringToBase64(SerializeToJson(
                        request.Options, compact: true)));
                }
                var targetPanel = string.IsNullOrWhiteSpace(request.Panel) ? "default" : request.Panel;
                return await PostStreamRequest(
                    string.IsNullOrWhiteSpace(request.Slot)
                        ? $"panels/{targetPanel}/display"
                        : $"panels/{targetPanel}/slots/{request.Slot}/display",
                    request.Stream, headers);
            }
            else
            {
                return await PostJsonRequest("display", request);
            }
        }

        public async Task<ApiResponse> Display(params DisplayRequest[] requests)
        {
            foreach (var r in requests)
            {
                if (r.Stream != null)
                {
                    throw new ArgumentException(
                        "At least one of the given display requests has stream content." +
                        " Stream display requests must be send individually.",
                        nameof(requests));
                }
            }
            AcceptOverride(PLAIN_TEXT_MIME_TYPE);
            return await PostJsonRequest("display", requests);
        }

        public Task<ApiResponse> Display(IEnumerable<DisplayRequest> requests) 
            => Display(requests.ToArray());

        public async Task<ApiResponse> Evaluate(EvaluationRequest request)
        {
            AcceptOverride(PLAIN_TEXT_MIME_TYPE);
            if (request.Stream != null)
            {
                var headers = new Dictionary<string, string>();
                var contentType = "application/javascript";
                headers.Add("Content-Type", contentType);
                var targetPanel = string.IsNullOrWhiteSpace(request.Panel) ? "default" : request.Panel;
                return await PostStreamRequest($"panels/{targetPanel}/eval", request.Stream, headers);
            }
            else
            {
                return await PostJsonRequest("eval", request);
            }
        }

        public async Task<ApiResponse> Evaluate(params EvaluationRequest[] requests)
        {
            foreach (var r in requests)
            {
                if (r.Stream != null)
                {
                    throw new ArgumentException(
                        "At least one of the given evaluation requests has stream content." +
                        " Stream evaluation requests must be send individually.",
                        nameof(requests));
                }
            }
            AcceptOverride(PLAIN_TEXT_MIME_TYPE);
            return await PostJsonRequest("eval", requests);
        }

        public Task<ApiResponse> Evaluate(IEnumerable<EvaluationRequest> requests)
            => Evaluate(requests.ToArray());

        public async Task<IdListResponse> GetPanelIds()
            => new IdListResponse(await GetRequest("panels", PLAIN_TEXT_MIME_TYPE));

        public async Task<ApiResponse> GetPanelRaw(string id, string acceptMimeType = "text/plain")
            => await GetRequest($"panels/{id}/layout", new MediaTypeWithQualityHeaderValue(acceptMimeType));

        public async Task<PanelLayoutResponse> GetPanel(string id)
            => new PanelLayoutResponse(await GetRequest($"panels/{id}/layout", JSON_MIME_TYPE), jsonSettings);

        public async Task<ApiResponse> AddPanel(string id, PanelLayout layout)
            => await PutJsonRequest($"panels/{id}/layout", layout);

        public async Task<ApiResponse> SetPanelLayout(string id, PanelLayout layout)
            => await PutJsonRequest($"panels/{id}/layout", layout);

        public async Task<ApiResponse> ClearPanel(string id)
            => await PostEmptyRequest($"panels/{id}/clear");

        public async Task<ApiResponse> ClearSlot(string panelId, string slotId)
            => await PostEmptyRequest($"panels/{panelId}/slots/{slotId}/clear");

        public async Task<ApiResponse> ExportAllPanels(ExportRequest exportRequest)
            => await PostJsonRequest($"panels/export", exportRequest);

        public async Task<ApiResponse> ExportPanel(string panelId, ExportRequest exportRequest)
            => await PostJsonRequest($"panels/{panelId}/export", exportRequest);

        public async Task<ApiResponse> ExportSlot(string panelId, string slotId, ExportRequest exportRequest)
            => await PostJsonRequest($"panels/{panelId}/slots/{slotId}/export", exportRequest);

        public async Task<ApiResponse> DeletePanel(string id)
            => await DeleteRequest($"panels/{id}");

        public async Task<IdListResponse> GetPresetIds()
            => new IdListResponse(await GetRequest("presets", PLAIN_TEXT_MIME_TYPE));

        public async Task<ApiResponse> GetPresetRaw(string id, string acceptMimeType = "text/plain")
            => await GetRequest($"presets/{id}", new MediaTypeWithQualityHeaderValue(acceptMimeType));

        public async Task<DisplayOptionsResponse> GetPreset(string id)
            => new DisplayOptionsResponse(await GetRequest($"presets/{id}", JSON_MIME_TYPE), jsonSettings);

        public async Task<ApiResponse> AddPreset(string id, DisplayOptions options)
            => await PutJsonRequest($"presets/{id}", options);

        public async Task<ApiResponse> UpdatePreset(string id, DisplayOptions options)
            => await PutJsonRequest($"presets/{id}", options);

        public async Task<ApiResponse> DeletePreset(string id)
            => await DeleteRequest($"presets/{id}");

        public async Task<IdListResponse> GetMediaTypeIds()
            => new IdListResponse(await GetRequest("types", PLAIN_TEXT_MIME_TYPE));

        public async Task<ApiResponse> GetMediaTypeRaw(string mimeType, string acceptMimeType = "text/plain")
            => await GetRequest($"types/{mimeType}", new MediaTypeWithQualityHeaderValue(acceptMimeType));

        public async Task<MediaTypeResponse> GetMediaType(string mimeType)
            => new MediaTypeResponse(await GetRequest($"types/{mimeType}", JSON_MIME_TYPE), jsonSettings);

        public async Task<ApiResponse> AddMediaType(string id, MediaType mediaType)
            => await PutJsonRequest($"types/{id}", mediaType);

        public async Task<ApiResponse> UpdateMediaType(string mimeType, MediaType mediaType)
            => await PutJsonRequest($"types/{mimeType}", mediaType);

        public async Task<ApiResponse> DeleteMediaType(string mimeType)
            => await DeleteRequest($"types/{mimeType}");

        public async Task<IdListResponse> GetActionIds()
            => new IdListResponse(await GetRequest("actions", PLAIN_TEXT_MIME_TYPE));

        public async Task<ApiResponse> GetActionRaw(string id, string acceptMimeType = "text/plain")
            => await GetRequest($"actions/{id}", new MediaTypeWithQualityHeaderValue(acceptMimeType));

        public async Task<BoomackActionResponse> GetAction(string id)
            => new BoomackActionResponse(await GetRequest($"actions/{id}", JSON_MIME_TYPE), jsonSettings);

        public async Task<ApiResponse> AddAction(string id, BoomackAction action)
            => await PutJsonRequest($"actions/{id}", action);

        public async Task<ApiResponse> UpdateAction(string id, BoomackAction action)
            => await PutJsonRequest($"actions/{id}", action);

        public async Task<ApiResponse> DeleteAction(string id)
            => await DeleteRequest($"actions/{id}");
    }
}
