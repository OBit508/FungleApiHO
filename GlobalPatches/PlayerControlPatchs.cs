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
using static Rewired.ReInput;

namespace FungleApiHO.GlobalPatches
{
    [HarmonyPatch(typeof(PlayerControl))]
    internal static class PlayerControlPatchs
    {
        internal static List<Il2CppSystem.Type> AllPlayerComponents = new List<Il2CppSystem.Type>();
        [HarmonyPatch(nameof(PlayerControl.Start))]
        [HarmonyPrefix]
        public static void StartPrefix(PlayerControl __instance)
        {
            foreach (Il2CppSystem.Type type in AllPlayerComponents)
            {
                __instance.gameObject.AddComponent(type).SafeCast<PlayerComponent>().player = __instance;
            }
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
