using AmongUs.InnerNet.GameDataMessages;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Hazel;
using Il2CppInterop.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Networking
{
    public class RpcStream
    {
        public Queue<IGameDataMessage> reliableMessageQueue = new Queue<IGameDataMessage>();
        public void AddMessage(IGameDataMessage rpcMessage)
        {
            reliableMessageQueue.Enqueue(rpcMessage);
        }
        public void AddMessage(uint netId, byte callId, Action<MessageWriter> write)
        {
            reliableMessageQueue.Enqueue(CustomRpcMessage.CreateOne(netId, callId, write));
        }
        public void SendMessages()
        {
            MessageWriter messageWriter = MessageWriter.Get(SendOption.Reliable);

            messageWriter.StartMessage(5);
            messageWriter.Write(AmongUsClient.Instance.GameId);

            int num = 0;

            while (num < AmongUsClient.Instance.GetMaxMessagePackingLimit() && reliableMessageQueue.Count > 0)
            {
                reliableMessageQueue.Peek().Serialize(messageWriter);

                reliableMessageQueue.Dequeue();
                num++;
            }

            messageWriter.EndMessage();

            AmongUsClient.Instance.SendOrDisconnect(messageWriter);

            messageWriter.Recycle();
        }
        internal class CustomRpcMessage : Il2CppSystem.Object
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
