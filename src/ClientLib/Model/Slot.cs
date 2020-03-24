using Newtonsoft.Json;

namespace Boomack.Client.Model
{
    public class Slot
    {
        public int? Index { get; set; }

        public int? History { get; set; }

        public int? Extensions { get; set; }

        public bool? Toolbar { get; set; }

        public bool? ShowId { get; set; }

        public bool? Border { get; set; }

        public float? Zoom { get; set; }

        [JsonIgnore]
        public string CssColorFilter { get; set; }

        [JsonIgnore]
        public float[] ColorFilterMatrix { get; set; }

        public object ColorFilter
        {
            get => (object)CssColorFilter ?? (object)ColorFilterMatrix;
        }
    }

    public class GridSlot : Slot
    {
        public int? Column { get; set; }

        public int? Row { get; set; }

        public int? ColumnSpan { get; set; }

        public int? RowSpan { get; set; }
    }

    public class DocumentSlot : Slot
    {
        public string MinHeight { get; set; }
    }
}
