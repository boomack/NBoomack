# Preset Management

Managing presets encompasses the following interactions:

* Listing all preset IDs
* Getting the display options of a preset
* Creating or updating a preset
* Deleting a preset

The following examples assume you already have a configured
@Boomack.Client.BoomackClient
instance in the variable `client`.
See [Get Started](get-started.md) if you do not know how to configure
a @Boomack.Client.BoomackClient instance.

## List Preset IDs

The method @Boomack.Client.BoomackClient.GetPresetIds
returns a @Boomack.Client.Responses.IdListResponse,
which is an enumerable of strings.

```cs
var response = await client.GetPresetIds();
foreach (var id in response)
{
    Console.WriteLine("- " + id);
}
```

## Get Preset

The method @Boomack.Client.BoomackClient.GetPreset(System.String)
returns a @Boomack.Client.Responses.DisplayOptionsResponse.

```cs
var response = await client.GetPreset("my-preset");
var options = response.DisplayOptions;
Console.WriteLine("Text Transformation: {0}", options.Transformation);
Console.WriteLine("Syntax: {0}", options.Syntax);
```

## Create or Update Preset

On the HTTP API level of the Boomack Server,
creating and updating are the same operation.
Both are implemented by an HTTP PUT request.

To make the code using this client library more readable,
however, two methods are available that do the same thing in the background:

* @Boomack.Client.BoomackClient.AddPreset(System.String,Boomack.Client.Model.DisplayOptions)
* @Boomack.Client.BoomackClient.UpdatePreset(System.String,Boomack.Client.Model.DisplayOptions)

```cs
var options = new DisplayOptions()
{
    Transformation = "highlight",
    Syntax = "csharp",
};
await client.AddPreset("my-preset", options);
```

## Delete Preset

For the deletion of a preset you just need the preset ID.

```cs
await client.DeletePreset("my-preset");
```

----
Next: [**Media Type Management**](media-types.md)
