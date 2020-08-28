using System.Collections.Generic;
using System.Dynamic;

namespace Boomack.Client
{
    internal class DynamicDictionaryWrapper : DynamicObject
    {
        private readonly IDictionary<string, object> _dictionary;

        public DynamicDictionaryWrapper(IDictionary<string, object> dictionary)
        {
            _dictionary = dictionary;
        }

        public override IEnumerable<string> GetDynamicMemberNames() => _dictionary.Keys;

        public override bool TryGetMember(GetMemberBinder binder, out object result)
            => _dictionary.TryGetValue(binder.Name, out result);

        public override bool TrySetMember(SetMemberBinder binder, object value)
        {
            _dictionary[binder.Name] = value;
            return true;
        }
    }
}
