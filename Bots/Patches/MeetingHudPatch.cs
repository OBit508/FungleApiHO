using BepInEx.Unity.IL2CPP.Utils.Collections;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Bots.Patches
{
    [HarmonyPatch(typeof(MeetingHud))]
    internal static class MeetingHudPatch
    {
        [HarmonyPatch(nameof(MeetingHud.PopulateButtons))]
        [HarmonyPostfix]
        public static void PopulateButtonsPostfix(MeetingHud __instance)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            __instance.StartCoroutine(WaitForPlayers().WrapToIl2Cpp());
        }
        public static System.Collections.IEnumerator WaitForPlayers()
        {
            yield return new WaitForSeconds(1);

            foreach (NetworkedPlayerInfo info in GameData.Instance.AllPlayers)
            {
                if (!info.Disconnected && info.Object == null && !info.IsBot())
                {
                    info.Disconnected = true;
                    info.MarkDirty();
                }
            }
        }
    }
}
