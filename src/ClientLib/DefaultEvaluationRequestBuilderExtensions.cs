using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Boomack.Client.Model;

namespace Boomack.Client
{
    public static class DefaultEvaluationRequestBuilderExtensions
    {
        public static IEvaluationRequestBuilder LocalScriptFile(
            this IEvaluationRequestBuilder builder, string path)
        {
            var s = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            return builder
                .Stream(s);
        }

    }
}
