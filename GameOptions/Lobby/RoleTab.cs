using AmongUs.GameOptions;
using FungleApiHO.Api;
using FungleApiHO.Extensions;
using FungleApiHO.PluginLoading;
using FungleApiHO.Roles;
using FungleApiHO.Teams;
using FungleApiHO.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using xCloud;

namespace FungleApiHO.GameOptions.Lobby
{
    public class RoleTab : LobbyTab
    {
        public override string EditTabButtonText => StringNames.RolesSettings.GetString();
        public override string TabDescriptionText => StringNames.RoleSettingsDescription.GetString();
        public virtual void SetQuotaTab(RolesSettingsMenu rolesSettingsMenu, List<CategoryHeaderEditRole> headerEditRoles)
        {
            float num = 0.662f;
            rolesSettingsMenu.roleTabs = new Il2CppSystem.Collections.Generic.List<PassiveButton>();
            rolesSettingsMenu.roleTabs.Add(rolesSettingsMenu.AllButton);
            Dictionary<ModdedTeam, List<CustomRole>> teams = Plugin.GetTeamsAndRoles();
            foreach (KeyValuePair<ModdedTeam, List<CustomRole>> pair in teams)
            {
                List<CustomRole> validRoles = pair.Value;
                validRoles.RemoveAll(r => r.HideInLobby);
                if (validRoles.Count > 0)
                {
                    CategoryHeaderEditRole categoryHeaderEditRole = pair.Key.CreatCategoryHeaderEditRole(rolesSettingsMenu.RoleChancesSettings.transform);
                    categoryHeaderEditRole.transform.localPosition = new Vector3(4.986f, num, -2f);
                    headerEditRoles.Add(categoryHeaderEditRole);
                    num -= 0.522f;
                    foreach (CustomRole role in validRoles)
                    {
                        CreateQuotaOption(rolesSettingsMenu, role, ref num);
                    }
                    num -= 0.22f;
                }
            }
        }
        public virtual void CreateQuotaOption(RolesSettingsMenu rolesSettingsMenu, CustomRole customRole, ref float yPos)
        {
            RoleOptionSetting option = UnityEngine.Object.Instantiate(rolesSettingsMenu.roleOptionSettingOrigin, rolesSettingsMenu.RoleChancesSettings.transform);

            SpriteRenderer[] componentsInChildren = option.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < componentsInChildren.Length; i++)
            {
                componentsInChildren[i].material.SetInt(PlayerMaterial.MaskLayer, 20);
            }
            foreach (TextMeshPro textMeshPro in option.GetComponentsInChildren<TextMeshPro>(true))
            {
                textMeshPro.fontMaterial.SetFloat("_StencilComp", 3f);
                textMeshPro.fontMaterial.SetFloat("_Stencil", (float)20);
            }

