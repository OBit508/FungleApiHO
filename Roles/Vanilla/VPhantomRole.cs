using AmongUs.GameOptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Roles.Vanilla
{
    public class VPhantomRole : VImpostorRole
    {
        public override StringNames RoleName => StringNames.PhantomRole;
        public override RoleTypes BaseRole => RoleTypes.Phantom;
    }
}
