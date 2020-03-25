using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client.Model
{
    public class DisplayRequestBuilder
    {
        private readonly DisplayRequest request;

        internal DisplayRequestBuilder()
        {
            request = new DisplayRequest();
            request.Options = new List<object>();
        }

        public DisplayRequestBuilder Target(string panel = null, string slot = null)
        {
            request.Panel = panel;
            request.Slot = slot;
            return this;
        }

        public DisplayRequestBuilder Text(string text)
        {
            request.Text = text;
            request.Data = null;
            request.Src = null;
            request.Type = "text/plain";
            return this;
        }

        public DisplayRequestBuilder Html(string html)
        {
            request.Text = html;
            request.Data = null;
            request.Src = null;
            request.Type = "text/html";
            return this;
        }

        public DisplayRequestBuilder Code(string code, string language)
        {
            request.Text = code;
            request.Data = null;
            request.Src = null;
            request.Type = "text/plain";
            return WithOptions(new DisplayOptions { Syntax = language });
        }

        public DisplayRequestBuilder Blob(byte[] data, string mimeType)
        {
            request.Text = null;
            request.Data = data;
            request.Src = null;
            request.Type = mimeType;
            return this;
        }

        public DisplayRequestBuilder LocalTextFile(string path)
        {
            request.Text = null;
            request.Data = null;
            request.Src = new Uri("file:///" + path, UriKind.Absolute);
            request.Type = "text/plain";
            return this;
        }

        public DisplayRequestBuilder LocalHtmlFile(string path, bool iFrame)
        {
            request.Text = null;
            request.Data = null;
            request.Src = new Uri("file:///" + path, UriKind.Absolute);
            request.Type = "text/html";
            return WithOptions(new DisplayOptions { IFrame = iFrame });
        }

        public DisplayRequestBuilder LocalFile(string path, string mimeType)
        {
            request.Text = null;
            request.Data = null;
            request.Src = new Uri("file:///" + path, UriKind.Absolute);
            request.Type = mimeType;
            return this;
        }

        public DisplayRequestBuilder Url(Uri url, string mimeType)
        {
            request.Text = null;
            request.Data = null;
            request.Src = url;
            request.Type = mimeType;
            return this;
        }

        public DisplayRequestBuilder WithOptions(DisplayOptions options)
        {
            request.Options.Add(options);
            return this;
        }

        public DisplayRequestBuilder WithOptions(IDictionary<string, object> options)
        {
            request.Options.Add(options);
            return this;
        }

        public DisplayRequestBuilder WithOptionSets(params string[] optionSetIds)
        {
            foreach (var optionSetId in optionSetIds)
            {
                request.Options.Add(optionSetId);
            }
            return this;
        }

        public DisplayRequest Build()
        {
            if (request.Options.Count == 0) request.Options = null;
            return request;
        }
    }

}
