using FungleAPI.Base.Rpc;
using FungleApiHO.Extensions;
using FungleApiHO.Teams;
using FungleApiHO.Utilities;
using Hazel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Roles.Networking
{
    internal class RpcConfigureRole : AdvancedRpc<CustomRole, PlayerControl>
    {
        public override void Write(MessageWriter messageWriter, CustomRole data)
        {
            messageWriter.Write(data.RoleName.GetString());
            messageWriter.Write(data.RoleDescription.GetString());
            messageWriter.Write(((Color32)data.RoleColor).r);
            messageWriter.Write(((Color32)data.RoleColor).g);
            messageWriter.Write(((Color32)data.RoleColor).b);
            if (data.Team.KnowMembers)
            {
                IEnumerable<PlayerControl> members = PlayerControl.AllPlayerControls.ToSystemList().FindAll(p => p != data.Player && p.GetRole().Team == data.Team);
                messageWriter.WritePacked(members.Count());
                foreach (PlayerControl playerControl in members)
                {
                    messageWriter.Write(playerControl.GetRole().RoleName.GetString());
                    messageWriter.Write(((Color32)playerControl.GetRole().RoleColor).r);
                    messageWriter.Write(((Color32)playerControl.GetRole().RoleColor).g);
                    messageWriter.Write(((Color32)playerControl.GetRole().RoleColor).b);
                }
            }
            else
            {
                messageWriter.WritePacked(0);
            }
        }
        public override void Handle(PlayerControl innerNetObject, MessageReader messageReader)
        {
            if (innerNetObject.OwnerId != AmongUsClient.Instance.HostId) return;
        }
    }
}
