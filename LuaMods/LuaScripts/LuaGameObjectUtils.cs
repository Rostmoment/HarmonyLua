using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace HarmonyLua.LuaMods.LuaScripts
{
    class LuaGameObjectUtils
    {
        public GameObject Create(string name = "") => new GameObject(name);
        public GameObject Find(string name) => GameObject.Find(name);
        public UnityEngine.Object[] FindObjectsOfType(string type) => GameObject.FindObjectsOfType(LuaReflectionUtils.GetType(type));
        public Component AddComponent(GameObject game, string type) => game.AddComponent(LuaReflectionUtils.GetType(type));
        public Component GetComponent(GameObject game, string type) => game.GetComponent(LuaReflectionUtils.GetType(type));
        public void Disable(GameObject game) => game.SetActive(false);
        public void Enable(GameObject game) => game.SetActive(true);
        public void Destroy(GameObject game) => GameObject.Destroy(game);
        public void Destroy(GameObject game, double time) => GameObject.Destroy(game, (float)time);
    }
}
