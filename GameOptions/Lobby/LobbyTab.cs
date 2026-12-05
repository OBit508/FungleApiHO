using FungleApiHO.PluginLoading;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.GameOptions.Lobby
{
    public abstract class LobbyTab
    {
        public PassiveButton EditSettingsButton;

        public abstract string EditTabButtonText { get; }
        public abstract string TabDescriptionText { get; }

        public ModPlugin Plugin;

        public abstract void BuildEditTab(GameOptionsMenu gameOptionsMenu);

        public LobbyTab(ModPlugin modPlugin)
        {
            Plugin = modPlugin;
        }
    }
}
