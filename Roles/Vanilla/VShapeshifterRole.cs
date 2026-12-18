using AmongUs.GameOptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Roles.Vanilla
{
    public class VShapeshifterRole : VImpostorRole
    {
        public override StringNames RoleName => StringNames.ShapeshifterRole;
        public override RoleTypes BaseRole => RoleTypes.Shapeshifter;
    }
}
