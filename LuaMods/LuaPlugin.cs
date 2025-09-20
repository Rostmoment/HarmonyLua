using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using HarmonyLua.LuaMods.LuaScripts;
using MoonSharp.Interpreter;
using Newtonsoft.Json;
using SimpleJson.Reflection;
using UnityEngine;

namespace HarmonyLua.LuaMods
{
    class LuaPlugin
    {

        private const string INFO_FILE_NAME = "info.json";
        private const string MAIN_FILE_NAME = "main.lua";
        private static string ModsPath => Path.Combine(Paths.PluginPath, "HarmonyLua", "Mods");

        private static List<LuaPlugin> plugins = new List<LuaPlugin>();
        public static List<LuaPlugin> Plugins => plugins;

        public string Author { get; set; }
        public string Name { get; set; }
        public string GUID { get; set; }
        public string Version { get; set; }

        public string Folder { get; private set; }
        public Script Lua { get; private set; }
        public Harmony Harmony { get; private set; }

        private static LuaPlugin FromFolder(string folder)
        {
            string path = Path.Combine(folder, INFO_FILE_NAME);
            if (!File.Exists(path))
                return null;

            LuaPlugin luaPlugin = JsonConvert.DeserializeObject<LuaPlugin>(File.ReadAllText(path));
            if (plugins.Exists(x => x.GUID == luaPlugin.GUID))
            {
                BasePlugin.Logger.LogInfo($"Skiping second {luaPlugin.GUID} mod!");
                return null;
            }
            luaPlugin.Folder = folder;

            luaPlugin.Lua = new Script();
            luaPlugin.Lua.Options.ScriptLoader = new HarmonyLuaScrpitLoader(folder);

            plugins.Add(luaPlugin);
            BasePlugin.Logger.LogInfo($"Loaded plugin [ {luaPlugin.Name} || {luaPlugin.GUID} || {luaPlugin.Version} ] by {luaPlugin.Author}");
            
            luaPlugin.Lua.Globals["Logger"] = new LuaModLogger(luaPlugin);
            luaPlugin.Lua.Globals["UnityTime"] = new LuaTime();
            luaPlugin.Lua.Globals["UnityInput"] = new LuaInputs();
            luaPlugin.Lua.Globals["LuaPlugin"] = luaPlugin;
            luaPlugin.Lua.Globals["GameObjectUtils"] = new LuaGameObjectUtils();
            luaPlugin.Lua.Globals["ReflectionUtils"] = new LuaReflectionUtils();
            luaPlugin.Lua.Globals["AssetsUtils"] = new LuaAssetsUtils();
            luaPlugin.Lua.Globals["ResourcesUtils"] = new LuaResources();
            luaPlugin.Lua.Globals["HarmonyUtils"] = new LuaHarmonyUtils(luaPlugin);
            luaPlugin.Lua.Globals["UnityRandom"] = new LuaRandom();
            luaPlugin.Lua.Globals["ThisPlugin"] = luaPlugin;

            luaPlugin.Harmony = new Harmony(luaPlugin.GUID);

            path = Path.Combine(folder, MAIN_FILE_NAME);
            if (!File.Exists(path))
                return null;


            luaPlugin.Lua.DoFile(path);

            luaPlugin.CallFunction("Awake");

            return luaPlugin;
        }
        public static void LoadAll()
        {
            foreach (string directory in Directory.GetDirectories(ModsPath))
                FromFolder(directory);
        }

        public void CallFunction(string function, params object[] arguments) => CallWithValue(function, null, arguments);
        public object CallWithValue(string function, Type expectedType, params object[] arguments)
        {
            DynValue func = Lua.Globals.Get(function);
            if (func.Type != DataType.Function)
                throw new InvalidOperationException($"Lua function '{function}' does not exist or is not a function.");

            DynValue result = Lua.Call(func, arguments);

            if (expectedType == null)
                return null;
            
            return LuaReflectionUtils.ConvertValue(result.ToObject(), expectedType);
        }
        public void LoadScript(string fileName)
        {
            if (File.Exists(Path.Combine(Folder, fileName)))
                Lua.DoFile(Path.Combine(Folder, fileName));
        }
    }
}
