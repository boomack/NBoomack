using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client
{
    public class JsonNameConversion : INameConversion
    {
        public string FromModel(string name)
        {
            var chars = name.ToCharArray();
            if (chars.Length > 0)
            {
                chars[0] = char.ToUpper(chars[0]);
            }
            return new string(chars);
        }

        public string ToModel(string name)
        {
            var chars = name.ToCharArray();
            if (chars.Length > 0)
            {
                chars[0] = char.ToLower(chars[0]);
            }
            return new string(chars);
        }
    }
}
