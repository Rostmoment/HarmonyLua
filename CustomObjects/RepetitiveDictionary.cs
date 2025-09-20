using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HarmonyLua.CustomObjects
{
    #region Just for inteface implementation
    class RepetitiveDictionaryEnumerator<K, V> : IEnumerator
    {
        private int position = -1;
        private RepetitiveDictionary<K, V> dictionary; 
        public RepetitiveDictionaryEnumerator(RepetitiveDictionary<K, V> dictionary)
        {
            this.dictionary = dictionary;
        }

        public object Current => dictionary[position];

        public bool MoveNext()
        {
            position++;
            return (position < dictionary.Count);
        }

        public void Reset() => position = -1;
    }
    #endregion

    class RepetitiveDictionary<K, V> : IEnumerable<(K key, V value)>
    {
        private List<K> keys;
        public K[] Keys => keys.ToArray();

        private List<V> values;
        public V[] Values => values.ToArray();

        public int Count => keys.Count;

        public RepetitiveDictionary(params (K key, V value)[] init)
        {
            keys = [];
            values = [];

            foreach (var (key, value) in init)
                Add(key, value);
        }

        public void Add(K key, V value)
        {
            keys.Add(key);
            values.Add(value);
        }
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= keys.Count)
                throw new IndexOutOfRangeException();

            keys.RemoveAt(index);
            values.RemoveAt(index);
        }
        public void RemoveAll(K key)
        {
            for (int i = keys.Count - 1; i >= 0 && i >= 0; i--)
            {
                if (EqualityComparer<K>.Default.Equals(key, keys[i]))
                {
                    keys.RemoveAt(i);
                    values.RemoveAt(i);
                }
            }
        }
        public void Remove(K key) => Remove(key, 1);
        public void Remove(K key, int n)
        {
            int t = n;
            for (int i = keys.Count - 1; i >= 0 && i >= 0; i--)
            {
                if (t == 0)
                    break;

                if (EqualityComparer<K>.Default.Equals(key, keys[i]))
                {
                    keys.RemoveAt(i);
                    values.RemoveAt(i);
                    t--;
                }
            }
        }
        public bool ContainsKey(K key)
        {
            for (int i = 0; i < keys.Count; i++)
            {
                if (EqualityComparer<K>.Default.Equals(key, keys[i]))
                    return true;
            }
            return false;
        }
        public bool TryGet(K key, out V value)
        {
            for (int i = 0; i < keys.Count; i++)
            {
                if (EqualityComparer<K>.Default.Equals(key, keys[i]))
                {
                    value = values[i];
                    return true;
                }
            }
            value = default;
            return false;
        }
        #region IEnumerator
        public IEnumerator<(K key, V value)> GetEnumerator() => (IEnumerator<(K key, V value)>)(new RepetitiveDictionaryEnumerator<K, V>(this));
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        #endregion

        #region indexators
        public V[] this[K key]
        {
            get
            {
                List<V> foundValues = [];
                for (int i = 0; i < keys.Count; i++)
                {
                    if (EqualityComparer<K>.Default.Equals(key, keys[i]))
                        foundValues.Add(values[i]);
                }
                return foundValues.ToArray();
            }
        }
        public (K key, V value) this[int index]
        {
            get
            {
                if (index < 0 || index >= keys.Count)
                    throw new IndexOutOfRangeException();

                return (keys[index], values[index]);
            }
            set
            {
                if (index < 0 || index >= keys.Count)
                    throw new IndexOutOfRangeException();

                keys[index] = value.key;
                values[index] = value.value;
            }
        }
        #endregion

    }
}
