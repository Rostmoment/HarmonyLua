using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;
using HarmonyLua.LuaMods;
using HarmonyLua.LuaMods.Builders;
using HarmonyLua.LuaMods.LuaScripts;
using MoonSharp.Interpreter;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace HarmonyLua
{
    class PluginInfo
    {
        public const string GUID = "rost.moment.unity.harmonylua";
        public const string VERSION = "0.0.4";
        public const string NAME = "HarmonyLua";
    }

    [BepInPlugin(PluginInfo.GUID, PluginInfo.NAME, PluginInfo.VERSION)]
    public class BasePlugin : BaseUnityPlugin
    {
        public static Harmony HarmonyInstance { private set; get; }
        public static BasePlugin Instance { private set; get; }
        public static new ManualLogSource Logger { private set; get; }

        private void Awake()
        {
            Logger = base.Logger;
            Instance = this;
            HarmonyInstance = new Harmony(PluginInfo.GUID);
            RegisterBaseTypes();
            LuaPlugin.LoadAll();
            DontDestroyOnLoad(new GameObject("HarmonyLuaUpdater", [typeof(LuaPluginsController)]));
        }
        
        private void Update()
        {
        }


        private void RegisterBaseTypes()
        {
            UserData.RegisterType<LuaModLogger>();
            UserData.RegisterType<LuaTime>();
            UserData.RegisterType<LuaGameObjectUtils>();
            UserData.RegisterType<LuaInputs>();
            UserData.RegisterType<LuaReflectionUtils>();
            UserData.RegisterType<LuaAssetsUtils>();
            UserData.RegisterType<LuaResources>();
            UserData.RegisterType<LuaHarmonyUtils>();
            UserData.RegisterType<LuaRandom>();
            UserData.RegisterType<LuaPlugin>();

            UserData.RegisterType<LuaReflectionCallBuilder>();
            UserData.RegisterType<LuaInstanceCreatorBuilder>();
            UserData.RegisterType<LuaPatcherBuilder>();

            UserData.RegisterType<GameObject>();
            UserData.RegisterType<Component>();
            UserData.RegisterType<UnityEngine.Object>();

            UserData.RegisterType<System.Type>();
        }
    }
}