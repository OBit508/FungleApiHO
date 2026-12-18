using AmongUs.GameOptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Roles.Vanilla
{
    public class VViperRole : VImpostorRole
    {
        public override StringNames RoleName => StringNames.ViperRole;
        public override RoleTypes BaseRole => RoleTypes.Viper;
    }
}
