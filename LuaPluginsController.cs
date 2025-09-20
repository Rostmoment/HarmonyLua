using HarmonyLua.LuaMods;
using MoonSharp.Interpreter;
using System.Collections.Generic;
using UnityEngine;

namespace HarmonyLua
{
    class LuaPluginsController : MonoBehaviour
    {
        private readonly List<(LuaPlugin plugin, DynValue start, DynValue update)> _pluginFuncs = new List<(LuaPlugin, DynValue, DynValue)>();

        private void Awake()
        {
        }

        private void Start()
        {
            foreach (LuaPlugin plugin in LuaPlugin.Plugins)
            {
                var startFunc = plugin.Lua.Globals.Get("Start");
                var updateFunc = plugin.Lua.Globals.Get("Update");

                _pluginFuncs.Add((
                    plugin,
                    startFunc.Type == DataType.Function ? startFunc : DynValue.Nil,
                    updateFunc.Type == DataType.Function ? updateFunc : DynValue.Nil
                ));
            }

            foreach (var (plugin, start, _) in _pluginFuncs)
            {
                if (start.IsNotNil())
                    plugin.Lua.Call(start);
            }
        }

        private void Update()
        {
            foreach (var (plugin, _, update) in _pluginFuncs)
            {
                if (update.IsNotNil())
                    plugin.Lua.Call(update);
            }
        }
    }
}
