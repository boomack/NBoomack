using Boomack.Client.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Boomack.Client
{
    public static class DefaultDisplayRequestBuilderExtensions
    {
        #region Display Content

        public static IDisplayRequestBuilder Json<T>(
            this IDisplayRequestBuilder builder, T data, string contentType = "application/json",
            JsonSerializerSettings jsonSettings = null) => builder
                .Text(JsonConvert.SerializeObject(data, jsonSettings), contentType);

        public static IDisplayRequestBuilder Html(
            this IDisplayRequestBuilder builder, string html, bool? iFrame = null) => builder
                .Text(html, "text/html")
                .Configure(options => { options.IFrame = iFrame; });

        public static IDisplayRequestBuilder Code(
            this IDisplayRequestBuilder builder, string text, string language = null) => builder
            .Text(text, "text/plain")
            .Highlight(language);

        public static IDisplayRequestBuilder Image(
            this IDisplayRequestBuilder builder, Stream stream, CommonImageType type,
            ScaleMode? scale = null, Alignment? align = null, CacheMode? cache = null) => builder
            .Stream(stream, GetCommonImageType(type))
            .Configure(options =>
            {
                options.Cache = cache;
                options.Scale = scale;
                options.Align = align;
            });

        public static IDisplayRequestBuilder Image(
            this IDisplayRequestBuilder builder, byte[] data, CommonImageType type,
            ScaleMode? scale = null, Alignment? align = null, CacheMode? cache = null) => builder
            .Image(new MemoryStream(data), type,
                scale: scale, align: align, cache: cache);

        public static IDisplayRequestBuilder Audio(
            this IDisplayRequestBuilder builder, Stream stream, CommonAudioType type,
            CacheMode? cache = null,
            bool? mediaControls = null, bool? autoplay = true, bool? loop = null) => builder
            .Stream(stream, GetCommonAudioType(type))
            .Configure(options =>
            {
                options.Cache = cache;
            })
            .ConfigureDynamic(options =>
            {
                if (mediaControls.HasValue) options.mediaControls = mediaControls.Value;
                if (autoplay.HasValue) options.autoplay = autoplay.Value;
                if (loop.HasValue) options.loop = loop.Value;
            });

        public static IDisplayRequestBuilder Audio(
            this IDisplayRequestBuilder builder, byte[] data, CommonAudioType type,
            CacheMode? cache = null,
            bool? mediaControls = null, bool? autoplay = true, bool? loop = null) => builder
            .Audio(new MemoryStream(data), type,
                cache: cache, mediaControls: mediaControls, autoplay: autoplay, loop: loop);

        public static IDisplayRequestBuilder Video(
            this IDisplayRequestBuilder builder, Stream stream, CommonVideoType type,
            ScaleMode? scale = null, Alignment? align = null, CacheMode? cache = null,
            bool? mediaControls = null, bool? autoplay = true, bool? loop = null, bool? muted = null) => builder
            .Stream(stream, GetCommonVideoType(type))
            .Configure(options =>
            {
                options.Cache = cache;
                options.Scale = scale;
                options.Align = align;
            })
            .ConfigureDynamic(options =>
            {
                if (mediaControls.HasValue) options.mediaControls = mediaControls.Value;
                if (autoplay.HasValue) options.autoplay = autoplay.Value;
                if (loop.HasValue) options.loop = loop.Value;
                if (muted.HasValue) options.muted = muted.Value;
            });

        public static IDisplayRequestBuilder Video(
            this IDisplayRequestBuilder builder, byte[] data, CommonVideoType type,
            ScaleMode? scale = null, Alignment? align = null, CacheMode? cache = null,
            bool? mediaControls = null, bool? autoplay = true, bool? loop = null, bool? muted = null) => builder
            .Video(new MemoryStream(data), type,
                scale: scale, align: align, cache: cache,
                mediaControls: mediaControls, autoplay: autoplay, loop: loop, muted: muted);

        public static IDisplayRequestBuilder ServerFile(
            this IDisplayRequestBuilder builder, string path, string contentType = "application/octet-stream") => builder
            .Url(new Uri("file:///" + path, UriKind.Absolute), contentType);

        public static IDisplayRequestBuilder ServerTextFile(
            this IDisplayRequestBuilder builder, string path) => builder
            .ServerFile(path, "text/plain");

        public static IDisplayRequestBuilder ServerCodeFile(
            this IDisplayRequestBuilder builder, string path, string language = null) => builder
            .ServerTextFile(path)
            .Highlight(language);

        public static IDisplayRequestBuilder ServerHtmlFile(
            this IDisplayRequestBuilder builder, string path, bool? iFrame = null) => builder
            .ServerFile(path, "text/html")
            .Configure(options => { options.IFrame = iFrame; });

        public static IDisplayRequestBuilder ServerImageFile(
            this IDisplayRequestBuilder builder, string path, string contentType = null,
            ScaleMode? scale = null, Alignment? align = null, CacheMode? cache = null) => builder
            .ServerFile(path, contentType ?? GuessImageType(path))
            .Configure(options =>
            {
                options.Cache = cache;
                options.Scale = scale;
                options.Align = align;
            });

        public static IDisplayRequestBuilder ServerAudioFile(
            this IDisplayRequestBuilder builder, string path, string contentType = null,
            CacheMode? cache = null,
            bool? mediaControls = null, bool? autoplay = true, bool? loop = null) => builder
            .ServerFile(path, contentType ?? GuessAudioType(path))
            .Configure(options =>
            {
                options.Cache = cache;
            })
            .ConfigureDynamic(options =>
            {
                if (mediaControls.HasValue) options.mediaControls = mediaControls.Value;
                if (autoplay.HasValue) options.autoplay = autoplay.Value;
                if (loop.HasValue) options.loop = loop.Value;
            });

        public static IDisplayRequestBuilder ServerVideoFile(
            this IDisplayRequestBuilder builder, string path, string contentType = null,
            ScaleMode? scale = null, Alignment? align = null, CacheMode? cache = null,
            bool? mediaControls = null, bool? autoplay = true, bool? loop = null, bool? muted = null) => builder
            .ServerFile(path, contentType ?? GuessVideoType(path))
            .Configure(options =>
            {
                options.Cache = cache;
                options.Scale = scale;
                options.Align = align;
            })
            .ConfigureDynamic(options =>
            {
                if (mediaControls.HasValue) options.mediaControls = mediaControls.Value;
                if (autoplay.HasValue) options.autoplay = autoplay.Value;
                if (loop.HasValue) options.loop = loop.Value;
                if (muted.HasValue) options.muted = muted.Value;
            });

        public static IDisplayRequestBuilder LocalFile(
            this IDisplayRequestBuilder builder, string path, string contentType = "application/octet-stream", CacheMode? cacheMode = null)
        {
            var s = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            return builder
                .Stream(s, contentType)
                .WithCache(cacheMode);
        }

        public static IDisplayRequestBuilder LocalTextFile(
            this IDisplayRequestBuilder builder, string path) => builder
            .LocalFile(path, "text/plain");

        public static IDisplayRequestBuilder LocalCodeFile(
            this IDisplayRequestBuilder builder, string path, string language = null) => builder
            .LocalTextFile(path)
            .Highlight(language);

        public static IDisplayRequestBuilder LocalHtmlFile(
            this IDisplayRequestBuilder builder, string path, bool? iFrame = null) => builder
            .LocalFile(path, "text/html")
            .Configure(options => { options.IFrame = iFrame; });

        public static IDisplayRequestBuilder LocalImageFile(
            this IDisplayRequestBuilder builder, string path, string contentType = null,
            ScaleMode? scale = null, Alignment? align = null, CacheMode? cache = null) => builder
            .LocalFile(path, contentType ?? GuessImageType(path))
            .Configure(options =>
            {
                options.Cache = cache;
                options.Scale = scale;
                options.Align = align;
            });

        public static IDisplayRequestBuilder LocalAudioFile(
            this IDisplayRequestBuilder builder, string path, string contentType = null,
            CacheMode? cache = null,
            bool? mediaControls = null, bool? autoplay = true, bool? loop = null) => builder
            .LocalFile(path, contentType ?? GuessAudioType(path))
            .Configure(options =>
            {
                options.Cache = cache;
            })
            .ConfigureDynamic(options =>
            {
                if (mediaControls.HasValue) options.mediaControls = mediaControls.Value;
                if (autoplay.HasValue) options.autoplay = autoplay.Value;
                if (loop.HasValue) options.loop = loop.Value;
            });

        public static IDisplayRequestBuilder LocalVideoFile(
            this IDisplayRequestBuilder builder, string path, string contentType = null,
            ScaleMode? scale = null, Alignment? align = null, CacheMode? cache = null,
            bool? mediaControls = null, bool? autoplay = true, bool? loop = null, bool? muted = null) => builder
            .LocalFile(path, contentType ?? GuessVideoType(path))
            .Configure(options =>
            {
                options.Cache = cache;
                options.Scale = scale;
                options.Align = align;
            })
            .ConfigureDynamic(options =>
            {
                if (mediaControls.HasValue) options.mediaControls = mediaControls.Value;
                if (autoplay.HasValue) options.autoplay = autoplay.Value;
                if (loop.HasValue) options.loop = loop.Value;
                if (muted.HasValue) options.muted = muted.Value;
            });

        #endregion

        #region Media Types

        private static string GetCommonImageType(CommonImageType type)
        {
            switch (type)
            {
                case CommonImageType.Bmp:
                    return "image/bmp";
                case CommonImageType.Emf:
                    return "image/emf";
                case CommonImageType.Gif:
                    return "image/gif";
                case CommonImageType.Heif:
                    return "image/heif";
                case CommonImageType.Jpeg:
                    return "image/jpeg";
                case CommonImageType.Jpeg2000:
                    return "image/jp2";
                case CommonImageType.Png:
                    return "image/png";
                case CommonImageType.Svg:
                    return "image/svg+xml";
                case CommonImageType.Tiff:
                    return "image/tiff";
                case CommonImageType.Wmf:
                    return "image/wmf";
                default:
                    return "image/x-unknown";
            }
        }

        private static string GuessImageType(string path)
        {
            switch (Path.GetExtension(path)?.ToLowerInvariant())
            {
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".gif":
                    return "image/gif";
                case ".svg":
                    return "image/svg+xml";
                case ".tif":
                case ".tiff":
                    return "image/tiff";
                case ".heif":
                    return "image/heif";
                case ".heic":
                    return "image/heic";
                case ".bmp":
                    return "image/bmp";
                case ".jp2":
                    return "image/jp2";
                case ".wmf":
                    return "image/wmf";
                case ".emf":
                    return "image/emf";
                default:
                    return "image/x-unknown";
            }
        }

        private static string GetCommonAudioType(CommonAudioType type)
        {
            switch (type)
            {
                case CommonAudioType._3gpp:
                    return "audio/3gpp";
                case CommonAudioType._3gpp2:
                    return "audio/3gpp2";
                case CommonAudioType.Aac:
                    return "audio/aac";
                case CommonAudioType.Ac3:
                    return "audio/ac3";
                case CommonAudioType.Aiff:
                    return "audio/x-aiff";
                case CommonAudioType.Au:
                    return "audio/basic";
                case CommonAudioType.Flac:
                    return "audio/flac";
                case CommonAudioType.Midi:
                    return "audio/x-midi";
                case CommonAudioType.Mp3:
                    return "audio/mpeg";
                case CommonAudioType.Mp4:
                    return "audio/mp4";
                case CommonAudioType.Ogg:
                    return "audio/ogg";
                case CommonAudioType.Opus:
                    return "audio/opus";
                case CommonAudioType.Snd:
                    return "audio/basic";
                case CommonAudioType.Vox:
                    return "audio/voxware";
                case CommonAudioType.Wav:
                    return "audio/wav";
                case CommonAudioType.Webm:
                    return "audio/webm";
                case CommonAudioType.Wma:
                    return "audio/x-ms-wma";
                default:
                    return "audio/x-unknown";
            }
        }

        private static string GuessAudioType(string path)
        {
            switch (Path.GetExtension(path)?.ToLowerInvariant())
            {
                case ".mp3":
                case ".mpa":
                    return "audio/mpeg";
                case ".m4a":
                case ".mp4":
                    return "audio/mp4";
                case ".aac":
                    return "audio/aac";
                case ".wma":
                    return "audio/x-ms-wma";
                case ".ac3":
                    return "audio/ac3";
                case ".oga":
                case ".ogg":
                    return "audio/ogg";
                case ".opus":
                    return "audio/opus";
                case ".weba":
                case ".webm":
                    return "audio/webm";
                case ".flac":
                    return "audio/flac";
                case ".wav":
                    return "audio/wav";
                case ".3gp":
                    return "audio/3gpp";
                case ".3g2":
                    return "audio/3gpp2";
                case ".vox":
                    return "audio/voxware";
                case ".mid":
                case ".midi":
                    return "audio/x-midi";
                case ".au":
                case ".snd":
                    return "audio/basic";
                case ".aif":
                case ".aiff":
                case ".aifc":
                    return "audio/x-aiff";
                default:
                    return "audio/x-unknown";
            }
        }

        private static string GetCommonVideoType(CommonVideoType type)
        {
            switch (type)
            {
                case CommonVideoType._3gpp:
                    return "video/3gpp";
                case CommonVideoType._3gpp2:
                    return "video/3gpp2";
                case CommonVideoType.Avi:
                    return "video/x-msvideo";
                case CommonVideoType.Flv:
                    return "video/x-flv";
                case CommonVideoType.Mjpeg:
                    return "video/jpeg";
                case CommonVideoType.Mjpeg2000:
                    return "video/jp2";
                case CommonVideoType.Mp2t:
                    return "video/MP2T";
                case CommonVideoType.Mp4:
                    return "video/mp4";
                case CommonVideoType.Mpeg:
                    return "video/mpeg";
                case CommonVideoType.Ogg:
                    return "video/ogg";
                case CommonVideoType.Quicktime:
                    return "video/quicktime";
                case CommonVideoType.Webm:
                    return "video/webm";
                case CommonVideoType.Wmv:
                    return "video/x-ms-wmv";
                default:
                    return "video/x-unknown";
            }
        }

        private static string GuessVideoType(string path)
        {
            switch (Path.GetExtension(path)?.ToLowerInvariant())
            {
                case ".avi":
                    return "video/x-msvideo";
                case ".wmv":
                    return "video/x-ms-wmv";
                case ".mp4":
                    return "video/mp4";
                case ".mpv":
                    return "video/mpv";
                case ".flv":
                    return "video/x-flv";
                case ".mpg":
                case ".mpeg":
                    return "video/mpeg";
                case ".ts":
                    return "video/MP2T";
                case ".mov":
                    return "video/quicktime";
                case ".webm":
                    return "video/webm";
                case ".ogv":
                case ".ogg":
                    return "video/ogg";
                case ".3gp":
                    return "video/3gpp";
                case ".3g2":
                    return "video/3gpp2";
                case ".mpjg":
                case ".mjpeg":
                    return "video/JPEG";
                case ".mj2":
                    return "video/mj2";
                default:
                    return "video/x-unknown";
            }
        }

        #endregion

        #region Presets

        public static IDisplayRequestBuilder WithPresets(
            this IDisplayRequestBuilder builder, params string[] presetIds) => builder
            .WithPresets((IEnumerable<string>)presetIds);

        public static IDisplayRequestBuilder WithPresets(
            this IDisplayRequestBuilder builder, IEnumerable<string> presetIds)
        {
            foreach (var presetId in presetIds)
            {
                builder.WithPreset(presetId);
            }
            return builder;
        }

        #endregion Presets

        #region Display Options

        public static IDisplayRequestBuilder ConfigureDynamic(
            this IDisplayRequestBuilder builder, Action<dynamic> configurer) => builder
            .Configure(target => configurer(target.DynamicWrapper));

        public static IDisplayRequestBuilder WithOption(
            this IDisplayRequestBuilder builder, string name, object value) => builder
            .Configure(target =>
            {
                target[name] = value;
            });

        public static IDisplayRequestBuilder WithOptions(
            this IDisplayRequestBuilder builder, IDictionary<string, object> options) => builder
            .Configure(target =>
            {
                foreach (var kvp in options)
                {
                    target[kvp.Key] = kvp.Value;
                }
            });

        public static IDisplayRequestBuilder WithTransformation(
            this IDisplayRequestBuilder builder, string transformation) => builder
            .Configure(options => { options.Transformation = transformation; });

        public static IDisplayRequestBuilder Highlight(
            this IDisplayRequestBuilder builder, string language) => builder
            .Configure(options =>
            {
                if (language != null) options.Transformation = null;
                options.Syntax = language;
            });

        public static IDisplayRequestBuilder InIFrame(
           this IDisplayRequestBuilder builder, bool iFrame = true) => builder
            .Configure(options => { options.IFrame = iFrame; });

        public static IDisplayRequestBuilder WithCache(
            this IDisplayRequestBuilder builder, CacheMode? cacheMode) => builder
            .Configure(options => { options.Cache = cacheMode; });

        public static IDisplayRequestBuilder WithRenderer(
            this IDisplayRequestBuilder builder, string renderer) => builder
            .Configure(options => { options.Renderer = renderer; });

        public static IDisplayRequestBuilder Prepend(
            this IDisplayRequestBuilder builder) => builder
            .Configure(options => { options.Extend = ExtensionMode.Begin; });

        public static IDisplayRequestBuilder Append(
            this IDisplayRequestBuilder builder) => builder
            .Configure(options => { options.Extend = ExtensionMode.End; });

        public static IDisplayRequestBuilder ExtendAt(
            this IDisplayRequestBuilder builder, ExtensionMode extensionMode) => builder
            .Configure(options => { options.Extend = extensionMode; });

        public static IDisplayRequestBuilder Scale(
            this IDisplayRequestBuilder builder, ScaleMode scaleMode) => builder
            .Configure(options => { options.Scale = scaleMode; });

        public static IDisplayRequestBuilder Align(
            this IDisplayRequestBuilder builder, Alignment alignment) => builder
            .Configure(options => { options.Align = alignment; });

        public static IDisplayRequestBuilder WithBackground(
            this IDisplayRequestBuilder builder, string cssBackground) => builder
            .Configure(options => { options.Background = cssBackground; });

        public static IDisplayRequestBuilder Debug(
            this IDisplayRequestBuilder builder, bool debug = true) => builder
            .Configure(options => { options.Debug = debug; });

        #endregion
    }
}

namespace Boomack.Client.Model
{
    public enum CommonImageType
    {
        Unknown = 0,
        Bmp,
        Emf,
        Gif,
        Heif,
        Jpeg,
        Jpeg2000,
        Png,
        Svg,
        Tiff,
        Wmf,
    }

    public enum CommonAudioType
    {
        Unknown = 0,
        _3gpp,
        _3gpp2,
        Aac,
        Ac3,
        Aiff,
        Au,
        Flac,
        Midi,
        Mp3,
        Mp4,
        Ogg,
        Opus,
        Snd,
        Vox,
        Wav,
        Webm,
        Wma,
    }

    public enum CommonVideoType
    {
        Unknown = 0,
        _3gpp,
        _3gpp2,
        Avi,
        Flv,
        Mjpeg,
        Mjpeg2000,
        Mp2t,
        Mp4,
        Mpeg,
        Ogg,
        Quicktime,
        Webm,
        Wmv,
    }
}
