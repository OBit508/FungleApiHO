using AmongUs.GameOptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Roles.Vanilla
{
    public class VEngineerRole : VCrewmateRole
    {
        public override StringNames RoleName => StringNames.EngineerRole;
        public override RoleTypes BaseRole => RoleTypes.Engineer;
    }
}
