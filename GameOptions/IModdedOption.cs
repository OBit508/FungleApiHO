using BepInEx.Configuration;
using FungleApiHO.PluginLoading;
using Hazel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.GameOptions
{
    public interface IModdedOption
    {
        ConfigEntry<string> Entry { get; set; }
        BaseGameSetting Data { get; set; }
        string StringOptionId { get; set; }
        ModPlugin OwnerPlugin { get; set; }
        object DefaultValue { get; set; }
        void SetValue(object value, bool amHost);
        string GetStringValue(bool amHost);
        void SaveValue(ConfigEntry<string> configEntry);
        void LoadValue(ConfigEntry<string> configEntry);
        void SetOnValueChange(Action action);
        OptionBehaviour CreateOption(Transform parent);
    }
}
