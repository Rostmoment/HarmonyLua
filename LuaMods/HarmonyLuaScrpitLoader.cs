using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Loaders;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HarmonyLua.LuaMods
{
    class HarmonyLuaScrpitLoader : ScriptLoaderBase
    {
        private readonly string _modsPath;
        public HarmonyLuaScrpitLoader(string modsPath)
        {
            _modsPath = modsPath;
        }

        public override object LoadFile(string file, Table globalContext)
        {
            string fullPath = Path.Combine(_modsPath, file);
            return File.ReadAllText(fullPath);
        }

        public override bool ScriptFileExists(string file)
        {
            string fullPath = Path.Combine(_modsPath, file);
            return File.Exists(fullPath);
        }
    }
}
