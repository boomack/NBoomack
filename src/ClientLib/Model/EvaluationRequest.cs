using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace Boomack.Client.Model
{
    public class EvaluationRequest : IEquatable<EvaluationRequest>
    {
        public static IEvaluationRequestBuilder Builder => new EvaluationRequestBuilder();

        public string Panel { get; set; }

        public string Script { get; set; }

        [JsonIgnore]
        public Stream Stream { get; set; }

        public override bool Equals(object obj) => Equals(obj as EvaluationRequest);

        public bool Equals(EvaluationRequest other) => !(other is null) &&
            Panel == other.Panel &&
            Script == other.Script &&
            EqualityComparer<Stream>.Default.Equals(Stream, other.Stream);

        public override int GetHashCode()
        {
            int hashCode = 2106938260;
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Panel);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Script);
            hashCode = hashCode * -1521134295 + EqualityComparer<Stream>.Default.GetHashCode(Stream);
            return hashCode;
        }
    }
}
