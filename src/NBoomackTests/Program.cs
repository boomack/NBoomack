using Boomack.Client;
using Boomack.Client.Model;
using System;
using System.Threading.Tasks;

namespace Boomack.Tests
{
    class Program
    {
        static void Main(string[] args)
        {
            Run().Wait();
        }

        static async Task Run()
        {
            var boomack = new BoomackClient(ClientConfiguration.Builder
                .With(ResponseFormat.Text)
                .Build());

            var panelTests = new PanelTests(boomack);
            await panelTests.ResetDefaultPanel();
            await panelTests.ChangeLayoutOnDefaultPanel();
            await panelTests.AddPanel();
            await panelTests.ListPanels();
            await panelTests.GetPanelRaw();
            await panelTests.GetPanel();
            await panelTests.DeletePanel();
            await panelTests.ListPanels();

            var displayTests = new DisplayTests(boomack);
            await displayTests.DisplayText();
            await displayTests.DisplayTextViaBlob();
            await displayTests.DisplayHtml();

            var optionSetTests = new OptionSetTests(boomack);
            await optionSetTests.AddOptionSet();
            await optionSetTests.ListOptionSets();
            await optionSetTests.GetOptionSetRaw();
            await optionSetTests.UpdateOptionSet();
            await optionSetTests.GetOptionSet();
            await optionSetTests.DeleteOptionSet();
            await optionSetTests.ListOptionSets();

            var actionTests = new BoomActionTests(boomack);
            await actionTests.AddAction();
            await actionTests.ListActions();
            await actionTests.GetActionRaw();
            await actionTests.UpdateAction();
            await actionTests.GetAction();
            await actionTests.DeleteAction();
            await actionTests.ListActions();
        }
    }
}
