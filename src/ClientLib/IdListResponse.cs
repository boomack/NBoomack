using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Boomack.Client
{
    public class IdListResponse : ApiResponse, IReadOnlyCollection<string>
    {
        private readonly string[] ids;

        public IdListResponse(ApiResponse response) 
            : base(response.StatusCode, response.Content, response.Stats)
        {
            ids = (response.Content ?? string.Empty).Trim().Split('\n');
            for (int i = 0; i < ids.Length; i++) ids[i] = ids[i].Trim();
        }

        public int Count => ids.Length;

        public IEnumerator<string> GetEnumerator()
        {
            foreach (var id in ids) yield return id;
        }

        IEnumerator IEnumerable.GetEnumerator() => ids.GetEnumerator();
    }
}
