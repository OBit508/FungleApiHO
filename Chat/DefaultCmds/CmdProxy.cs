using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Chat.DefaultCmds
{
    internal class CmdProxy : BaseChatCommand
    {
        public override string CommandName => "cmd";
        public override string[] Arguments { get; } = new string[] { "command" };
    }
}
