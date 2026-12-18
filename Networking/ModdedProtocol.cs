using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace FungleApiHO.Networking
{
    [HarmonyPatch(typeof(Constants))]
    public static class ModdedProtocol
    {
        public static bool Active = true;
        [HarmonyPatch(nameof(Constants.IsVersionModded))]
        [HarmonyPrefix]
        public static bool IsVersionModdedPrefix(ref bool __result)
        {
            if (!Active) return true;

            __result = true;
            return false;
        }
        [HarmonyPatch(nameof(Constants.GetBroadcastVersion))]
        [HarmonyPostfix]
        private static void GetBroadcastVersionPostfix(ref int __result)
        {
            if (!Active) return;

            if (SceneManager.GetActiveScene().name != "FindAGame" && AmongUsClient.Instance.NetworkMode == NetworkModes.OnlineGame)
            {
                int r = __result % 50;
                if (r < 25)
                {
                    __result += 25;
                }
            }
        }
    }
}
