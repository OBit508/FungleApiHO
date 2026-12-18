using AmongUs.GameOptions;
using FungleApiHO.Teams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Roles.Vanilla
{
    public class VImpostorRole : CustomRole
    {
        public override ModdedTeam Team => ModdedTeamManager.Impostors;
        public override StringNames RoleName => StringNames.Impostor;
        public override StringNames RoleDescription => default;
        public override Color RoleColor => Palette.ImpostorRed;
        public override RoleTypes BaseRole => RoleTypes.Impostor;
        public override byte GetCount() => (byte)GameOptionsManager.Instance.CurrentGameOptions.RoleOptions.GetNumPerGame(BaseRole);
        public override byte GetChance() => (byte)GameOptionsManager.Instance.CurrentGameOptions.RoleOptions.GetChancePerGame(BaseRole);
    }
}
