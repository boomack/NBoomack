using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Boomack.Client.Model
{
    public class Slot
    {
        public int? Index { get; set; }

        public int? History { get; set; }

        public int? Extensions { get; set; }

        public bool? Toolbar { get; set; }

        public bool? NoPause { get; set; }

        public bool? NoZoom { get; set; }

        public bool? NoClear { get; set; }

        public bool? NoMaximize { get; set; }

        public bool? NoSingleOut { get; set; }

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
            set
            {
                if (value is string)
                {
                    CssColorFilter = (string)value;
                    ColorFilterMatrix = null;
                }
                else if (value is ICollection items && (items.Count == 5 * 4 || items.Count == 4 * 3))
                {
                    var values = new List<float>();
                    foreach (var item in items)
                    {
                        float? v = null;
                        try
                        {
                            v = Convert.ToSingle(item);
                        }
                        catch (FormatException) { }
                        catch (InvalidCastException) { }
                        catch (OverflowException) { }
                        values.Add(v ?? 0f);
                    }
                    CssColorFilter = null;
                    ColorFilterMatrix = values.ToArray();
                }
            }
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
