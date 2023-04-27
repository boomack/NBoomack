using System.Collections.Generic;
using System.Threading.Tasks;
using Boomack.Client;
using Boomack.Client.Model;

namespace Boomack.Tests
{
    class PanelTests : TestBase
    {
        public PanelTests(BoomackClient boomack) : base(boomack)
        {
        }

        public async Task ListPanels() => Print("Panel",
            await boomack.GetPanelIds());

        public async Task GetPanelRaw() => Print("Get Panel Raw",
            await boomack.GetPanelRaw("test"));

        public async Task GetPanel() => Print("Get Panel",
            await boomack.GetPanel("test"));

        public async Task ClearDefaultPanel() => Print("Clear Default Panel",
            await boomack.ClearPanel("default"));

        public async Task ChangeLayoutOnDefaultPanel() => Print("Change Panel Layout",
            await boomack.SetPanelLayout("default", new GridPanelLayout
            {
                ThemeVariation = ThemeVariation.Slim,
                Grid = new GridLayout { Rows = 5, Columns = 2 },
                DefaultSlot = "main",
                Slots = new Dictionary<string, GridSlot>{
                    { "head", new GridSlot { Row = 0, Border = false, Toolbar = false } },
                    { "main", new GridSlot { Row = 1, RowSpan = 2, ColumnSpan = 2, History = 19 } },
                    { "left", new GridSlot { Row = 3, RowSpan = 2, Column = 0, History = 9 } },
                    { "right", new GridSlot { Row = 3, RowSpan = 2, Column = 1, History = 9 } },
                },
            }));

        public async Task AddPanel() => Print("Add Panel",
            await boomack.AddPanel("test", new GridPanelLayout
            {
                Grid = new GridLayout
                {
                    Rows = 3,
                    Columns = 2,
                },
                Slots = new Dictionary<string, GridSlot>{
                    { "headline", new GridSlot { Toolbar = false, Border = false, ColumnSpan = 2 } },
                    { "left", new GridSlot { Row = 1, Column = 0, RowSpan = 2 } },
                    { "right", new GridSlot { Row = 1, Column = 1, RowSpan = 2 } },
                },
            }));

        public async Task DeletePanel() => Print("Delete Panel",
            await boomack.DeletePanel("test"));
    }
}
