using AmongUs.Data;
using AmongUs.GameOptions;
using AmongUs.InnerNet.GameDataMessages;
using AsmResolver.PE.File;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Utils;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Cpp2IL.Core.Extensions;
using FungleApiHO.Bots;
using FungleApiHO.GameOptions;
using FungleApiHO.GameOptions.Lobby;
using FungleApiHO.Networking;
using FungleApiHO.PlayerTags;
using FungleApiHO.PluginLoading;
using FungleApiHO.Utilities;
using HarmonyLib;
using Hazel;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using InnerNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using static FungleApiHO.Networking.RpcStream;
using static UnityEngine.GraphicsBuffer;

namespace FungleApiHO.Api
{
    [BepInProcess("Among Us.exe")]
    [BepInPlugin(ModId, "FungleApiHO", "0.0.1")]
    public class FungleApiHOPlugin : BasePlugin, IFungleBasePlugin
    {
        public const string ModId = "fungleapiho";
        public static FungleApiHOPlugin Instance { get; private set; }
        public static Harmony Harmony { get; } = new Harmony(ModId);
        public static ModPlugin Plugin => FunglePlugin<FungleApiHOPlugin>.Plugin;
        public MonoBehaviour Helper { get; private set; }

        public string ModName { get; } = "FungleAPI HO";
        public string ModVersion { get; } = "0.0.1";

        public override void Load()
        {
            Instance = this;

            ModPlugin plugin = new ModPlugin();
            ModPluginManager.Register(plugin, Assembly.GetExecutingAssembly(), this);
            plugin.FunglePlugin = this;
            ModPluginManager.AllPlugins.Add(plugin);
            ModPluginManager.AllAssemblies.Add(plugin.ModAssembly, plugin);

            ClassInjector.RegisterTypeInIl2Cpp<RpcStream.CustomRpcMessage>(new RegisterTypeOptions
            {
                Interfaces = new Il2CppInterfaceCollection([typeof(IGameDataMessage)])
            });

            Harmony.PatchAll();

            Helper = AddComponent<FHelper>();

            IL2CPPChainloader.Instance.PluginLoad += (pluginInfo, assembly, basePlugin) => 
            {
                if (basePlugin is IFungleBasePlugin fungle)
                {
                    ModPlugin plugin = new ModPlugin();
                    ModPluginManager.Register(plugin, assembly, basePlugin);
                    plugin.FunglePlugin = basePlugin as IFungleBasePlugin;
                    ModPluginManager.AllPlugins.Add(plugin);
                    ModPluginManager.AllAssemblies.Add(plugin.ModAssembly, plugin);
                    fungle.AlmostLoaded();
                }
            };
            IL2CPPChainloader.Instance.Finished += () =>
            {
                IOrderedEnumerable<ModPlugin> ordered = ModPluginManager.AllPlugins.FindAll(p => p != Plugin)
                    .OrderBy(p => string.IsNullOrWhiteSpace(p.FunglePlugin.PluginInfo.Metadata.GUID) ? p.ModAssembly?.GetName().Name ?? string.Empty : p.FunglePlugin.PluginInfo.Metadata.GUID, StringComparer.Ordinal);
                ModPluginManager.AllPlugins.Clear();
                ModPluginManager.AllPlugins.Add(Plugin);
                ModPluginManager.AllPlugins.AddRange(ordered);

                foreach (ModPlugin mod in ModPluginManager.AllPlugins)
                {
                    ModPluginManager.RegisterTypes(mod);
                }
            };

            SceneManager.add_sceneLoaded(new Action<Scene, LoadSceneMode>(delegate (Scene scene, LoadSceneMode loadSceneMode)
            {
                if (!Helpers.GameIsRunning)
                {
                    Helpers.GameIsRunning = true;
                    FungleAssets.LoadAll();
                    Helper.StartCoroutine(TagManager.LoadInternalTags().WrapToIl2Cpp());
                }
            }));
        }
        public System.Collections.Generic.List<LobbyTab> LoadTabs(ModPlugin plugin) => new System.Collections.Generic.List<LobbyTab>() { new VanillaSettingTab(plugin), new SettingTab(plugin, new ExtraSettingsTab(plugin)), new RoleTab(plugin) };
        private class FHelper : MonoBehaviour { }
    }
}
