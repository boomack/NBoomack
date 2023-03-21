using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client.Model
{
    public abstract class JsonMap : Dictionary<string, object>
    {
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
                    _dynamicWrapper = new DynamicDictionaryWrapper(this, new JsonNameConversion());
                }
                return (dynamic)_dynamicWrapper;
            }
        }

        protected T GetTyped<T>(string key, T def)
            => TryGetValue(key, out object value) ? (T)value : def;

        protected void SetOrRemove(string key, object value)
        {
            if (value != null)
                this[key] = value;
            else
                Remove(key);
        }
    }

}
