using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Boomack.Client.Model;
using Boomack.Client.Responses;

namespace Boomack.Client
{
    public static class BoomackClientExtensions
    {
        public static async Task<ApiResponse> Display(
            this BoomackClient boomack, Action<IDisplayRequestBuilder> requestCreator)
        {
            var builder = DisplayRequest.Builder;
            requestCreator(builder);
            var request = builder.Build();
            return await boomack.Display(request);
        }

        public static async Task<ApiResponse> Evaluate(
            this BoomackClient boomack, Action<IEvaluationRequestBuilder> requestBuilder)
        {
            var builder = EvaluationRequest.Builder;
            requestBuilder(builder);
            var request = builder.Build();
            return await boomack.Evaluate(request);
        }
    }
}
