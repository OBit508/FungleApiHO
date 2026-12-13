using FungleApiHO.Api;
using FungleApiHO.Extensions;
using FungleApiHO.Utilities;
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
                ChatManager.SendSystemMessage(pc, ChatTranslations.CmdDisabledMessage.GetString());
                return;
            }

            if (args.Count() == 1)
            {
                if (byte.TryParse(args.ElementAt(0), out byte result))
                {
                    if (result >= Palette.PlayerColors.Count)
                    {
                        ChatManager.SendSystemMessage(pc, ChatTranslations.InvalidColorMessage.GetString());
                        return;
                    }

                    pc.RpcSetColor(result);
                    ChatManager.SendSystemMessage(pc, ChatTranslations.SetColorMessage.GetString());
                }
                else
                {
                    string st = args.ElementAt(0).ToLower();
                    StringNames stringNames = Palette.ColorNames.FirstOrDefault(c => c.GetString().ToLower() == st);
                    if (stringNames != default)
                    {
                        pc.RpcSetColor((byte)Palette.ColorNames.GetIndex(stringNames));
                        ChatManager.SendSystemMessage(pc, ChatTranslations.SetColorMessage.GetString());
                        return;
                    }
                    ChatManager.SendSystemMessage(pc, ChatTranslations.InvalidColorMessage.GetString());
                }
            }
        }
    }
}
