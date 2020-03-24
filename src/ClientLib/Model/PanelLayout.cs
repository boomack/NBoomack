using System.Collections.Generic;

namespace Boomack.Client.Model
{
    public class PanelLayout
    {
        public string Theme { get; set; }

        public bool? Header { get; set; }

        public GridLayout Grid { get; set; }

        public DocumentLayout Document { get; set; }

        public IDictionary<string, Slot> Slots { get; set; }

        public string DefaultSlot { get; set; }
    }

    public class GridLayout
    {
        public int? Columns { get; set; }

        public int? Rows { get; set; }
    }

    public class DocumentLayout
    {
        public Slot SlotTemplate { get; set; }
    }
}