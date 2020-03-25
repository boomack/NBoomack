using Boomack.Client.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client.Responses
{
    public class DisplayOptionsResponse : ApiResponse
    {
        public DisplayOptions DisplayOptions { get; }

        public DisplayOptionsResponse(ApiResponse response, JsonSerializerSettings jsonSettings)
            : base(response.StatusCode, response.Content, response.Stats)
        {
            if (response.Success)
            {
                DisplayOptions = JsonConvert.DeserializeObject<DisplayOptions>(
                    response.Content, jsonSettings);
            }
        }
    }
}
