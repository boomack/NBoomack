using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client
{
    public class NoNameConversion : INameConversion
    {
        public string FromModel(string name) => name;

        public string ToModel(string name) => name;
    }
}
