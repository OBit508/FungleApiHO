using BepInEx.Configuration;
using FungleApiHO.Roles;
using FungleApiHO.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.GameOptions.Collections
{
    public class RoleOptionCollection : OptionCollection
    {
        public ConfigEntry<byte> LocalRoleCount;
        public byte NonHostRoleCount;

        public ConfigEntry<byte> LocalRoleChance;
        public byte NonHostRoleChance;

        public CustomRole Role;

        public void SetLocal(byte count, byte chance)
        {
            LocalRoleCount.Value = count;
            LocalRoleChance.Value = chance;
        }
        public override void LoadOptions(ConfigFile configFile, string collectionId)
        {
            LocalRoleCount = configFile.Bind(collectionId, "RoleCount", Role.DefaultCount);
            LocalRoleChance = configFile.Bind(collectionId, "RoleChance", Role.DefaultChance);
            base.LoadOptions(configFile, collectionId);
        }
        public override void SetAsDefault(bool amHost)
        {
            if (amHost && LocalRoleCount != null && LocalRoleChance != null)
            {
                LocalRoleCount.Value = Role.DefaultCount;
                LocalRoleChance.Value = Role.DefaultChance;
            }
            else
            {
                NonHostRoleCount = Role.DefaultCount;
                NonHostRoleChance = Role.DefaultChance;
            }

            base.SetAsDefault(amHost);
        }
        public RoleOptionCollection(CustomRole customRole)
            : base("Roles", $"{customRole.GetType().Name}_{customRole.GetType().GetShortUniqueId()}")
        {
            Role = customRole;
        }
    }
}
