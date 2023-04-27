using System;
using System.Collections.Generic;

namespace Boomack.Client.Model
{
    public class ExportRequest : IEquatable<ExportRequest>
    {
        public static readonly ExportRequest Default = new ExportRequest();

        public string Theme { get; set; }

        public string Path { get; set; }

        public string Name { get; set; }

        public override bool Equals(object obj) => Equals(obj as ExportRequest);

        public bool Equals(ExportRequest other) => !(other is null) &&
            Theme == other.Theme &&
            Path == other.Path &&
            Name == other.Name;

        public override int GetHashCode()
        {
            int hashCode = 1799332222;
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Theme);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Path);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name);
            return hashCode;
        }
    }
}
