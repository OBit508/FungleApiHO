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
    public class HostTag : BaseTag
    {
        public override StringNames Name => StringNames.HostHeader;
        public override Color Color => new Color32(229, 184, 255, byte.MaxValue);
        public override string[] Permissions { get; set; } = new string[] { "Host" };
    }
}
