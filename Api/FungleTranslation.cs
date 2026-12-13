using FungleApiHO.Translation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Api
{
    [Translation("FungleApiHO.Assets.FungleTranslations")]
    public static class FungleTranslation
    {
        public static Translator CountText { get; } = new Translator("Player Count");
        public static Translator TeamPriorityText { get; } = new Translator("Team Priority");
        public static Translator TeamsRemainText { get; } = new Translator("Remaining Teams: {0}");
        public static Translator TeamsAmongUs { get; } = new Translator("There are {0} among us");
        public static Translator ImpostorsText { get; } = new Translator("Impostors");
        public static Translator AndText { get; } = new Translator(" and ");
        public static Translator TeamConfigButtonText { get; } = new Translator("Teams Settings");
        public static Translator TeamConfigDescText { get; } = new Translator("Edit the Teams settings for your lobby.");
        public static Translator LobbyMessage { get; } = new Translator("<b>Welcome!</b>\nYou're playing in a <color=red>modded</color> lobby.\n<size=1.5>Created using <b><color=#454545>FungleApiHO v{0}</color></b></size>\n\n<b>/mods</b> to list loaded mods\n<b>/help</b> for more");
    }
}
