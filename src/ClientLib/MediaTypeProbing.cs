using System;
using System.Linq;
using System.Net.Http;

namespace Boomack.Client
{
    public static class MediaTypeProbing
    {
        public static string ProbeMediaType(Uri url, TimeSpan? timeout = null)
        {
            try
            {
                using (var httpClient = new HttpClient())
                using (var headMsg = new HttpRequestMessage(HttpMethod.Head, url.ToString()))
                {
                    httpClient.Timeout = timeout ?? TimeSpan.FromSeconds(10);
                    var response = httpClient.SendAsync(headMsg).Result;
                    response.EnsureSuccessStatusCode();
                    return response.Content.Headers.GetValues("Content-Type").FirstOrDefault();
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
