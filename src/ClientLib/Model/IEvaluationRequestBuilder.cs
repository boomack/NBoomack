using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Boomack.Client.Model
{
    public interface IEvaluationRequestBuilder
    {
        IEvaluationRequestBuilder Target(string panel = null);

        IEvaluationRequestBuilder Script(string script);

        IEvaluationRequestBuilder Stream(Stream stream);

        EvaluationRequest Build();
    }
}
