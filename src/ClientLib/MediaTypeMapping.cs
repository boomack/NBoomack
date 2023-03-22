using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Boomack.Client
{
    internal class MediaTypeMapping
    {
        private readonly List<Entry> entries;

        public MediaTypeMapping(IDictionary<string, string> typeMapping) 
        {
            entries = new List<Entry>(
                typeMapping.Select(kvp => new Entry(kvp.Key, kvp.Value)));
            entries.Sort();
        }

        public string LookupMediaType(string filename) => entries
            .FirstOrDefault(e => e.IsMatch(filename))
            ?.MediaType;

        public string LookupMediaType(string filename, string mainType) => entries
            .Where(e => e.MediaType.StartsWith(mainType + "/"))
            .FirstOrDefault(e => e.IsMatch(filename))
            ?.MediaType;

        [DebuggerDisplay("Type Map Entry: {_globPattern} ⇒ {MediaType}")]
        private class Entry : IComparable, IComparable<Entry>, IEquatable<Entry>
        {
            private readonly string _globPattern;
            private readonly Regex _regex;

            public Entry(string globPattern, string mediaType)
            {
                _globPattern = globPattern;
                _regex = new Regex(
                    "^" + Regex.Escape(_globPattern).Replace("\\*", ".*").Replace("\\?", ".") + "$",
                    RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
                MediaType = mediaType;
            }

            public string MediaType { get; }

            public bool IsMatch(string filename) 
                => _regex.IsMatch(Path.GetFileName(filename));

            public int CompareTo(object obj)
            {
                if (obj == null) return -1;
                if (!(obj is Entry)) return -1;
                return this.CompareTo((Entry)obj);
            }

            public int CompareTo(Entry other)
            {
                if (other == null) return -1;
                var poThis = PriorityOrder;
                var poOther = other.PriorityOrder;
                if (poThis != poOther)
                {
                    return poThis - poOther;
                }
                if (_globPattern.Length != other._globPattern.Length)
                {
                    return _globPattern.Length - other._globPattern.Length;
                }
                return string.Compare(_globPattern, other._globPattern, StringComparison.InvariantCultureIgnoreCase);
            }

            public bool Equals(Entry other)
            {
                if (other == null) return false;
                return string.Equals(_globPattern, other._globPattern, StringComparison.InvariantCultureIgnoreCase);
            }

            public override int GetHashCode()
            {
                return _globPattern.ToLowerInvariant().GetHashCode();
            }

            private int PriorityOrder
            {
                get
                {
                    if (_globPattern.Contains("*")) return 2;
                    if (_globPattern.Contains("?")) return 1;
                    return 0;
                }
            }
        }
    }
}
