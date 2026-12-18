using FungleApiHO.Bots;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Il2CppMono.Security.X509.X520;

namespace FungleApiHO.Chat.DefaultCmds
{
    internal class HelpCommand : BaseChatCommand
    {
        public override string CommandName => "help";
        public override void ExecuteCommand(IEnumerable<string> args, PlayerControl pc)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            ChatManager.SendSystemMessage(pc, ChatTranslations.HelpMessage.GetString());
        }
    }
}
