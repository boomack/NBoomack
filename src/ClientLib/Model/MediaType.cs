using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client.Model
{
    public class MediaType
    {
        public bool? Text { get; set; }

        public IList<string> Presets { get; set; }

        public DisplayOptions Options { get; set; }
    }
}
