using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Boomack.Client.Responses
{
    public class ApiResponse
    {
        public bool Success { get; }

        public HttpStatusCode StatusCode { get; }

        public string Content { get; }

        public ResponseStats Stats { get; }

        internal ApiResponse(HttpStatusCode statusCode, string content,
            ResponseStats stats)
        {
            StatusCode = statusCode;
            Success = (int)statusCode >= 200 && (int)statusCode < 300;
            Content = content;
            Stats = stats;
        }
    }
}
