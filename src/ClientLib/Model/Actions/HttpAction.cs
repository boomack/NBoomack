using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Boomack.Client.Model.Actions
{
    public class HttpAction : BoomackAction, IEquatable<HttpAction>
    {
        public HttpAction()
            : base("http")
        {
        }

        public HttpAction(string url)
            : this()
        {
            Url = url;
        }

        public string Method
        {
            get => GetTyped<string>(nameof(Method), "GET");
            set => SetOrRemove(nameof(Method), value);
        }

        public string PrefixUrl
        {
            get => GetTyped<string>(nameof(PrefixUrl), null);
            set => SetOrRemove(nameof(PrefixUrl), value);
        }

        public string Url
        {
            get => GetTyped<string>(nameof(Url), null);
            set => SetOrRemove(nameof(Url), value);
        }

        public IDictionary<string, string> SearchParams
        {
            get
            {
                var searchParams = GetTyped<IDictionary<string, string>>(nameof(SearchParams), null);
                if (searchParams == null)
                {
                    searchParams = new Dictionary<string, string>();
                    SetOrRemove(nameof(SearchParams), searchParams);
                }
                return searchParams;
            }
            set => SetOrRemove(nameof(SearchParams), value);
        }

        public bool AllowSeachParamsFromPayload
        {
            get => GetTyped<bool>(nameof(AllowSeachParamsFromPayload), false);
            set => SetOrRemove(nameof(AllowSeachParamsFromPayload), value);
        }

        public bool AllowHeadersFromPayload
        {
            get => GetTyped<bool>(nameof(AllowHeadersFromPayload), false);
            set => SetOrRemove(nameof(AllowHeadersFromPayload), value);
        }

        public IDictionary<string, string> Headers
        {
            get
            {
                var headers = GetTyped<IDictionary<string, string>>("headers", null);
                if (headers == null)
                {
                    headers = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);
                    SetOrRemove("headers", headers);
                }
                return headers;
            }
            set => SetOrRemove("headers", value);
        }

        public string ContentType
        {
            get => Headers.TryGetValue("Content-Type", out var value) ? value : null;
            set => Headers["Content-Type"] = value;
        }

        public string Accept
        {
            get => Headers.TryGetValue("Accept", out var value) ? value : null;
            set => Headers["Accept"] = value;
        }

        public string TextBody
        {
            get
            {
                var base64 = GetTyped<bool>("Base64", false);
                return base64 ? null : GetTyped<string>("Body", null);
            }
            set
            {
                if (value != null)
                {
                    SetOrRemove("Base64", null);
                    ContentType = "text/plain";
                }
                SetOrRemove("Body", value);
            }
        }

        public byte[] BinaryBody
        {
            get
            {
                var base64 = GetTyped<bool>("Base64", false);
                if (base64)
                {
                    var text = GetTyped<string>("Body", null);
                    if (text == null) return null;
                    return Convert.FromBase64String(text);
                }
                return null;
            }
            set
            {
                if (value != null)
                {
                    SetOrRemove("Base64", true);
                    SetOrRemove("Body", Convert.ToBase64String(value));
                    ContentType = "application/octet-stream";
                }
                else
                {
                    SetOrRemove("Base64", null);
                    SetOrRemove("Body", null);
                }
            }
        }

        public void SetJsonBody<T>(T body, JsonSerializerSettings jsonSettings = null)
        {
            TextBody = JsonConvert.SerializeObject(body, jsonSettings);
            ContentType = "application/json";
        }

        public uint? Timeout
        {
            get => GetTyped<uint?>(nameof(Timeout), null);
            set => SetOrRemove(nameof(Timeout), value);
        }

        public bool DiscardResponseBody
        {
            get => GetTyped<bool>(nameof(DiscardResponseBody), false);
            set => SetOrRemove(nameof(DiscardResponseBody), value);
        }

        public bool Equals(HttpAction other) => base.Equals(other);
    }
}