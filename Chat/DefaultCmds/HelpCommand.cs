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

            ChatManager.SendSystemMessage(pc, "<b>Command list:</b>\n" +
                "<b>/ban {id}</b> bans a player (Host)\n" +
                "<b>/kick {id}</b> kicks a player (Host)\n" +
                "<b>/color {id}</b> sets your color\n" +
                "<b>/summonDummy</b> summons a dummy (Host)\n" +
                "<b>/noclip</b> allows wall clipping\n" +
                "<b>/mods</b> shows loaded mods\n" +
                "<b>/id</b> returns players ids\n" +
                "<b>/help</b> shows this message\n\n" +
                "<b>Use /cmd on the start of the commands to avoid showing to others.\n(Ex: /cmd color 5)");
        }
    }
}
