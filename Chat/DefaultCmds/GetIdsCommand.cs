using FungleApiHO.Bots;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Chat.DefaultCmds
{
    internal class GetIdsCommand : BaseChatCommand
    {
        public override string CommandName => "id";
        public override void ExecuteCommand(IEnumerable<string> args, PlayerControl pc)
        {
            ChatManager.SendSystemMessage(pc, $"{string.Join("\n", PlayerControl.AllPlayerControls.ToArray().Where(p => p.Data != null && !p.Data.IsBot()).Select(p => $"{p.Data.PlayerName}: {p.PlayerId}"))}");
        }
    }
}
