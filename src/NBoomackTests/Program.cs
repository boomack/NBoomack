using Boomack.Client;
using Boomack.Client.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
            var clientConfig = ClientConfiguration.Builder
                .With(ResponseFormat.Text)
                .Build();
            var boomack = new BoomackClient(clientConfig);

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

            await ParallelImages(clientConfig);

            var optionSetTests = new OptionSetTests(boomack);
            await optionSetTests.AddOptionSet();
            await optionSetTests.ListOptionSets();
            await optionSetTests.GetOptionSetRaw();
            await optionSetTests.UpdateOptionSet();
            await optionSetTests.GetOptionSet();
            await optionSetTests.DeleteOptionSet();
            await optionSetTests.ListOptionSets();

            //var actionTests = new BoomActionTests(boomack);
            //await actionTests.AddAction();
            //await actionTests.ListActions();
            //await actionTests.GetActionRaw();
            //await actionTests.UpdateAction();
            //await actionTests.GetAction();
            //await actionTests.DeleteAction();
            //await actionTests.ListActions();
        }

        static async Task ParallelImages(ClientConfiguration clientConfig)
        {
            const int N = 20;
            var clients = new BoomackClient[10];
            var warmupTasks = new List<Task>();
            var sw = new Stopwatch();
            var client = 0;

            for (int i = 0; i < clients.Length; i++)
            {
                clients[i] = new BoomackClient(clientConfig);
            }
            DisplayTests nextContext()
                => new DisplayTests(clients[(client++) % clients.Length]);

            var imageTasks = new List<Task>();
            for (int i = 0; i < N; i++)
            {
                imageTasks.Add(nextContext().DisplayRandomImageBlob());
                imageTasks.Add(nextContext().DisplayRandomStreamedImage());
            }
            await Task.WhenAll(imageTasks);
        }
    }
}
