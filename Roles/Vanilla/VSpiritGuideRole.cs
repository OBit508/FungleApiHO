using AmongUs.GameOptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Roles.Vanilla
{
    public class VSpiritGuideRole : VCrewmateRole
    {
        public override StringNames RoleName => StringNames.SpiritGuideRole;
        public override RoleTypes BaseRole => RoleTypes.SpiritGuide;
    }
}
