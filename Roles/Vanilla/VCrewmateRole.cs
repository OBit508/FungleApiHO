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
    public class VCrewmateRole : CustomRole
    {
        public override ModdedTeam Team => ModdedTeamManager.Crewmates;
        public override StringNames RoleName => StringNames.Crewmate;
        public override StringNames RoleDescription => default;
        public override Color RoleColor => Palette.CrewmateBlue;
        public override RoleTypes BaseRole => RoleTypes.Crewmate;
        public override byte GetCount() => (byte)GameOptionsManager.Instance.CurrentGameOptions.RoleOptions.GetNumPerGame(BaseRole);
        public override byte GetChance() => (byte)GameOptionsManager.Instance.CurrentGameOptions.RoleOptions.GetChancePerGame(BaseRole);
    }
}
