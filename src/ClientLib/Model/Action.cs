using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client.Model
{
    public abstract class BoomackAction
    {
        [JsonIgnore]
        public abstract BoomackActionType Type { get; }

        [JsonProperty("Type")]
        public string TypeString => Type.ToString().ToLowerInvariant();
    }

    public enum BoomackActionType
    {
        Shell,
    }

    public class BoomackShellAction : BoomackAction
    {
        public override BoomackActionType Type => BoomackActionType.Shell;

        public string Command { get; }

        public string[] Args { get; }

        [JsonIgnore]
        public ShellActionPayloadMode Payload { get; }

        [JsonProperty("payload")]
        public string PayloadString
        {
            get
            {
                switch (Payload)
                {
                    case ShellActionPayloadMode.STDIN: return "stdin";
                    case ShellActionPayloadMode.Arguments: return "args";
                    default: return null;
                }
            }
        }
    }

    public enum ShellActionPayloadMode
    {
        STDIN,
        Arguments,
    }
}
