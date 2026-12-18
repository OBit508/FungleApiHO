using BepInEx.Unity.IL2CPP.Utils.Collections;
using FungleApiHO.Api;
using FungleApiHO.Components;
using FungleApiHO.Extensions;
using FungleApiHO.Utilities;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static Rewired.ReInput;

namespace FungleApiHO.GlobalPatches
{
    [HarmonyPatch(typeof(PlayerControl))]
    internal static class PlayerControlPatchs
    {
        internal static List<Il2CppSystem.Type> AllPlayerComponents = new List<Il2CppSystem.Type>();
        [HarmonyPatch(nameof(PlayerControl.Start))]
        [HarmonyPrefix]
        public static bool StartPrefix(PlayerControl __instance, ref Il2CppSystem.Collections.IEnumerator __result)
        {
            foreach (Il2CppSystem.Type type in AllPlayerComponents)
            {
                __instance.gameObject.AddComponent(type).SafeCast<PlayerComponent>().player = __instance;
            }
            __result = __instance.GetComponent<Components.PlayerHelper>().StartPlayer().WrapToIl2Cpp();
            return false;
        }
        [HarmonyPatch(nameof(PlayerControl.CheckName))]
        [HarmonyPrefix]
        public static bool CheckNamePrefix(PlayerControl __instance, string playerName)
        {
            if (!__instance.Data)
            {
                Debug.LogWarning("CheckName was called while NetworkedPlayerInfo was null");
                return false;
            }
            Il2CppSystem.Collections.Generic.List<NetworkedPlayerInfo> allPlayers = GameData.Instance.AllPlayers;
            bool flag = allPlayers.Any<NetworkedPlayerInfo>((NetworkedPlayerInfo i) => i.PlayerId != __instance.PlayerId && i.PlayerName.Equals(playerName, StringComparison.OrdinalIgnoreCase));
            if (flag)
            {
                for (int k = 1; k < 100; k++)
                {
                    string text = playerName + " " + k.ToString();
                    flag = false;
                    for (int j = 0; j < allPlayers.Count; j++)
                    {
                        if (allPlayers[j].PlayerId != __instance.PlayerId && allPlayers[j].PlayerName.Equals(text, StringComparison.OrdinalIgnoreCase))
                        {
                            flag = true;
                            break;
                        }
                    }
                    if (!flag)
                    {
                        playerName = text;
                        break;
                    }
                }
            }
            __instance.GetComponent<Components.PlayerHelper>().OriginalPlayerName = playerName;
            __instance.Data.PlayerName = $"<color=white>{playerName}";
            __instance.Data.CensorNameAsync(new Action(delegate
            {
                __instance.RpcSetName(__instance.Data.PlayerName);
            }));

            return false;
        }
        [HarmonyPatch(nameof(PlayerControl.CheckColor))]
        [HarmonyPrefix]
        public static bool CheckColorPrefix(PlayerControl __instance, byte bodyColor)
        {
            if (__instance.isDummy || ExtraSettingsTab.Commands.Color.EnumValue != ExtraSettingsTab.UseCondition.Everyone) return true;

            __instance.RpcSetColor(bodyColor);

            return false;
        }
    }
}
