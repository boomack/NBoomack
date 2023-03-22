using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Boomack.Client.Model
{
    public class EvaluationRequestBuilder : IEvaluationRequestBuilder
    {
        private readonly EvaluationRequest request;

        internal EvaluationRequestBuilder()
        {
            request = new EvaluationRequest();
        }

        public IEvaluationRequestBuilder Target(string panel = null)
        {
            request.Panel = panel;
            return this;
        }

        public IEvaluationRequestBuilder Script(string script)
        {
            if (request.Stream != null) throw new InvalidOperationException("The content is already specified by a stream.");
            request.Script = script;
            return this;
        }

        public IEvaluationRequestBuilder Stream(Stream stream)
        {
            if (request.Script != null) throw new InvalidOperationException("The script is already specified with a string.");
            request.Stream = stream;
            return this;
        }

        public EvaluationRequest Build()
        {
            return request;
        }
    }

}
