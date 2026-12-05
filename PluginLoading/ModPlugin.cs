using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.PluginLoading
{
    public class ModPlugin
    {
        public Assembly ModAssembly;
        public BasePlugin BasePlugin;
        public IFungleBasePlugin FunglePlugin;

        public Dictionary<int, Type> AllPriorityTypes = new Dictionary<int, Type>();
        public List<Type> AllTypes = new List<Type>();

        internal ModPlugin()
        {
        }
    }
}
