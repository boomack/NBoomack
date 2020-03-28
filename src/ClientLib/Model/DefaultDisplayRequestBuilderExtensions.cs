using Boomack.Client.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client.Model
{
    public static class DefaultDisplayRequestBuilderExtensions
    {
        public static IDisplayRequestBuilder Html(
            this IDisplayRequestBuilder builder, string html, bool iFrame = false) => builder
            .Text(html, "text/html")
            .WithOptions(new DisplayOptions { IFrame = iFrame });

        public static IDisplayRequestBuilder Code(
            this IDisplayRequestBuilder builder, string code, string language) => builder
            .Text(code, "test/plain")
            .WithOptions(new DisplayOptions { Syntax = language });

        public static IDisplayRequestBuilder LocalFile(
            this IDisplayRequestBuilder builder, string path, string contentType = "application/octet-stream") => builder
            .Url(new Uri("file:///" + path, UriKind.Absolute), contentType);

        public static IDisplayRequestBuilder LocalTextFile(
            this IDisplayRequestBuilder builder, string path) => builder
            .Url(new Uri("file:///" + path, UriKind.Absolute), "text/plain");

        public static IDisplayRequestBuilder LocalHtmlFile(
            this IDisplayRequestBuilder builder, string path, bool iFrame = true) => builder
            .Url(new Uri("file:///" + path, UriKind.Absolute), "text/html")
            .WithOptions(new DisplayOptions { IFrame = iFrame });

        public static IDisplayRequestBuilder WithOptions(
            this IDisplayRequestBuilder builder, DisplayOptions options) => builder
            .WithOptions(options);

        public static IDisplayRequestBuilder WithOptionSets(
            this IDisplayRequestBuilder builder, params string[] optionSetIds)
        {
            foreach (var optionSetId in optionSetIds)
            {
                builder.WithOptionSet(optionSetId);
            }
            return builder;
        }
    }
}
