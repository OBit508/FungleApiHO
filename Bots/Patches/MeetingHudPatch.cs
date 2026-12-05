using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Bots.Patches
{
    [HarmonyPatch(typeof(MeetingHud))]
    internal static class MeetingHudPatch
    {
        [HarmonyPatch(nameof(MeetingHud.Close))]
        [HarmonyPostfix]
        public static void ClosePostfix()
        {
            if (!AmongUsClient.Instance.AmHost) return;

            foreach (NetworkedPlayerInfo info in GameData.Instance.AllPlayers)
            {
                if (!info.Disconnected && !info.IsBot())
                {
                    info.Disconnected = true;
                    info.MarkDirty();
                }
            }
        }
    }
}
