using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Boomack.Client
{
    public class IdListResponse : ApiResponse, IReadOnlyCollection<string>
    {
        private readonly List<string> ids;

        internal IdListResponse(ApiResponse response) 
            : base(response.StatusCode, response.Content, response.Stats)
        {
            ids = new List<string>();
            var candidates = (response.Content ?? string.Empty).Trim().Split('\n');
            foreach (var candidate in candidates)
            {
                if (!string.IsNullOrWhiteSpace(candidate)) ids.Add(candidate);
            }
        }

        public int Count => ids.Count;

        public IEnumerator<string> GetEnumerator()
        {
            foreach (var id in ids) yield return id;
        }

        IEnumerator IEnumerable.GetEnumerator() => ids.GetEnumerator();
    }
}
