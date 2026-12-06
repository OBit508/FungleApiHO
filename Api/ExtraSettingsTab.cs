using FungleApiHO.Attributes;
using FungleApiHO.GameOptions;
using FungleApiHO.GameOptions.Options;
using FungleApiHO.PluginLoading;
using FungleApiHO.Translation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Api
{
    internal class ExtraSettingsTab : BaseSettingTab
    {
        public override StringNames EditTabButtonText { get; } = TranslationManager.GetStringName("Extra Settings");
        public override StringNames TabDescriptionText { get; } = TranslationManager.GetStringName("Configure extra lobby settings.");
        public class Commands : SettingsGroup
        {
            public override StringNames GroupName { get; } = TranslationManager.GetStringName("Commands");

            public static ModdedToggleOption Color = new ModdedToggleOption("/color active", true);
            public static ModdedToggleOption Noclip = new ModdedToggleOption("/noclip active", true);
        }
        public ExtraSettingsTab(ModPlugin modPlugin)
        {
            Initialize(modPlugin);
        }
    }
}
