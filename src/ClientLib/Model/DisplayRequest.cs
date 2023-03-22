using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using YamlDotNet.Serialization;

namespace Boomack.Client.Model
{
    public class DisplayRequest
    {
        public string Panel { get; set; }

        public string Slot { get; set; }

        public string Title { get; set; }

        public string Type { get; set; }

        public string Text { get; set; }

        [JsonIgnore]
        public byte[] Data { get; set; }

        [JsonProperty("data")]
        [YamlMember(Alias = "Data")]
        public string DataAsBase64 => Data != null
            ? Convert.ToBase64String(Data, Base64FormattingOptions.None)
            : null;

        public Uri Src { get; set; }

        [JsonIgnore]
        public Stream Stream { get; set; }

        public IList<string> Presets { get; set; }

        public DisplayOptions Options { get; set; }

        public static IDisplayRequestBuilder Builder => new DisplayRequestBuilder();

        public static IDisplayRequestBuilder BuilderFor(BoomackClient client)
            => new DisplayRequestBuilder(client.LookupMediaType);

    }
}
