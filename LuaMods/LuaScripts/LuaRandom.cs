using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace HarmonyLua.LuaMods.LuaScripts
{
    class LuaRandom
    {
        public static double Seed
        {
            get => UnityEngine.Random.seed; // TODO: find better way to get seed
            set => UnityEngine.Random.InitState((int)value);
        }

        public static double RandomDouble(double min, double max) => UnityEngine.Random.Range((float)min, (float)max);
        public static double RandomInt(double min, double max) => UnityEngine.Random.Range((int)min, (int)max);

        public static Vector3 InsideUnitSphere => UnityEngine.Random.insideUnitSphere;
        public static Vector3 OnUnitSphere => UnityEngine.Random.onUnitSphere;
        public static Vector2 InsideUnitCircle => UnityEngine.Random.insideUnitCircle;
        public static double RandomValue => UnityEngine.Random.value;
        public static Quaternion Rotation => UnityEngine.Random.rotation;
        public static Quaternion RotationUniform => UnityEngine.Random.rotationUniform;
    }
}
