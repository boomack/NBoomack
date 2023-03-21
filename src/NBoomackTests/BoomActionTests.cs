using Boomack.Client;
using Boomack.Client.Model;
using Boomack.Client.Model.Actions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Boomack.Tests
{
    class BoomackActionTests : TestBase
    {
        public BoomackActionTests(BoomackClient boomack) : base(boomack)
        {
        }

        public async Task ListActions() => Print("Action",
            await boomack.GetActionIds());

        public async Task GetActionRaw() => Print("Get Action Raw",
            await boomack.GetActionRaw("test"));

        public async Task GetAction() => Print("Get Action Raw",
            await boomack.GetAction("test"));

        public async Task AddAction() => Print("Add Action",
            await boomack.AddAction("test", new BoomackAction("mqtt")
            {
                { "connectUrl", "mqtt://127.0.0.1:1883" },
                { "topic", "demo/test" },
                { "custom", new { ParamValue1 = "ParamOne", ParamValue2 = false } },
            }));

        public async Task UpdateAction() => Print("Update Action",
            await boomack.UpdateAction("test", new HttpAction("/v1/display")
            {
                PrefixUrl = "http://127.0.0.1:3000",
                Method = "POST",
                SearchParams = new Dictionary<string, string>
                {
                    { "a", "123" },
                    { "b", "xyz" },
                },
                BinaryBody = Encoding.UTF8.GetBytes("Hällö"),
            }));

        public async Task DeleteAction() => Print("Delete Action",
            await boomack.DeleteAction("test"));

    }
}
