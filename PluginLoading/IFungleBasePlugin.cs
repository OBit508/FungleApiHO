using BepInEx;
using BepInEx.Unity.IL2CPP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.PluginLoading
{
    public interface IFungleBasePlugin
    {
        PluginInfo PluginInfo => ModPluginManager.TryGetPluginInfo(this as BasePlugin);
        string ModName => PluginInfo?.Metadata?.Name ?? GetType().Assembly.GetName().Name ?? "Unknown Mod";
        string ModVersion => PluginInfo?.Metadata?.Version.Clean() ?? GetType().Assembly.GetName().Version?.ToString() ?? "0.0.0";
        bool UseAutoRegistration => true;
        bool RequiredOnAllClients => true;
        void ShowCreditsScreen() { }
        void AlmostLoaded() { }
        void FullyLoaded() { }
    }
}
