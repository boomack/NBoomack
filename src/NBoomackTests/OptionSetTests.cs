using Boomack.Client;
using Boomack.Client.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Boomack.Tests
{
    class OptionSetTests : TestBase
    {
        public OptionSetTests(BoomackClient boomack) : base(boomack)
        {
        }

        public async Task ListOptionSets() => Print("Option-Set",
            await boomack.GetOptionSetIds());

        public async Task GetOptionSetRaw() => Print("Get Option-Set Raw",
            await boomack.GetOptionSetRaw("test"));

        public async Task GetOptionSet() => Print("Get Option-Set",
            await boomack.GetOptionSet("test"));

        public async Task AddOptionSet() => Print("Add Option-Set",
            await boomack.AddOptionSet("test", new DisplayOptions
            {
                Transformation = "highlight",
                Syntax = "json",
                Align = Alignment.BottomLeft,
            }));

        public async Task UpdateOptionSet() => Print("Update Option-Set",
            await boomack.UpdateOptionSet("test", new DisplayOptions
            {
                Cache = CacheMode.Memory,
                Renderer = "download",
            }));

        public async Task DeleteOptionSet() => Print("Delete Option-Set",
            await boomack.DeleteOptionSet("test"));
    }
}
