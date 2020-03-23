using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Boomack
{
    public class ApiResponse
    {
        public bool Success { get; }

        public HttpStatusCode StatusCode { get; }

        public string Content { get; }

        public ApiResponse(HttpStatusCode statusCode, string content)
        {
            StatusCode = statusCode;
            Success = (int)statusCode >= 200 && (int)statusCode < 300;
            Content = content;
        }
    }
}
