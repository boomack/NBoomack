using System;
using System.Collections.Generic;
using System.Text;

namespace Boomack.Client
{
    public interface INameConversion
    {
        string ToModel(string name);

        string FromModel(string name);
    }
}
