using AmongUs.InnerNet.GameDataMessages;
using Assets.CoreScripts;
using FungleApiHO.Utilities;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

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

                command.text = ChatCommandManager.TryFindSomeCommand(text, useCmd, ref baseChatCommand);
            }
        }
        [HarmonyPatch(nameof(ChatController.AddChat))]
        [HarmonyPostfix]
        public static bool AddChatPrefix(ChatController __instance, string chatText)
        {
            if (!AmongUsClient.Instance.AmHost) return true;

            BaseChatCommand baseChatCommand = null;

            bool useCmd = false;

            if (chatText.StartsWith("/cmd ") && chatText.Length > 5)
            {
                chatText = chatText.Substring(5);
                chatText = "/" + chatText;
                useCmd = true;
            }

            if (string.IsNullOrEmpty(chatText)) return true;

            ChatCommandManager.TryFindSomeCommand(chatText, false, ref baseChatCommand);

            if (baseChatCommand != null)
            {
                baseChatCommand.ExecuteCommand(chatText.Split(" ").Skip(1));
            }

            return !useCmd;
        }
        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcSendChat))]
        public static class PlayerControlFix
        { 
            public static bool Prefix(PlayerControl __instance, string chatText)
            {
                if (!__instance.AmOwner || !AmongUsClient.Instance.AmHost) return true;

                if (string.IsNullOrWhiteSpace(chatText))
                {
                    return false;
                }
                if (AmongUsClient.Instance.AmClient && DestroyableSingleton<HudManager>.Instance)
                {
                    DestroyableSingleton<HudManager>.Instance.Chat.AddChat(__instance, chatText, true);
                }

                if (!chatText.StartsWith("/cmd "))
                {
                    RpcSendChatMessage rpcSendChatMessage = new RpcSendChatMessage(__instance.NetId, chatText);
                    AmongUsClient.Instance.LateBroadcastReliableMessage(rpcSendChatMessage.SafeCast<IGameDataMessage>());
                }

                return false;
            }
        }
    }
}
