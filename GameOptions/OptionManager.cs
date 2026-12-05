using AmongUs.GameOptions;
using FungleApiHO.Api;
using FungleApiHO.GameOptions.Lobby;
using FungleApiHO.GameOptions.Options;
using FungleApiHO.PluginLoading;
using FungleApiHO.Utilities;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace FungleApiHO.GameOptions
{
    public static class OptionManager
    {
        internal static uint __optionId = uint.MinValue;
        public static Dictionary<string, IModdedOption> AllOptions = new Dictionary<string, IModdedOption>();

        public static Dictionary<string, List<LobbyTab>> LobbyTabs = new Dictionary<string, List<LobbyTab>>()
        {
            { "Vanilla", new List<LobbyTab>() { new VanillaSettingTab() } }
        };

        public static List<IModdedOption> GetAndInitializeModdedOptions(Type type, ModPlugin modPlugin)
        {
            List<IModdedOption> moddedOptions = new List<IModdedOption>();

            foreach (PropertyInfo propertyInfo in type.GetProperties())
            {
                if (propertyInfo.ShouldIgnore()) continue;

                try
                {
                    if (propertyInfo.GetMethod != null && typeof(BaseModdedOption).IsAssignableFrom(propertyInfo.PropertyType) && propertyInfo.GetValue(null) is BaseModdedOption option && option != null)
                    {
                        option.Initialize(propertyInfo);
                        option.OwnerPlugin = modPlugin;
                        option.OptionId = __optionId;
                        __optionId++;

                        moddedOptions.Add(option);
                        continue;
                    }
                }
                catch { }
            }
            foreach (FieldInfo fieldInfo in type.GetFields())
            {
                if (fieldInfo.ShouldIgnore()) continue;

                try
                {
                    if (typeof(BaseModdedOption).IsAssignableFrom(fieldInfo.FieldType) && fieldInfo.GetValue(null) is BaseModdedOption option && option != null)
                    {
                        option.Initialize(fieldInfo);
                        option.OwnerPlugin = modPlugin;
                        option.OptionId = __optionId;
                        __optionId++;

                        moddedOptions.Add(option);
                    }
                }
                catch { }
            }

            return moddedOptions;
        }
        public static StringOption CreateEnumOption(Transform transform, StringGameSetting data, Action onChange)
        {
            StringOption stringOption = GameObject.Instantiate(PrefabUtils.FindPrefab<StringOption>(), transform);
            stringOption.SetUpFromData(data, 20);
            stringOption.OnValueChanged = new Action<OptionBehaviour>(delegate
            {
                onChange();
            });
            stringOption.Title = data.Title;
            stringOption.Values = data.Values;
            FixOption(stringOption);
            return stringOption;
        }
        public static NumberOption CreateNumberOption(Transform transform, FloatGameSetting data, Action onChange)
        {
            NumberOption option = GameObject.Instantiate(PrefabUtils.FindPrefab<NumberOption>(), Vector3.zero, Quaternion.identity, transform);
            option.SetUpFromData(data, 20);
            option.OnValueChanged = new Action<OptionBehaviour>(delegate
            {
                onChange();
            });
            option.Title = data.Title;
            option.Increment = data.Increment;
            option.ValidRange = data.ValidRange;
            option.FormatString = data.FormatString;
            option.ZeroIsInfinity = data.ZeroIsInfinity;
            option.SuffixType = data.SuffixType;
            option.floatOptionName = FloatOptionNames.Invalid;
            FixOption(option);
            return option;
        }
        public static void SetUpFromData(OptionBehaviour option, int maskLayer = 20)
        {
            SpriteRenderer[] componentsInChildren = option.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < componentsInChildren.Length; i++)
            {
                componentsInChildren[i].material.SetInt(PlayerMaterial.MaskLayer, maskLayer);
            }
            foreach (TextMeshPro textMeshPro in option.GetComponentsInChildren<TextMeshPro>(true))
            {
                textMeshPro.fontMaterial.SetFloat("_StencilComp", 3f);
                textMeshPro.fontMaterial.SetFloat("_Stencil", maskLayer);
                textMeshPro.enabled = true;
            }
            option.enabled = false;
        }
        public static void FixOption(OptionBehaviour option)
        {
            foreach (TextMeshPro textMeshPro in option.GetComponentsInChildren<TextMeshPro>(true))
            {
                textMeshPro.enabled = true;
            }
            foreach (GameOptionButton gameOptionButton in option.GetComponentsInChildren<GameOptionButton>(true))
            {
                gameOptionButton.enabled = true;
            }
            foreach (PassiveButton passiveButton in option.GetComponentsInChildren<PassiveButton>(true))
            {
                passiveButton.enabled = true;
            }
            foreach (BoxCollider2D boxCollider2D in option.GetComponentsInChildren<BoxCollider2D>(true))
            {
                boxCollider2D.enabled = true;
            }
            option.GetComponent<UIScrollbarHelper>().enabled = true;
            option.LabelBackground.enabled = false;
            option.name = "ModdedOption";
            option.enabled = true;
        }
        internal static float Quantize(float value, float defaultValue, FloatGameSetting setting)
        {
            float increment = setting.Increment > 0f ? setting.Increment : 1f;
            float clamped = Mathf.Clamp(value, setting.ValidRange.min, setting.ValidRange.max);
            float steps = Mathf.Round((clamped - defaultValue) / increment);
            float snapped = defaultValue + steps * increment;
            snapped = Mathf.Clamp(snapped, setting.ValidRange.min, setting.ValidRange.max);
            int decimals = GetDecimalPlaces(increment);
            snapped = (float)Math.Round(snapped, decimals, MidpointRounding.AwayFromZero);
            return snapped;
        }
        private static int GetDecimalPlaces(float increment)
        {
            string s = increment.ToString("G9", System.Globalization.CultureInfo.InvariantCulture);
            int idx = s.IndexOf('.');
            if (idx < 0) return 0;
            return Math.Min(s.Length - idx - 1, 6);
        }
    }
}
