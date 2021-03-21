using System.Collections.Generic;

namespace Boomack.Client.Model
{
    public abstract class PanelLayout
    {
        public string Theme { get; set; }

        public bool? Header { get; set; }

        public string DefaultSlot { get; set; }
    }

    public class GridPanelLayout : PanelLayout
    {
        public GridLayout Grid { get; set; }

        public IDictionary<string, GridSlot> Slots { get; set; }
    }

    public class DocumentPanelLayout : PanelLayout
    {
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