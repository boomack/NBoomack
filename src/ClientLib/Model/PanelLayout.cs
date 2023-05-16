using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Boomack.Client.Model
{
    public abstract class PanelLayout : IEquatable<PanelLayout>
    {
        public string Title { get; set; }

        public string Theme { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ThemeVariation? ThemeVariation { get; set; }

        public string Style { get; set; }

        public string Script { get; set; }

        public IList<string> Requires { get; set; }

        public bool? Header { get; set; }

        public bool? HeaderTools { get; set; }

        public bool? ShowLogo { get; set; }

        public bool? Hidden { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public PanelUpdateMode? Update { get; set; }

        public string DefaultSlot { get; set; }

        public abstract string Type { get; }

        public override bool Equals(object obj) => Equals(obj as PanelLayout);

        public bool Equals(PanelLayout other) => !(other is null) &&
            Title == other.Title &&
            Theme == other.Theme &&
            ThemeVariation == other.ThemeVariation &&
            Style == other.Style &&
            Script == other.Script &&
            Requires.EqualsDeep(other.Requires) &&
            Header == other.Header &&
            HeaderTools == other.HeaderTools &&
            ShowLogo == other.ShowLogo &&
            Hidden == other.Hidden &&
            Update == other.Update &&
            DefaultSlot == other.DefaultSlot &&
            Type == other.Type;

        public override int GetHashCode()
        {
            int hashCode = 720242434;
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Title);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Theme);
            hashCode = hashCode * -1521134295 + ThemeVariation.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Style);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Script);
            hashCode = hashCode * -1521134295 + Requires.GetDeepHashCode();
            hashCode = hashCode * -1521134295 + Header.GetHashCode();
            hashCode = hashCode * -1521134295 + HeaderTools.GetHashCode();
            hashCode = hashCode * -1521134295 + ShowLogo.GetHashCode();
            hashCode = hashCode * -1521134295 + Hidden.GetHashCode();
            hashCode = hashCode * -1521134295 + Update.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DefaultSlot);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Type);
            return hashCode;
        }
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

    public class GridPanelLayout : PanelLayout, IEquatable<GridPanelLayout>
    {
        public override string Type => "grid";

        public GridLayout Grid { get; set; }

        public IDictionary<string, GridSlot> Slots { get; set; }

        public override bool Equals(object obj) => Equals(obj as GridPanelLayout);

        public bool Equals(GridPanelLayout other) => !(other is null) && base.Equals(other) &&
            EqualityComparer<GridLayout>.Default.Equals(Grid, other.Grid) &&
            Slots.EqualsDeep(other.Slots);

        public override int GetHashCode()
        {
            int hashCode = 1594461221;
            hashCode = hashCode * -1521134295 + base.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<GridLayout>.Default.GetHashCode(Grid);
            hashCode = hashCode * -1521134295 + Slots.GetDeepHashCode();
            return hashCode;
        }
    }

    public class DocumentPanelLayout : PanelLayout, IEquatable<DocumentPanelLayout>
    {
        public override string Type => "document";

        public DocumentLayout Document { get; set; }

        public IDictionary<string, DocumentSlot> Slots { get; set; }

        public override bool Equals(object obj) => Equals(obj as DocumentPanelLayout);

        public bool Equals(DocumentPanelLayout other) => !(other is null) && base.Equals(other) &&
            EqualityComparer<DocumentLayout>.Default.Equals(Document, other.Document) &&
            Slots.EqualsDeep(other.Slots);

        public override int GetHashCode()
        {
            int hashCode = -391476768;
            hashCode = hashCode * -1521134295 + base.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<DocumentLayout>.Default.GetHashCode(Document);
            hashCode = hashCode * -1521134295 + Slots.GetDeepHashCode();
            return hashCode;
        }
    }

    public class GridLayout : IEquatable<GridLayout>
    {
        public int? Columns { get; set; }

        public int? Rows { get; set; }

        public bool? NoMargin { get; set; }

        public bool? NoGap { get; set; }

        public double? Zoom { get; set; }

        public override bool Equals(object obj) => Equals(obj as GridLayout);

        public bool Equals(GridLayout other) => !(other is null) &&
            Columns == other.Columns &&
            Rows == other.Rows &&
            NoMargin == other.NoMargin &&
            NoGap == other.NoGap &&
            Zoom == other.Zoom;

        public override int GetHashCode()
        {
            int hashCode = 1198557798;
            hashCode = hashCode * -1521134295 + Columns.GetHashCode();
            hashCode = hashCode * -1521134295 + Rows.GetHashCode();
            hashCode = hashCode * -1521134295 + NoMargin.GetHashCode();
            hashCode = hashCode * -1521134295 + NoGap.GetHashCode();
            hashCode = hashCode * -1521134295 + Zoom.GetHashCode();
            return hashCode;
        }
    }

    public class DocumentLayout : IEquatable<DocumentLayout>
    {
        public Slot SlotTemplate { get; set; }

        public double? Zoom { get; set; }

        public override bool Equals(object obj) => Equals(obj as DocumentLayout);

        public bool Equals(DocumentLayout other) => !(other is null) &&
            EqualityComparer<Slot>.Default.Equals(SlotTemplate, other.SlotTemplate) &&
            Zoom == other.Zoom;

        public override int GetHashCode()
        {
            int hashCode = -1547904031;
            hashCode = hashCode * -1521134295 + EqualityComparer<Slot>.Default.GetHashCode(SlotTemplate);
            hashCode = hashCode * -1521134295 + Zoom.GetHashCode();
            return hashCode;
        }
    }
}