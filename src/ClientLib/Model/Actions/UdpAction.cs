using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Boomack.Client.Model.Actions
{
    public class UdpAction : BoomackAction, IEquatable<UdpAction>
    {
        protected UdpAction(string actionType)
            : base(actionType) 
        {
        }

        public UdpAction()
            : base("udp")
        {
        }

        public UdpAction(string address, ushort port)
            : this()
        {
            Address = address;
            Port = port;
        }

        public string Address
        {
            get => GetTyped<string>(nameof(Address), null);
            set => SetOrRemove(nameof(Address), value);
        }

        public ushort? Port
        {
            get => GetTyped<ushort?>(nameof(Port), null);
            set => SetOrRemove(nameof(Port), value);
        }

        public string TextPayload
        {
            get
            {
                var base64 = GetTyped<bool>("Base64", false);
                return base64 ? null : GetTyped<string>("Payload", null);
            }
            set
            {
                if (value != null) SetOrRemove("Base64", null);
                SetOrRemove("Payload", value);
            }
        }

        public byte[] BinaryPayload
        {
            get
            {
                var base64 = GetTyped<bool>("Base64", false);
                if (base64)
                {
                    var text = GetTyped<string>("Payload", null);
                    if (text == null) return null;
                    return Convert.FromBase64String(text);
                }
                return null;
            }
            set
            {
                if (value != null)
                {
                    SetOrRemove("Base64", true);
                    SetOrRemove("Payload", Convert.ToBase64String(value));
                }
                else
                {
                    SetOrRemove("Base64", null);
                    SetOrRemove("Payload", null);
                }
            }
        }

        public void SetJsonPayload<T>(T payload, JsonSerializerSettings jsonSettings = null)
        {
            TextPayload = JsonConvert.SerializeObject(payload, jsonSettings);
        }

        public bool Equals(UdpAction other) => base.Equals(other);
    }

    public class Udp6Action : UdpAction
    {
        public Udp6Action()
            : base("udp6")
        {
        }

        public Udp6Action(string address, ushort port)
            : this()
        {
            Address = address;
            Port = port;
        }
    }
}