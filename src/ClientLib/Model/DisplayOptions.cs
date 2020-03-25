using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client.Model
{
    public class DisplayOptions : Dictionary<string, object>
    {
        public DisplayOptions()
        {
        }

        public DisplayOptions(IDictionary<string, object> source) : base(source)
        {
        }

        private T GetTyped<T>(string key, T def)
            => TryGetValue(key, out object value) ? (T)value : def;

        public string Transformation
        {
            get => GetTyped<string>("transformation", null);
            set => this["transformation"] = value;
        }

        public string Syntax
        {
            get => GetTyped<string>("syntax", null);
            set => this["syntax"] = value;
        }

        public bool? IFrame
        {
            get => GetTyped<bool?>("iframe", null);
            set => this["iframe"] = value;
        }

        public CacheMode Cache
        {
            get
            {
                var value = GetTyped<string>("cache", null);
                if (value == null) return CacheMode.Auto;
                switch (value)
                {
                    case "memory": return CacheMode.Memory;
                    case "file": return CacheMode.File;
                    default: return CacheMode.None;
                }
            }
            set {
                switch (value)
                {
                    case CacheMode.Memory:
                        this["cache"] = "memory";
                        break;
                    case CacheMode.File:
                        this["cache"] = "file";
                        break;
                    case CacheMode.None:
                        this["cache"] = "none";
                        break;
                    default:
                        Remove("cache");
                        break;
                }
            }
        }

        public bool? Embed
        {
            get => GetTyped<bool?>("embed", null);
            set => this["embed"] = value;
        }

        public string Renderer
        {
            get => GetTyped<string>("renderer", null);
            set => this["renderer"] = value;
        }

        public ExtensionMode Extension
        {
            get
            {
                var value = GetTyped<string>("extension", null);
                if (value == null) return ExtensionMode.None;
                switch (value)
                {
                    case "begin": return ExtensionMode.Begin;
                    case "end": return ExtensionMode.End;
                    default: return ExtensionMode.None;
                }
            }
            set
            {
                switch (value)
                {
                    case ExtensionMode.Begin:
                        this["extension"] = "begin";
                        break;
                    case ExtensionMode.End:
                        this["extension"] = "end";
                        break;
                    default:
                        Remove("extension");
                        break;
                }
            }
        }

        public string[] Requires
        {
            get => GetTyped<string[]>("requires", Array.Empty<string>());
            set => this["requires"] = value;
        }

        public ScaleMode Scale
        {
            get
            {
                var value = GetTyped<string>("scale", null);
                if (value == null) return ScaleMode.None;
                switch (value)
                {
                    case "cover": return ScaleMode.Cover;
                    case "fill": return ScaleMode.Fill;
                    case "contain": return ScaleMode.Contain;
                    case "scale-down": return ScaleMode.ScaleDown;
                    default: return ScaleMode.None;
                }
            }
            set
            {
                switch (value)
                {
                    case ScaleMode.Cover:
                        this["scale"] = "cover";
                        break;
                    case ScaleMode.Fill:
                        this["scale"] = "fill";
                        break;
                    case ScaleMode.Contain:
                        this["contain"] = "contain";
                        break;
                    case ScaleMode.ScaleDown:
                        this["scale"] = "scale-down";
                        break;
                    default:
                        Remove("scale");
                        break;
                }
            }
        }

        public Align Align
        {
            get
            {
                var value = GetTyped<string>("align", null);
                if (value == null) return Align.None;
                switch (value)
                {
                    case "top left": return Align.TopLeft;
                    case "top center": return Align.TopCenter;
                    case "top right": return Align.TopRight;
                    case "middle left": return Align.MiddleLeft;
                    case "middle center": return Align.MiddleCenter;
                    case "middle right": return Align.MiddleRight;
                    case "bottom left": return Align.BottomLeft;
                    case "bottom center": return Align.BottomCenter;
                    case "bottom right": return Align.BottomRight;
                    default: return Align.None;
                }
            }
            set
            {
                switch (value)
                {
                    case Align.TopLeft:
                        this["align"] = "top left";
                        break;
                    case Align.TopCenter:
                        this["align"] = "top center";
                        break;
                    case Align.TopRight:
                        this["align"] = "top right";
                        break;
                    case Align.MiddleLeft:
                        this["align"] = "middle left";
                        break;
                    case Align.MiddleCenter:
                        this["align"] = "middle center";
                        break;
                    case Align.MiddleRight:
                        this["align"] = "middle right";
                        break;
                    case Align.BottomLeft:
                        this["align"] = "bottom left";
                        break;
                    case Align.BottomCenter:
                        this["align"] = "bottom center";
                        break;
                    case Align.BottomRight:
                        this["align"] = "bottom right";
                        break;
                    default:
                        Remove("align");
                        break;
                }
            }
        }

        public string Background
        {
            get => GetTyped<string>("background", null);
            set => this["background"] = value;
        }

        public bool? Debug
        {
            get => GetTyped<bool?>("debug", null);
            set => this["debug"] = value;
        }

    }

    public enum CacheMode
    {
        Auto,
        Memory,
        File,
        None,
    }

    public enum ExtensionMode
    {
        Begin,
        End,
        None,
    }

    public enum ScaleMode
    {
        None,
        Cover,
        Fill,
        Contain,
        ScaleDown,
    }

    public enum Align
    {
        None,
        TopLeft,
        TopCenter,
        TopRight,
        MiddleLeft,
        MiddleCenter,
        MiddleRight,
        BottomLeft,
        BottomCenter,
        BottomRight,
    }

}
