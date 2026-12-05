using BepInEx.Unity.IL2CPP.Utils.Collections;
using HarmonyLib;
using Hazel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Bots.Patches
{
    [HarmonyPatch(typeof(GameManager), nameof(GameManager.RpcEndGame))]
    internal static class GameManagerPatch
    {
        public static bool Prefix(GameManager __instance, GameOverReason endReason)
        {
            if (!AmongUsClient.Instance.AmHost) return true;

            foreach (NetworkedPlayerInfo info in GameData.Instance.AllPlayers)
            {
                if (info.Disconnected && !info.IsBot())
                {
                    info.Disconnected = false;
                    info.MarkDirty();
                }

                if (info.Object != null)
                {
                    if (info.Object.TryGetComponent(out PlayerBot playerBot) && playerBot.RemoveBeforeEndGame)
                    {
                        playerBot.Remove();
                    }
                }
            }

            __instance.ShouldCheckForGameEnd = false;
            __instance.logger.Info(string.Format("Endgame for {0}", endReason), null);

            __instance.StartCoroutine(CoEndGame(__instance, endReason).WrapToIl2Cpp());

            return false;
        }
        public static System.Collections.IEnumerator CoEndGame(GameManager gameManager, GameOverReason endReason)
        {
            if (GameData.Instance.AllPlayers.ToArray().Any(p => p.IsBot() && p.Disconnected))
            {
                yield return new WaitForSeconds(0.21f);
                BotManager.DestroyAllDisconnected();
            }
            MessageWriter messageWriter = AmongUsClient.Instance.StartEndGame();
            messageWriter.Write((byte)endReason);
            messageWriter.Write(false);
            AmongUsClient.Instance.FinishEndGame(messageWriter);
        }
    }
}
