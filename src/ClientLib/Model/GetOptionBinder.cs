using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace Boomack.Client.Model
{
    internal class GetOptionBinder : GetMemberBinder
    {
        public GetOptionBinder(string name)
            : base(name, false)
        {
        }

        public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
        {
            return target;
        }
    }
}
