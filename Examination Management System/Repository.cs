using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_Management_System
{
    internal class Repository<T> where T : ICloneable, IComparable<T>
    {
        private T[] _items;
        private int _count;

        public Repository(int initialCapacity = 4)
        {
            _items = new T[initialCapacity];
            _count = 0;
        }

        public void Add(T item)
        {
            if (_count == _items.Length)
            {
                T[] newArray = new T[_items.Length * 2];
                Array.Copy(_items, newArray, _items.Length);
                _items = newArray;
            }

            _items[_count] = item;
            _count++;
        }

        public void Remove(T item)
        {
            int index = Array.IndexOf(_items, item, 0, _count);

            if (index >= 0)
            {
                for (int i = index; i < _count - 1; i++)
                {
                    _items[i] = _items[i + 1];
                }

                _count--;
                _items[_count] = default(T);
            }
        }

        public void Sort()
        {
            Array.Sort(_items, 0, _count);
        }

        public T[] GetAll()
        {
            T[] result = new T[_count];
            Array.Copy(_items, result, _count);
            return result;
        }
    }
}
