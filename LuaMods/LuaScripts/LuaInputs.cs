using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace HarmonyLua.LuaMods.LuaScripts
{
    class LuaInputs
    {
        public bool GetKey(string key) => Input.GetKey((KeyCode)Enum.Parse(typeof(KeyCode), key));
        public bool GetKeyDown(string key) => Input.GetKeyDown((KeyCode)Enum.Parse(typeof(KeyCode), key));
        public bool GetKeyUp(string key) => Input.GetKeyUp((KeyCode)Enum.Parse(typeof(KeyCode), key));
        public bool AnyKey() => Input.anyKey;
        public bool AnyKeyDown() => Input.anyKeyDown;
    }
}
