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
        public ConfigEntry<byte> RoleCount;
        public ConfigEntry<byte> RoleChance;

        public CustomRole Role;

        public void SetLocal(byte count, byte chance)
        {
            RoleCount.Value = count;
            RoleChance.Value = chance;
        }
        public override void LoadOptions(ConfigFile configFile, string collectionId)
        {
            RoleCount = configFile.Bind(collectionId, "RoleCount", Role.DefaultCount);
            RoleChance = configFile.Bind(collectionId, "RoleChance", Role.DefaultChance);
            base.LoadOptions(configFile, collectionId);
        }
        public override void SetAsDefault(bool amHost)
        {
            if (amHost && RoleCount != null && RoleChance != null)
            {
                RoleCount.Value = Role.DefaultCount;
                RoleChance.Value = Role.DefaultChance;
            }

            base.SetAsDefault(amHost);
        }
        public RoleOptionCollection(CustomRole customRole)
            : base("Roles", $"{customRole.GetType().Name}_{customRole.GetType().FullName}")
        {
            Role = customRole;
        }
    }
}