            option.OnValueChanged = new Action<OptionBehaviour>(delegate
            {
                customRole.RoleOptions.SetLocal((byte)option.RoleMaxCount, (byte)option.RoleChance);
                option.UpdateValuesAndText(GameOptionsManager.Instance.CurrentGameOptions.RoleOptions);
            });
            option.roleMaxCount = customRole.MaxRoleCount;
            option.UpdateValuesAndText(GameOptionsManager.Instance.CurrentGameOptions.RoleOptions);
            option.SetClickMask(rolesSettingsMenu.ButtonClickMask);
            option.transform.localPosition = new Vector3(-0.15f, yPos, -2f);
            option.titleText.text = customRole.RoleName.GetString();
            option.labelSprite.color = customRole.RoleColor;
            option.countText.text = customRole.RoleOptions.LocalRoleCount.Value.ToString();
            option.chanceText.text = customRole.RoleOptions.LocalRoleChance.Value.ToString();
            option.AdjustCountButtonsActiveState();
            option.AdjustChanceButtonsActiveState();
            if (customRole.RoleOptions.Options.Count > 0)
            {
                PassiveButton cog = GameObject.Instantiate(FungleAssets.CogPrefab, option.transform);
                cog.transform.localPosition = new Vector3(-1.278f, -0.3f, 0f);
                cog.ClickMask = rolesSettingsMenu.ButtonClickMask;
                cog.SetNewAction(delegate
                {
                    ChangeTab(rolesSettingsMenu, customRole);
                });
            }
            option.gameObject.SetActive(true);
            rolesSettingsMenu.roleChances.Add(option);
            yPos += -0.43f;
        }
        public virtual void ChangeTab(RolesSettingsMenu rolesSettingsMenu, CustomRole customRole)
        {
            rolesSettingsMenu.roleDescriptionText.transform.parent.localPosition = new Vector3(2.5176f, -0.2731f, -1f);
            rolesSettingsMenu.roleDescriptionText.transform.parent.localScale = new Vector3(0.0675f, 0.1494f, 0.5687f);
            rolesSettingsMenu.AdvancedRolesSettings.transform.FindChild("InfoLabelBackground").transform.localPosition = new Vector3(1.082f, 0.1054f, -2.5f);
            rolesSettingsMenu.roleScreenshot.sprite = null;
            if (customRole.Screenshot != null)
            {
                RenderTexture rt = RenderTexture.GetTemporary(370, 230);
                Graphics.Blit(customRole.Screenshot.texture, rt);
                RenderTexture previous = RenderTexture.active;
                RenderTexture.active = rt;
                Texture2D resized = new Texture2D(370, 230);
                resized.ReadPixels(new Rect(0, 0, 370, 230), 0, 0);
                resized.Apply();
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);
                rolesSettingsMenu.roleScreenshot.sprite = Sprite.Create(resized, new Rect(0f, 0f, 370f, 230f), Vector2.one / 2f, 100f);
            }
            Transform transform = rolesSettingsMenu.AdvancedRolesSettings.transform.Find("Background");
            transform.localPosition = new Vector3(1.4041f, -7.08f, 0f);
            transform.GetComponent<SpriteRenderer>().size = new Vector2(89.4628f, 100f);
            for (int i = 0; i < rolesSettingsMenu.advancedSettingChildren.Count; i++)
            {
                GameObject.Destroy(rolesSettingsMenu.advancedSettingChildren[i].gameObject);
            }
            rolesSettingsMenu.ControllerSelectable.Clear();
            rolesSettingsMenu.advancedSettingChildren.Clear();
            rolesSettingsMenu.roleDescriptionText.text = customRole.RoleDescription.GetString();
            rolesSettingsMenu.roleTitleText.text = customRole.RoleName.GetString();
            float num = -0.872f;
            rolesSettingsMenu.roleHeaderSprite.color = customRole.RoleColor;
            rolesSettingsMenu.roleHeaderText.color = customRole.RoleColor.Darken(0.3f);
            rolesSettingsMenu.roleHeaderText.text = customRole.RoleName.GetString();
            foreach (IModdedOption config in customRole.RoleOptions.Options)
            {
                OptionBehaviour op = config.CreateOption(rolesSettingsMenu.AdvancedRolesSettings.transform);
                op.SetClickMask(rolesSettingsMenu.ButtonClickMask);
                op.transform.localPosition = new Vector3(2.17f, num, -2f);
                rolesSettingsMenu.advancedSettingChildren.Add(op);
                num += -0.45f;
            }
            rolesSettingsMenu.scrollBar.CalculateAndSetYBounds(rolesSettingsMenu.AdvancedRolesSettings.transform.GetChildCount(), 1f, 6f, 0.45f);
            rolesSettingsMenu.scrollBar.ScrollToTop();
            rolesSettingsMenu.RoleChancesSettings.SetActive(false);
            rolesSettingsMenu.AdvancedRolesSettings.SetActive(true);
            rolesSettingsMenu.RefreshChildren();
            rolesSettingsMenu.InitializeControllerNavigation();
        }
        public override void BuildEditTab(GameOptionsMenu gameOptionsMenu)
        {
            throw new NotImplementedException();
        }
        public RoleTab(ModPlugin modPlugin)
            : base(modPlugin) { }
    }
}
