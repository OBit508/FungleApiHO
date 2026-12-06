using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using FungleApiHO.GameOptions;
using FungleApiHO.GameOptions.Collections;
using FungleApiHO.Roles;
using FungleApiHO.Teams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.PluginLoading
{
    public class ModPlugin
    {
        public Assembly ModAssembly;
        public BasePlugin BasePlugin;
        public IFungleBasePlugin FunglePlugin;

        public List<ModdedTeam> Teams = new List<ModdedTeam>();
        public List<CustomRole> Roles = new List<CustomRole>();
        public List<OptionCollection> OptionCollections = new List<OptionCollection>();

        public List<BaseSettingTab> SettingTabs = new List<BaseSettingTab>();

        public Dictionary<int, Type> AllPriorityTypes = new Dictionary<int, Type>();
        public List<Type> AllTypes = new List<Type>();

        internal bool ImplementedCredits;

        public Dictionary<ModdedTeam, List<CustomRole>> GetTeamsAndRoles()
        {
            Dictionary<ModdedTeam, List<CustomRole>> teams = new Dictionary<ModdedTeam, List<CustomRole>>();
            if (Roles.Any(r => r.Team == ModdedTeamManager.Crewmates))
            {
                teams.Add(ModdedTeamManager.Crewmates, new List<CustomRole>());
            }
            if (Roles.Any(r => r.Team == ModdedTeamManager.Impostors))
            {
                teams.Add(ModdedTeamManager.Impostors, new List<CustomRole>());
            }
            foreach (CustomRole role in Roles)
            {
                ModdedTeam team = role.Team;
                if (teams.TryGetValue(team, out List<CustomRole> roles))
                {
                    roles.Add(role);
                }
                else
                {
                    teams[team] = new List<CustomRole>() { role };
                }
            }
            return teams;
        }
        internal ModPlugin()
        {
        }
    }
}
