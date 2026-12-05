using FungleApiHO.Api;
using FungleApiHO.Assets;
using Mono.Cecil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleApiHO.Assets.Late
{
    public class LateBundle : LateAsset<AssetBundle>
    {
        private Assembly __assembly;
        private string __resource;
        public LateBundle(string Resource, Assembly assembly = null)
        {
            __assembly = assembly;
            if (__assembly == null)
            {
                __assembly = Assembly.GetCallingAssembly();
            }
            __resource = Resource;
        }
        protected override AssetBundle LoadAsset()
        {
            AssetBundle assetBundle = null;
            try
            {
                FungleApiHOPlugin.Instance.Log.LogInfo($"Created {__resource}");
                assetBundle = AssetLoader.LoadBundle(__assembly, __resource);
            }
            catch (Exception ex)
            {
                FungleApiHOPlugin.Instance.Log.LogError("Failed to create late asset message:\n" + ex.Message);
            }
            return assetBundle;
        }
    }
}
