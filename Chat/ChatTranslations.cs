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
        public static Translator InvalidArgumentsError { get; } = new Translator("Invalid arguments.");
        public static Translator NoPermissionError { get; } = new Translator("You don't have permission to use this command.");
        public static Translator SetColorMessage { get; } = new Translator("Your color has been changed.");
        public static Translator InvalidColorMessage { get; } = new Translator("Invalid color id.");
        public static Translator NoclipMessage { get; } = new Translator("Noclip enabled (it will be disabled when game starts).");
        public static Translator NoclipDisableMessage { get; } = new Translator("You can't disable noclip.");
        public static Translator SetRoleMessage { get; } = new Translator("{0}'s next role will be {1}.");
        public static Translator CmdDisabledMessage { get; } = new Translator("This command was disabled by host.");
        public static Translator OnlyHostCmdMessage { get; } = new Translator("Only the host can use this command.");
        public static Translator OnlyLobbyCmdMessage { get; } = new Translator("This command only can be used on lobby.");
        public static Translator HelpMessage { get; } = new Translator("<b>Command list:</b>\n" +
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
