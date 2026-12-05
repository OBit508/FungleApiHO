using FungleApiHO.GameOptions;
using FungleApiHO.GameOptions.Lobby;
using FungleApiHO.PluginLoading;
using FungleApiHO.Utilities;
using GameCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Api
{
    internal class VanillaSettingTab : LobbyTab
    {
        public override string EditTabButtonText => StringNames.GameSettingsLabel.GetString();
        public override string TabDescriptionText => StringNames.GameSettingsDescription.GetString();
        public override void BuildEditTab(GameOptionsMenu gameOptionsMenu)
        {
            float num = 0.713f;

            foreach (RulesCategory rulesCategory in GameManager.Instance.GameSettingsList.AllCategories)
            {
                CategoryHeaderMasked categoryHeaderMasked = GameObject.Instantiate<CategoryHeaderMasked>(gameOptionsMenu.categoryHeaderOrigin, Vector3.zero, Quaternion.identity, gameOptionsMenu.settingsContainer);
                categoryHeaderMasked.SetHeader(rulesCategory.CategoryName, 20);
                categoryHeaderMasked.transform.localScale = Vector3.one * 0.63f;
                categoryHeaderMasked.transform.localPosition = new Vector3(-0.903f, num, -2f);
                num -= 0.63f;
                foreach (BaseGameSetting baseGameSetting in rulesCategory.AllGameSettings)
                {
                    if (rulesCategory.CategoryName == StringNames.ImpostorsCategory && baseGameSetting != rulesCategory.AllGameSettings[0] || rulesCategory.CategoryName != StringNames.ImpostorsCategory)
                    {
                        OptionBehaviour optionBehaviour = null;
                        switch (baseGameSetting.Type)
                        {
                            case OptionTypes.Checkbox:
                                {
                                    optionBehaviour = GameObject.Instantiate<ToggleOption>(gameOptionsMenu.checkboxOrigin, Vector3.zero, Quaternion.identity, gameOptionsMenu.settingsContainer);
                                    optionBehaviour.transform.localPosition = new Vector3(0.952f, num, -2f);
                                    optionBehaviour.SetClickMask(gameOptionsMenu.ButtonClickMask);
                                    optionBehaviour.SetUpFromData(baseGameSetting, 20);
                                    gameOptionsMenu.Children.Add(optionBehaviour);
                                    break;
                                }
                            case OptionTypes.String:
                                {
                                    optionBehaviour = GameObject.Instantiate<StringOption>(gameOptionsMenu.stringOptionOrigin, Vector3.zero, Quaternion.identity, gameOptionsMenu.settingsContainer);
                                    optionBehaviour.transform.localPosition = new Vector3(0.952f, num, -2f);
                                    optionBehaviour.SetClickMask(gameOptionsMenu.ButtonClickMask);
                                    optionBehaviour.SetUpFromData(baseGameSetting, 20);
                                    gameOptionsMenu.Children.Add(optionBehaviour);
                                    break;
                                }
                            case OptionTypes.Float:
                            case OptionTypes.Int:
                                {
                                    optionBehaviour = GameObject.Instantiate<NumberOption>(gameOptionsMenu.numberOptionOrigin, Vector3.zero, Quaternion.identity, gameOptionsMenu.settingsContainer);
                                    optionBehaviour.transform.localPosition = new Vector3(0.952f, num, -2f);
                                    optionBehaviour.SetClickMask(gameOptionsMenu.ButtonClickMask);
                                    optionBehaviour.SetUpFromData(baseGameSetting, 20);
                                    gameOptionsMenu.Children.Add(optionBehaviour);
                                    break;
                                }
                            case OptionTypes.Player:
                                {
                                    optionBehaviour = GameObject.Instantiate<PlayerOption>(gameOptionsMenu.playerOptionOrigin, Vector3.zero, Quaternion.identity, gameOptionsMenu.settingsContainer);
                                    optionBehaviour.transform.localPosition = new Vector3(0.952f, num, -2f);
                                    optionBehaviour.SetClickMask(gameOptionsMenu.ButtonClickMask);
                                    optionBehaviour.SetUpFromData(baseGameSetting, 20);
                                    gameOptionsMenu.Children.Add(optionBehaviour);
                                    break;
                                }
                        }
                        if (optionBehaviour != null)
                        {
                            optionBehaviour.OnValueChanged = new Action<OptionBehaviour>(gameOptionsMenu.ValueChanged);
                        }
                        num -= 0.45f;
                    }
                }
            }
            gameOptionsMenu.scrollBar.ScrollToTop();
            gameOptionsMenu.scrollBar.SetYBoundsMax(-num - 1.65f);
        }
        public VanillaSettingTab(ModPlugin modPlugin)
            : base(modPlugin) { }
    }
}
