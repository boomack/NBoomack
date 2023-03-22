using Boomack.Client;
using Boomack.Client.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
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
                .Target(slot: "head")
                .Html(@"
                    <h1>Headline</h1>
                    <ol>
                        <li>HTML &check;</li>
                        <li>Working &check;</li>
                    </ol>
                ")
                .Build()));

        public async Task DisplayTextViaBlob() => Print("Display Text via BLOB",
            await boomack.Display(DisplayRequest.Builder
                .Blob(Encoding.Unicode.GetBytes("This 📄 was 📤 via a BASE64 🎛 BLOB."), "text/plain; charset=utf16le")
                .Configure(options => { options.Align = Alignment.MiddleCenter; })
                .ConfigureDynamic(options => { options.Background = "#E0FFF0"; })
                .Build()));

        public async Task DisplayVegaLite() => Print("Display Vega Lite Chart",
            await boomack.Display(DisplayRequest.Builder
                .Json(
                    new
                    {
                        data = new
                        {
                            values = new[]
                                {
                                    new { a = "A", b = 28 },
                                    new { a = "B", b = 55 },
                                    new { a = "C", b = 43 },
                                    new { a = "D", b = 91 },
                                    new { a = "E", b = 81 },
                                    new { a = "F", b = 53 },
                                    new { a = "G", b = 19 },
                                    new { a = "H", b = 87 },
                                    new { a = "I", b = 52 },
                                },
                        },
                        mark = "bar",
                        encoding = new
                        {
                            x = new { field = "a", type = "nominal", axis = new { labelAngle = 0 } },
                            y = new { field = "b", type = "quantitative" },
                        },
                    },
                    contentType: "application/x-vega-lite-spec")
                .ConfigureDynamic(config =>
                    {
                        config.vega = new
                        {
                            padding = 30,
                            Renderer = "canvas",
                        };
                    })
                .Target(slot: "left")
                .WithTitle("Vega Lite plot")
                .Build()));

        public async Task DisplayRandomImageBlob() => Print("Display Image",
            await boomack.Display(DisplayRequest.Builder
                .Target(slot: "left")
                .WithTitle("embeded image")
                .ImageBlob(new Size(512, 512), PaintBoxes)
                .Configure(options => { options.Cache = CacheMode.Embed; })
                .Build()));

        public async Task DisplayRandomStreamedImage() => Print("Display streamed Image",
            await boomack.Display(DisplayRequest.Builder
                .Target(slot: "right")
                .WithTitle("streamed image")
                .ImageStream(new Size(512, 512), PaintLines)
                .Configure(options => { options.Cache = CacheMode.Memory; })
                .Build()));

        public async Task DisplayRemoteImage() => Print("Display remote Image",
            await boomack.Display(DisplayRequest.Builder
                .Target(slot: "left")
                .WithTitle("remote image")
                .Url(new Uri("https://bit.ly/3tgSmpM"))
                .ProbeUrlMediaType()
                .Build()));

        private void PaintLines(Graphics g, Size s)
        {
            var rand = new Random();
            var pens = new Pen[10];
            for (var i = 0; i < pens.Length; i++)
            {
                pens[i] = new Pen(
                    Color.FromArgb(
                        rand.Next(256),
                        rand.Next(256),
                        rand.Next(256),
                        rand.Next(256)),
                    (float)(rand.NextDouble() * 10));
            }
            for (var i = 0; i < 512; i++)
            {
                g.DrawLine(pens[rand.Next(pens.Length)],
                    rand.Next(s.Width), rand.Next(s.Height),
                    rand.Next(s.Width), rand.Next(s.Height));
            }
            for (var i = 0; i < pens.Length; i++)
            {
                pens[i].Dispose();
            }
        }

        private void PaintBoxes(Graphics g, Size s)
        {
            var rand = new Random();
            var brushes = new Brush[10];
            for (var i = 0; i < brushes.Length; i++)
            {
                brushes[i] = new SolidBrush(
                    Color.FromArgb(
                        rand.Next(256),
                        rand.Next(256),
                        rand.Next(256),
                        rand.Next(256)));
            }
            for (var i = 0; i < 512; i++)
            {
                var w = rand.Next(s.Width / 2);
                var h = rand.Next(s.Height / 2);
                var x = rand.Next(s.Width - w);
                var y = rand.Next(s.Height - h);
                g.FillRectangle(
                    brushes[rand.Next(brushes.Length)],
                    x, y, w, h);
            }
            for (var i = 0; i < brushes.Length; i++)
            {
                brushes[i].Dispose();
            }
        }
    }
}
