using System;
using System.Collections.Generic;
using System.Text;
using Boomack;
using Boomack.Client;
using Boomack.Client.Model;
using Boomack.Client.Model.Actions;
using Newtonsoft.Json;
using YamlDotNet.Serialization;

namespace Boomack.Client.Model
{
    public class BoomackAction : JsonMap
    {
        public BoomackAction() { }

        public BoomackAction(string type)
        {
            Type = type;
        }

        public string Type
        {
            get => GetTyped<string>(nameof(Type), null);
            set => SetOrRemove(nameof(Type), value);
        }
    }
}
