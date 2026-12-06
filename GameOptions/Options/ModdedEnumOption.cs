using BepInEx.Configuration;
using Epic.OnlineServices.RTC;
using FungleApiHO.Assets.Late;
using FungleApiHO.Extensions;
using FungleApiHO.Translation;
using FungleApiHO.Utilities;
using Hazel;
using Il2CppSystem.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.UIElements.StylePropertyAnimationSystem;

namespace FungleApiHO.GameOptions.Options
{
    public class ModdedEnumOption<TEnum> : BaseModdedOption where TEnum : Enum
    {
        public int LocalValue;
        public int NonHostValue;

        public Dictionary<int, TEnum> Values = new Dictionary<int, TEnum>();

        public TEnum EnumValue => Values[AmongUsClient.Instance.AmHost ? LocalValue : NonHostValue];

        public override void SetValue(object value, bool amHost)
        {
            int realValue = amHost ? LocalValue : NonHostValue;

            if (value is int intValue) { realValue = intValue; }

            if (amHost)
            {
                LocalValue = realValue;
                SaveValue(Entry);
            }
            else
            {
                NonHostValue = realValue;
            }
            OnValueChange?.Invoke();
        }
        public override string GetStringValue(bool amHost)
        {
            StringGameSetting stringGameSetting = Data.SafeCast<StringGameSetting>();
            if (amHost) return stringGameSetting.Values[LocalValue].GetString();
            return stringGameSetting.Values[NonHostValue].GetString();
        }
        public override void SaveValue(ConfigEntry<string> configEntry)
        {
            configEntry.Value = LocalValue.ToString();
        }
        public override void LoadValue(ConfigEntry<string> configEntry)
        {
            LocalValue = int.Parse(configEntry.Value);
            if ((Values.Count - 1) < LocalValue)
            {
                LocalValue = Values.Count - 1;
            }
        }
        public override OptionBehaviour CreateOption(Transform parent)
        {
            StringGameSetting stringGameSetting = Data.SafeCast<StringGameSetting>();
            StringOption stringOption = null;
            stringOption = OptionManager.CreateEnumOption(parent, stringGameSetting, delegate
            {
                SetValue(stringOption.Value, true);
                stringGameSetting.Index = stringOption.Value;
            });
            stringOption.Value = LocalValue;
            return stringOption;
        }
        public ModdedEnumOption(StringNames optionName, TEnum defaultValue, Dictionary<TEnum, StringNames> valuesNames)
        {
            DefaultValue = valuesNames.Keys.GetIndex(defaultValue);
            Data = ScriptableObject.CreateInstance<StringGameSetting>().DontUnload();
            StringGameSetting stringGameSetting = (StringGameSetting)Data;
            stringGameSetting.Type = OptionTypes.String;
            stringGameSetting.Title = optionName;
            stringGameSetting.Values = valuesNames.Values.ToArray();

            int i = 0;
            foreach (TEnum @enum in valuesNames.Keys)
            {
                Values.Add(i, @enum);
                i++;
            }
        }
        public ModdedEnumOption(string optionName, TEnum defaultValue, Dictionary<TEnum, string> valuesNames)
        {
            DefaultValue = valuesNames.Keys.GetIndex(defaultValue);
            Data = ScriptableObject.CreateInstance<StringGameSetting>().DontUnload();
            StringGameSetting stringGameSetting = (StringGameSetting)Data;
            stringGameSetting.Type = OptionTypes.String;
            stringGameSetting.Title = TranslationManager.GetStringName(optionName);

            List<StringNames> stringNames = new List<StringNames>();
            foreach (string str in valuesNames.Values)
            {
                stringNames.Add(TranslationManager.GetStringName(str));
            }
            stringGameSetting.Values = stringNames.ToArray();

            int i = 0;
            foreach (TEnum @enum in valuesNames.Keys)
            {
                Values.Add(i, @enum);
                i++;
            }
        }
        public static implicit operator TEnum(ModdedEnumOption<TEnum> moddedEnumOption)
        {
            return moddedEnumOption.EnumValue;
        }
    }
}
