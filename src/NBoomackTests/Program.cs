using Boomack.Client;
using System;
using System.Threading.Tasks;

namespace Boomack.Tests
{
    class Program
    {
        static void Main(string[] args)
        {
            var boomack = new BoomackClient(ClientConfiguration.Builder
                .With(ResponseFormat.Text)
                .Build());
            Run(boomack).Wait();
        }

        static async Task Run(BoomackClient boomack)
        {
            var panelTests = new PanelTests(boomack);
            await panelTests.ResetDefaultPanel();
            await panelTests.ChangeLayoutOnDefaultPanel();
            await panelTests.CreatePanel();
            await panelTests.ListPanels();
            await panelTests.GetPanel();
            await panelTests.DeletePanel();
            await panelTests.ListPanels();
        }
    }
}
