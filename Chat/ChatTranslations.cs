using FungleApiHO.Translation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Chat
{
    [Translation("FungleApiHO.Assets.ChatTranslations")]
    public static class ChatTranslations
    {
        public static Translator SetColorMessage { get; } = new Translator("Your color has been changed.");
        public static Translator InvalidColorMessage { get; } = new Translator("Invalid color id.");
        public static Translator NoclipMessage { get; } = new Translator("Noclip enabled (it will be disabled when game starts).");
        public static Translator NoclipDisableMessage { get; } = new Translator("You can't disable noclip.");
        public static Translator CmdDisabledMessage { get; } = new Translator("This command was disabled by host.");
        public static Translator OnlyHostCmdMessage { get; } = new Translator("Only the host can use this command.");
        public static Translator OnlyLobbyCmdMessage { get; } = new Translator("This command only can be used on lobby.");
    }
}
