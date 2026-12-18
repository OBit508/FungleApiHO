using AmongUs.GameOptions;
using FungleApiHO.Components;
using FungleApiHO.Extensions;
using FungleApiHO.GameOptions.Lobby;
using FungleApiHO.Roles.Vanilla;
using FungleApiHO.Teams;
using FungleApiHO.Utilities;
using HarmonyLib;
using InnerNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Roles.Patches
{
    [HarmonyPatch(typeof(RoleManager))]
    internal static class RoleManagerPatch
    {
        public static Dictionary<PlayerControl, CustomRole> ForcedRoles = new Dictionary<PlayerControl, CustomRole>();
        public static Dictionary<PlayerControl, CustomRole> AssignedRoles = new Dictionary<PlayerControl, CustomRole>();
        [HarmonyPatch(nameof(RoleManager.SelectRoles))]
        [HarmonyPrefix]
        public static bool SelectRolesPrefix(RoleManager __instance)
        {
            AssignedRoles.Clear();

            for (int i = ForcedRoles.Count - 1; i >= 0; i--)
            {
                PlayerControl playerControl = ForcedRoles.ElementAt(i).Key;
                if (playerControl == null)
                {
                    AssignedRoles.Remove(playerControl);
                }
            }

            IGameOptions currentGameOptions = GameOptionsManager.Instance.CurrentGameOptions;
            Il2CppSystem.Collections.Generic.List<ClientData> list = new Il2CppSystem.Collections.Generic.List<ClientData>();
            AmongUsClient.Instance.GetAllClients(list);
            List<NetworkedPlayerInfo> list2 = Enumerable.ToList(Enumerable.Select(Enumerable.OrderBy(Enumerable.Where(Enumerable.Where(Enumerable.Where(list.ToSystemList(), c => c.Character != null), c => c.Character.Data != null), c => !c.Character.Data.Disconnected && !c.Character.Data.IsDead), c => c.Id), c => c.Character.Data));
            foreach (NetworkedPlayerInfo networkedPlayerInfo in GameData.Instance.AllPlayers)
            {
                if (networkedPlayerInfo.Object != null && networkedPlayerInfo.Object.isDummy)
                {
                    list2.Add(networkedPlayerInfo);
                }
            }
            list2.Shuffle();

            if (GameManager.Instance.LogicRoleSelection is LogicRoleSelectionNormal logicRoleSelectionNormal)
            {
                List<ModdedTeam> teams = ModdedTeamManager.Teams.Values.ToList().FindAll(t => t != null && t.TeamOptions != null && t.TeamOptions.LocalTeamCount.Value > 0 && t != ModdedTeamManager.Crewmates);
                teams.Sort((a, b) => b.GetPriority().CompareTo(a.GetPriority()));
                foreach (ModdedTeam team in teams)
                {
                    if (list2.Count <= 0) break;

                    AssignRolesForTeam(logicRoleSelectionNormal, list2, team);
                }
                if (list2.Count > 0)
                {
                    AssignRolesForTeam(logicRoleSelectionNormal, list2, ModdedTeamManager.Crewmates);
                }
            }
            else if (GameManager.Instance.LogicRoleSelection is LogicRoleSelectionHnS logicRoleSelectionHnS)
            {
                Il2CppSystem.Collections.Generic.List<NetworkedPlayerInfo> list3 = list2.ToIl2CppList();
                for (int x = 0; x < 2; x++)
                {
                    if (x == 1)
                    {
                        list3.ForEach(new Action<NetworkedPlayerInfo>(delegate (NetworkedPlayerInfo player)
                        {
                            AssignedRoles[player.Object] = CustomRoleManager.GetRole<VEngineerRole>(); 
                        }));
                        continue;
                    }
                    bool flag = !AmongUsClient.Instance.IsGamePublic;
                    if (logicRoleSelectionHnS.hnsManager.LogicOptionsHnS.HasImpostorPlayerID() && logicRoleSelectionHnS.hnsManager.LogicOptionsHnS.ValidateImpostorPlayerID(list3) && flag)
                    {
                        NetworkedPlayerInfo networkedPlayerInfo = list3.Find((NetworkedPlayerInfo p) => (int)p.PlayerId == logicRoleSelectionHnS.hnsManager.LogicOptionsHnS.ImpostorPlayerID());
                        AssignedRoles[networkedPlayerInfo.Object] = CustomRoleManager.GetRole<VImpostorRole>();
                        list2.Remove(networkedPlayerInfo);
                        continue;
                    }
                    int num = 0;
                    while (num < 1 && list3.Count > 0)
                    {
                        PseudoRandomList<NetworkedPlayerInfo> pseudoRandomList = new PseudoRandomList<NetworkedPlayerInfo>(AmongUsClient.Instance.GameId);
                        pseudoRandomList.AddRange(list3.SafeCast<Il2CppSystem.Collections.Generic.IEnumerable<NetworkedPlayerInfo>>());
                        for (int i = 0; i < GameData.RoundsPlayedInSession; i++)
                        {
                            pseudoRandomList.PickRandom();
                        }
                        NetworkedPlayerInfo networkedPlayerInfo = pseudoRandomList.PickRandom();
                        AssignedRoles[networkedPlayerInfo.Object] = CustomRoleManager.GetRole<VImpostorRole>();
                        list3.Remove(networkedPlayerInfo);
                        num++;
                    }
                }
            }

            List<PlayerControl> avaiblePlayers = AssignedRoles.Keys.ToList().FindAll(p => !ForcedRoles.ContainsKey(p));

            foreach (KeyValuePair<PlayerControl, CustomRole> forced in ForcedRoles)
            {
                PlayerControl playerControl = avaiblePlayers.FirstOrDefault(p => forced.Value == AssignedRoles[p]);
                if (playerControl == null)
                {
                    playerControl = avaiblePlayers.FirstOrDefault(p => forced.Value.Team.DefaultRole == AssignedRoles[p]);
                }

                if (playerControl != null)
                {
                    AssignedRoles[playerControl] = AssignedRoles[forced.Key];
                }
                AssignedRoles[forced.Key] = forced.Value;
            }

            foreach (KeyValuePair<PlayerControl, CustomRole> r in AssignedRoles)
            {
                r.Key.RpcSetCustomRole(r.Value);
            }
            foreach (PlayerControl pc in PlayerControl.AllPlayerControls)
            {
                pc.GetRole().Initialize(pc);
            }

            return false;
        }
        public static void AssignRolesForTeam(LogicRoleSelectionNormal logicRoleSelectionNormal, List<NetworkedPlayerInfo> players, ModdedTeam team)
        {
            void AssignRolesFromList(List<NetworkedPlayerInfo> players, int teamMax, List<CustomRole> roleList, ref int rolesAssigned)
            {
                while (roleList.Count > 0 && players.Count > 0 && rolesAssigned < teamMax)
                {
                    int num = HashRandom.FastNext(roleList.Count);
                    CustomRole roleTypes = roleList[num];
                    roleList.RemoveAt(num);
                    int num2 = HashRandom.FastNext(players.Count);
                    AssignedRoles[players[num2].Object] = roleTypes;
                    players.RemoveAt(num2);
                    rolesAssigned++;
                }
            }

            int rolesAssigned = 0;
            IEnumerable<CustomRole> availableRoles = CustomRoleManager.AllRoles.Values.Where(role => role.Team == team && !RoleManager.IsGhostRole(role.BaseRole));

            IRoleOptionsCollection roleOptions = GameOptionsManager.Instance.CurrentGameOptions.RoleOptions;

            List<CustomRole> roleList = new List<CustomRole>();

            IEnumerable<RoleAssignmentData> guaranteedRoles = availableRoles.Where(role => role.GetChance() >= 100).Select(role => new RoleAssignmentData(role, role.GetCount(), 100));

            foreach (RoleAssignmentData assignment in guaranteedRoles)
            {
                for (int i = 0; i < assignment.Count; i++)
                {
                    roleList.Add(assignment.Role);
                }
            }

            AssignRolesFromList(players, team.TeamOptions.LocalTeamCount.Value, roleList, ref rolesAssigned);

            List<RoleAssignmentData> randomRoles = availableRoles.Select(role => new { Role = role, Chance = role.RoleOptions.RoleChance.Value }).Where(x => x.Chance > 0 && x.Chance < 100).Select(x => new RoleAssignmentData(x.Role, x.Role.GetCount(), x.Chance)).ToList();

            roleList.Clear();

            foreach (RoleAssignmentData assignment in randomRoles)
            {
                for (int i = 0; i < assignment.Count; i++)
                {
                    if (HashRandom.Next(101) < assignment.Chance)
                    {
                        roleList.Add(assignment.Role);
                    }
                }
            }

            AssignRolesFromList(players, team.TeamOptions.LocalTeamCount.Value, roleList, ref rolesAssigned);

            while (roleList.Count < players.Count && roleList.Count + rolesAssigned < team.TeamOptions.LocalTeamCount.Value)
            {
                roleList.Add(team.DefaultRole);
            }
            AssignRolesFromList(players, team.TeamOptions.LocalTeamCount.Value, roleList, ref rolesAssigned);
        }
        public class RoleAssignmentData
        {
            public RoleAssignmentData(CustomRole role, int count, int chance)
            {
                Role = role;
                Count = count;
                Chance = chance;
            }
            public CustomRole Role;
            public int Count;
            public int Chance;
        }
    }
}
