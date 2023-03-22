using System.Collections.Generic;
using System.Threading.Tasks;
using Boomack.Client;

namespace Boomack.Tests
{
    class Program
    {
        static void Main()
        {
            Run().Wait();
        }

        static async Task Run()
        {
            var builder = ClientConfiguration.Builder
                .UseEnvironmentVariables()
                .WithTypeMapping("*.xyz", "application/x-y-z")
                .WithResponseFormat(ResponseFormat.Text);
            var boomack = builder.BuildClient();

            var panelTests = new PanelTests(boomack);
            await panelTests.ClearDefaultPanel();
            await panelTests.ChangeLayoutOnDefaultPanel();
            await panelTests.AddPanel();
            await panelTests.ListPanels();
            await panelTests.GetPanelRaw();
            await panelTests.GetPanel();

            var evaluationTests = new EvaluationTests(boomack);
            await evaluationTests.EvaluateSingleScript();
            await evaluationTests.EvaluateMultipleScripts();

            await panelTests.DeletePanel();
            await panelTests.ListPanels();

            var displayTests = new DisplayTests(boomack);
            await displayTests.DisplayText();
            await displayTests.DisplayTextViaBlob();
            await displayTests.DisplayHtml();
            await displayTests.DisplayVegaLite();
            await Task.Delay(500);

            await ParallelImages(builder);

            await displayTests.DisplayRemoteImage();

            var presetTests = new PresetTests(boomack);
            await presetTests.AddPreset();
            await presetTests.ListPresets();
            await presetTests.GetPresetRaw();
            await presetTests.GetPreset();
            await presetTests.UpdatePreset();
            await presetTests.GetPresetRaw();
            await presetTests.GetPreset();
            await presetTests.DeletePreset();
            await presetTests.ListPresets();

            var mediaTypeTests = new MediaTypeTests(boomack);
            await mediaTypeTests.AddMediaType();
            await mediaTypeTests.ListMediaTypes();
            await mediaTypeTests.GetMediaTypeRaw();
            await mediaTypeTests.GetMediaType();
            await boomack.Display(builder => builder
                .Target(slot: "left")
                .Text("{\n\t\"Instant\": \"Before Update\"\n}", MediaTypeTests.TEST_MIME_TYPE)
            );
            await mediaTypeTests.UpdateMediaType();
            await mediaTypeTests.GetMediaTypeRaw();
            await mediaTypeTests.GetMediaType();
            await boomack.Display(builder => builder
                .Target(slot: "right")
                .Text("{\n\t\"Instant\": \"After Update\"\n}", MediaTypeTests.TEST_MIME_TYPE)
            );
            await mediaTypeTests.DeleteMediaType();
            await mediaTypeTests.ListMediaTypes();

            await mediaTypeTests.GuessDefaultMediaType();
            await mediaTypeTests.GuessCustomMediaType();

            var actionTests = new BoomackActionTests(boomack);
            await actionTests.AddAction();
            await actionTests.ListActions();
            await actionTests.GetActionRaw();
            await actionTests.GetAction();
            await actionTests.UpdateAction();
            await actionTests.GetAction();
            await actionTests.DeleteAction();
            await actionTests.ListActions();
        }

        static async Task ParallelImages(IBoomackClientBuilder builder)
        {
            const int N = 20;
            var clients = new BoomackClient[10];
            var client = 0;

            for (int i = 0; i < clients.Length; i++)
            {
                clients[i] = builder.BuildClient();
            }
            DisplayTests nextContext() => new (clients[(client++) % clients.Length]);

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
