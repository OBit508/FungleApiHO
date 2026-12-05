using AmongUs.GameOptions;
using AmongUs.InnerNet.GameDataMessages;
using FungleApiHO.Bots;
using FungleApiHO.Networking;
using FungleApiHO.Utilities;
using Hazel;
using InnerNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace FungleApiHO.Chat.DefaultCmds
{
    internal class NoclipCommand : BaseChatCommand
    {
        public override string CommandName => "noclip";
        public override string[] Arguments { get; } = new string[] { "true / false" };
        public override void ExecuteCommand(IEnumerable<string> args, PlayerControl pc)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            if (LobbyBehaviour.Instance == null)
            {
                ChatManager.SendSystemMessage(pc, "This command only can be used on lobby.");
                return;
            }

            if (args.Count() == 1)
            {
                if (bool.TryParse(args.ElementAt(0), out bool result))
                {
                    if (result)
                    {
                        if (pc.gameObject.layer == LayerMask.NameToLayer("Ghost"))
                        {
                            ChatManager.SendSystemMessage(pc, "Noclip is already enabled.");
                            return;
                        }
                        pc.gameObject.layer = LayerMask.NameToLayer("Ghost");
                        if (!pc.AmOwner)
                        {
                            MessageWriter messageWriter = AmongUsClient.Instance.StartRpcImmediately(BotManager.SystemBot.Player.NetId, 12, SendOption.Reliable, -1);
                            messageWriter.WriteNetObject(pc);
                            messageWriter.Write((int)(MurderResultFlags.Succeeded | MurderResultFlags.DecisionByHost));
                            AmongUsClient.Instance.FinishRpcImmediately(messageWriter);
                        }
                        ChatManager.SendSystemMessage(pc, "Noclip enabled.");
                    }
                    else
                    {
                        if (pc.gameObject.layer == LayerMask.NameToLayer("Players"))
                        {
                            ChatManager.SendSystemMessage(pc, "Noclip is already disabled.");
                            return;
                        }
                        pc.gameObject.layer = LayerMask.NameToLayer("Players");
                        if (!pc.AmOwner)
                        {
                            RpcStream rpcStream = new RpcStream();
                            rpcStream.AddMessage(new RpcSetRoleMessage(pc.NetId, RoleTypes.CrewmateGhost, true).SafeCast<IGameDataMessage>());
                            rpcStream.AddMessage(new RpcSetRoleMessage(pc.NetId, RoleTypes.Crewmate, true).SafeCast<IGameDataMessage>());
                            rpcStream.SendMessages(pc.OwnerId);
                        }
                        ChatManager.SendSystemMessage(pc, "Noclip disabled.");
                    }
                }
            }
        }
    }
}
