using Boomack.Client;
using Boomack.Client.Model;
using Boomack.Client.Model.Actions;
using Examples;

/*** Getting Started - Basic Style ***/

//var config = new ClientConfiguration()
//{
//    ServerUrl = new Uri("http://127.0.0.1:3000"),
//    Token = null,
//};
//using var client = new BoomackClient(config);

//var request = new DisplayRequest()
//{
//    Panel = "default",
//    Text = "Hello World!",
//    Type = "text/plain",
//};
//var response = await client.Display(request);
//if (!response.Success)
//{
//    Console.Error.WriteLine("HTTP Response Status {0}", response.StatusCode);
//    Console.Error.WriteLine(response.Content);
//}

/*** Getting Started - Fluent Style ***/

//using var client = BoomackClient.Builder
//    .For("http://127.0.0.1:3000")
//    .WithToken(null)
//    .BuildClient();

//var response = await client.Display(builder => builder
//    .Target(panel: "default")
//    .Text("Hello World!"));

//if (!response.Success)
//{
//    Console.Error.WriteLine("HTTP Response Status {0}", response.StatusCode);
//    Console.Error.WriteLine(response.Content);
//}

/*** Loading Configuration - Basic Style ***/

//var config = new ClientConfiguration()
//{
//    ServerUrl = new Uri("http://127.0.0.1:3000"),
//    Token = "<Your Authentication Token>",
//    RequestTimeout = TimeSpan.FromSeconds(20),
//    ResponseFormat = ResponseFormat.JSON,
//};
//config.TypeMapping = DefaultMediaTypeMapping.LoadMapping();
//config.TypeMapping["*.xyz"] = "application/x-y-z";

/*** Loading Configuration - Fluent Style ***/

//var config = ClientConfiguration.Builder
//    .For("http://127.0.0.1:3000")
//    .WithToken("<Your Authentication Token>")
//    .WithRequestTimeout(TimeSpan.FromSeconds(20))
//    .WithResponseFormat(ResponseFormat.JSON)
//    .WithTypeMapping("*.xyz", "application/x-y-z")
//    .UseDefaultConfigFiles()
//    .UseConfigFile("my-custom-config.yaml", required: true)
//    .UseEnvironmentVariables()
//    .BuildConfiguration();

/***
 *** 
 *** Default Client for Following Requests
 ***
 ***/

ClientConfiguration.Default.ServerUrl = new Uri("http://127.0.0.1:3000");
using var client = new BoomackClient();

/*** Display Requests ***/

//var request = new DisplayRequest()
//{
//    Panel = "my-panel",
//    Slot = "my-slot",
//    Title = "My Content Title",
//    Type = "text/plain",
//    Text = "Your plain text to display",
//};
//await client.Display(request);

//await client.Display(builder => builder
//    .Target(panel: "my-panel", slot: "my-slot")
//    .WithTitle("My Content Title")
//    .Text("Your plain text to display"));

//var request = new DisplayRequest()
//{
//    Type = "text/html",
//    Text = "<h1>My Headline</h1>",
//    Options = new DisplayOptions() { IFrame = false },
//};
//await client.Display(request);

//await client.Display(builder => builder
//    .Html("<h1>My Headline</h1>", iFrame: false));

//var html = "<!DOCTYPE html>\n"
//    + "<html><head>\n"
//    + "<style> body { background: Navy; color: White; } </style>\n"
//    + "</head><body>\n"
//    + "<h1>My Page</h1>\n"
//    + "<p>Hello World!</p>\n"
//    + "</body></html>";

//var request = new DisplayRequest()
//{
//    Type = "text/html",
//    Text = html,
//    Options = new DisplayOptions { IFrame = true },
//};
//await client.Display(request);

//await client.Display(builder => builder
//    .Html(html, iFrame: true));

//var path = "my-fragment.html";
//using var s = File.OpenRead(path);
//var request = new DisplayRequest()
//{
//    Type = "text/html",
//    Stream = s,
//    Options = new DisplayOptions { IFrame = false },
//};
//await client.Display(request);

//await client.Display(builder => builder
//    .LocalHtmlFile("my-fragment.html", iFrame: false));

//var path = "my-image.png";
//using var s = File.OpenRead(path);
//var request = new DisplayRequest()
//{
//    Stream = s,
//    Type = "image/png",
//    Options = new DisplayOptions()
//    {
//        Scale = ScaleMode.Contain,
//        Cache = CacheMode.Memory,
//    },
//};

//await client.Display(builder => builder
//    .LocalImageFile("my-image.png", scale: ScaleMode.Contain, cache: CacheMode.Memory));

