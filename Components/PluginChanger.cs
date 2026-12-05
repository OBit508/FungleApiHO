using FungleApiHO.Api;
using FungleApiHO.Attributes;
using FungleApiHO.PluginLoading;
using FungleApiHO.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace FungleApiHO.Components
{
    [RegisterTypeInIl2Cpp]
    public class PluginChanger : MonoBehaviour
    {
        public int CurrentIndex;
        public ModPlugin CurrentPlugin;
        public List<ModPlugin> Plugins;
        public Action<ModPlugin> OnChange;
        public TextMeshPro Text;
        public PassiveButton RightButton;
        public PassiveButton LeftButton;
        public void Awake()
        {
            Text = GetComponentInChildren<TextMeshPro>();
            RightButton = GetComponentsInChildren<PassiveButton>()[0];
            LeftButton = GetComponentsInChildren<PassiveButton>()[1];
            CurrentPlugin = FungleApiHOPlugin.Plugin;

            void up()
            {
                if (Plugins.Count <= 0) return;

                CurrentPlugin = Plugins[CurrentIndex];
                Text.text = CurrentPlugin + GetSubText();
                OnChange?.Invoke(CurrentPlugin);
            }

            RightButton.SetNewAction(new Action(delegate
            {
                if ((CurrentIndex + 1) >= Plugins.Count)
                {
                    CurrentIndex = 0;
                }
                else
                {
                    CurrentIndex++;
                }
                up();
            }));
            LeftButton.SetNewAction(new Action(delegate
            {
                if ((CurrentIndex - 1) <= -1)
                {
                    CurrentIndex = Plugins.Count - 1;
                }
                else
                {
                    CurrentIndex--;
                }
                up();
            }));
        }
        public void Start()
        {
            Text.text = "Vanilla" + GetSubText();
        }
        public string GetSubText()
        {
            return $"\n<size=40%>{Color.yellow.ToTextColor()}({CurrentIndex + 1}/{ModPluginManager.AllPlugins.Count})</color></size>";
        }
    }
}
