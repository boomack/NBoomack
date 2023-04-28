using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Boomack.Client.Model;

namespace NBoomackClientTest.Model
{
    [TestClass]
    public class PanelLayoutTest
    {
        [TestMethod]
        public void EqualityTest() 
        {
            PanelLayout a = new GridPanelLayout
            {
                Title = "title",
                Style = "style",
                Script = "script",
                Theme = "theme",
                ThemeVariation = ThemeVariation.Slim,
                Header = true,
                HeaderTools = true,
                ShowLogo = null,
                Hidden = null,
                Update = PanelUpdateMode.Auto,
                DefaultSlot = "main",
                Grid = new GridLayout
                {
                    Columns = 2,
                    Rows = 3,
                    Zoom = 1.25,
                },
                Slots = new Dictionary<string, GridSlot>()
                {
                    { 
                        "main",
                        new GridSlot
                        {
                            Column = 1,
                            Row = 2,
                            ShowId = false,
                        }
                    },
                },
            };
            PanelLayout b = new GridPanelLayout
            {
                Title = "title",
                Style = "style",
                Script = "script",
                Theme = "theme",
                ThemeVariation = ThemeVariation.Slim,
                Header = true,
                HeaderTools = true,
                ShowLogo = null,
                Hidden = null,
                Update = PanelUpdateMode.Auto,
                DefaultSlot = "main",
                Grid = new GridLayout
                {
                    Columns = 2,
                    Rows = 3,
                    Zoom = 1.25,
                },
                Slots = new Dictionary<string, GridSlot>()
                {
                    {
                        "main",
                        new GridSlot
                        {
                            Column = 1,
                            Row = 2,
                            ShowId = false,
                        }
                    },
                },
            };

            Assert.IsTrue(Equals(a, b));
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
        }
    }
}
