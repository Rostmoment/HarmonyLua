using HarmonyLua.LuaMods.Builders;
using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace HarmonyLua.LuaMods.LuaScripts
{
    class LuaReflectionUtils
    {

        private static readonly Dictionary<string, Type> typeAliases = new()
        {
            { "bool", typeof(bool) },
            { "byte", typeof(byte) },
            { "sbyte", typeof(sbyte) },
            { "char", typeof(char) },
            { "decimal", typeof(decimal) },
            { "double", typeof(double) },
            { "float", typeof(float) },
            { "int", typeof(int) },
            { "uint", typeof(uint) },
            { "long", typeof(long) },
            { "ulong", typeof(ulong) },
            { "object", typeof(object) },
            { "short", typeof(short) },
            { "ushort", typeof(ushort) },
            { "string", typeof(string) },
            { "void", typeof(void) }
        };

        public static Type GetType(string typeName)
        {
            if (typeName == null)
                return null;

            if (typeAliases.ContainsKey(typeName))
                return typeAliases[typeName];

            Type type = Type.GetType(typeName);
            if (type != null) return type;
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                type = assembly.GetType(typeName);
                if (type != null)
                    return type;
            }
            return null;
        }
        public static LuaReflectionCallBuilder CreateCallBuilder() => new LuaReflectionCallBuilder();
        public static LuaInstanceCreatorBuilder CreateInstanceBuilder() => new LuaInstanceCreatorBuilder();

        public static object CreateInstanceWithoutConstructor(string type) => CreateInstanceWithoutConstructor(GetType(type));
        public static object CreateInstanceWithoutConstructor(Type type) => FormatterServices.GetUninitializedObject(type);

        public static void RegisterType(string type) => UserData.RegisterType(GetType(type));
        public static void RegisterType(Type type) => UserData.RegisterType(type);
        public static object GetInstanceValue(object obj, string memberName)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));

            Type type = obj.GetType();
            PropertyInfo property = type.GetProperty(memberName, BindingFlags.Public | BindingFlags.Instance);
            if (property != null)
                return property.GetValue(obj);

            FieldInfo field = type.GetField(memberName, BindingFlags.Public | BindingFlags.Instance);
            if (field != null)
                return field.GetValue(obj);

            throw new InvalidOperationException($"Can not find '{memberName}' in {type.Name} type");
        }
        public static void SetInstanceValue(object obj, string memberName, object value)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));

            Type type = obj.GetType();

            PropertyInfo property = type.GetProperty(memberName, BindingFlags.Public | BindingFlags.Instance);
            if (property != null)
            {
                object converted = ConvertValue(value, property.PropertyType);
                property.SetValue(obj, converted);
                return;
            }

            FieldInfo field = type.GetField(memberName, BindingFlags.Public | BindingFlags.Instance);
            if (field != null)
            {
                object converted = ConvertValue(value, field.FieldType);
                field.SetValue(obj, converted);
                return;
            }

            throw new InvalidOperationException($"Can not find '{memberName}' in {type.Name} type");
        }

        public static object GetStaticValue(string type, string memberName) => GetStaticValue(GetType(type), memberName);
        public static object GetStaticValue(Type type, string memberName)
        {
            if (type == null) throw new ArgumentNullException(nameof(type));

            PropertyInfo property = type.GetProperty(memberName, BindingFlags.Public | BindingFlags.Static);
            if (property != null)
                return property.GetValue(null);

            FieldInfo field = type.GetField(memberName, BindingFlags.Public | BindingFlags.Static);
            if (field != null)
                return field.GetValue(null);

            throw new InvalidOperationException($"Can not find static '{memberName}' in {type.Name} type");
        }


        public static void SetStaticValue(string type, string memberName, object value) => SetStaticValue(GetType(type), memberName, value);
        public static void SetStaticValue(Type type, string memberName, object value)
        {
            if (type == null) throw new ArgumentNullException(nameof(type));

            PropertyInfo property = type.GetProperty(memberName, BindingFlags.Public | BindingFlags.Static);
            if (property != null)
            {
                object converted = ConvertValue(value, property.PropertyType);
                property.SetValue(null, converted);
                return;
            }

            FieldInfo field = type.GetField(memberName, BindingFlags.Public | BindingFlags.Static);
            if (field != null)
            {
                object converted = ConvertValue(value, field.FieldType);
                field.SetValue(null, converted);
                return;
            }

            throw new InvalidOperationException($"Can not find static '{memberName}' in {type.Name} type");
        }

        public static object ConvertValue(object value, Type targetType)
        {
            if (value == null) return null;

            Type underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (underlyingType.IsEnum)
            {
                if (value is string s)
                    return Enum.Parse(underlyingType, s);
                else
                    return Enum.ToObject(underlyingType, value);
            }

            return Convert.ChangeType(value, underlyingType);
        }

    }
}
