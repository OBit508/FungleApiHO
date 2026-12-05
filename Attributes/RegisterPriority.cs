using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class RegisterPriority : Attribute
    {
        public int Priority { get; }
        public RegisterPriority(int priority)
        {
            Priority = priority;
        }
    }
}
