using HarmonyLua.LuaMods.LuaScripts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HarmonyLua.LuaMods.Builders
{
    class LuaInstanceCreatorBuilder
    {
        private object[] arguments;
        private Type[] types;
        private Type[] generics;
        private Type target;

        public LuaInstanceCreatorBuilder SetArguments(params object[] arguments)
        {
            this.arguments = arguments;
            return this;
        }
        public LuaInstanceCreatorBuilder SetTypes(params string[] strings) => SetTypes(strings.Select(LuaReflectionUtils.GetType).ToArray());
        public LuaInstanceCreatorBuilder SetTypes(params Type[] types)
        {
            this.types = types;
            return this;
        }
        public LuaInstanceCreatorBuilder SetTargetType(string type) => SetTargetType(LuaReflectionUtils.GetType(type));
        public LuaInstanceCreatorBuilder SetTargetType(Type type)
        {
            target = type;
            return this;
        }

        public LuaInstanceCreatorBuilder SetGenerics(params string[] generics) =>
           SetGenerics(generics.Select(LuaReflectionUtils.GetType).ToArray());
        public LuaInstanceCreatorBuilder SetGenerics(params Type[] generics)
        {
            this.generics = generics;
            return this;
        }

        public object Create()
        {
            arguments ??= [];
            types ??= [];
            generics ??= [];

            if (target == null)
                throw new ArgumentNullException("Target class for creating can not be null!");

            if (types.Length != arguments.Length)
                throw new ArgumentException("Lenght of arguments and types should be same");

            for (int i = 0; i < arguments.Length; i++)
                arguments[i] = LuaReflectionUtils.ConvertValue(arguments[i], types[i]);

            Type finalTargetType = target;
            if (generics.Length > 0 && target.IsGenericTypeDefinition)
                finalTargetType = target.MakeGenericType(generics);

            return Activator.CreateInstance(finalTargetType, arguments);
        }
    }
}
