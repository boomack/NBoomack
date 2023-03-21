using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace Boomack.Client
{
    internal class DynamicDictionaryWrapper : DynamicObject
    {
        private readonly IDictionary<string, object> _dictionary;

        private readonly INameConversion _nameConversion;

        public DynamicDictionaryWrapper(IDictionary<string, object> dictionary, INameConversion nameConversion)
        {
            _dictionary = dictionary;
            _nameConversion = nameConversion;
        }

        public override IEnumerable<string> GetDynamicMemberNames()
            => _dictionary.Keys.Select(_nameConversion.FromModel);

        public override bool TryGetMember(GetMemberBinder binder, out object result)
            => _dictionary.TryGetValue(_nameConversion.ToModel(binder.Name), out result);

        public override bool TrySetMember(SetMemberBinder binder, object value)
        {
            _dictionary[_nameConversion.ToModel(binder.Name)] = value;
            return true;
        }
    }
}
