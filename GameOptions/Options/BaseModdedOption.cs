using BepInEx.Configuration;
using FungleApiHO.Attributes;
using FungleApiHO.PluginLoading;
using FungleApiHO.Utilities;
using Hazel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Unity.Properties;
using UnityEngine;

namespace FungleApiHO.GameOptions.Options
{
    public abstract class BaseModdedOption : IModdedOption
    {
        public Action OnValueChange;
        public ConfigEntry<string> Entry { get; set; }
        public BaseGameSetting Data { get; set; }
        public object DefaultValue { get; set; }
        public uint OptionId { get; set; }
        public string StringOptionId { get; set; }
        public ModPlugin OwnerPlugin { get; set; }
        public void SetOnValueChange(Action action) => OnValueChange += action;
        public abstract void SetValue(object value, bool amHost);
        public abstract string GetStringValue(bool amHost);
        public abstract void SaveValue(ConfigEntry<string> configEntry);
        public abstract void LoadValue(ConfigEntry<string> configEntry);
        public abstract OptionBehaviour CreateOption(Transform parent);
        public virtual void Initialize(PropertyInfo propertyInfo) { StringOptionId = $"{propertyInfo.Name}.{propertyInfo.DeclaringType.GetShortUniqueId()}"; }
        public virtual void Initialize(FieldInfo fieldInfo) { StringOptionId = $"{fieldInfo.Name}.{fieldInfo.DeclaringType.GetShortUniqueId()}"; }
    }
}
