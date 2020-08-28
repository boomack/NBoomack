using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace Boomack.Client.Model
{
    internal class SetOptionBinder : SetMemberBinder
    {
        public SetOptionBinder(string name)
            : base(name, false)
        {
        }

        public override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion)
        {
            return target;
        }
    }
}
