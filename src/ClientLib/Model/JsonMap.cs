using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;

namespace Boomack.Client.Model
{
    public abstract class JsonMap : Dictionary<string, object>, IEquatable<JsonMap>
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

        protected IList<T> GetTypedArray<T>(string key)
            => TryGetValue(_nameConversion.ToModel(key), out object value)
                ? (value as JArray)?.ToObject<List<T>>() : null;

        protected void SetOrRemove(string key, object value)
        {
            key = _nameConversion.ToModel(key);
            if (value != null)
                this[key] = value;
            else
                Remove(key);
        }

        public override bool Equals(object obj) => Equals(obj as JsonMap);

        public bool Equals(JsonMap other) => !(other is null) && 
            EqualityComparer<Dictionary<string, object>>.Default.Equals(other);

        public override int GetHashCode()
        {
            int hashCode = 736742982;
            hashCode = hashCode * -1521134295 + EqualityComparer<Dictionary<string, object>>.Default.GetHashCode(this);
            return hashCode;
        }
    }

}
