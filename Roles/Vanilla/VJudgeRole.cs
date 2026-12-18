using AmongUs.GameOptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Roles.Vanilla
{
    public class VJudgeRole : VCrewmateRole
    {
        public override StringNames RoleName => StringNames.JudgeRole;
        public override RoleTypes BaseRole => RoleTypes.Judge;
    }
}
