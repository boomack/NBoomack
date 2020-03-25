using Boomack.Client;
using Boomack.Client.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Boomack.Tests
{
    class DisplayTests : TestBase
    {
        public DisplayTests(BoomackClient boomack) : base(boomack)
        {
        }

        public async Task DisplayText() => Print("Display Text",
            await boomack.Display(DisplayRequest.Builder
                .Text("Hello World!\nNice to see the result.")
                .Build()));
        public async Task DisplayHtml() => Print("Display HTML",
            await boomack.Display(DisplayRequest.Builder
                .Target(slot: "b")
                .Html("<h1>Headline</h1><ol><li>HTML &check;</li><li>Working &check;</li></ol>")
                .Build()));

        public async Task DisplayTextViaBlob() => Print("Display Text via BLOB",
            await boomack.Display(DisplayRequest.Builder
                .Blob(Encoding.Unicode.GetBytes("This 📄 was 📤 via a BASE64 🎛 BLOB."), "text/plain; charset=utf16le")
                .Build()));

    }
}
