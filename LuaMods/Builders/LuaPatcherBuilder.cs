using HarmonyLib;
using HarmonyLua.CustomObjects;
using HarmonyLua.LuaMods.LuaScripts;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;   

namespace HarmonyLua.LuaMods.Builders
{
    class LuaPatcherBuilder
    {
        private string prefix;
        private string postfix;
        private string finalizer;
        private Type[] generics;
        private Type[] parameters;

        private LuaPlugin plugin;
        public LuaPatcherBuilder(LuaPlugin plugin) { this.plugin = plugin; }


        public LuaPatcherBuilder SetPrexix(string prefix)
        {
            this.prefix = prefix;
            return this;
        }
        public LuaPatcherBuilder SetPostfix(string postfix)
        {
            this.postfix = postfix;
            return this;
        }
        public LuaPatcherBuilder SetFinalizer(string finalizer)
        {
            this.finalizer = finalizer;
            return this;
        }

        public LuaPatcherBuilder SetGenerics(params string[] generics) => SetGenerics(generics.Select(LuaReflectionUtils.GetType).ToArray());
        public LuaPatcherBuilder SetGenerics(params Type[] generics)
        {
            this.generics = generics;
            return this;
        }

        public LuaPatcherBuilder SetParameters(params string[] parameters) => SetParameters(parameters.Select(LuaReflectionUtils.GetType).ToArray());
        public LuaPatcherBuilder SetParameters(params Type[] parameters)
        {
            this.parameters = parameters;
            return this;
        }

        public void Patch(string targerMethod, string targetType) => Patch(targerMethod, LuaReflectionUtils.GetType(targetType));
        public void Patch(string targerMethod, Type targetType)
        {
            MethodInfo methodInfo = AccessTools.Method(targetType, targerMethod, parameters, generics);

            if (methodInfo == null)
                throw new TargetException($"Cannot find method {targerMethod} in type {targetType.FullName}");

            new LuaPatchProxy(plugin, methodInfo, prefix, postfix, finalizer);

            plugin.Harmony.Patch(methodInfo,
                prefix: prefix != null ? new HarmonyMethod(typeof(LuaPatchProxy).GetMethod(nameof(LuaPatchProxy.Prefix))) : null,
                postfix: postfix != null ? new HarmonyMethod(typeof(LuaPatchProxy).GetMethod(nameof(LuaPatchProxy.Postfixes))) : null,
                finalizer: finalizer != null ? new HarmonyMethod(typeof(LuaPatchProxy).GetMethod(nameof(LuaPatchProxy.Finalizer))) : null
                );
        }
    }
    class LuaPatchProxy
    {
        private static RepetitiveDictionary<MethodBase, LuaPlugin> plugins = new RepetitiveDictionary<MethodBase, LuaPlugin>();
        private static Dictionary<LuaPlugin, Dictionary<MethodBase, string>> prefixes = new Dictionary<LuaPlugin, Dictionary<MethodBase, string>>();
        private static Dictionary<LuaPlugin, Dictionary<MethodBase, string>> postfixes = new Dictionary<LuaPlugin, Dictionary<MethodBase, string>>();
        private static Dictionary<LuaPlugin, Dictionary<MethodBase, string>> finalizers = new Dictionary<LuaPlugin, Dictionary<MethodBase, string>>();

        public LuaPatchProxy(LuaPlugin plugin, MethodInfo info, string prefix, string postfix, string finizer)
        {
            plugins.Add(info, plugin);

            if (!prefixes.ContainsKey(plugin))
                prefixes[plugin] = new Dictionary<MethodBase, string>();

            if (!postfixes.ContainsKey(plugin))
                postfixes[plugin] = new Dictionary<MethodBase, string>();

            if (!finalizers.ContainsKey(plugin))
                finalizers[plugin] = new Dictionary<MethodBase, string>();

            prefixes[plugin][info] = prefix;
            postfixes[plugin][info] = postfix;
            finalizers[plugin][info] = finizer;
        }

        public static bool Prefix(object __instance, MethodBase __originalMethod, object[] __args)
        {
            AverageBoolean result = new AverageBoolean();
            foreach (var data in prefixes)
            {
                if (data.Value.TryGetValue(__originalMethod, out string function))
                    if (function != null)
                        result.Add((bool)data.Key.CallWithValue(function, typeof(bool), __args));
            }

            if (result.Count == 0)
                return true;

            return result.Average;
        }


        public static void Postfixes(object __instance, MethodBase __originalMethod, object[] __args)
        {
            foreach (var data in postfixes)
            {
                if (data.Value.TryGetValue(__originalMethod, out string function))
                    if (function != null)
                        data.Key.CallFunction(function, __instance, __args);
            }
        }

        public static void Finalizer(object __instance, MethodBase __originalMethod, object[] __args, Exception __exception)
        {
            foreach (var data in finalizers)
            {
                if (data.Value.TryGetValue(__originalMethod, out string function))
                    if (function != null)
                        data.Key.CallFunction(function, __instance, __exception, __args);
            }
        }
    }
}
