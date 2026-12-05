using FungleApiHO.Bots;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Chat.DefaultCmds
{
    internal class SummonDummyCommand : BaseChatCommand
    {
        public override string CommandName => "summonDummy";
        public override void ExecuteCommand(IEnumerable<string> args, PlayerControl pc)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            if (!pc.AmOwner)
            {
                ChatManager.SendSystemMessage(pc, "Only the host can use this command.");
                return;
            }

            BotManager.CreateBot("Dummy", null, LobbyBehaviour.Instance != null, null, delegate (PlayerBot playerBot)
            {
                playerBot.Player.CheckName("Dummy");
                playerBot.Player.CheckColor(0);
                playerBot.KeepGameRunning = true;
                playerBot.GetComponent<DummyBehaviour>().enabled = true;
            });
        }
    }
}
