using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Boomack.Client.Model;

namespace NBoomackClientTest.Model
{
    [TestClass]
    public class DisplayRequestTest
    {
        [TestMethod]
        public void EqualityTest()
        {
            var a = new DisplayRequest
            {
                Panel = "panel",
                Slot = "slot",
                Title = "title",
                Text = "text",
                Data = new byte[] { 1, 2, 3 },
                Src = new Uri("http://test"),
                Presets = new[] { "x", "y" },
                Options = new DisplayOptions
                {
                    Debug = true,
                    IFrame = false,
                    Transformation = "transformation",
                },
            };
            var b = new DisplayRequest
            {
                Panel = "panel",
                Slot = "slot",
                Title = "title",
                Text = "text",
                Data = new byte[] { 1, 2, 3 },
                Src = new Uri("http://test"),
                Presets = new[] { "x", "y" },
                Options = new DisplayOptions
                {
                    Debug = true,
                    IFrame = false,
                    Transformation = "transformation",
                },
            };
            Assert.IsTrue(a.Equals(b));
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
        }
    }
}
