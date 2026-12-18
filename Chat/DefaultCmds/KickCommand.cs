using FungleApiHO.Api;
using FungleApiHO.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Chat.DefaultCmds
{
    internal class KickCommand : BaseChatCommand
    {
        public override string CommandName => "kick";
        public override string[] Arguments { get; } = new string[] { "id" };
        public override void ExecuteCommand(IEnumerable<string> args, PlayerControl pc)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            if (!pc.GetComponent<PlayerHelper>().Permissions.Contains("Host"))
            {
                ChatManager.SendSystemMessage(pc, ChatTranslations.OnlyHostCmdMessage.GetString());
                return;
            }

            if (args.Count() == 1)
            {
                if (byte.TryParse(args.ElementAt(0), out byte result))
                {
                    int clientId = GameData.Instance.GetPlayerById(result)?.ClientId ?? int.MinValue;

                    if (clientId == int.MinValue) return;

                    AmongUsClient.Instance.KickPlayer(clientId, false);
                }
            }
        }
    }
}
