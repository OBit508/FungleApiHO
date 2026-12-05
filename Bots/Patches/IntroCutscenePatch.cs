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
        [HarmonyPatch(nameof(IntroCutscene.ShowRole))]
        [HarmonyPostfix]
        public static void ShowRolePostfix(IntroCutscene __instance)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            BotManager.SystemBot = BotManager.CreateBot("<color=#404040>◀System▶", new UnityEngine.Vector2(50, 50), false, delegate (NetworkedPlayerInfo.PlayerOutfit playerOutfit)
            {
                playerOutfit.ColorId = 15;
                playerOutfit.HatId = "hat_wallcap";
                playerOutfit.SkinId = "skin_Wall";
            });
            BotManager.SystemBot.RemoveBeforeStart = true;
            BotManager.SystemBot.RemoveBeforeMeeting = true;
        }
    }
}
