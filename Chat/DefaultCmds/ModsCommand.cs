using FungleApiHO.Bots;
using FungleApiHO.PluginLoading;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Chat.DefaultCmds
{
    internal class ModsCommand : BaseChatCommand
    {
        public override string CommandName => "mods";
        public override void ExecuteCommand(IEnumerable<string> args, PlayerControl pc)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            ChatManager.SendSystemMessage(pc, $"{string.Join("\n", ModPluginManager.AllPlugins.Select(p => $"{p.FunglePlugin.ModName} ({p.FunglePlugin.PluginInfo.Metadata.GUID}): {p.FunglePlugin.ModVersion}"))}");
        }
    }
}
