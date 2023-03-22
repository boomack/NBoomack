using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Boomack.Client.Model
{
    public class DisplayRequestBuilder : IDisplayRequestBuilder
    {
        private readonly DisplayRequest _request;

        private readonly Func<string, string, string> _mediaTypeLookup = null;

        internal DisplayRequestBuilder(Func<string, string, string> mediaTypeLookup = null)
        {
            _request = new DisplayRequest
            {
                Presets = new List<string>(),
                Options = new DisplayOptions()
            };
            _mediaTypeLookup = mediaTypeLookup;
            if (_mediaTypeLookup == null)
            {
                _mediaTypeLookup = DefaultMediaTypeMapping.Instance.LookupMediaType;
            }
        }

        public string LookupMediaType(string filename, string mainType = null) 
            => _mediaTypeLookup(filename, mainType);

        public IDisplayRequestBuilder Target(string panel = null, string slot = null)
        {
            _request.Panel = panel;
            _request.Slot = slot;
            return this;
        }

        public IDisplayRequestBuilder WithTitle(string title)
        {
            _request.Title = title;
            return this;
        }

        public IDisplayRequestBuilder AsMediaType(string contentType)
        {
            _request.Type = contentType;
            return this;
        }

        public IDisplayRequestBuilder Text(string text, string contentType = "text/plain")
        {
            if (_request.Data != null) throw new InvalidOperationException("The content is already specified by a BLOB.");
            if (_request.Src != null) throw new InvalidOperationException("The content is already specified by a URL.");
            if (_request.Stream != null) throw new InvalidOperationException("The content is already specified by a stream.");
            _request.Text = text;
            _request.Type = contentType;
            return this;
        }

        public IDisplayRequestBuilder Blob(byte[] data, string contentType = "application/octet-stream")
        {
            if (_request.Text != null) throw new InvalidOperationException("The content is already specified by text.");
            if (_request.Src != null) throw new InvalidOperationException("The content is already specified by a URL.");
            if (_request.Stream != null) throw new InvalidOperationException("The content is already specified by a stream.");
            _request.Data = data;
            _request.Type = contentType;
            return this;
        }

        public IDisplayRequestBuilder Url(Uri url, string contentType = "application/octet-stream", bool? iFrame = null)
        {
            if (_request.Text != null) throw new InvalidOperationException("The content is already specified by text.");
            if (_request.Data != null) throw new InvalidOperationException("The content is already specified by a BLOB.");
            if (_request.Stream != null) throw new InvalidOperationException("The content is already specified by a stream.");
            _request.Src = url;
            _request.Type = contentType;
            _request.Options.IFrame = iFrame;
            return this;
        }

        public IDisplayRequestBuilder Stream(Stream stream, string contentType = "application/octet-stream")
        {
            if (_request.Text != null) throw new InvalidOperationException("The content is already specified by text.");
            if (_request.Data != null) throw new InvalidOperationException("The content is already specified by a BLOB.");
            if (_request.Src != null) throw new InvalidOperationException("The content is already specified by a URL.");
            _request.Stream = stream;
            _request.Type = contentType;
            return this;
        }

        public IDisplayRequestBuilder Configure(Action<DisplayOptions> configurer)
        {
            configurer(_request.Options);
            return this;
        }

        public IDisplayRequestBuilder WithPreset(string presetId)
        {
            _request.Presets.Add(presetId);
            return this;
        }

        public DisplayRequest Build()
        {
            // remove empty collections
            if (_request.Options.Requires != null && _request.Options.Requires.Count == 0)
            {
                _request.Options.Requires = null;
            }
            if (_request.Presets != null && _request.Presets.Count == 0)
            {
                _request.Presets = null;
            }
            // return request
            return _request;
        }
    }

}
