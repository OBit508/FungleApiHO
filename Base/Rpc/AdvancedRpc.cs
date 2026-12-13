using AmongUs.InnerNet.GameDataMessages;
using FungleApiHO.Api;
using FungleApiHO.Attributes;
using FungleApiHO.Base.Rpc;
using FungleApiHO.Networking;
using FungleApiHO.PluginLoading;
using FungleApiHO.Utilities;
using Hazel;
using InnerNet;
using System;

namespace FungleAPI.Base.Rpc
{
    /// <summary>
    /// Base class to create a Rpc
    /// </summary>
    /// <typeparam name="TData">The given type to the Write</typeparam>
    [FungleIgnore]
    public class AdvancedRpc<DataT> : BaseRpcHelper<InnerNetObject>
    {
        /// <summary>
        /// Send the Rpc
        /// </summary>
        public void Send(DataT data, InnerNetObject innerNetObject, SendOption sendOption = SendOption.Reliable, int targetClientId = -1)
        {
            CustomRpcManager.SendRpc(innerNetObject, CustomRpcManager.DefaultRpc, delegate (MessageWriter writer)
            {
                writer.WritePacked(RpcId);
                writer.StartMessage(0);
                Write(innerNetObject, writer, data);
                writer.EndMessage();
            }, sendOption, targetClientId);
        }
        /// <summary>
        /// Send the Rpc
        /// </summary>
        public RpcStream.CustomRpcMessage SendLate(DataT data, InnerNetObject innerNetObject, bool send = true)
        {
            MessageWriter tempWriter = MessageWriter.Get(SendOption.Reliable);
            Write(innerNetObject, tempWriter, data);

            int headerOffset = 3;
            int payloadLength = tempWriter.Length - headerOffset;
            byte[] payload = new byte[payloadLength];
            Buffer.BlockCopy(tempWriter.Buffer, headerOffset, payload, 0, payloadLength);

            RpcStream.CustomRpcMessage customRpcMessage = RpcStream.CustomRpcMessage.CreateOne(innerNetObject.NetId, CustomRpcManager.DefaultRpc, delegate (MessageWriter writer)
            {
                writer.WritePacked(RpcId);
                writer.StartMessage(0);
                writer.Write(payload, 0, payload.Length);
                writer.EndMessage();
            });

            if (send)
            {
                AmongUsClient.Instance.LateBroadcastReliableMessage(customRpcMessage.SafeCast<IGameDataMessage>());
            }
            return customRpcMessage;
        }
        /// <summary>
        /// Write the Rpc data into the message writer
        /// </summary>
        public virtual void Write(MessageWriter messageWriter, DataT data)
        {
        }
        /// <summary>
        /// Write the Rpc data with access to the related InnerNetObject
        /// </summary>
        public virtual void Write(InnerNetObject innerNetObject, MessageWriter messageWriter, DataT data)
        {
            Write(messageWriter, data);
        }
    }
    /// <summary>
    /// Base class to create a Rpc
    /// </summary>
    /// <typeparam name="TData">The given type to the Write</typeparam>
    /// <typeparam name="TNetObject">The InnerNetObject Type</typeparam>
    [FungleIgnore]
    public class AdvancedRpc<DataT, TNetObject> : BaseRpcHelper<TNetObject> where TNetObject : InnerNetObject
    {
        /// <summary>
        /// Send the Rpc
        /// </summary>
        public void Send(DataT data, TNetObject innerNetObject, SendOption sendOption = SendOption.Reliable, int targetClientId = -1)
        {
            CustomRpcManager.SendRpc(innerNetObject, CustomRpcManager.DefaultRpc, delegate (MessageWriter writer)
            {
                writer.WritePacked(RpcId);
                writer.StartMessage(0);
                Write(innerNetObject, writer, data);
                writer.EndMessage();
            }, sendOption, targetClientId);
        }
        /// <summary>
        /// Send the Rpc
        /// </summary>
        public RpcStream.CustomRpcMessage SendLate(DataT data, TNetObject innerNetObject, bool send = true)
        {
            MessageWriter tempWriter = MessageWriter.Get(SendOption.Reliable);
            Write(innerNetObject, tempWriter, data);

            int headerOffset = 3;
            int payloadLength = tempWriter.Length - headerOffset;
            byte[] payload = new byte[payloadLength];
            Buffer.BlockCopy(tempWriter.Buffer, headerOffset, payload, 0, payloadLength);

            tempWriter.Recycle();

            RpcStream.CustomRpcMessage customRpcMessage = RpcStream.CustomRpcMessage.CreateOne(innerNetObject.NetId, CustomRpcManager.DefaultRpc, delegate (MessageWriter writer)
            {
                writer.WritePacked(RpcId);
                writer.StartMessage(0);
                writer.Write(payload, 0, payload.Length);
                writer.EndMessage();
            });

            if (send)
            {
                AmongUsClient.Instance.LateBroadcastReliableMessage(customRpcMessage.SafeCast<IGameDataMessage>());
            }
            return customRpcMessage;
        }
        /// <summary>
        /// Write the Rpc data into the message writer
        /// </summary>
        public virtual void Write(MessageWriter messageWriter, DataT data)
        {
        }
        /// <summary>
        /// Write the Rpc data with access to the specific InnerNetObject type
        /// </summary>
        public virtual void Write(TNetObject innerNetObject, MessageWriter messageWriter, DataT data)
        {
            Write(messageWriter, data);
        }
    }
}