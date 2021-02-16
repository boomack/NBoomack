using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using YamlDotNet.Serialization;

namespace Boomack.Client.Model
{
    public abstract class BoomAction
    {
        [JsonIgnore]
        public abstract BoomActionType Type { get; }

        [JsonProperty("type")]
        [YamlMember(Alias = "Type")]
        public string TypeString => Type.ToString().ToLowerInvariant();
    }

    public enum BoomActionType
    {
        Shell,
    }

    public class BoomShellAction : BoomAction
    {
        public BoomShellAction()
        {
        }

        public BoomShellAction(ShellActionPayloadMode payload, string command, params string[] args)
        {
            Payload = payload;
            Command = command;
            Args = args;
        }
        
        public override BoomActionType Type => BoomActionType.Shell;

        public string Command { get; set; }

        public string[] Args { get; set; }

        [JsonIgnore]
        public ShellActionPayloadMode Payload { get; set; }

        [JsonProperty("payload")]
        [YamlMember(Alias = "Payload")]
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
            set
            {
                switch (value)
                {
                    case "stdin":
                        Payload = ShellActionPayloadMode.STDIN;
                        break;
                    default:
                        Payload = ShellActionPayloadMode.Arguments;
                        break;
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
