using AmongUs.Data;
using AmongUs.InnerNet.GameDataMessages;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using FungleApiHO.Api.Rpcs;
using FungleApiHO.Extensions;
using FungleApiHO.Networking;
using FungleApiHO.PlayerTags;
using FungleApiHO.Utilities;
using Hazel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace FungleApiHO.Components
{
    public class PlayerHelper : PlayerComponent
    {
        public bool ModdedPlayer;
        public string OriginalPlayerName;
        public List<string> Permissions = new List<string>();
        public bool UsingTag;
        public System.Collections.IEnumerator SetTag()
        {
            if (!AmongUsClient.Instance.AmHost) yield break;

            if (TagManager.PlTags.TryGetValue(player.FriendCode, out List<BaseTag> tags))
            {
                if (player.AmOwner)
                {
                    List<BaseTag> t = new List<BaseTag>() { new HostTag() };
                    t.AddRange(tags);
                    tags = t;
                }

                if (!AmongUsClient.Instance.IsGameStarted)
                {
                    string tag = string.Empty;

                    foreach (BaseTag baseTag in tags)
                    {
                        if (baseTag.ShowOnName)
                        {
                            tag += (tags.First() == baseTag ? string.Empty : " ") + baseTag.Color.ToTag() + baseTag.Name.GetString();
                        }
                        Permissions.AddRange(baseTag.Permissions.Where(p => !Permissions.Any(c => c == p)));
                    }

                    if (!string.IsNullOrEmpty(tag))
                    {
                        tag = $"<size=65%>{tag}<#ffffff></size>";
                        if (ModdedPlayer)
                        {
                            tag += $"\n{OriginalPlayerName}";
                        }
                        else
                        {
                            tag += $" - {OriginalPlayerName}";
                        }

                        player.SetName(tag);

                        yield return new WaitForSeconds(0.2f);
                        RpcStream rpcStream = new RpcStream();
                        rpcStream.AddMessage(new RpcSetNameMessage(player.NetId, player.Data.NetId, name).SafeCast<IGameDataMessage>());
                        if (ModdedPlayer && !player.AmOwner)
                        {
                            rpcStream.AddMessage(Rpc<RpcSendTagEnabled>.Instance, PlayerControl.LocalPlayer);
                        }
                        rpcStream.SendMessages();

                        UsingTag = true;
                    }
                }
            }
        }
        public System.Collections.IEnumerator StartPlayer()
        {
            yield return player.AssertWithTimeout(new Func<bool>(() => player.PlayerId != byte.MaxValue), new Action(delegate
            {
                AmongUsClient.Instance.EnqueueDisconnect(DisconnectReasons.Error, "Timeout while waiting for player ID assignment");
            }), 30f);
            yield return player.AssertWithTimeout(new Func<bool>(() => GameManager.Instance != null && GameData.Instance != null && player.Data != null), new Action(delegate
            {
                AmongUsClient.Instance.EnqueueDisconnect(DisconnectReasons.Error, "Timeout while waiting for player data containers");
            }), 30f);
            player.RemainingEmergencies = GameManager.Instance.LogicOptions.GetNumEmergencyMeetings();
            player.SetColorBlindTag();
            player.cosmetics.UpdateVisibility();
            if (player.AmOwner)
            {
                ModdedPlayer = true;
                player.lightSource = GameObject.Instantiate<LightSource>(player.LightPrefab, player.transform, false);
                player.lightSource.Initialize(player.Collider.offset * 0.5f);
                PlayerControl.LocalPlayer = player;
                player.cosmetics.SetAsLocalPlayer();
                Camera.main.GetComponent<FollowerCamera>().SetTarget(player);
                Rpc<RpcSendAmModded>.Instance.Send(player);
                player.SetName(DataManager.Player.Customization.Name);
                player.SetColor((int)DataManager.Player.Customization.Color);
                if (Application.targetFrameRate > 30)
                {
                    player.MyPhysics.EnableInterpolation();
                }
                player.CmdCheckName(DataManager.Player.Customization.Name);
                player.CmdCheckColor(DataManager.Player.Customization.Color);
                player.RpcSetPet(DataManager.Player.Customization.Pet);
                player.RpcSetHat(DataManager.Player.Customization.Hat);
                player.RpcSetSkin(DataManager.Player.Customization.Skin);
                if (DestroyableSingleton<HatManager>.Instance.GetHatById(DataManager.Player.Customization.Hat).BlocksVisors)
                {
                    DataManager.Player.Customization.Visor = "visor_EmptyVisor";
                }
                player.RpcSetVisor(DataManager.Player.Customization.Visor);
                player.RpcSetNamePlate(DataManager.Player.Customization.NamePlate);
                player.RpcSetLevel(DataManager.Player.Stats.Level);
                StartCoroutine(SetTag().WrapToIl2Cpp());
            }
            else
            {
                player.StartCoroutine(ClientInitialize().WrapToIl2Cpp());
            }
            if (!player.Data.Role)
            {
                player.Data.Role = GameObject.Instantiate<RoleBehaviour>(GameData.Instance.DefaultRole);
                player.Data.Role.Initialize(player);
            }
            player.MyPhysics.SetBodyType(player.BodyType);
            if (player.isNew)
            {
                player.isNew = false;
                player.StartCoroutine(player.MyPhysics.CoSpawnPlayer(LobbyBehaviour.Instance));
            }
            if (PlayerControl.LocalPlayer == player)
            {
                player.clickKillCollider.enabled = false;
            }
        }
        public System.Collections.IEnumerator ClientInitialize()
        {
            player.Visible = false;
            yield return player.AssertWithTimeout(new Func<bool>(() => GameData.Instance != null && player.Data != null && !player.Data.IsIncomplete), new Action(delegate
            {
                AmongUsClient.Instance.EnqueueDisconnect(DisconnectReasons.Error, "Timeout while waiting for other player data");
            }), 30f);
            NetworkedPlayerInfo.PlayerOutfit defaultOutfit = player.Data.DefaultOutfit;
            player.SetName(defaultOutfit.PlayerName);
            player.SetColor(defaultOutfit.ColorId);
            player.SetHat(defaultOutfit.HatId, defaultOutfit.ColorId);
            player.SetSkin(defaultOutfit.SkinId, defaultOutfit.ColorId);
            player.SetPet(defaultOutfit.PetId);
            player.SetVisor(defaultOutfit.VisorId, defaultOutfit.ColorId);
            player.SetNamePlate(defaultOutfit.NamePlateId);
            player.SetLevel(player.Data.PlayerLevel);
            player.Visible = true;
            yield return SetTag();
        }
    }
}
