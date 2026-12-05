using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Bots.Patches
{
    [HarmonyPatch(typeof(CustomNetworkTransform), nameof(CustomNetworkTransform.FixedUpdate))]
    internal static class CustomNetworkTransformPatch
    {
        public static bool Prefix(CustomNetworkTransform __instance)
        {
            if (AmongUsClient.Instance.AmHost && __instance.myPlayer.isDummy) return false;
            return true;
        }
    }
}
