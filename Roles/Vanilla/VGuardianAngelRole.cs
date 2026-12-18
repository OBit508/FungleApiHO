using AmongUs.GameOptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Roles.Vanilla
{
    public class VGuardianAngelRole : VCrewmateRole
    {
        public override StringNames RoleName => StringNames.GuardianAngelRole;
        public override RoleTypes BaseRole => RoleTypes.GuardianAngel;
    }
}
