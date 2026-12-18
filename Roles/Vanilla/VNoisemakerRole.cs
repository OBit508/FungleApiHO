using AmongUs.GameOptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Roles.Vanilla
{
    public class VNoisemakerRole : VCrewmateRole
    {
        public override StringNames RoleName => StringNames.NoisemakerRole;
        public override RoleTypes BaseRole => RoleTypes.Noisemaker;
    }
}
