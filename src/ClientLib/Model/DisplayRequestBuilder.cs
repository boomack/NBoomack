using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Boomack.Client.Model
{
    public class DisplayRequestBuilder : IDisplayRequestBuilder
    {
        private readonly DisplayRequest request;

        internal DisplayRequestBuilder()
        {
            request = new DisplayRequest();
            request.Presets = new List<string>();
            request.Options = new DisplayOptions();
        }

        public IDisplayRequestBuilder Target(string panel = null, string slot = null)
        {
            request.Panel = panel;
            request.Slot = slot;
            return this;
        }

        public IDisplayRequestBuilder WithTitle(string title)
        {
            request.Title = title;
            return this;
        }

        public IDisplayRequestBuilder Text(string text, string contentType = "text/plain")
        {
            if (request.Data != null) throw new InvalidOperationException("The content is already specified by a BLOB.");
            if (request.Src != null) throw new InvalidOperationException("The content is already specified by a URL.");
            if (request.Stream != null) throw new InvalidOperationException("The content is already specified by a stream.");
            request.Text = text;
            request.Type = contentType;
            return this;
        }

        public IDisplayRequestBuilder Blob(byte[] data, string contentType = "application/octet-stream")
        {
            if (request.Text != null) throw new InvalidOperationException("The content is already specified by text.");
            if (request.Src != null) throw new InvalidOperationException("The content is already specified by a URL.");
            if (request.Stream != null) throw new InvalidOperationException("The content is already specified by a stream.");
            request.Data = data;
            request.Type = contentType;
            return this;
        }

        public IDisplayRequestBuilder Url(Uri url, string contentType = "application/octet-stream", bool? iFrame = null)
        {
            if (request.Text != null) throw new InvalidOperationException("The content is already specified by text.");
            if (request.Data != null) throw new InvalidOperationException("The content is already specified by a BLOB.");
            if (request.Stream != null) throw new InvalidOperationException("The content is already specified by a stream.");
            request.Src = url;
            request.Type = contentType;
            request.Options.IFrame = iFrame;
            return this;
        }

        public IDisplayRequestBuilder Stream(Stream stream, string contentType = "application/octet-stream")
        {
            if (request.Text != null) throw new InvalidOperationException("The content is already specified by text.");
            if (request.Data != null) throw new InvalidOperationException("The content is already specified by a BLOB.");
            if (request.Src != null) throw new InvalidOperationException("The content is already specified by a URL.");
            request.Stream = stream;
            request.Type = contentType;
            return this;
        }

        public IDisplayRequestBuilder Configure(Action<DisplayOptions> configurer)
        {
            configurer(request.Options);
            return this;
        }

        public IDisplayRequestBuilder WithPreset(string presetId)
        {
            request.Presets.Add(presetId);
            return this;
        }

        public DisplayRequest Build()
        {
            // remove empty collections
            if (request.Options.Requires != null && request.Options.Requires.Count == 0)
            {
                request.Options.Requires = null;
            }
            if (request.Presets != null && request.Presets.Count == 0)
            {
                request.Presets = null;
            }
            // return request
            return request;
        }
    }

}
