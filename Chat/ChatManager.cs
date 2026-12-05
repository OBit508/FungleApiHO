using AmongUs.InnerNet.GameDataMessages;
using FungleApiHO.Bots;
using FungleApiHO.Chat;
using FungleApiHO.Networking;
using FungleApiHO.PluginLoading;
using FungleApiHO.Utilities;
using Hazel;
using Il2CppSystem.Runtime.Serialization.Formatters.Binary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.UIElements;
using xCloud;

namespace FungleApiHO.Chat
{
    public static class ChatManager
    {
        public static Dictionary<string, BaseChatCommand> AllCommands = new Dictionary<string, BaseChatCommand>();

        internal static void RegisterCommand(Type type, ModPlugin modPlugin)
        {
            BaseChatCommand baseChatCommand = (BaseChatCommand)Activator.CreateInstance(type);

            if (AllCommands.ContainsKey(baseChatCommand.CommandName))
            {
                modPlugin.BasePlugin.Log.LogError($"Some command has the same name from {type.Name}");
                return;
            }

            AllCommands.Add(baseChatCommand.CommandName, baseChatCommand);

            modPlugin.BasePlugin.Log.LogInfo($"Registered Chat Command {type.Name}");
        }
        public static void SendSystemMessage(PlayerControl pc, string message)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            if (BotManager.SystemBot != null && BotManager.SystemBot.IsReady)
            {
                if (pc.AmOwner)
                {
                    HudManager.Instance.Chat.AddChat(BotManager.SystemBot.Player, message, true);
                    return;
                }
                MessageWriter messageWriter = AmongUsClient.Instance.StartRpcImmediately(BotManager.SystemBot.Player.NetId, 13, SendOption.Reliable, pc.OwnerId);
                messageWriter.Write(message);
                AmongUsClient.Instance.FinishRpcImmediately(messageWriter);
            }
            else
            {
                if (pc.AmOwner)
                {
                    string playerName = pc.Data.PlayerName;
                    pc.Data.PlayerName = BotManager.SystemBotName;
                    HudManager.Instance.Chat.AddChat(pc, message, true);
                    pc.Data.PlayerName = playerName;
                    return;
                }
                RpcStream rpcStream = new RpcStream();
                rpcStream.AddMessage(new RpcSetNameMessage(pc.NetId, pc.Data.NetId, BotManager.SystemBotName).SafeCast<IGameDataMessage>());
                rpcStream.AddMessage(new RpcSendChatMessage(pc.NetId, message).SafeCast<IGameDataMessage>());
                rpcStream.AddMessage(new RpcSetNameMessage(pc.NetId, pc.Data.NetId, pc.Data.PlayerName).SafeCast<IGameDataMessage>());
                rpcStream.SendMessages(pc.OwnerId);
            }
        }
        public static string TryFindSomeCommand(string entry, bool useCmd, ref BaseChatCommand baseChatCommand)
        {
            if (!entry.StartsWith("/")) return string.Empty;

            entry = entry.Substring(1);

            if (entry.Length <= 0) return string.Empty;

            string[] parts = entry.Split(" ");
            string commandPart = parts[0];

            if (commandPart.Length <= 0) return string.Empty;

            int args = parts.Skip(1).Count(p => p.Length > 0);

            string anyCommand = AllCommands.Keys.FirstOrDefault(c => c.StartsWith(commandPart));

            if (anyCommand == null || anyCommand.Length <= 0) return string.Empty;

            if (AllCommands.TryGetValue(anyCommand, out baseChatCommand))
            {
                string command = $"/{baseChatCommand.CommandName}";

                string[] typedArgs = parts.Skip(1).Where(p => p.Length > 0).ToArray();
                foreach (string typedArg in typedArgs)
                {
                    command += " " + typedArg;
                }

                for (int i = args; i < baseChatCommand.Arguments.Length; i++)
                {
                    command += " {" + baseChatCommand.Arguments[i] + "}";
                }

                if (useCmd) return $"/cmd {command.Substring(1)}";

                return command;
            }

            return string.Empty;
        }
    }
}
