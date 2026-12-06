using FungleApiHO.PluginLoading;
using FungleApiHO.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.GameOptions.Lobby
{
    public class SettingTab : LobbyTab
    {
        public BaseSettingTab Owner;

        public override string EditTabButtonText => Owner.EditTabButtonText.GetString();
        public override string TabDescriptionText => Owner.TabDescriptionText.GetString();
        public override void BuildEditTab(GameOptionsMenu gameOptionsMenu)
        {
            float num = 2;
            foreach (SettingsGroup group in Owner.Groups)
            {
                CategoryHeaderMasked categoryHeaderMasked = UnityEngine.Object.Instantiate(gameOptionsMenu.categoryHeaderOrigin, Vector3.zero, Quaternion.identity, gameOptionsMenu.settingsContainer);
                categoryHeaderMasked.SetHeader(group.GroupName, 20);
                categoryHeaderMasked.transform.localScale = Vector3.one * 0.63f;
                categoryHeaderMasked.transform.localPosition = new Vector3(-0.903f, num, -2f);
                num -= 0.63f;
                foreach (IModdedOption option in group.Options)
                {
                    OptionBehaviour op = option.CreateOption(gameOptionsMenu.settingsContainer);
                    op.LabelBackground.enabled = true;
                    op.transform.localPosition = new Vector3(0.952f, num, -2f);
                    op.SetClickMask(gameOptionsMenu.ButtonClickMask);
                    gameOptionsMenu.Children.Add(op);
                    num -= 0.45f;
                }
            }
            gameOptionsMenu.scrollBar.ScrollToTop();
            gameOptionsMenu.scrollBar.SetYBoundsMax(-num - 1.65f);
        }
        public SettingTab(ModPlugin modPlugin, BaseSettingTab baseSettingTab)
            : base(modPlugin) { Owner = baseSettingTab; }
    }
}
