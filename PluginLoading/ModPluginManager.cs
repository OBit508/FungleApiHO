using BepInEx;
using BepInEx.Unity.IL2CPP;
using FungleApiHO.Api;
using FungleApiHO.Attributes;
using FungleApiHO.Base.Rpc;
using FungleApiHO.Bots.Patches;
using FungleApiHO.Chat;
using FungleApiHO.Components;
using FungleApiHO.GameOptions;
using FungleApiHO.Networking;
using FungleApiHO.PlayerTags;
using FungleApiHO.Roles;
using FungleApiHO.Teams;
using FungleApiHO.Translation;
using FungleApiHO.Utilities;
using GameCore;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace FungleApiHO.PluginLoading
{
    public static class ModPluginManager
    {
        public static readonly Dictionary<Assembly, ModPlugin> AllAssemblies = new Dictionary<Assembly, ModPlugin>();
        public static readonly List<ModPlugin> AllPlugins = new List<ModPlugin>();
        internal static void Register(ModPlugin plugin, Assembly assembly, BasePlugin basePlugin)
        {
            plugin.ModAssembly = assembly;
            plugin.BasePlugin = basePlugin;
            HashSet<Type> visited = new HashSet<Type>();
            foreach (Type type in plugin.ModAssembly.GetTypes())
            {
                AddTypeRecursively(type, plugin, visited);
            }

            plugin.ImplementedCredits = basePlugin.GetType().GetMethod(nameof(IFungleBasePlugin.ShowCreditsScreen), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly) != null;

            plugin.AllPriorityTypes = plugin.AllPriorityTypes.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
        }
        private static void AddTypeRecursively(Type type, ModPlugin plugin, HashSet<Type> visited)
        {
            if (!visited.Add(type)) return;

            plugin.AllTypes.Add(type);

            RegisterPriority registerPriority = type.GetCustomAttribute<RegisterPriority>();
            if (registerPriority != null)
            {
                plugin.AllPriorityTypes.Add(registerPriority.Priority, type);
            }

            foreach (Type nested in type.GetNestedTypes(AccessTools.all))
            {
                AddTypeRecursively(nested, plugin, visited);
            }
        }
        public static void RegisterTypes(ModPlugin plugin)
        {
            plugin.BasePlugin.Log.LogInfo($"Registering Types on FungleApiHO");

            IFungleBasePlugin fungleBasePlugin = plugin.FunglePlugin;

            if (fungleBasePlugin.UseAutoRegistration)
            {
                foreach (Type type in plugin.AllPriorityTypes.Values)
                {
                    if (type.ShouldIgnore()) continue;
                    try
                    {
                        bool registeredInIl2cpp = false;
                        ProcessType(type, plugin, ref registeredInIl2cpp);
                        if (!registeredInIl2cpp && type.GetCustomAttribute<RegisterTypeInIl2Cpp>() != null)
                        {
                            ClassInjector.RegisterTypeInIl2Cpp(type);
                        }

                        TranslationAttribute translationAttribute = type.GetCustomAttribute<TranslationAttribute>();
                        if (translationAttribute != null)
                        {
                            TranslationManager.TranslateFromJsonFolder(plugin.ModAssembly, type, translationAttribute.JsonFolderPath);
                        }
                    }
                    catch (Exception ex)
                    {
                        plugin.BasePlugin.Log.LogError($"Failed to register type {type.FullName}: {ex}");
                    }
                }

                foreach (Type type in plugin.AllTypes.FindAll(t => !plugin.AllPriorityTypes.Values.Contains(t)))
                {
                    if (type.ShouldIgnore()) continue;
                    try
                    {
                        bool registeredInIl2cpp = false;
                        ProcessType(type, plugin, ref registeredInIl2cpp);
                        if (!registeredInIl2cpp && type.GetCustomAttribute<RegisterTypeInIl2Cpp>() != null)
                        {
                            ClassInjector.RegisterTypeInIl2Cpp(type);
                        }

                        TranslationAttribute translationAttribute = type.GetCustomAttribute<TranslationAttribute>();
                        if (translationAttribute != null)
                        {
                            TranslationManager.TranslateFromJsonFolder(plugin.ModAssembly, type, translationAttribute.JsonFolderPath);
                        }
                    }
                    catch (Exception ex)
                    {
                        plugin.BasePlugin.Log.LogError($"Failed to register type {type.FullName}: {ex}");
                    }
                }
            }

            fungleBasePlugin?.FullyLoaded();
            OptionManager.LobbyTabs[plugin] = fungleBasePlugin.LoadTabs(plugin);
        }
        private static void ProcessType(Type type, ModPlugin plugin, ref bool registeredInIl2cpp)
        {
            if (typeof(BaseChatCommand).IsAssignableFrom(type))
            {
                ChatManager.RegisterCommand(type, plugin);
                return;
            }
            else if (typeof(BaseSettingTab).IsAssignableFrom(type))
            {
                plugin.SettingTabs.Add((BaseSettingTab)Activator.CreateInstance(type));
                return;
            }
            else if (typeof(CustomRole).IsAssignableFrom(type))
            {
                CustomRoleManager.RegisterRole(type, plugin);
                return;
            }
            else if (typeof(BaseTag).IsAssignableFrom(type))
            {
                TagManager.Tags[type] = (BaseTag)Activator.CreateInstance(type);
                return;
            }
            else if (typeof(RpcHelper).IsAssignableFrom(type))
            {
                CustomRpcManager.RegisterRpc(type, plugin);
                return;
            }
            else if (typeof(ModdedTeam).IsAssignableFrom(type))
            {
                ModdedTeamManager.RegisterTeam(type, plugin);
                return;
            }
            else if (typeof(CustomRole).IsAssignableFrom(type))
            {
                CustomRoleManager.RegisterRole(type, plugin);
                return;
            }
            else if (typeof(PlayerComponent).IsAssignableFrom(type))
            {
                registeredInIl2cpp = true;
                ClassInjector.RegisterTypeInIl2Cpp(type);
                GlobalPatches.PlayerControlPatchs.AllPlayerComponents.Add(Il2CppType.From(type));
                return;
            }
        }
        public static ModPlugin GetModPlugin(Assembly assembly)
        {
            if (AllAssemblies.TryGetValue(assembly, out ModPlugin modPlugin))
            {
                return modPlugin;
            }
            return null;
        }
        public static PluginInfo TryGetPluginInfo(BasePlugin basePlugin)
        {
            PluginInfo pluginInfo = IL2CPPChainloader.Instance.Plugins.Values.FirstOrDefault(p => p.Instance == basePlugin);
            if (pluginInfo != null)
            {
                return pluginInfo;
            }
            return null;
        }
    }
}
