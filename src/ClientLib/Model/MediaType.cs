using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client.Model
{
    public class MediaType : IEquatable<MediaType>
    {
        public bool? Text { get; set; }

        public IList<string> Presets { get; set; }

        public DisplayOptions Options { get; set; }

        public override bool Equals(object obj) => Equals(obj as MediaType);

        public bool Equals(MediaType other) => !(other is null) &&
            Text == other.Text &&
            EqualityComparer<IList<string>>.Default.Equals(Presets, other.Presets) &&
            EqualityComparer<DisplayOptions>.Default.Equals(Options, other.Options);

        public override int GetHashCode()
        {
            int hashCode = -1564080302;
            hashCode = hashCode * -1521134295 + Text.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<IList<string>>.Default.GetHashCode(Presets);
            hashCode = hashCode * -1521134295 + EqualityComparer<DisplayOptions>.Default.GetHashCode(Options);
            return hashCode;
        }
    }
}
