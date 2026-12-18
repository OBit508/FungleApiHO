using AmongUs.GameOptions;
using FungleApiHO.Api;
using FungleApiHO.Roles;
using FungleApiHO.Roles.Vanilla;
using FungleApiHO.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Teams
{
    public class ImpostorTeam : ModdedTeam
    {
        public override bool FriendlyFire => false;
        public override bool KnowMembers => true;
        public override Color TeamColor => Palette.ImpostorRed;
        public override StringNames TeamName => StringNames.Impostor;
        public override StringNames PluralName { get; } = FungleTranslation.ImpostorsText;
        public override void CallGameOver(GameManager gameManager)
        {
            switch (GameData.LastDeathReason)
            {
                case DeathReason.Exile:
                    gameManager.RpcEndGame(GameOverReason.ImpostorsByVote, false);
                    break;
                case DeathReason.Kill:
                    gameManager.RpcEndGame(GameOverReason.ImpostorsByKill, false);
                    break;
                default:
                    gameManager.RpcEndGame(GameOverReason.CrewmateDisconnect, false);
                    break;
            }
        }
        public override CategoryHeaderEditRole CreatCategoryHeaderEditRole(Transform parent)
        {
            CategoryHeaderEditRole categoryHeaderEditRole = UnityEngine.Object.Instantiate(PrefabUtils.FindPrefab<CategoryHeaderEditRole>(), Vector3.zero, Quaternion.identity, parent);
            categoryHeaderEditRole.SetHeader(StringNames.ImpostorRolesHeader, 20);
            categoryHeaderEditRole.Title.enabled = true;
            return categoryHeaderEditRole;
        }
        public override CategoryHeaderRoleVariant CreateCategoryHeaderRoleVariant(Transform parent)
        {
            CategoryHeaderRoleVariant categoryHeaderRoleVariant = UnityEngine.Object.Instantiate(PrefabUtils.FindPrefab<CategoryHeaderRoleVariant>(), parent);
            categoryHeaderRoleVariant.SetHeader(StringNames.ImpostorRolesHeader, 61);
            categoryHeaderRoleVariant.Title.enabled = true;
            for (int i = 2; i < categoryHeaderRoleVariant.transform.GetChildCount(); i++)
            {
                categoryHeaderRoleVariant.transform.GetChild(i).gameObject.SetActive(false);
            }
            return categoryHeaderRoleVariant;
        }
        public override CustomRole DefaultRole => CustomRoleManager.GetRole<VImpostorRole>();
        public override byte DefaultPriority => 10;
    }
}
