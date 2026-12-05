using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Bots.Patches
{
    [HarmonyPatch(typeof(IntroCutscene))]
    internal static class IntroCutscenePatch
    {
        [HarmonyPatch(nameof(IntroCutscene.ShowTeam))]
        [HarmonyPostfix]
        public static void ShowTeamPostfix(IntroCutscene __instance)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            BotManager.DestroyAllDisconnected();
        }
    }
}
