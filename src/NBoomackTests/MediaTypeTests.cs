using Boomack.Client;
using Boomack.Client.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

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
                Options = new DisplayOptions { Background = "rgb(200, 220, 255)" },
            }));

        public async Task DeleteMediaType() => Print("Delete Media Type",
            await boomack.DeleteMediaType(TEST_MIME_TYPE));

    }
}
