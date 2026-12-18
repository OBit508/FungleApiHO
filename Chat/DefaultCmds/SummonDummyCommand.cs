using FungleApiHO.Api;
using FungleApiHO.Bots;
using FungleApiHO.Components;
using FungleApiHO.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Chat.DefaultCmds
{
    internal class SummonDummyCommand : BaseChatCommand
    {
        public override string CommandName => "summondummy";
        public override void ExecuteCommand(IEnumerable<string> args, PlayerControl pc)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            if (!pc.GetComponent<PlayerHelper>().Permissions.Contains("Host"))
            {
                ChatManager.SendSystemMessage(pc, ChatTranslations.OnlyHostCmdMessage.GetString());
                return;
            }

            BotManager.CreateBot(StringNames.Dummy.GetString(), null, LobbyBehaviour.Instance != null, null, delegate (PlayerBot playerBot)
            {
                playerBot.Player.CheckName(StringNames.Dummy.GetString());
                playerBot.Player.CheckColor(0);
                playerBot.KeepGameRunning = true;
                playerBot.GetComponent<DummyBehaviour>().enabled = true;
            });
        }
    }
}
