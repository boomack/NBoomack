using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using YamlDotNet.Serialization;

namespace Boomack.Client.Model
{
    public class DisplayRequest : IEquatable<DisplayRequest>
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

        public override bool Equals(object obj) => Equals(obj as DisplayRequest);

        public bool Equals(DisplayRequest other) => !(other is null) &&
            Panel == other.Panel &&
            Slot == other.Slot &&
            Title == other.Title &&
            Type == other.Type &&
            Text == other.Text &&
            EqualityComparer<byte[]>.Default.Equals(Data, other.Data) &&
            EqualityComparer<Uri>.Default.Equals(Src, other.Src) &&
            EqualityComparer<Stream>.Default.Equals(Stream, other.Stream) &&
            EqualityComparer<IList<string>>.Default.Equals(Presets, other.Presets) &&
            EqualityComparer<DisplayOptions>.Default.Equals(Options, other.Options);

        public override int GetHashCode()
        {
            int hashCode = -869232679;
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Panel);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Slot);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Title);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Type);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Text);
            hashCode = hashCode * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(Data);
            hashCode = hashCode * -1521134295 + EqualityComparer<Uri>.Default.GetHashCode(Src);
            hashCode = hashCode * -1521134295 + EqualityComparer<Stream>.Default.GetHashCode(Stream);
            hashCode = hashCode * -1521134295 + EqualityComparer<IList<string>>.Default.GetHashCode(Presets);
            hashCode = hashCode * -1521134295 + EqualityComparer<DisplayOptions>.Default.GetHashCode(Options);
            return hashCode;
        }
    }
}
