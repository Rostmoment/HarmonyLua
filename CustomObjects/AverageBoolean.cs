using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HarmonyLua.CustomObjects
{
    class AverageBoolean
    {
        private int count;
        private int value;

        public int Count => count;
        public bool Average => (float)value / (float)count >= 0.5f;

        public AverageBoolean()
        {
            count = 0; 
            value = 0;
        }
        public void Add(bool b)
        {
            count++;
            if (b) 
                value++;
        }
    }
}
