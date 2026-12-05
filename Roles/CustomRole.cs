using AmongUs.GameOptions;
using FungleApiHO.Attributes;
using FungleApiHO.GameOptions.Collections;
using FungleApiHO.Teams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Roles
{
    [FungleIgnore]
    public abstract class CustomRole
    {
        public abstract ModdedTeam Team { get; }
        public abstract StringNames RoleName { get; }
        public abstract StringNames RoleDescription { get; }
        public abstract Color RoleColor { get; }
        public abstract RoleTypes BaseRole { get; }
        public virtual bool CanUseVent { get; }
        public virtual bool CanMurder { get; }
        public virtual bool CanSabotage { get; }
        public virtual bool KeepGameRunning { get; }
        public virtual bool CompletedTasksCountForProgress { get; }
        public virtual CustomRole GhostRole { get; }
        public virtual Sprite Screenshot { get; }
        public virtual bool HideInLobby { get; }
        public virtual bool HideInFreeplay { get; }
        public virtual byte MaxRoleCount { get; } = 15;
        public virtual byte DefaultCount { get; } = 0;
        public virtual byte DefaultChance { get; } = 0;
        public RoleOptionCollection RoleOptions;
    }
}
