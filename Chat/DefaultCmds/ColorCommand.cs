using FungleApiHO.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Chat.DefaultCmds
{
    internal class ColorCommand : BaseChatCommand
    {
        public override string CommandName => "color";
        public override string[] Arguments { get; } = new string[] { "id" };
        public override void ExecuteCommand(IEnumerable<string> args, PlayerControl pc)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            if (ExtraSettingsTab.Commands.Color.EnumValue != ExtraSettingsTab.UseCondition.Everyone && !pc.AmOwner || ExtraSettingsTab.Commands.Color.EnumValue == ExtraSettingsTab.UseCondition.Nobody)
            {
                ChatManager.SendSystemMessage(pc, "/color was disabled by host.");
                return;
            }

            if (args.Count() == 1)
            {
                if (byte.TryParse(args.ElementAt(0), out byte result))
                {
                    pc.RpcSetColor(result);
                    ChatManager.SendSystemMessage(pc, "Your color has been changed.");
                }
            }
        }
    }
}
