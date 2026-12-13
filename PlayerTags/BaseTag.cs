using FungleApiHO.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.PlayerTags
{
    [FungleIgnore]
    public abstract class BaseTag
    {
        public abstract StringNames Name { get; }
        public abstract Color Color { get; }

        public virtual bool ShowOnName { get; } = true;
        public virtual string[] Permissions { get; set; } = new string[0];
    }
}