//var request = new DisplayRequest()
//{
//    Src = new Uri("https://bit.ly/3tgSmpM"),
//    Type = "image/jpeg",
//    Options = new DisplayOptions()
//    {
//        Scale = ScaleMode.None,
//        Align = Alignment.TopLeft,
//        Cache = CacheMode.Embed,
//    },
//};
//await client.Display(request);

//await client.Display(builder => builder
//    .RemoteContent("https://bit.ly/3tgSmpM")
//    .Scale(ScaleMode.None)
//    .Align(Alignment.TopLeft)
//    .Embed());

//await client.Display(builder => builder
//    .RemoteImage("https://bit.ly/3tgSmpM",
//        scale: ScaleMode.None, align: Alignment.TopLeft));

//var request = new DisplayRequest()
//{
//    Src = new Uri("https://duckduckgo.com/?q=boomack"),
//    Type = "text/html",
//    Options = new DisplayOptions() { IFrame = true },
//};
//await client.Display(request);

//await client.Display(builder => builder
//    .Website("https://duckduckgo.com/?q=boomack"));


//var path = "my-plot.vegalite";
//var request = new DisplayRequest()
//{
//    Text = System.IO.File.ReadAllText(path, System.Text.Encoding.UTF8),
//    Type = "application/x-vega-lite-spec",
//};

//await client.Display(builder => builder
//    .LocalFile("my-plot.vegalite"));

//var vegaLiteSpec = new
//{
//    data = new
//    {
//        values = new[]
//                    {
//                        new { a = "A", b = 28 },
//                        new { a = "B", b = 55 },
//                        new { a = "C", b = 43 },
//                        new { a = "D", b = 91 },
//                        new { a = "E", b = 81 },
//                        new { a = "F", b = 53 },
//                    },
//    },
//    mark = "bar",
//    encoding = new
//    {
//        x = new { field = "a", type = "nominal", axis = new { labelAngle = 0 } },
//        y = new { field = "b", type = "quantitative" },
//    },
//};

//var json = Newtonsoft.Json.JsonConvert.SerializeObject(vegaLiteSpec);
//var displayOptions = new DisplayOptions();
//displayOptions["Vega"] = new
//{
//    Padding = 20,
//    Renderer = "svg",
//};
//var request = new DisplayRequest()
//{
//    Text = json,
//    Type = "application/x-vega-lite-spec",
//    Options = displayOptions,
//};
//await client.Display(request);

//await client.Display(builder => builder
//    .Json(vegaLiteSpec, "application/x-vega-lite-spec")
//    .ConfigureDynamic(options =>
//    {
//        options.Vega = new
//        {
//            Padding = 20,
//            Renderer = "svg",
//        };
//    }));

//var request = new DisplayRequest()
//{
//    Stream = ClientResources.OpenClientResourceStream("Logo.png"),
//    Type = "image/png",
//    Options = new DisplayOptions()
//    {
//        Scale = ScaleMode.ScaleDown,
//    },
//};
//await client.Display(request);

//await client.Display(builder => builder
//    .Stream(ClientResources.OpenClientResourceStream("Logo.png"), "image/png")
//    .Scale(ScaleMode.ScaleDown));

//await client.Display(builder => builder
//    .Image(ClientResources.OpenClientResourceStream("Logo.png"), CommonImageType.Png,
//        scale: ScaleMode.ScaleDown));

/*** Clear Requests ***/

//await client.ClearSlot("my-panel", "my-slot");
//await client.ClearPanel("my-panel");

/*** Evaluation Requests ***/

//var request = new EvaluationRequest()
//{
//    Panel = "my-panel",
//    Script = "window.alert('Hello World!');",
//};
//await client.Evaluate(request);

//await client.Evaluate(builder => builder
//    .Target("my-panel")
//    .Script("window.alert('Hello World!');"));

//var request = new EvaluationRequest()
//{
//    Panel = "my-panel",
//    Stream = File.OpenRead("my-script-file.js"),
//};
//await client.Evaluate(request);

//await client.Evaluate(builder => builder
//    .Target("my-panel")
//    .LocalScriptFile("my-script-file.js"));

//var request = new EvaluationRequest()
//{
//    Panel = "my-panel",
//    Stream = ClientResources.OpenClientResourceStream("Demo.js"),
//};
//await client.Evaluate(request);

//await client.Evaluate(builder => builder
//    .Target("my-panel")
//    .Stream(ClientResources.OpenClientResourceStream("Demo.js")));

/*** Panel Management ***/

//var response = await client.GetPanelIds();
//foreach (var id in response)
//{
//    Console.WriteLine("- " + id);
//}

