using BepInEx.Bootstrap;
using HarmonyLib;
using HarmonyLua.LuaMods.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HarmonyLua.LuaMods.LuaScripts
{
    class LuaHarmonyUtils
    {
        private LuaPlugin plugin;
        public LuaHarmonyUtils(LuaPlugin plugin) { this.plugin = plugin; }

        public static bool HasInstalledBepInEx(string guid) => Chainloader.PluginInfos.ContainsKey(guid);
        public static bool HasInstalledLua(string guid) => LuaPlugin.Plugins.Exists(x => x.GUID == guid);

        public static void Unpatch(string guid) => Harmony.UnpatchID(guid);
        public static void UnpatchAll() => Harmony.UnpatchAll();

        public LuaPatcherBuilder CreatePatcherBuilder() => new LuaPatcherBuilder(plugin);
    }
}
