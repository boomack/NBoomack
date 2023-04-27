using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json;

namespace Boomack.Client.Model
{
    public abstract class PanelLayout
    {
        public string Title { get; set; }

        public string Theme { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ThemeVariation? ThemeVariation { get; set; }

        public string Style { get; set; }

        public string Script { get; set; }

        public bool? Header { get; set; }

        public bool? HeaderTools { get; set; }

        public bool? ShowLogo { get; set; }

        public bool? Hidden { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public PanelUpdateMode? Update { get; set; }

        public string DefaultSlot { get; set; }

        public abstract string Type { get; }
    }

    public enum ThemeVariation
    {
        [EnumMember(Value = "full")]
        Full,

        [EnumMember(Value = "slim")]
        Slim,
    }

    public enum PanelUpdateMode
    {
        [EnumMember(Value = "auto")]
        Auto,

        [EnumMember(Value = "always")]
        Always,

        [EnumMember(Value = "never")]
        Never,
    }

    public class GridPanelLayout : PanelLayout
    {
        public override string Type => "grid";

        public GridLayout Grid { get; set; }

        public IDictionary<string, GridSlot> Slots { get; set; }
    }

    public class DocumentPanelLayout : PanelLayout
    {
        public override string Type => "document";

        public DocumentLayout Document { get; set; }

        public IDictionary<string, DocumentSlot> Slots { get; set; }
    }

    public class GridLayout
    {
        public int? Columns { get; set; }

        public int? Rows { get; set; }

        public double? Zoom { get; set; }
    }

    public class DocumentLayout
    {
        public Slot SlotTemplate { get; set; }

        public double? Zoom { get; set; }
    }
}