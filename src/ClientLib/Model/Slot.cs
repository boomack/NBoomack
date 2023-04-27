using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Boomack.Client.Model
{
    public class Slot : IEquatable<Slot>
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
                if (value is string cssColorFilter)
                {
                    CssColorFilter = cssColorFilter;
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

        public override bool Equals(object obj) => Equals(obj as Slot);

        public bool Equals(Slot other) => !(other is null) &&
            Index == other.Index &&
            History == other.History &&
            Extensions == other.Extensions &&
            Toolbar == other.Toolbar &&
            NoPause == other.NoPause &&
            NoZoom == other.NoZoom &&
            NoClear == other.NoClear &&
            NoMaximize == other.NoMaximize &&
            NoSingleOut == other.NoSingleOut &&
            ShowId == other.ShowId &&
            Border == other.Border &&
            Zoom == other.Zoom &&
            CssColorFilter == other.CssColorFilter &&
            EqualityComparer<float[]>.Default.Equals(ColorFilterMatrix, other.ColorFilterMatrix);

        public override int GetHashCode()
        {
            int hashCode = -803942513;
            hashCode = hashCode * -1521134295 + Index.GetHashCode();
            hashCode = hashCode * -1521134295 + History.GetHashCode();
            hashCode = hashCode * -1521134295 + Extensions.GetHashCode();
            hashCode = hashCode * -1521134295 + Toolbar.GetHashCode();
            hashCode = hashCode * -1521134295 + NoPause.GetHashCode();
            hashCode = hashCode * -1521134295 + NoZoom.GetHashCode();
            hashCode = hashCode * -1521134295 + NoClear.GetHashCode();
            hashCode = hashCode * -1521134295 + NoMaximize.GetHashCode();
            hashCode = hashCode * -1521134295 + NoSingleOut.GetHashCode();
            hashCode = hashCode * -1521134295 + ShowId.GetHashCode();
            hashCode = hashCode * -1521134295 + Border.GetHashCode();
            hashCode = hashCode * -1521134295 + Zoom.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CssColorFilter);
            hashCode = hashCode * -1521134295 + EqualityComparer<float[]>.Default.GetHashCode(ColorFilterMatrix);
            return hashCode;
        }
    }

    public class GridSlot : Slot, IEquatable<GridSlot>
    {
        public int? Column { get; set; }

        public int? Row { get; set; }

        public int? ColumnSpan { get; set; }

        public int? RowSpan { get; set; }

        public override bool Equals(object obj) => Equals(obj as GridSlot);

        public bool Equals(GridSlot other) => !(other is null) && base.Equals(other) &&
            Column == other.Column &&
            Row == other.Row &&
            ColumnSpan == other.ColumnSpan &&
            RowSpan == other.RowSpan;

        public override int GetHashCode()
        {
            int hashCode = 1627187687;
            hashCode = hashCode * -1521134295 + base.GetHashCode();
            hashCode = hashCode * -1521134295 + Column.GetHashCode();
            hashCode = hashCode * -1521134295 + Row.GetHashCode();
            hashCode = hashCode * -1521134295 + ColumnSpan.GetHashCode();
            hashCode = hashCode * -1521134295 + RowSpan.GetHashCode();
            return hashCode;
        }
    }

    public class DocumentSlot : Slot, IEquatable<DocumentSlot>
    {
        public string MinHeight { get; set; }

        public override bool Equals(object obj) => Equals(obj as DocumentSlot);

        public bool Equals(DocumentSlot other)
        {
            return other is DocumentSlot slot &&
                   base.Equals(other) &&
                   MinHeight == slot.MinHeight;
        }

        public override int GetHashCode()
        {
            int hashCode = -996305698;
            hashCode = hashCode * -1521134295 + base.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(MinHeight);
            return hashCode;
        }
    }
}
