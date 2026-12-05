using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.GlobalPatches
{
    [HarmonyPatch(typeof(PlayerControl))]
    internal static class PlayerControlPatchs
    {
        [HarmonyPatch(nameof(PlayerControl.CheckColor))]
        [HarmonyPrefix]
        public static bool CheckColorPrefix(PlayerControl __instance, byte bodyColor)
        {
            if (__instance.isDummy) return true;

            __instance.RpcSetColor(bodyColor);

            return false;
        }
    }
}
