using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client.Model
{
    public abstract class JsonMap : Dictionary<string, object>
    {
        private static readonly INameConversion _nameConversion = new JsonNameConversion();

        protected JsonMap()
        {
        }

        protected JsonMap(IDictionary<string, object> source)
            : base(source)
        {
        }

        private DynamicDictionaryWrapper _dynamicWrapper;

        public dynamic DynamicWrapper
        {
            get
            {
                if (_dynamicWrapper == null)
                {
                    _dynamicWrapper = new DynamicDictionaryWrapper(this, _nameConversion);
                }
                return (dynamic)_dynamicWrapper;
            }
        }

        protected T GetTyped<T>(string key, T def)
            => TryGetValue(_nameConversion.ToModel(key), out object value) ? (T)value : def;

        protected void SetOrRemove(string key, object value)
        {
            key = _nameConversion.ToModel(key);
            if (value != null)
                this[key] = value;
            else
                Remove(key);
        }
    }

}
