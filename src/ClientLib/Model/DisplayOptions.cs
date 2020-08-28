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

        private DynamicDictionaryWrapper _dynamicWrapper;

        public dynamic DynamicWrapper
        {
            get
            {
                if (_dynamicWrapper == null)
                {
                    _dynamicWrapper = new DynamicDictionaryWrapper(this);
                }
                return (dynamic)_dynamicWrapper;
            }
        }

        private T GetTyped<T>(string key, T def)
            => TryGetValue(key, out object value) ? (T)value : def;

        private void SetOrRemove(string key, object value)
        {
            if (value != null)
                this[key] = value;
            else
                Remove(key);
        }

        public string Transformation
        {
            get => GetTyped<string>("transformation", null);
            set => SetOrRemove("transformation", value);
        }

        public string Syntax
        {
            get => GetTyped<string>("syntax", null);
            set => SetOrRemove("syntax", value);
        }

        public bool? IFrame
        {
            get => GetTyped<bool?>("iframe", null);
            set => SetOrRemove("iframe", value);
        }

        public CacheMode? Cache
        {
            get
            {
                var value = GetTyped<string>("cache", null);
                if (value == null) return null;
                switch (value)
                {
                    case "auto": return CacheMode.Auto;
                    case "embed": return CacheMode.Embed;
                    case "memory": return CacheMode.Memory;
                    case "file": return CacheMode.File;
                    case "none": return CacheMode.None;
                    default: return null;
                }
            }
            set
            {
                switch (value)
                {
                    case CacheMode.Auto:
                        this["cache"] = "auto";
                        break;
                    case CacheMode.Embed:
                        this["cache"] = "embed";
                        break;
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

        public string Renderer
        {
            get => GetTyped<string>("renderer", null);
            set => SetOrRemove("renderer", value);
        }

        public ExtensionMode? Extension
        {
            get
            {
                var value = GetTyped<string>("extension", null);
                if (value == null) return null;
                switch (value)
                {
                    case "begin": return ExtensionMode.Begin;
                    case "end": return ExtensionMode.End;
                    case "no": return ExtensionMode.No;
                    default: return null;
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
                    case ExtensionMode.No:
                        this["extension"] = "no";
                        break;
                    default:
                        Remove("extension");
                        break;
                }
            }
        }

        public IList<string> Requires
        {
            get => GetTyped<IList<string>>("requires", null);
            set => SetOrRemove("requires", value);
        }

        public ScaleMode? Scale
        {
            get
            {
                var value = GetTyped<string>("scale", null);
                if (value == null) return null;
                switch (value)
                {
                    case "none": return ScaleMode.None;
                    case "auto": return ScaleMode.Auto;
                    case "cover": return ScaleMode.Cover;
                    case "fill": return ScaleMode.Fill;
                    case "contain": return ScaleMode.Contain;
                    case "scale-down": return ScaleMode.ScaleDown;
                    default: return null;
                }
            }
            set
            {
                switch (value)
                {
                    case ScaleMode.None:
                        this["scale"] = "none";
                        break;
                    case ScaleMode.Auto:
                        this["scale"] = "auto";
                        break;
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

        public Alignment? Align
        {
            get
            {
                var value = GetTyped<string>("align", null);
                if (value == null) return null;
                switch (value)
                {
                    case "top left": return Alignment.TopLeft;
                    case "top center": return Alignment.TopCenter;
                    case "top right": return Alignment.TopRight;
                    case "middle left": return Alignment.MiddleLeft;
                    case "middle center": return Alignment.MiddleCenter;
                    case "middle right": return Alignment.MiddleRight;
                    case "bottom left": return Alignment.BottomLeft;
                    case "bottom center": return Alignment.BottomCenter;
                    case "bottom right": return Alignment.BottomRight;
                    default: return null;
                }
            }
            set
            {
                switch (value)
                {
                    case Alignment.TopLeft:
                        this["align"] = "top left";
                        break;
                    case Alignment.TopCenter:
                        this["align"] = "top center";
                        break;
                    case Alignment.TopRight:
                        this["align"] = "top right";
                        break;
                    case Alignment.MiddleLeft:
                        this["align"] = "middle left";
                        break;
                    case Alignment.MiddleCenter:
                        this["align"] = "middle center";
                        break;
                    case Alignment.MiddleRight:
                        this["align"] = "middle right";
                        break;
                    case Alignment.BottomLeft:
                        this["align"] = "bottom left";
                        break;
                    case Alignment.BottomCenter:
                        this["align"] = "bottom center";
                        break;
                    case Alignment.BottomRight:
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
            set => SetOrRemove("background", value);
        }

        public bool? Debug
        {
            get => GetTyped<bool?>("debug", null);
            set => SetOrRemove("debug", value);
        }
    }

    public enum CacheMode
    {
        Auto,
        Embed,
        Memory,
        File,
        None,
    }

    public enum ExtensionMode
    {
        Begin,
        End,
        No,
    }

    public enum ScaleMode
    {
        None,
        Auto,
        Cover,
        Fill,
        Contain,
        ScaleDown,
    }

    public enum Alignment
    {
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
