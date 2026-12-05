using FungleApiHO.Bots;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.GameOver.Patches
{
    [HarmonyPatch(typeof(LogicGameFlow), nameof(LogicGameFlow.GetPlayerCounts))]
    internal static class LogicGameFlowPatch
    {
        public static bool Prefix(LogicGameFlow __instance, ref Il2CppSystem.ValueTuple<int, int, int> __result)
        {
            int num = 0;
            int num2 = 0;
            int num3 = 0;
            for (int i = 0; i < GameData.Instance.PlayerCount; i++)
            {
                NetworkedPlayerInfo networkedPlayerInfo = GameData.Instance.AllPlayers[i];

                if (!networkedPlayerInfo) continue;

                if (networkedPlayerInfo.IsBot())
                {
                    if (networkedPlayerInfo.Object == null || !networkedPlayerInfo.Object.TryGetComponent(out PlayerBot playerBot) || !playerBot.KeepGameRunning) continue;
                }

                if (!networkedPlayerInfo.Disconnected && !(networkedPlayerInfo.Role == null))
                {
                    if (networkedPlayerInfo.Role.IsImpostor)
                    {
                        num3++;
                    }
                    if (!networkedPlayerInfo.IsDead)
                    {
                        if (networkedPlayerInfo.Role.IsImpostor)
                        {
                            num2++;
                        }
                        else
                        {
                            num++;
                        }
                    }
                    else
                    {
                        ImpostorGhostRole impostorGhostRole = networkedPlayerInfo.Role as ImpostorGhostRole;
                        if (impostorGhostRole != null && impostorGhostRole.WasManuallyPicked)
                        {
                            num2++;
                        }
                    }
                }
            }
            __result = new Il2CppSystem.ValueTuple<int, int, int>(num, num2, num3);
            return false;
        }
    }
}
