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
        public static Dictionary<Type, CustomRole> AllRoles = new Dictionary<Type, CustomRole>();

        public static CustomRole GetRole(Type type)
        {
            if (AllRoles.TryGetValue(type, out CustomRole customRole))
            {
                return customRole;
            }
            return null;
        }
        public static T GetRole<T>() where T : CustomRole
        {
            CustomRole customRole = GetRole(typeof(T));
            return customRole == null ? null : (T)customRole;
        }
        public static void RpcSetCustomRole(this PlayerControl playerControl, CustomRole customRole, bool roleSelection = false)
        {
            playerControl.RpcSetRole(customRole.BaseRole);
            CustomRoleHolder customRoleHolder = playerControl.GetComponent<CustomRoleHolder>();
            customRoleHolder.Role = customRole;
            customRoleHolder.Init(roleSelection);
        }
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
        public static void RegisterRole(Type type, ModPlugin modPlugin) 
        {
            CustomRole customRole = (CustomRole)Activator.CreateInstance(type);

            modPlugin.Roles.Add(customRole);
            AllRoles.Add(type, customRole);

            modPlugin.BasePlugin.Log.LogInfo($"Registered Custom role {type.Name}");
        }
    }
}
