using System;
using System.Collections.Generic;
using System.Text;
using Boomack;
using Boomack.Client;
using Boomack.Client.Model;
using Boomack.Client.Model.Actions;

namespace Boomack.Client.Model.Actions
{
    public class ShellAction : BoomackAction
    {
        public ShellAction() : base("shell")
        {
        }

        public ShellAction(string command, params string[] args)
            : this()
        {
            Command = command;
            Args = args;
        }

        public string Command
        {
            get => GetTyped<string>(nameof(Command), null);
            set => SetOrRemove(nameof(Command), value);
        }

        public string[] Args
        {
            get => GetTyped<string[]>(nameof(Args), null);
            set => SetOrRemove(nameof(Args), value);
        }

        public string WorkingDirectory
        {
            get => GetTyped<string>("cwd", null);
            set => SetOrRemove("cwd", value);
        }

        public string PathPrefix
        {
            get => GetTyped<string>(nameof(PathPrefix), null);
            set => SetOrRemove(nameof(PathPrefix), value);
        }

        public string PathSuffix
        {
            get => GetTyped<string>(nameof(PathSuffix), null);
            set => SetOrRemove(nameof(PathSuffix), value);
        }

        public IDictionary<string, string> Environment
        {
            get
            {
                var env = GetTyped<IDictionary<string, string>>("env", null);
                if (env == null)
                {
                    env = new Dictionary<string, string>();
                    SetOrRemove("env", env);
                }
                return env;
            }
            set => SetOrRemove("env", value);
        }

        public ShellMode? UseShell
        {
            get
            {
                var boolValue = GetTyped<bool?>("Shell", null);
                var stringValue = GetTyped<string>("Shell", null);
                if (boolValue == null && stringValue == null) return null;
                return boolValue.HasValue
                    ? boolValue.Value
                        ? ShellMode.SystemShell
                        : ShellMode.NoShell
                    : ShellMode.CustomShell;
            }
            set
            {
                switch (value)
                {
                    case ShellMode.NoShell:
                        SetOrRemove("Shell", false);
                        break;
                    case ShellMode.SystemShell:
                        SetOrRemove("Shell", true);
                        break;
                    case ShellMode.CustomShell:
                        if (GetTyped<string>("Shell", null) == null)
                        {
                            SetOrRemove("Shell", true);
                        }
                        break;
                    default:
                        SetOrRemove("Shell", null);
                        break;
                }
            }
        }

        public string CustomShell
        {
            get => GetTyped<string>("Shell", null);
            set => SetOrRemove("Shell", value);
        }

        public ShellActionPayloadMode? Payload
        {
            get
            {
                switch (GetTyped<string>(nameof(Payload), null))
                {
                    case "stdin": return ShellActionPayloadMode.STDIN;
                    case "args": return ShellActionPayloadMode.Arguments;
                    case "command": return ShellActionPayloadMode.Command;
                    case "discard": return ShellActionPayloadMode.Discard;
                    default: return null;
                }
            }
            set
            {
                switch (value)
                {
                    case ShellActionPayloadMode.STDIN:
                        SetOrRemove(nameof(Payload), "stdin");
                        break;
                    case ShellActionPayloadMode.Arguments:
                        SetOrRemove(nameof(Payload), "args");
                        break;
                    case ShellActionPayloadMode.Command:
                        SetOrRemove(nameof(Payload), "command");
                        break;
                    case ShellActionPayloadMode.Discard:
                        SetOrRemove(nameof(Payload), "discard");
                        break;
                    default:
                        SetOrRemove(nameof(Payload), null);
                        break;
                }
            }
        }
    }

    public enum ShellActionPayloadMode
    {
        Discard,
        STDIN,
        Arguments,
        Command,
    }

    public enum ShellMode
    {
        NoShell,
        SystemShell,
        CustomShell,
    }
}
