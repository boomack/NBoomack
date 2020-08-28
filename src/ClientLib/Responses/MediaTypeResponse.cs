using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using Boomack.Client.Model;

namespace Boomack.Client.Responses
{
    public class MediaTypeResponse : ApiResponse
    {
        public MediaType MediaType { get; }

        public MediaTypeResponse(ApiResponse response, JsonSerializerSettings jsonSettings)
            : base(response.StatusCode, response.Content, response.Stats)
        {
            if (response.Success)
            {
                MediaType = JsonConvert.DeserializeObject<MediaType>(
                    response.Content, jsonSettings);
            }
        }
    }
}
