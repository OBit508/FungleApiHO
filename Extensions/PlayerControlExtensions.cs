using FungleApiHO.Roles;
using FungleApiHO.Teams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Extensions
{
    public static class PlayerControlExtensions
    {
        public static CustomRole GetRole(this PlayerControl playerControl)
        {
            return playerControl.GetRoleHolder().Role;
        }
        public static ModdedTeam GetTeam(this PlayerControl playerControl)
        {
            return playerControl.GetRole().Team;
        }
    }
}
