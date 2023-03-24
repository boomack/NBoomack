using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;

namespace Boomack.Client
{
    public static class DefaultMediaTypeMapping
    {
        private static MediaTypeMapping _instance = null;

        public static IDictionary<string, string> LoadMapping()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var ns = typeof(DefaultMediaTypeMapping).Namespace;
            using (var s = assembly.GetManifestResourceStream($"{ns}.default-types.json"))
            using(var r = new StreamReader(s, Encoding.UTF8))
            {
                return JsonConvert.DeserializeObject<Dictionary<string, string>>(r.ReadToEnd());
            }
        }

        internal static MediaTypeMapping Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new MediaTypeMapping(LoadMapping());
                }
                return _instance;
            }
        }
    }
}
