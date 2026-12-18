using FungleApiHO.Api;
using FungleApiHO.Assets;
using FungleApiHO.Attributes;
using FungleApiHO.Translation;
using InnerNet;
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
        public static bool IsHost(string friendCode) => friendCode == EOSManager.Instance.FriendCode && AmongUsClient.Instance.AmHost;
        public static bool HasPermission(string friendCode, params string[] pr)
        {
            if (pr.Contains("Host") && IsHost(friendCode)) return true;

            if (PlTags.TryGetValue(friendCode, out List<BaseTag> b))
            {
                bool isHost = IsHost(friendCode);

                foreach (BaseTag tag in b)
                {
                    string[] perms = tag.Permissions;
                    if (perms == null) continue;

                    if (perms.Contains("All")) return true;

                    foreach (string permission in pr)
                    {
                        if (perms.Contains(permission)) return true;

                        if (isHost && perms.Contains("Host-" + permission)) return true;
                    }
                }
            }
            return false;
        }
        public static bool HasPermission(this PlayerControl playerControl, params string[] pr)
        {
            if (string.IsNullOrEmpty(playerControl.FriendCode)) return false;

            return HasPermission(playerControl.FriendCode, pr);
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
            string json = null;

            UnityWebRequest apiRequest = UnityWebRequest.Get("https://api.github.com/repos/OBit508/FungleApiHO/contents/Assets/FungleAssets/DefaultTags.json?ref=master");
            apiRequest.SetRequestHeader("Accept", "application/vnd.github.raw+json");
            apiRequest.SetRequestHeader("User-Agent", "FungleApiHO");
            yield return apiRequest.SendWebRequest();

            if (apiRequest.result == UnityWebRequest.Result.Success && !string.IsNullOrWhiteSpace(apiRequest.downloadHandler.text))
            {
                json = apiRequest.downloadHandler.text;
            }
            apiRequest.Dispose();

            if (json == null)
            {
                UnityWebRequest rawRequest = UnityWebRequest.Get("https://raw.githubusercontent.com/OBit508/FungleApiHO/refs/heads/master/Assets/FungleAssets/DefaultTags.json");
                yield return rawRequest.SendWebRequest();

                if (rawRequest.result == UnityWebRequest.Result.Success && !string.IsNullOrWhiteSpace(rawRequest.downloadHandler.text))
                {
                    json = rawRequest.downloadHandler.text;
                }
                rawRequest.Dispose();
            }

            if (json == null)
            {
                json = AssetLoader.ReadText(Assembly.GetExecutingAssembly(), "FungleApiHO.Assets.FungleAssets.DefaultTags.json");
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
            public override StringNames? Name => Tag != null ? TranslationManager.GetStringName(Tag) : null;
            public override Color Color => HexToColor(Hex);
            public override string[] Permissions { get; set; }
        }
    }
}
