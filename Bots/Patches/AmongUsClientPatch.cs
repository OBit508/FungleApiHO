using AmongUs.GameOptions;
using AmongUs.InnerNet.GameDataMessages;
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
                        RpcStream rpcStream = new RpcStream();
                        rpcStream.AddMessage(new RpcSetRoleMessage(playerControl.NetId, RoleTypes.CrewmateGhost, true).SafeCast<IGameDataMessage>());
                        rpcStream.AddMessage(new RpcSetRoleMessage(playerControl.NetId, RoleTypes.Crewmate, true).SafeCast<IGameDataMessage>());
                        rpcStream.SendMessages(playerControl.OwnerId);
                    }
                }
            }
        }
    }
}
