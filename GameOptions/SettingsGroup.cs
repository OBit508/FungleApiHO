using FungleApiHO.PluginLoading;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.GameOptions
{
    public abstract class SettingsGroup
    {
        public List<IModdedOption> Options;
        public abstract StringNames GroupName { get; }
        public virtual void Initialize(ModPlugin modPlugin)
        {
            Options = OptionManager.GetAndInitializeModdedOptions(GetType(), modPlugin);
        }
    }
}
