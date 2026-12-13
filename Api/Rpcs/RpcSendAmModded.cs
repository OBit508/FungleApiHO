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
    internal class RpcSendAmModded : SimpleRpc<PlayerControl>
    {
        public override void Write(MessageWriter messageWriter)
        {
            messageWriter.Write(EOSManager.Instance.FriendCode);
        }
        public override void Handle(PlayerControl innerNetObject, MessageReader messageReader)
        {
            innerNetObject.FriendCode = messageReader.ReadString();
            innerNetObject.GetComponent<PlayerHelper>().ModdedPlayer = true;
        }
    }
}
