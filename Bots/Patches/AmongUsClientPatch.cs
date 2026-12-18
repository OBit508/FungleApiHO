using AmongUs.GameOptions;
using AmongUs.InnerNet.GameDataMessages;
using FungleApiHO.Components;
using FungleApiHO.Networking;
using FungleApiHO.Utilities;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Bots.Patches
{
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.CoStartGameHost))]
    internal static class AmongUsClientPatch
    {
        public static void Prefix(AmongUsClient __instance)
        {
            if (!__instance.AmHost) return;

            RpcStream rpcStream = new RpcStream();
            foreach (PlayerControl playerControl in PlayerControl.AllPlayerControls)
            {
                if (playerControl.TryGetComponent(out PlayerBot playerBot) && playerBot.RemoveBeforeStart)
                {
                    playerBot.Remove();
                }

                if (playerControl.gameObject.layer == LayerMask.NameToLayer("Ghost"))
                {
                    playerControl.gameObject.layer = LayerMask.NameToLayer("Players");
                    if (!playerControl.AmOwner)
                    {
                        rpcStream.AddMessage(new RpcSetRoleMessage(playerControl.NetId, RoleTypes.CrewmateGhost, true).SafeCast<IGameDataMessage>());
                    }
                }

                if (playerControl.TryGetComponent(out PlayerHelper playerHelper) && playerHelper.UsingTag)
                {
                    rpcStream.AddMessage(new RpcSetNameMessage(playerControl.NetId, playerControl.Data.NetId, $"<color=white>{playerHelper.OriginalPlayerName}").SafeCast<IGameDataMessage>());
                }
            }
            rpcStream.SendMessages();
        }
    }
}
