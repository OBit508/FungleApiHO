using FungleApiHO.Base.Rpc;
using FungleApiHO.Components;
using Hazel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Api.Rpcs
{
    internal class RpcSendTagEnabled : SimpleRpc<PlayerControl>
    {
        public override void Handle(PlayerControl innerNetObject, MessageReader messageReader)
        {
            if (innerNetObject.OwnerId != AmongUsClient.Instance.HostId) return;

            PlayerControl.LocalPlayer.GetComponent<PlayerHelper>().UsingTag = true;
        }
    }
}
