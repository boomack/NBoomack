using System;
using System.Threading.Tasks;
using Boomack.Client;
using Boomack.Client.Model;

namespace Boomack.Tests
{
    class MediaTypeTests : TestBase
    {
        public const string TEST_MIME_TYPE = "application/x-test.TYPE-01+json";

        public MediaTypeTests(BoomackClient boomack) : base(boomack)
        {
        }

        public async Task ListMediaTypes() => Print("MediaType",
            await boomack.GetMediaTypeIds());

        public async Task GetMediaTypeRaw() => Print("Get Media Type Raw",
            await boomack.GetMediaTypeRaw(TEST_MIME_TYPE));

        public async Task GetMediaType() => Print("Get Media Type Raw",
            await boomack.GetMediaType(TEST_MIME_TYPE));

        public async Task AddMediaType() => Print("Add Media Type",
            await boomack.AddMediaType(TEST_MIME_TYPE, new MediaType
            {
                Text = true,
                Options = new DisplayOptions { Syntax = "json" },
            }));

        public async Task UpdateMediaType() => Print("Update Media Type",
            await boomack.UpdateMediaType(TEST_MIME_TYPE, new MediaType
            {
                Text = true,
                Options = new DisplayOptions { Background = "${secondary}" },
            }));

        public async Task DeleteMediaType() => Print("Delete Media Type",
            await boomack.DeleteMediaType(TEST_MIME_TYPE));

        public async Task GuessDefaultMediaType() => Print("Guess Default Media Type",
            await boomack.Display(builder => builder
                .Target(slot: "left")
                .Url(new Uri("http://not-existant/test.png"))
                .WithMediaTypeFromUrlPath()
                .Debug(true)
                .Build()));

        public async Task GuessCustomMediaType() => Print("Guess Custom Media Type",
            await boomack.Display(builder => builder
                .Target(slot: "right")
                .Url(new Uri("http://not-existant/test.xyz"))
                .WithMediaTypeFromUrlPath()
                .Debug(true)
                .Build()));
    }
}
