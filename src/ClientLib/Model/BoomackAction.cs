using System;

namespace Boomack.Client.Model
{
    public class BoomackAction : JsonMap, IEquatable<BoomackAction>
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

        public bool Equals(BoomackAction other) => base.Equals(other);

        public override bool Equals(object obj) => Equals(obj as BoomackAction);

        public override int GetHashCode()
        {
            int hashCode = 119114538;
            hashCode = hashCode * -1521134295 + base.GetHashCode();
            return hashCode;
        }
    }
}
