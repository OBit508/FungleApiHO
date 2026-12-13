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
                ChatManager.SendSystemMessage(pc, ChatTranslations.OnlyLobbyCmdMessage.GetString());
                return;
            }

            if (ExtraSettingsTab.Commands.Noclip.EnumValue != ExtraSettingsTab.UseCondition.Everyone && !pc.AmOwner || ExtraSettingsTab.Commands.Noclip.EnumValue == ExtraSettingsTab.UseCondition.Nobody)
            {
                ChatManager.SendSystemMessage(pc, ChatTranslations.CmdDisabledMessage.GetString());
                return;
            }

            if (pc.gameObject.layer == LayerMask.NameToLayer("Ghost"))
            {
                ChatManager.SendSystemMessage(pc, ChatTranslations.NoclipDisableMessage.GetString());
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
            ChatManager.SendSystemMessage(pc, ChatTranslations.NoclipMessage.GetString());
        }
    }
}
