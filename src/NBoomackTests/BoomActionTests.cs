using Boomack.Client;
using Boomack.Client.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Boomack.Tests
{
    class BoomActionTests : TestBase
    {
        public BoomActionTests(BoomackClient boomack) : base(boomack)
        {
        }

        public async Task ListActions() => Print("Action",
            await boomack.GetActionIds());

        public async Task GetActionRaw() => Print("Get Action Raw",
            await boomack.GetActionRaw("test"));

        public async Task GetAction() => Print("Get Action Raw",
            await boomack.GetAction("test"));

        public async Task AddAction() => Print("Add Action",
            await boomack.AddAction("test", new BoomShellAction(ShellActionPayloadMode.Arguments,
                "command", "-o", "option", "-v", null, "--")));

        public async Task UpdateAction() => Print("Update Action",
            await boomack.UpdateAction("test", new BoomShellAction(ShellActionPayloadMode.STDIN,
                "grep", "keyword")));

        public async Task DeleteAction() => Print("Delete Action",
            await boomack.DeleteAction("test"));

    }
}
