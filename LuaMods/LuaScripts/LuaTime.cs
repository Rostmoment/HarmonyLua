using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace HarmonyLua.LuaMods.LuaScripts
{
    class LuaTime
    {
        public float time => Time.time;
        public float deltaTime => Time.deltaTime;
        public float fixedDeltaTime => Time.fixedDeltaTime;
        public int frameCount => Time.frameCount;

        public float realtimeSinceStartup => Time.realtimeSinceStartup;
        public float unscaledTime => Time.unscaledTime;
        public float unscaledDeltaTime => Time.unscaledDeltaTime;
        public float fixedUnscaledTime => Time.fixedUnscaledTime;
        public float fixedUnscaledDeltaTime => Time.fixedUnscaledDeltaTime;
        public float timeSinceLevelLoad => Time.timeSinceLevelLoad;

        public float timeScale
        {
            get => Time.timeScale;
            set => Time.timeScale = value;
        }

        public float fixedTime => Time.fixedTime;
        public float maximumDeltaTime => Time.maximumDeltaTime;
        public float maximumParticleDeltaTime => Time.maximumParticleDeltaTime;
        public float smoothDeltaTime => Time.smoothDeltaTime;

        public int renderedFrameCount => Time.renderedFrameCount;
        public int captureFramerate
        {
            get => Time.captureFramerate;
            set => Time.captureFramerate = value;
        }
    }
}