using HarmonyLib;
using HarmonyLua.LuaMods.LuaScripts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HarmonyLua.LuaMods.Builders
{
    public class LuaReflectionCallBuilder
    {
        private object _instance;
        private Type _staticType;
        private string _methodName;
        private Type[] _parameterTypes;
        private object[] _parameters;
        private Type[] _genericTypes;


        public LuaReflectionCallBuilder SetParameterTypes(params string[] types) => SetParameterTypes(types.Select(LuaReflectionUtils.GetType).ToArray());
        public LuaReflectionCallBuilder SetParameterTypes(params Type[] parameterTypes)
        {
            _parameterTypes = parameterTypes;
            return this;
        }

        public LuaReflectionCallBuilder SetParameters(params object[] parameters)
        {
            _parameters = parameters;
            return this;
        }

        public LuaReflectionCallBuilder SetInstance(object instance)
        {
            _instance = instance;
            _staticType = null;
            return this;
        }

        public LuaReflectionCallBuilder SetStatic(string type) => SetStatic(LuaReflectionUtils.GetType(type));
        public LuaReflectionCallBuilder SetStatic(Type type)
        {
            _staticType = type;
            _instance = null;
            return this;
        }

        public LuaReflectionCallBuilder SetGenerics(params string[] genericTypes) => SetGenerics(genericTypes.Select(LuaReflectionUtils.GetType).ToArray());
        public LuaReflectionCallBuilder SetGenerics(params Type[] genericTypes)
        {
            _genericTypes = genericTypes;
            return this;
        }

        public LuaReflectionCallBuilder SetMethod(string methodName)
        {
            _methodName = methodName;
            return this;
        }

        public object Call()
        {
            if (string.IsNullOrEmpty(_methodName))
                throw new InvalidOperationException("Method name is not set.");

            Type targetType = _staticType ?? _instance?.GetType();
            if (targetType == null)
                throw new InvalidOperationException("No instance or static type set.");
           
            if (_parameterTypes == null && _parameters != null)
                _parameterTypes = _parameters.Select(p => p?.GetType() ?? typeof(object)).ToArray();

            BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic;
            flags |= _staticType != null ? BindingFlags.Static : BindingFlags.Instance;

            MethodInfo method = targetType.GetMethods(flags)
                .FirstOrDefault(m =>
                    m.Name == _methodName &&
                    m.GetParameters().Length == (_parameterTypes?.Length ?? 0) &&
                    (_parameterTypes == null || m.GetParameters()
                        .Select(p => p.ParameterType)
                        .SequenceEqual(_parameterTypes))
                );

            if (method == null)
                throw new MissingMethodException($"Method {_methodName} with specified parameters not found in {targetType}.");

            if (_genericTypes != null && _genericTypes.Length > 0)
                method = method.MakeGenericMethod(_genericTypes);

            if (_parameters != null && _parameterTypes != null)
            {
                for (int i = 0; i < _parameters.Length; i++)
                {
                    if (_parameters[i] != null && _parameterTypes[i] != _parameters[i].GetType())
                    {
                        _parameters[i] = Convert.ChangeType(_parameters[i], _parameterTypes[i]);
                    }
                }
            }

            return method.Invoke(_instance, _parameters);
        }
    }
}
