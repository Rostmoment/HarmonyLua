using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace HarmonyLua.LuaMods.LuaScripts
{
    class LuaResources
    {
        public static UnityEngine.Object[] FindObjectsOfTypeAll(string type) => FindObjectsOfTypeAll(LuaReflectionUtils.GetType(type));
        public static UnityEngine.Object[] FindObjectsOfTypeAll(Type type) => Resources.FindObjectsOfTypeAll(type);

        public static UnityEngine.Object LoadOfName(string name, string type, bool ignoreCase = false) => LoadOfName(name, LuaReflectionUtils.GetType(type), ignoreCase);
        public static UnityEngine.Object LoadOfName(string name, Type type, bool ignoreCase = false)
        {
            UnityEngine.Object[] objects = Resources.FindObjectsOfTypeAll(type);

            if (ignoreCase)
                return objects.FirstOrDefault(x => x.name.ToLower() == name.ToLower());

            return objects.FirstOrDefault(x => x.name == name);
        }
    }
}
