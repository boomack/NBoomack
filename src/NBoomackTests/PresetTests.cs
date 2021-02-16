using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Boomack.Client;
using Boomack.Client.Model;

namespace Boomack.Tests
{
    class PresetTests : TestBase
    {
        public PresetTests(BoomackClient boomack) : base(boomack)
        {
        }

        public async Task ListPresets() => Print("Presets",
            await boomack.GetPresetIds());

        public async Task GetPresetRaw() => Print("Get Preset Raw",
            await boomack.GetPresetRaw("test"));

        public async Task GetPreset() => Print("Get Preset",
            await boomack.GetPreset("test"));

        public async Task AddPreset()
        {
            var options = new DisplayOptions
            {
                Transformation = "highlight",
                Syntax = "json",
                Align = Alignment.BottomLeft,
            };
            dynamic dynOptions = options.DynamicWrapper;
            dynOptions.DynamicProperty = "dynamic";
            Print("Add Preset", await boomack.AddPreset("test", options));
        }

        public async Task UpdatePreset()
        {
            var options = new DisplayOptions
            {
                Cache = CacheMode.Memory,
                Renderer = "download",
                Align = Alignment.MiddleCenter,
            };
            options["align"] = Alignment.BottomRight;
            Print("Update Preset", await boomack.UpdatePreset("test", options));
        }

        public async Task DeletePreset() => Print("Delete Preset",
            await boomack.DeletePreset("test"));
    }
}
