using FungleApiHO.Components;
using FungleApiHO.PluginLoading;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Roles
{
    public static class CustomRoleManager
    {
        internal static Dictionary<PlayerControl, CustomRoleHolder> assignedRole = new Dictionary<PlayerControl, CustomRoleHolder>();

        public static CustomRoleHolder GetRoleHolder(this PlayerControl playerControl)
        {
            if (assignedRole.TryGetValue(playerControl, out CustomRoleHolder customRoleHolder))
            {
                return customRoleHolder;
            }
            CustomRoleHolder holder = playerControl.GetComponent<CustomRoleHolder>();
            assignedRole[playerControl] = holder;
            return holder;
        }
        public static void RegisterRole(Type type, ModPlugin modPlugin) { }
    }
}
