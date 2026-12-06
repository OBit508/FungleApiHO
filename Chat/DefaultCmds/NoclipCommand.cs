using AmongUs.GameOptions;
using AmongUs.InnerNet.GameDataMessages;
using FungleApiHO.Api;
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
        public override void ExecuteCommand(IEnumerable<string> args, PlayerControl pc)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            if (LobbyBehaviour.Instance == null)
            {
                ChatManager.SendSystemMessage(pc, "This command only can be used on lobby.");
                return;
            }

            if (ExtraSettingsTab.Commands.Noclip.EnumValue != ExtraSettingsTab.UseCondition.Everyone && !pc.AmOwner || ExtraSettingsTab.Commands.Noclip.EnumValue == ExtraSettingsTab.UseCondition.Nobody)
            {
                ChatManager.SendSystemMessage(pc, "/noclip was disabled by host.");
                return;
            }

            if (pc.gameObject.layer == LayerMask.NameToLayer("Ghost"))
            {
                ChatManager.SendSystemMessage(pc, "You can't disable noclip.");
                return;
            }
            pc.gameObject.layer = LayerMask.NameToLayer("Ghost");
            if (!pc.AmOwner)
            {
                MessageWriter messageWriter = AmongUsClient.Instance.StartRpcImmediately(BotManager.SystemBot.Player.NetId, 12, SendOption.Reliable, pc.OwnerId);
                messageWriter.WriteNetObject(pc);
                messageWriter.Write((int)(MurderResultFlags.Succeeded | MurderResultFlags.DecisionByHost));
                AmongUsClient.Instance.FinishRpcImmediately(messageWriter);
            }
            ChatManager.SendSystemMessage(pc, "Noclip enabled (it will be disabled when game starts).");
        }
    }
}
