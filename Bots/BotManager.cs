using Hazel;
using InnerNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Bots
{
    public static class BotManager
    {
        public const string SystemBotName = "<color=#404040>◀System▶";
        public static PlayerBot SystemBot;
        public static bool IsBot(this NetworkedPlayerInfo networkedPlayerInfo) => networkedPlayerInfo.ClientId == AmongUsClient.Instance.HostId && networkedPlayerInfo.PlayerId != PlayerControl.LocalPlayer.PlayerId;
        public static PlayerBot CreateBot(string name = "Fungle Bot", Vector2? position = null, bool lobbySpawnAnim = false, Action<NetworkedPlayerInfo.PlayerOutfit> configureOutfit = null, Action<PlayerBot> onReady = null)
        {
            if (!AmongUsClient.Instance.AmHost) return null;
            if (!GameData.Instance || !GameManager.Instance) return null;

            NetworkedPlayerInfo info = GameData.Instance.AllPlayers.ToArray().FirstOrDefault(n => n && n.IsBot() && n.Disconnected); 
            byte id;
            if (info) id = info.PlayerId;
            else
            {
                sbyte n = GameData.Instance.GetAvailableId();
                if (n < 0) return null;
                id = (byte)n;
            }

            PlayerControl pc = GameObject.Instantiate(AmongUsClient.Instance.PlayerPrefab);
            pc.PlayerId = id;
            pc.FriendCode = string.Empty;
            pc.Puid = string.Empty;
            pc.isDummy = true;
            if (!lobbySpawnAnim) { pc.isNew = false; pc.hasBeenSerialized = true; }
            pc.transform.position = position ?? Vector2.zero;

            bool reused = info;
            if (!reused)
            {
                info = UnityEngine.Object.Instantiate(GameData.Instance.PlayerInfoPrefab);
                info.Init(pc, AmongUsClient.Instance.ClientId);
                info.Role = UnityEngine.Object.Instantiate(GameData.Instance.DefaultRole);
                info.Role.Initialize(pc);
                GameData.Instance.AllPlayers.Add(info);
            }
            else
            {
                info.Init(pc, AmongUsClient.Instance.ClientId); 
                info.Disconnected = false;
                if (!info.Role) info.Role = UnityEngine.Object.Instantiate(GameData.Instance.DefaultRole);
            }
            info.PlayerLevel = 0;

            NetworkedPlayerInfo.PlayerOutfit o = info.DefaultOutfit;
            o.PlayerName = string.IsNullOrEmpty(name) ? "Fungle Bot" : name;
            o.ColorId = 0;
            o.HatId = "hat_NoHat";
            o.SkinId = "skin_None";
            o.VisorId = "visor_EmptyVisor";
            o.PetId = "pet_EmptyPet";
            o.NamePlateId = "nameplate_NoPlate";
            configureOutfit?.Invoke(o);

            if (!reused) AmongUsClient.Instance.Spawn(info, -2, SpawnFlags.None);
            AmongUsClient.Instance.Spawn(pc, -2, SpawnFlags.None);
            info.MarkDirty(); 
            info.RpcSetTasks(new byte[0]);
            pc.NetTransform.RpcSnapTo(position ?? Vector2.zero);

            PlayerBot bot = pc.gameObject.AddComponent<PlayerBot>();
            bot.Player = pc;
            bot.OnReady = delegate { onReady?.Invoke(bot); bot.IsReady = true; };
            return bot;
        }
        public static void DestroyAllDisconnected()
        {
            GameData.Instance.RemoveDisconnectedPlayers();
            AmongUsClient c = AmongUsClient.Instance;
            MessageWriter w = MessageWriter.Get(SendOption.Reliable);
            w.StartMessage(5); 
            w.Write(c.GameId);
            w.StartMessage(6);
            w.WritePacked(c.ClientId);
            w.Write("OnlineGame");
            w.EndMessage();
            w.EndMessage();
            c.SendOrDisconnect(w); 
            w.Recycle();
        }
    }
}
