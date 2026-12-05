using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Bots.Patches
{
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.CoStartGameHost))]
    internal static class AmongUsClientPatch
    {
        public static void Prefix(AmongUsClient __instance)
        {
            if (!__instance.AmHost) return;

            foreach (PlayerControl playerControl in PlayerControl.AllPlayerControls)
            {
                if (playerControl.TryGetComponent(out PlayerBot playerBot) && playerBot.RemoveBeforeStart)
                {
                    playerBot.Remove();
                }
            }
        }
    }
}
