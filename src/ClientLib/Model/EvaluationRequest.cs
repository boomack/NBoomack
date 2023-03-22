using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace Boomack.Client.Model
{
    public class EvaluationRequest
    {
        public string Panel { get; set; }

        public string Script { get; set; }

        [JsonIgnore]
        public Stream Stream { get; set; }

        public static IEvaluationRequestBuilder Builder => new EvaluationRequestBuilder();
    }
}
