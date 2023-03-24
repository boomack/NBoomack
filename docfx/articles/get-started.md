# Getting Started

The minimal example for displaying some content contains the following steps:

1. Creating a @Boomack.Client.BoomackClient instance with a configuration
2. Building and sending a @Boomack.Client.Model.DisplayRequest
3. Disposing the @Boomack.Client.BoomackClient instance, e. g. with the `using` directive

## Basic Style

```cs
using Boomack.Client;
using Boomack.Client.Model;

var config = new ClientConfiguration()
{
    ServerUrl = new Uri("http://127.0.0.1:3000"),
    Token = null,
};
using var client = new BoomackClient(config);

var request = new DisplayRequest()
{
    Panel = "default",
    Text = "Hello World!",
    Type = "text/plain",
};
var response = await client.Display(request);
if (!response.Success)
{
    Console.Error.WriteLine("HTTP Response Status {0}", response.StatusCode);
    Console.Error.WriteLine(response.Content);
}
```

## Fluent Style

```cs
using Boomack.Client;

using var client = BoomackClient.Builder
    .For("http://127.0.0.1:3000")
    .WithToken(null)
    .BuildClient();

var response = await client.Display(builder => builder
    .Target(panel: "default")
    .Text("Hello World!"));

if (!response.Success)
{
    Console.Error.WriteLine("HTTP Response Status {0}", response.StatusCode);
    Console.Error.WriteLine(response.Content);
}
```

----
Next: [**Client Configuration**](client-config.md)
