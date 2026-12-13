using AmongUs.Data;
using AmongUs.InnerNet.GameDataMessages;
using Assets.CoreScripts;
using FungleApiHO.Components;
using FungleApiHO.Utilities;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

namespace FungleApiHO.Chat.Patches
{
    [HarmonyPatch(typeof(ChatController))]
    internal static class ChatControllerPatch
    {
        public static string lastText;
        public static TextMeshPro command;
        [HarmonyPatch(nameof(ChatController.Awake))]
        [HarmonyPostfix]
        public static void AwakePostfix(ChatController __instance)
        {
            command = GameObject.Instantiate<TextMeshPro>(__instance.freeChatField.textArea.outputText, __instance.freeChatField.textArea.outputText.transform.parent);
            command.color = new Color(0.7f, 0.7f, 0.7f, 0.7f);
            command.text = string.Empty;
            lastText = string.Empty;
        }
        [HarmonyPatch(nameof(ChatController.Update))]
        [HarmonyPostfix]
        public static void UpdatePostfix(ChatController __instance)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            if (lastText != __instance.freeChatField.textArea.text)
            {
                command.transform.localPosition = __instance.freeChatField.textArea.outputText.transform.localPosition;

                lastText = __instance.freeChatField.textArea.text;

                BaseChatCommand baseChatCommand = null;

                string text = lastText;

                bool useCmd = false;

                if (text.StartsWith("/cmd ") && text.Length > 5)
                {
                    text = text.Substring(5);
                    text = "/" + text;
                    useCmd = true;
                }

                command.text = ChatManager.TryFindSomeCommand(text, useCmd, ref baseChatCommand);
            }
        }
        [HarmonyPatch(nameof(ChatController.AddChat))]
        [HarmonyPrefix]
        public static bool AddChatPrefix(ChatController __instance, PlayerControl sourcePlayer, string chatText, bool censor)
        {
            if (!AmongUsClient.Instance.AmHost) return true;

            BaseChatCommand baseChatCommand = null;

            if (string.IsNullOrEmpty(chatText)) return true;

            PlayerHelper playerHelper = sourcePlayer.GetComponent<PlayerHelper>();

            bool usingTag = !AmongUsClient.Instance.IsGameStarted && playerHelper.ModdedPlayer && playerHelper.UsingTag;
            if (usingTag)
            {
                chatText = chatText.Substring(1);
            }

            if (string.IsNullOrEmpty(chatText)) return true;

            bool useCmd = false;

            if (chatText.StartsWith("/cmd ") && chatText.Length > 5)
            {
                chatText = chatText.Substring(5);
                chatText = "/" + chatText;
                useCmd = true;
            }

            if (string.IsNullOrEmpty(chatText)) return true;

            ChatManager.TryFindSomeCommand(chatText, false, ref baseChatCommand);

            if (baseChatCommand != null && sourcePlayer)
            {
                if (!useCmd && sourcePlayer.AmOwner)
                {
                    NetworkedPlayerInfo data = PlayerControl.LocalPlayer.Data;
                    NetworkedPlayerInfo data2 = sourcePlayer.Data;
                    ChatBubble pooledBubble = __instance.GetPooledBubble();
                    try
                    {
                        pooledBubble.transform.SetParent(__instance.scroller.Inner);
                        pooledBubble.transform.localScale = Vector3.one;
                        bool flag = sourcePlayer == PlayerControl.LocalPlayer;
                        if (flag)
                        {
                            pooledBubble.SetRight();
                        }
                        else
                        {
                            pooledBubble.SetLeft();
                        }
                        bool flag2 = MeetingHud.Instance && MeetingHud.Instance.DidVote(sourcePlayer.PlayerId);
                        pooledBubble.SetCosmetics(data2);
                        __instance.SetChatBubbleName(pooledBubble, data2, data2.IsDead, flag2, PlayerNameColor.Get(data2), null);
                        if (censor && DataManager.Settings.Multiplayer.CensorChat)
                        {
                            chatText = BlockedWords.CensorWords(chatText, false);
                        }
                        pooledBubble.SetText(usingTag ? $"\n{chatText}" : chatText);
                        pooledBubble.AlignChildren();
                        __instance.AlignAllBubbles();
                        if (!__instance.IsOpenOrOpening && __instance.notificationRoutine == null)
                        {
                            __instance.notificationRoutine = __instance.StartCoroutine(__instance.BounceDot());
                        }
                        if (!flag && !__instance.IsOpenOrOpening)
                        {
                            SoundManager.Instance.PlaySound(__instance.messageSound, false, 1f, null).pitch = 0.5f + (float)sourcePlayer.PlayerId / 15f;
                            __instance.chatNotification.SetUp(sourcePlayer, chatText);
                        }
                    }
                    catch (Exception ex)
                    {
                        ChatController.Logger.Error(ex.Message, null);
                        __instance.chatBubblePool.Reclaim(pooledBubble);
                    }

                    baseChatCommand.ExecuteCommand(chatText.Split(" ").Skip(1), sourcePlayer);

                    return false;
                }
                baseChatCommand.ExecuteCommand(chatText.Split(" ").Skip(1), sourcePlayer);
            }

            return !useCmd;
        }
        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcSendChat))]
        public static class PlayerControlFix
        { 
            public static bool Prefix(PlayerControl __instance, string chatText)
            {
                if (!__instance.AmOwner) return true;

                bool usingTag = !AmongUsClient.Instance.IsGameStarted && __instance.GetComponent<PlayerHelper>().UsingTag;

                if (string.IsNullOrWhiteSpace(chatText))
                {
                    return false;
                }
                if (AmongUsClient.Instance.AmClient && DestroyableSingleton<HudManager>.Instance)
                {
                    DestroyableSingleton<HudManager>.Instance.Chat.AddChat(__instance, usingTag ? $"\n{chatText}" : chatText, true);
                }

                if (!chatText.StartsWith("/cmd ") || !AmongUsClient.Instance.AmHost)
                {
                    RpcSendChatMessage rpcSendChatMessage = new RpcSendChatMessage(__instance.NetId, usingTag ? $"\n{chatText}" : chatText);
                    AmongUsClient.Instance.LateBroadcastReliableMessage(rpcSendChatMessage.SafeCast<IGameDataMessage>());
                }

                return false;
            }
        }
    }
}
