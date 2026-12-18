using AmongUs.GameOptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Roles.Vanilla
{
    public class VDetectiveRole : VCrewmateRole
    {
        public override StringNames RoleName => StringNames.DetectiveRole;
        public override RoleTypes BaseRole => RoleTypes.Detective;
    }
}
