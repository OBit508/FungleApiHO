using FungleApiHO.Api;
using FungleApiHO.Assets;
using FungleApiHO.Attributes;
using FungleApiHO.Translation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace FungleApiHO.PlayerTags
{
    public static class TagManager
    {
        public static Dictionary<Type, BaseTag> Tags = new Dictionary<Type, BaseTag>();
        public static Dictionary<string, List<BaseTag>> PlTags = new Dictionary<string, List<BaseTag>>();
        public static void AddFriendCode(string code, Type type)
        {
            if (Tags.TryGetValue(type, out BaseTag baseTag))
            {
                if (PlTags.TryGetValue(code, out List<BaseTag> tags))
                {
                    if (!tags.Contains(baseTag))
                    {
                        tags.Add(baseTag);
                    }
                    return;
                }
                PlTags[code] = new List<BaseTag>() { baseTag };
            }
        }
        public static void AddFriendCode<T>(string code) where T : BaseTag
        {
            AddFriendCode(code, typeof(T));
        }
        internal static Color HexToColor(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color color))
            {
                return color;
            }
            return Color.white;
        }
        internal static System.Collections.IEnumerator LoadInternalTags()
        {
            string json = AssetLoader.ReadText(Assembly.GetExecutingAssembly(), "FungleApiHO.Assets.FungleAssets.DefaultTags.json");
            UnityWebRequest request = UnityWebRequest.Get("https://raw.githubusercontent.com/OBit508/FungleApiHO/refs/heads/master/Assets/FungleAssets/DefaultTags.json");
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                json = request.downloadHandler.text;
            }
            foreach (JsonTag jsonTag in JsonSerializer.Deserialize<IEnumerable<JsonTag>>(json))
            {
                if (PlTags.TryGetValue(jsonTag.FriendCode, out List<BaseTag> tags))
                {
                    tags.Add(jsonTag);
                }
                else
                {
                    PlTags[jsonTag.FriendCode] = new List<BaseTag>() { jsonTag };
                }
            }
        }
        [FungleIgnore]
        internal class JsonTag : BaseTag
        {
            public string FriendCode { get; set; }
            public string Tag { get; set; }
            public string Hex { get; set; }
            public bool Show { get; set; }
            public override StringNames Name => TranslationManager.GetStringName(Tag);
            public override Color Color => HexToColor(Hex);
            public override bool ShowOnName => Show;
            public override string[] Permissions { get; set; }
        }
    }
}
