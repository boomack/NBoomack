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
    /// <summary>
    /// This class is the actual Boomack API client.
    /// 
    /// It is instantiated with a <see cref="ClientConfiguration"/>
    /// and features two groups of methods:
    /// 
    /// 1. API methods
    /// 2. Low-level methods
    /// 
    /// The API methods represent all the HTTP routes of the Boomack API.
    /// 
    /// The low-level methods are the foundation for the API methods
    /// and you usually will not use them directly.
    /// However, in case the Boomack Server has evolved with
    /// some API routes, not supported by this library yet,
    /// the low-level methods might be a good way to access
    /// them without falling back to a bare `HttpClient`.
    /// </summary>
    public class BoomackClient : IDisposable
    {
        /// <summary>
        /// The entry point for the fluent API for building a client.
        /// 
        /// Call the extension method
        /// <see cref="BoomackClientBuilderExtensions.BuildClient(IBoomackClientBuilder)"/>
        /// to create the client from the builder.
        /// </summary>
        /// <example><code>
        /// var client = BoomackClient.Builder
        ///     .For("http://my-server:3000")
        ///     .WithToken("&lt;SECRET API TOKEN&gt;")
        ///     .BuildClient();
        /// </code></example>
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

        /// <summary>
        /// Create a new client with the given configuration.
        /// </summary>
        /// <param name="config">The configuration for the new client</param>
        /// <exception cref="ArgumentNullException">If the configuration is <c>null</c>.</exception>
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

        /// <summary>
        /// Create a new client with the
        /// <see cref="ClientConfiguration.Default">default configuration</see>.
        /// </summary>
        public BoomackClient()
            : this(ClientConfiguration.Default)
        {
        }

        private bool isDisposed;

        /// <summary>
        /// Dispose of the underlying `HttpClient`.
        /// </summary>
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

        /// <summary>
        /// Use the media type mapping from the client configuration,
        /// to find a media type for the given filename.
        /// 
        /// If the <paramref name="mainType"/> is set,
        /// only mapping for media types with the given main type
        /// are considered.
        /// </summary>
        /// <param name="filename">A filename or a path</param>
        /// <param name="mainType">A main media type like `"text"` or `"image"` to restrict the search</param>
        /// <returns>The media type or `null`</returns>
        /// <example><code>
        /// client.LookupMediaType(&quot;C:\\Users\\Me\\Pictures\\vacation.jpeg&quot;)
        /// </code></example>
        /// <example><code>
        /// client.LookupMediaType(&quot;C:\\Users\\Me\\some-file.log&quot;, &quot;text&quot;)
        /// </code></example>
        public string LookupMediaType(string filename, string mainType = null)
            => mainType == null
                ? _typeMapping.LookupMediaType(filename)
                : _typeMapping.LookupMediaType(filename, mainType);

        /// <summary>
        /// Convenience method for serializing an object to JSON
        /// with the JSON library used by the client itself.
        /// </summary>
        /// <param name="o">An object</param>
        /// <param name="compact">A flag to activate compact JSON formatting without indentation</param>
        /// <returns>The serialization result</returns>
        public static string SerializeToJson(object o, bool compact = false)
            => JsonConvert.SerializeObject(o, compact ? compactJsonSettings : jsonSettings);

        private static readonly UTF8Encoding utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        /// <summary>
        /// Convenience method for deserializing the given JSON into an object
        /// with the JSON library used by the client itself.
        /// </summary>
        /// <typeparam name="T">The type of the expected object</typeparam>
        /// <param name="json">The JSON encoded data</param>
        /// <returns>The deserialized object</returns>
        public static T DeserializeFromJson<T>(string json) => JsonConvert.DeserializeObject<T>(json, jsonSettings);

        /// <summary>
        /// Encode a given string with UTF8 into a byte sequence first
        /// and then encode the byte sequence with BASE64 into a string again.
        /// </summary>
        /// <param name="s">The string to encode</param>
        /// <returns>The BASE64 encoded data</returns>
        public static string EncodeUtf8StringToBase64(string s) => Convert.ToBase64String(utf8.GetBytes(s));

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

        /// <summary>
        /// Low-level method for a GET request
        /// to the Boomack HTTP API.
        /// </summary>
        /// <param name="route">The API route</param>
        /// <param name="accept">The accepted response type</param>
        /// <returns>The response object</returns>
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

        /// <summary>
        /// Low-level method for a POST request with a JSON body
        /// to the Boomack HTTP API.
        /// </summary>
        /// <param name="route">The API route</param>
        /// <param name="payload">The object to serialize as JSON for the body</param>
        /// <returns>The response object</returns>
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

        /// <summary>
        /// Low-level method for a POST request with the body from a stream
        /// to the Boomack HTTP API.
        /// </summary>
        /// <param name="route">The API route</param>
        /// <param name="stream">The stream to read the body from</param>
        /// <param name="headers">A dictionary with HTTP headers</param>
        /// <returns>The response object</returns>
        /// <remarks>Disposes the given stream.</remarks>
        public async Task<ApiResponse> PostStreamRequest(string route, Stream stream, IDictionary<string, string> headers)
        {
            AcceptOverride(PLAIN_TEXT_MIME_TYPE);
            var clock = new Stopwatch();
            HttpResponseMessage response;
            using (var content = new StreamContent(stream))
            {
                foreach (var header in headers) content.Headers.Add(header.Key, header.Value);
                clock.Start();
                response = await _httpClient.PostAsync(BuildUrl(route), content);
            }
            var responseTime = clock.Elapsed;
            clock.Restart();
            var body = await response.Content.ReadAsStringAsync();
            clock.Stop();
            var transmissionTime = clock.Elapsed;
            return new ApiResponse(response.StatusCode, body,
                new ResponseStats(TimeSpan.Zero, responseTime, transmissionTime));
        }

        /// <summary>
        /// Low-level method for a POST request with an empty body
        /// to the Boomack HTTP API.
        /// </summary>
        /// <param name="route">The API route</param>
        /// <returns>The response object</returns>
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

        /// <summary>
        /// Low-level method for a PUT request with a JSON body
        /// to the Boomack HTTP API.
        /// </summary>
        /// <param name="route">The API route</param>
        /// <param name="payload">The object to serialize as JSON for the bod</param>
        /// <returns>The response object</returns>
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

        /// <summary>
        /// Low-level method for a DELETE request
        /// to the Boomack HTTP API.
        /// </summary>
        /// <param name="route">The API route</param>
        /// <returns>The response object</returns>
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

        /// <summary>
        /// Send a display request.
        /// </summary>
        /// <param name="request">The display request</param>
        /// <returns>The response object</returns>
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

        /// <summary>
        /// Send multiple display requests.
        /// 
        /// Multiple display requests must be encoded as JSON.
        /// Therefore, display requests with <see cref="DisplayRequest.Stream"/>
        /// set are not allowed in this method.
        /// Use <see cref="Display(DisplayRequest)"/> instead.
        /// </summary>
        /// <param name="requests">An array with display requests</param>
        /// <returns>The response object</returns>
        /// <exception cref="ArgumentException">If one of the display requests uses a stream source</exception>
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

        /// <summary>
        /// Send multiple display requests.
        /// 
        /// Multiple display requests must be encoded as JSON.
        /// Therefore, display requests with <see cref="DisplayRequest.Stream"/>
        /// set are not allowed in this method.
        /// Use <see cref="Display(DisplayRequest)"/> instead.
        /// </summary>
        /// <param name="requests">An enumerable with display requests</param>
        /// <returns>The response object</returns>
        /// <exception cref="ArgumentException">If one of the display requests uses a stream source</exception>
        public Task<ApiResponse> Display(IEnumerable<DisplayRequest> requests) 
            => Display(requests.ToArray());

        /// <summary>
        /// Send an evaluation request.
        /// </summary>
        /// <param name="request">The evaluation request</param>
        /// <returns>The API response</returns>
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

        /// <summary>
        /// Send one or more evaluation requests.
        /// 
        /// Multiple evaluation requests must be encoded as JSON.
        /// Therefore, evaluation requests with <see cref="EvaluationRequest.Stream"/>
        /// set are not allowed in this method.
        /// Use <see cref="Evaluate(EvaluationRequest)"/> instead.
        /// </summary>
        /// <param name="requests">An array with evaluation requests</param>
        /// <returns>The API response</returns>
        /// <exception cref="ArgumentException">If one of the evaluation requests uses a stream source</exception>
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

        /// <summary>
        /// Send one or more evaluation requests.
        /// 
        /// Multiple evaluation requests must be encoded as JSON.
        /// Therefore, evaluation requests with <see cref="EvaluationRequest.Stream"/>
        /// set are not allowed in this method.
        /// Use <see cref="Evaluate(EvaluationRequest)"/> instead.
        /// </summary>
        /// <param name="requests">An enumerable with evaluation requests</param>
        /// <returns>The API response</returns>
        /// <exception cref="ArgumentException">If one of the evaluation requests uses a stream source</exception>
        public Task<ApiResponse> Evaluate(IEnumerable<EvaluationRequest> requests)
            => Evaluate(requests.ToArray());

        /// <summary>
        /// Get the IDs of all existing panels on the server.
        /// </summary>
        /// <returns>An enumerable of the panel IDs.</returns>
        public async Task<IdListResponse> GetPanelIds()
            => new IdListResponse(await GetRequest("panels", PLAIN_TEXT_MIME_TYPE));

        /// <summary>
        /// Get the definition of a panel as raw response string.
        /// 
        /// Specify the preferred format with the <paramref name="acceptMimeType"/>.
        /// Supported are at least: `text/plain`, `application/json`, and `text/html`.
        /// </summary>
        /// <param name="id">The panel ID</param>
        /// <param name="acceptMimeType">The preferred content type for the response</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> GetPanelRaw(string id, string acceptMimeType = "text/plain")
            => await GetRequest($"panels/{id}/layout", new MediaTypeWithQualityHeaderValue(acceptMimeType));

        /// <summary>
        /// Get the definition of a panel as a parsed structure.
        /// </summary>
        /// <param name="id">The panel ID</param>
        /// <returns>The parsed response</returns>
        public async Task<PanelLayoutResponse> GetPanel(string id)
            => new PanelLayoutResponse(await GetRequest($"panels/{id}/layout", JSON_MIME_TYPE), jsonSettings);

        /// <summary>
        /// Sets the layout of a new panel with the given ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="layout"></param>
        /// <returns>The API response</returns>
        /// <remarks>Behaves exactly the same as <see cref="SetPanelLayout"/>.</remarks>
        public async Task<ApiResponse> AddPanel(string id, PanelLayout layout)
            => await PutJsonRequest($"panels/{id}/layout", layout);

        /// <summary>
        /// Update the layout of an existing panel.
        /// </summary>
        /// <param name="id">The panel ID</param>
        /// <param name="layout">The new layout for the panel</param>
        /// <returns>The API response</returns>
        /// <remarks>Behaves exactly the same as <see cref="AddPanel"/>.</remarks>
        public async Task<ApiResponse> SetPanelLayout(string id, PanelLayout layout)
            => await PutJsonRequest($"panels/{id}/layout", layout);

        /// <summary>
        /// Remove an existing panel from the server.
        /// </summary>
        /// <param name="id">The panel ID</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> DeletePanel(string id)
            => await DeleteRequest($"panels/{id}");

        /// <summary>
        /// Send a clear request for a whole panel.
        /// </summary>
        /// <param name="id">The panel ID</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> ClearPanel(string id)
            => await PostEmptyRequest($"panels/{id}/clear");

        /// <summary>
        /// Send a clear request for an individual slot.
        /// </summary>
        /// <param name="panelId">The panel ID</param>
        /// <param name="slotId">The slot ID</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> ClearSlot(string panelId, string slotId)
            => await PostEmptyRequest($"panels/{panelId}/slots/{slotId}/clear");

        /// <summary>
        /// Export all panels as HTML files to a folder in the filesystem of the server.
        /// </summary>
        /// <param name="exportRequest">The export request</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> ExportAllPanels(ExportRequest exportRequest = null)
            => await PostJsonRequest($"panels/export", exportRequest ?? ExportRequest.Default);

        /// <summary>
        /// Export a single panel as HTML file to a folder in the filesystem of the server.
        /// </summary>
        /// <param name="panelId">The panel ID</param>
        /// <param name="exportRequest">The export request</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> ExportPanel(string panelId, ExportRequest exportRequest = null)
            => await PostJsonRequest($"panels/{panelId}/export", exportRequest ?? ExportRequest.Default);

        /// <summary>
        /// Export a single slot as HTML file to a folder in the filesystem of the server.
        /// </summary>
        /// <param name="panelId">The panel ID</param>
        /// <param name="slotId">The slot ID</param>
        /// <param name="exportRequest">The export request</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> ExportSlot(string panelId, string slotId, ExportRequest exportRequest = null)
            => await PostJsonRequest($"panels/{panelId}/slots/{slotId}/export", exportRequest ?? ExportRequest.Default);

        /// <summary>
        /// Get the IDs of all existing presets on the server.
        /// </summary>
        /// <returns>An enumerable of the preset IDs.</returns>
        public async Task<IdListResponse> GetPresetIds()
            => new IdListResponse(await GetRequest("presets", PLAIN_TEXT_MIME_TYPE));

        /// <summary>
        /// Get the definition of a preset as raw response string.
        /// 
        /// Specify the preferred format with the <paramref name="acceptMimeType"/>.
        /// Supported are at least: `text/plain`, `application/json`, and `text/html`.
        /// </summary>
        /// <param name="id">The preset ID</param>
        /// <param name="acceptMimeType">The preferred content type for the response</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> GetPresetRaw(string id, string acceptMimeType = "text/plain")
            => await GetRequest($"presets/{id}", new MediaTypeWithQualityHeaderValue(acceptMimeType));

        /// <summary>
        /// Get the definition of a preset as a parsed structure.
        /// </summary>
        /// <param name="id">The preset ID</param>
        /// <returns>The parsed response</returns>
        public async Task<DisplayOptionsResponse> GetPreset(string id)
            => new DisplayOptionsResponse(await GetRequest($"presets/{id}", JSON_MIME_TYPE), jsonSettings);

        /// <summary>
        /// Set the display options of a new preset with the given ID.
        /// </summary>
        /// <param name="id">The preset ID</param>
        /// <param name="options">The display options</param>
        /// <returns>The API response</returns>
        /// <remarks>Behaves exactly the same as <see cref="UpdatePreset"/>.</remarks>
        public async Task<ApiResponse> AddPreset(string id, DisplayOptions options)
            => await PutJsonRequest($"presets/{id}", options);

        /// <summary>
        /// Update the display options of an existing preset.
        /// </summary>
        /// <param name="id">The preset ID</param>
        /// <param name="options">The new display options for the preset</param>
        /// <returns>The API response</returns>
        /// <remarks>Behaves exactly the same as <see cref="AddPreset"/>.</remarks>
        public async Task<ApiResponse> UpdatePreset(string id, DisplayOptions options)
            => await PutJsonRequest($"presets/{id}", options);

        /// <summary>
        /// Remove an existing preset from the server.
        /// </summary>
        /// <param name="id">The preset ID</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> DeletePreset(string id)
            => await DeleteRequest($"presets/{id}");

        /// <summary>
        /// Get the IDs of all existing media types on the server.
        /// </summary>
        /// <returns>An enumerable of the media type IDs.</returns>
        public async Task<IdListResponse> GetMediaTypeIds()
            => new IdListResponse(await GetRequest("types", PLAIN_TEXT_MIME_TYPE));

        /// <summary>
        /// Get the definition of a media type as raw response string.
        /// 
        /// Specify the preferred format with the <paramref name="acceptMimeType"/>.
        /// Supported are at least: `text/plain`, `application/json`, and `text/html`.
        /// </summary>
        /// <param name="id">The media type ID</param>
        /// <param name="acceptMimeType">The preferred content type for the response</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> GetMediaTypeRaw(string mimeType, string acceptMimeType = "text/plain")
            => await GetRequest($"types/{mimeType}", new MediaTypeWithQualityHeaderValue(acceptMimeType));

        /// <summary>
        /// Get the definition of a media type as a parsed structure.
        /// </summary>
        /// <param name="id">The media type ID</param>
        /// <returns>The parsed response</returns>
        public async Task<MediaTypeResponse> GetMediaType(string mimeType)
            => new MediaTypeResponse(await GetRequest($"types/{mimeType}", JSON_MIME_TYPE), jsonSettings);

        /// <summary>
        /// Set the definition of a new media type with the given ID.
        /// </summary>
        /// <param name="id">The media type ID</param>
        /// <param name="mediaType">The media type definition</param>
        /// <returns>The API response</returns>
        /// <remarks>Behaves exactly the same as <see cref="UpdateMediaType"/>.</remarks>
        public async Task<ApiResponse> AddMediaType(string id, MediaType mediaType)
            => await PutJsonRequest($"types/{id}", mediaType);

        /// <summary>
        /// Update the definition of an existing media type.
        /// </summary>
        /// <param name="id">The media type ID</param>
        /// <param name="mediaType">The new definition for the media type</param>
        /// <returns>The API response</returns>
        /// <remarks>Behaves exactly the same as <see cref="AddMediaType"/>.</remarks>
        public async Task<ApiResponse> UpdateMediaType(string id, MediaType mediaType)
            => await PutJsonRequest($"types/{id}", mediaType);
        
        /// <summary>
        /// Remove an existing media type from the server.
        /// </summary>
        /// <param name="id">The media type ID</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> DeleteMediaType(string id)
            => await DeleteRequest($"types/{id}");

        /// <summary>
        /// Get the IDs of all existing actions on the server.
        /// </summary>
        /// <returns>An enumerable of the action IDs.</returns>
        public async Task<IdListResponse> GetActionIds()
            => new IdListResponse(await GetRequest("actions", PLAIN_TEXT_MIME_TYPE));

        /// <summary>
        /// Get the definition of an action as raw response string.
        /// 
        /// Specify the preferred format with the <paramref name="acceptMimeType"/>.
        /// Supported are at least: `text/plain`, `application/json`, and `text/html`.
        /// </summary>
        /// <param name="id">The action ID</param>
        /// <param name="acceptMimeType">The preferred content type for the response</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> GetActionRaw(string id, string acceptMimeType = "text/plain")
            => await GetRequest($"actions/{id}", new MediaTypeWithQualityHeaderValue(acceptMimeType));

        /// <summary>
        /// Get the definition of an action as a parsed structure.
        /// </summary>
        /// <param name="id">The preset ID</param>
        /// <returns>The parsed response</returns>
        public async Task<BoomackActionResponse> GetAction(string id)
            => new BoomackActionResponse(await GetRequest($"actions/{id}", JSON_MIME_TYPE), jsonSettings);


        /// <summary>
        /// Set the definition of a new action with the given ID.
        /// </summary>
        /// <param name="id">The action ID</param>
        /// <param name="action">The action definition</param>
        /// <returns>The API response</returns>
        /// <remarks>Behaves exactly the same as <see cref="UpdateAction"/>.</remarks>
        public async Task<ApiResponse> AddAction(string id, BoomackAction action)
            => await PutJsonRequest($"actions/{id}", action);

        /// <summary>
        /// Update the definition of an existing action.
        /// </summary>
        /// <param name="id">The action ID</param>
        /// <param name="options">The new definition for the action</param>
        /// <returns>The API response</returns>
        /// <remarks>Behaves exactly the same as <see cref="AddAction"/>.</remarks>
        public async Task<ApiResponse> UpdateAction(string id, BoomackAction action)
            => await PutJsonRequest($"actions/{id}", action);

        /// <summary>
        /// Remove an existing action from the server.
        /// </summary>
        /// <param name="id">The action ID</param>
        /// <returns>The API response</returns>
        public async Task<ApiResponse> DeleteAction(string id)
            => await DeleteRequest($"actions/{id}");
    }
}
