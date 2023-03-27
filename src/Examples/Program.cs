using Boomack.Client;
using Boomack.Client.Model;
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

/*** Default Client for Following Requests ***/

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
