using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Boomack.Client;
using Boomack.Client.Model;

namespace Boomack.Tests
{
    internal class EvaluationTests : TestBase
    {
        public EvaluationTests(BoomackClient boomack) : base(boomack)
        {
        }

        public async Task EvaluateSingleScript() => Print("Single Evaluation",
            await boomack.Evaluate(builder => builder
                .Script("console.log('Single Evaluation');")
                .Build()));

        public async Task EvaluateMultipleScripts() => Print("Multi Evaluation",
            await boomack.Evaluate(
                EvaluationRequest.Builder
                    .Target("default")
                    .Script("console.log('First of many');")
                    .Build(),
                EvaluationRequest.Builder
                    .Target("test")
                    .Script("console.log('Second of many');")
                    .Build()));
    }
}