//var response = await client.GetPanel("default");
//var layout = response.PanelLayout;
//Console.WriteLine("Layout Type: {0}", layout.Type);
//if (layout is GridPanelLayout gridLayout)
//{
//    Console.WriteLine("Grid: {0}x{1}",
//        gridLayout.Grid.Rows, gridLayout.Grid.Columns);
//}
//if (layout is DocumentPanelLayout documentLayout)
//{
//    Console.WriteLine("Slots:");
//    foreach (var slotId in documentLayout.Slots.Keys)
//    {
//        Console.WriteLine("- {0}", slotId);
//    }
//}

//var layout = new GridPanelLayout()
//{
//    Title = "My Panel",
//    DefaultSlot = "main",
//    Grid = new GridLayout()
//    {
//        Rows = 4,
//        Columns = 2,
//    },
//    Slots = new Dictionary<string, GridSlot>()
//    {
//        { "top", new GridSlot() { ColumnSpan = 2, Border = false, Toolbar = false } },
//        { "main", new GridSlot() { Row = 1, RowSpan = 2, ColumnSpan = 2 } },
//        { "left", new GridSlot() { Row = 3 } },
//        { "right", new GridSlot() { Row = 3, Column = 1 } },
//    },
//};
//var response = await client.SetPanelLayout("my-panel", layout);

//await client.DeletePanel("my-panel");

/*** Preset Management ***/

//var options = new DisplayOptions()
//{
//    Transformation = "highlight",
//    Syntax = "csharp",
//};
//await client.AddPreset("my-preset", options);

//var response = await client.GetPresetIds();
//foreach (var id in response)
//{
//    Console.WriteLine("- " + id);
//}

//var response = await client.GetPreset("my-preset");
//var options = response.DisplayOptions;
//Console.WriteLine("Text Transformation: {0}", options.Transformation);
//Console.WriteLine("Syntax: {0}", options.Syntax);

//await client.DeletePreset("my-preset");

/*** Media Type Management ***/

//var mediaType = new MediaType()
//{
//    Text = true,
//    Presets = new[] { "my-preset" },
//    Options = new DisplayOptions()
//    {
//        Background = "CornflowerBlue",
//    },
//};
//await client.AddMediaType("text/x-my-csharp", mediaType);

//var response = await client.GetMediaTypeIds();
//foreach (var id in response)
//{
//    Console.WriteLine("- " + id);
//}

//var response = await client.GetMediaType("text/x-my-csharp");
//var mediaType = response.MediaType;
//Console.WriteLine("Is Text: {0}", mediaType.Text);
//Console.WriteLine("Presets: ");
//foreach (var presetIds in mediaType.Presets)
//{
//    Console.WriteLine("- {0}", presetIds);
//}
//Console.WriteLine("Background: {0}", mediaType.Options.Background);

//await client.DeleteMediaType("text/x-my-csharp");

/*** Action Management ***/

//var action = new ShellAction()
//{
//    Command = "mysql",
//    Args = new[] {
//        "--host=localhost", "--port=3306",
//        "--user=me", "--password=SECRET",
//        "--batch", // do not use history file
//        "--html", // produce HTML output
//        "--skip-pager", // disable paging
//    },
//    Payload = ShellActionPayloadMode.STDIN,
//};
//await client.AddAction("my-action", action);

//var action = new BoomackAction("mqtt");
//// treat action definition as dictionary
//action["connectUrl"] = "mqtt://127.0.0.1:1883";
//// use the dynamic wrapper for prettier code
//var actionWrapper = action.DynamicWrapper;
//actionWrapper.Topic = "demo/dotnet";
//await client.AddAction("my-action", action);

//var response = await client.GetActionIds();
//foreach (var id in response)
//{
//    Console.WriteLine("- " + id);
//}

//var response = await client.GetAction("my-action");
//var action = response.Action;
//Console.WriteLine("Action Type: {0}", action.Type);
//if (action is ShellAction shellAction)
//{
//    Console.WriteLine("Command: {0}", shellAction.Command);
//    Console.WriteLine("Arguments: {0}", string.Join(" ", shellAction.Args));
//}

//await client.DeleteAction("my-action");

/*** Export ***/

//await client.ExportAllPanels(new ExportRequest()
//{
//    Path = "full-snapshot-01",
//    Theme = "dark",
//});


//await client.ExportPanel("default", new ExportRequest()
//{
//    Path = "my-snapshots",
//    Name = "my-panel-01",
//    Theme = "dark",
//});


//await client.ExportSlot("default", "main");