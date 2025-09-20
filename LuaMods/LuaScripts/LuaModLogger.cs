using BepInEx.Logging;
using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HarmonyLua.LuaMods.LuaScripts
{
    class LuaModLogger
    {
        private ManualLogSource logger;
        public LuaModLogger(LuaPlugin lua) 
        {
            logger = Logger.CreateLogSource($"HarmonyLua || {lua.Name}");
        }
        public void LogInfo(string message)
        {
            logger.LogInfo(message);
        }
        public void LogError(string message)
        {
            logger.LogError(message);
        }
        public void LogWarning(string message)
        {
            logger.LogWarning(message);
        }
    }
}
