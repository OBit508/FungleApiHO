using AmongUs.InnerNet.GameDataMessages;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Epic.OnlineServices.Presence;
using FungleApiHO.Api;
using FungleApiHO.Assets;
using FungleApiHO.Assets.Late;
using FungleApiHO.Chat;
using FungleApiHO.Networking;
using FungleApiHO.Utilities;
using HarmonyLib;
using Hazel;
using InnerNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace FungleApiHO.Bots.Patches
{
    [HarmonyPatch(typeof(PlayerControl))]
    internal static class PlayerControlPatch
    {
        public static LateSprite Test = new LateSprite("FungleApiHO.Assets.teste.png", 100, true);
        public static PlayerControl WaitingReport;
        [HarmonyPatch(nameof(PlayerControl.Start))]
        [HarmonyPostfix]
        public static void StartPostfix(PlayerControl __instance)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            __instance.StartCoroutine(WaitForPlayer(__instance).WrapToIl2Cpp());
        }
        [HarmonyPatch(nameof(PlayerControl.ReportDeadBody))]
        [HarmonyPrefix]
        public static bool ReportDeadBodyPrefix(PlayerControl __instance, NetworkedPlayerInfo target)
        {
            if (!AmongUsClient.Instance.AmHost) return true;

            if (AmongUsClient.Instance.IsGameOver)
            {
                return false;
            }
            if (MeetingHud.Instance)
            {
                return false;
            }
            if (target == null && PlayerControl.LocalPlayer.myTasks.ToArray().Any<PlayerTask>(new Func<PlayerTask, bool>(PlayerTask.TaskIsEmergency)))
            {
                return false;
            }
            if (__instance.Data.IsDead)
            {
                return false;
            }
            MeetingRoomManager.Instance.AssignSelf(__instance, target);
            if (GameManager.Instance.CheckTaskCompletion())
            {
                return false;
            }
            if (WaitingReport != null) return false;

            foreach (NetworkedPlayerInfo info in GameData.Instance.AllPlayers)
            {
                if (info.Disconnected && !info.IsBot())
                {
                    info.Disconnected = false;
                    info.MarkDirty();
                }

                if (info.Object != null)
                {
                    if (info.Object.TryGetComponent(out PlayerBot playerBot) && playerBot.RemoveBeforeMeeting)
                    {
                        playerBot.Remove();
                    }
                }
            }
            __instance.StartCoroutine(WaitToRemoveBots(__instance, target).WrapToIl2Cpp());

            return false;
        }
        public static System.Collections.IEnumerator WaitToRemoveBots(PlayerControl playerControl, NetworkedPlayerInfo target)
        {
            if (GameData.Instance.AllPlayers.ToArray().Any(p => p.IsBot() && p.Disconnected))
            {
                WaitingReport = playerControl;
                yield return new WaitForSeconds(0.21f);
                BotManager.DestroyAllDisconnected();
            }

            WaitingReport = null;
            DestroyableSingleton<HudManager>.Instance.OpenMeetingRoom(playerControl);
            playerControl.RpcStartMeeting(target);
        }
        public static System.Collections.IEnumerator WaitForPlayer(PlayerControl playerControl)
        {
            while (GameData.Instance == null || playerControl.Data == null || playerControl.Data.IsIncomplete) yield return null;

            if (playerControl.TryGetComponent(out PlayerBot playerBot))
            {
                playerBot.OnReady?.Invoke();
            }
            else
            {
                if (playerControl.AmOwner)
                {
                    if (BotManager.SystemBot != null) yield break;

                    if (Helpers.ServerIsVanilla)
                    {
                        ChatManager.SendSystemMessage(playerControl, string.Format(FungleTranslation.LobbyMessage.GetString(), FungleApiHOPlugin.Instance.ModVersion));
                        yield break;
                    }
                    BotManager.SystemBot = BotManager.CreateBot(BotManager.SystemBotName, new Vector2(0, 3.5f), false, delegate (NetworkedPlayerInfo.PlayerOutfit playerOutfit)
                    {
                        playerOutfit.ColorId = 15;
                        playerOutfit.HatId = "hat_wallcap";
                        playerOutfit.SkinId = "skin_Wall";
                    }, delegate (PlayerBot bot)
                    {
                        ChatManager.SendSystemMessage(playerControl, string.Format(FungleTranslation.LobbyMessage.GetString(), FungleApiHOPlugin.Instance.ModVersion));
                    });
                    BotManager.SystemBot.RemoveBeforeStart = true;
                    BotManager.SystemBot.RemoveBeforeMeeting = true;
                }
                else
                {
                    ChatManager.SendSystemMessage(playerControl, string.Format(FungleTranslation.LobbyMessage.GetString(), FungleApiHOPlugin.Instance.ModVersion));
                }
            }
        }
    }
}
