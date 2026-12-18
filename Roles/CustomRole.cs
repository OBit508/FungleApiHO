using AmongUs.GameOptions;
using AmongUs.InnerNet.GameDataMessages;
using FungleApiHO.Attributes;
using FungleApiHO.Components;
using FungleApiHO.Extensions;
using FungleApiHO.GameOptions.Collections;
using FungleApiHO.Networking;
using FungleApiHO.Teams;
using FungleApiHO.Utilities;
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
        public CustomRoleHolder Holder;
        public PlayerControl Player;

        public virtual void Initialize(PlayerControl owner)
        {
            Player = owner;
            Holder = owner.GetComponent<CustomRoleHolder>();

            RpcStream rpcStream = new RpcStream();
            rpcStream.AddMessage(new RpcSetNameMessage(Player.NetId, Player.Data.NetId, $"{RoleColor.ToTag()}<size=65%>{RoleName.GetString()}</size>\n{Holder.Helper.OriginalPlayerName}").SafeCast<IGameDataMessage>());
            rpcStream.AddMessage(new RpcSetRoleMessage(Player.NetId, BaseRole, false).SafeCast<IGameDataMessage>());

            if (Team.KnowMembers)
            {
                foreach (PlayerControl playerControl in PlayerControl.AllPlayerControls.FindAll(new Predicate<PlayerControl>(p => p != Player && p.GetRole().Team == Team)))
                {
                    rpcStream.AddMessage(new RpcSetNameMessage(playerControl.NetId, playerControl.Data.NetId, $"{playerControl.GetRole().RoleColor.ToTag()}<size=65%>{playerControl.GetRole().RoleName.GetString()}</size>\n{playerControl.GetComponent<PlayerHelper>().OriginalPlayerName}").SafeCast<IGameDataMessage>());

                    if (!Team.FriendlyFire && RoleManager.IsImpostorRole(BaseRole))
                    {
                        rpcStream.AddMessage(new RpcSetRoleMessage(playerControl.NetId, RoleManager.IsImpostorRole(playerControl.GetRole().BaseRole) ? playerControl.GetRole().BaseRole : RoleTypes.Impostor, true).SafeCast<IGameDataMessage>());
                    }
                }
            }

            rpcStream.SendMessages(Player.OwnerId);
        }
        public virtual void Deinitialize() { }

        public virtual byte GetCount() => RoleOptions.RoleCount.Value;
        public virtual byte GetChance() => RoleOptions.RoleChance.Value;
    }
}
