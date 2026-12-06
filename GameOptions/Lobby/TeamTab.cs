using FungleApiHO.Api;
using FungleApiHO.PluginLoading;
using FungleApiHO.Teams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.GameOptions.Lobby
{
    public class TeamTab : LobbyTab
    {
        public override string EditTabButtonText => FungleTranslation.TeamConfigButtonText.GetString();
        public override string TabDescriptionText => FungleTranslation.TeamConfigDescText.GetString();
        public override void BuildEditTab(GameOptionsMenu gameOptionsMenu)
        {
            float num = 2;
            foreach (ModdedTeam team in Plugin.Teams)
            {
                if (!team.HideInLobby)
                {
                    CategoryHeaderMasked categoryHeaderMasked = GameObject.Instantiate(gameOptionsMenu.categoryHeaderOrigin, Vector3.zero, Quaternion.identity, gameOptionsMenu.settingsContainer);
                    categoryHeaderMasked.SetHeader(team.TeamName, 20);
                    categoryHeaderMasked.transform.localScale = Vector3.one * 0.63f;
                    categoryHeaderMasked.transform.localPosition = new Vector3(-0.903f, num, -2f);
                    num -= 0.63f;
                    OptionBehaviour count = team.CreateCountOption(gameOptionsMenu.settingsContainer);
                    count.LabelBackground.enabled = true;
                    count.transform.localPosition = new Vector3(0.952f, num, -2f);
                    count.SetClickMask(gameOptionsMenu.ButtonClickMask);
                    gameOptionsMenu.Children.Add(count);
                    num -= 0.45f;
                    OptionBehaviour priority = team.CreatePriorityOption(gameOptionsMenu.settingsContainer);
                    priority.LabelBackground.enabled = true;
                    priority.transform.localPosition = new Vector3(0.952f, num, -2f);
                    priority.SetClickMask(gameOptionsMenu.ButtonClickMask);
                    gameOptionsMenu.Children.Add(priority);
                    num -= 0.45f;
                    foreach (IModdedOption option in team.TeamOptions.Options)
                    {
                        OptionBehaviour op = option.CreateOption(gameOptionsMenu.settingsContainer);
                        op.LabelBackground.enabled = true;
                        op.transform.localPosition = new Vector3(0.952f, num, -2f);
                        op.SetClickMask(gameOptionsMenu.ButtonClickMask);
                        gameOptionsMenu.Children.Add(op);
                        num -= 0.45f;
                    }
                }
            }
            gameOptionsMenu.scrollBar.ScrollToTop();
            gameOptionsMenu.scrollBar.SetYBoundsMax(-num - 1.65f);
        }
        public TeamTab(ModPlugin modPlugin)
            : base(modPlugin) { }
    }
}
