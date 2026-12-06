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
    [FungleIgnore]
    internal class ExtraSettingsTab : BaseSettingTab
    {
        public override StringNames EditTabButtonText { get; } = TranslationManager.GetStringName("Extra Settings");
        public override StringNames TabDescriptionText { get; } = TranslationManager.GetStringName("Configure extra lobby settings.");
        public class Commands : SettingsGroup
        {
            public override StringNames GroupName { get; } = TranslationManager.GetStringName("Commands");

            public static ModdedEnumOption<UseCondition> Color = new ModdedEnumOption<UseCondition>("Use /color condition", UseCondition.Everyone, new Dictionary<UseCondition, string>()
            {
                { UseCondition.Nobody, "Nobody" },
                { UseCondition.Host, "Host" },
                { UseCondition.Everyone, "Everyone" }
            });
            public static ModdedEnumOption<UseCondition> Noclip = new ModdedEnumOption<UseCondition>("Use /noclip condition", UseCondition.Everyone, new Dictionary<UseCondition, string>()
            {
                { UseCondition.Nobody, "Nobody" },
                { UseCondition.Host, "Host" },
                { UseCondition.Everyone, "Everyone" }
            });
        }
        public enum UseCondition
        {
            Nobody,
            Host,
            Everyone
        }
        public ExtraSettingsTab(ModPlugin modPlugin)
        {
            Initialize(modPlugin);
        }
    }
}
