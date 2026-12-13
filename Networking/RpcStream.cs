using AmongUs.InnerNet.GameDataMessages;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using FungleAPI.Base.Rpc;
using FungleApiHO.Base.Rpc;
using Hazel;
using Il2CppInterop.Runtime;
using InnerNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static Il2CppSystem.Globalization.CultureInfo;

namespace FungleApiHO.Networking
{
    public class RpcStream
    {
        public Queue<IGameDataMessage> reliableMessageQueue = new Queue<IGameDataMessage>();
        public void AddMessage(IGameDataMessage rpcMessage)
        {
            reliableMessageQueue.Enqueue(rpcMessage);
        }
        public void AddMessage(SimpleRpc simpleRpc, InnerNetObject innerNetObject)
        {
            reliableMessageQueue.Enqueue(simpleRpc.SendLate(innerNetObject, false));
        }
        public void AddMessage<TNetObject>(SimpleRpc<TNetObject> simpleRpc, TNetObject innerNetObject) where TNetObject : InnerNetObject
        {
            reliableMessageQueue.Enqueue(simpleRpc.SendLate(innerNetObject, false));
        }
        public void AddMessage<DataT>(AdvancedRpc<DataT> advancedRpc, DataT data, InnerNetObject innerNetObject)
        {
            reliableMessageQueue.Enqueue(advancedRpc.SendLate(data, innerNetObject, false));
        }
        public void AddMessage<DataT, TNetObject>(AdvancedRpc<DataT, TNetObject> advancedRpc, DataT data, TNetObject innerNetObject) where TNetObject : InnerNetObject
        {
            reliableMessageQueue.Enqueue(advancedRpc.SendLate(data, innerNetObject, false));
        }
        public void AddMessage(uint netId, byte callId, Action<MessageWriter> write)
        {
            reliableMessageQueue.Enqueue(CustomRpcMessage.CreateOne(netId, callId, write));
        }
        public void SendMessages(int targetClientId = -1)
        {
            while (reliableMessageQueue.Count > 0)
            {
                MessageWriter writer = MessageWriter.Get(SendOption.Reliable);

                if (targetClientId < 0)
                {
                    writer.StartMessage(Tags.GameData);
                    writer.Write(AmongUsClient.Instance.GameId);
                }
                else
                {
                    writer.StartMessage(Tags.GameDataTo);
                    writer.Write(AmongUsClient.Instance.GameId);
                    writer.WritePacked(targetClientId);
                }

                int limit = AmongUsClient.Instance.GetMaxMessagePackingLimit();
                int num = 0;

                while (num < limit && reliableMessageQueue.Count > 0)
                {
                    int len = writer.Length;
                    int pos = writer.Position;

                    reliableMessageQueue.Peek().Serialize(writer);

                    if (writer.Length > 500 && num > 0)
                    {
                        writer.Length = len;
                        writer.Position = pos;
                        break;
                    }

                    reliableMessageQueue.Dequeue();
                    num++;
                }

                writer.EndMessage();
                AmongUsClient.Instance.SendOrDisconnect(writer);
                writer.Recycle();
            }
        }
        public class CustomRpcMessage : Il2CppSystem.Object
        {
            public GameDataTypes GameDataType => GameDataTypes.RpcFlag;
            public byte CallId;
            public Action<MessageWriter> Write;
            public uint NetObject;
            public CustomRpcMessage(IntPtr ptr) : base(ptr) { }
            public void Serialize(MessageWriter msg)
            {
                msg.StartMessage((byte)GameDataType);
                msg.WritePacked(NetObject);
                msg.Write(CallId);
                Write(msg);
                msg.EndMessage();
            }
            public static CustomRpcMessage CreateOne(uint netObject, byte callId, Action<MessageWriter> writeValues)
            {
                CustomRpcMessage customRpcMessage = Il2CppSystem.Activator.CreateInstance(Il2CppType.Of<CustomRpcMessage>()).Cast<CustomRpcMessage>();
                customRpcMessage.CallId = callId;
                customRpcMessage.NetObject = netObject;
                customRpcMessage.Write = writeValues;
                return customRpcMessage;
            }
            public static implicit operator IGameDataMessage(CustomRpcMessage customRpcMessage)
            {
                return customRpcMessage.TryCast<IGameDataMessage>();
            }
        }
    }
}
