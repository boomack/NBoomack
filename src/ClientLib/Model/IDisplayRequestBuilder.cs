using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Boomack.Client.Model
{
    public interface IDisplayRequestBuilder
    {
        IDisplayRequestBuilder Target(string panel = null, string slot = null);

        IDisplayRequestBuilder WithTitle(string title);

        IDisplayRequestBuilder Text(string text, string contentType = "text/plain");

        IDisplayRequestBuilder Blob(byte[] data, string contentType = "application/octet-stream");

        IDisplayRequestBuilder Url(Uri url, string contentType = "application/octet-stream", bool? iFrame = null);

        IDisplayRequestBuilder Stream(Stream stream, string contentType = "application/octet-stream");

        IDisplayRequestBuilder AsMediaType(string contentType);

        IDisplayRequestBuilder WithPreset(string presetId);

        IDisplayRequestBuilder Configure(Action<DisplayOptions> configurer);

        DisplayRequest Build();

    }
}
