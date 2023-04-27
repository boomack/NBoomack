using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Boomack.Client.Model.Actions
{
    public class TcpAction : BoomackAction, IEquatable<TcpAction>
    {
        public TcpAction()
            : base("tcp")
        {
        }

        public TcpAction(string host, ushort port)
            : this()
        {
            Host = host;
            Port = port;
        }

        public string Host
        {
            get => GetTyped<string>(nameof(Host), null);
            set => SetOrRemove(nameof(Host), value);
        }

        public ushort? Port
        {
            get => GetTyped<ushort?>(nameof(Port), null);
            set => SetOrRemove(nameof(Port), value);
        }

        public string LocalAddress
        {
            get => GetTyped<string>(nameof(LocalAddress), null);
            set => SetOrRemove(nameof(LocalAddress), value);
        }

        public ushort? LocalPort
        {
            get => GetTyped<ushort?>(nameof(LocalPort), null);
            set => SetOrRemove(nameof(LocalPort), value);
        }

        public TcpProtocolFamily ProtocolFamily
        {
            get => (TcpProtocolFamily)GetTyped<int>("Family", 0);
            set => SetOrRemove("Family", (int)value);
        }
        
        public uint? Timeout
        {
            get => GetTyped<uint?>(nameof(Timeout), null);
            set => SetOrRemove(nameof(Timeout), value);
        }

        public ulong? ResponseLimit
        {
            get => GetTyped<ulong?>(nameof(ResponseLimit), null);
            set => SetOrRemove(nameof(ResponseLimit), value);
        }

        public bool DiscardResponse
        {
            get => GetTyped<bool>(nameof(DiscardResponse), false);
            set => SetOrRemove(nameof(DiscardResponse), value);
        }

        public string TextRequest
        {
            get
            {
                var base64 = GetTyped<bool>("Base64", false);
                return base64 ? null : GetTyped<string>("Request", null);
            }
            set
            {
                if (value != null) SetOrRemove("Base64", null);
                SetOrRemove("Request", value);
            }
        }

        public byte[] BinaryRequest
        {
            get
            {
                var base64 = GetTyped<bool>("Base64", false);
                if (base64)
                {
                    var text = GetTyped<string>("Request", null);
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
                    SetOrRemove("Request", Convert.ToBase64String(value));
                }
                else
                {
                    SetOrRemove("Base64", null);
                    SetOrRemove("Request", null);
                }
            }
        }

        public void SetJsonRequest<T>(T request, JsonSerializerSettings jsonSettings = null)
        {
            TextRequest = JsonConvert.SerializeObject(request, jsonSettings);
        }

        public bool Equals(TcpAction other) => base.Equals(other);
    }

    public enum TcpProtocolFamily
    {
        DualStack = 0,
        IPv4 = 4,
        IPv6 = 6,
    }
}