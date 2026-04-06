using System;
using System.Collections.Generic;
using System.Text;

namespace Pract__7_LABORATORY
{
    public class DynamicContainer<T>
    {
        private T[] data;
        private int size;
        private int capacity;

        public DynamicContainer(int initialCapacity = 4)
        {
            if (initialCapacity <= 0)
                throw new ArgumentException("Начальная ёмкость должна быть больше 0");
            capacity = initialCapacity;
            data = new T[capacity];
            size = 0;
        }

        public int Count
        {
            get { return size; }
        }

        public void Add(T item)
        {
            if (size == capacity)
            {
                Resize();
            }

            data[size++] = item;
        }

        private void Resize()
        {
            capacity *= 2;
            T[] newData = new T[capacity];

            for (int i = 0; i < size; i++)
                newData[i] = data[i];

            data = newData;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException();

            for (int i = index; i < size - 1; i++)
                data[i] = data[i + 1];

            size--;
            data[size] = default(T);
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException();

            if (size == capacity)
                Resize();

            for (int i = size; i > index; i--)
                data[i] = data[i - 1];

            data[index] = item;
            size++;
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= size)
                    throw new ArgumentOutOfRangeException();

                return data[index];
            }
            set
            {
                if (index < 0 || index >= size)
                    throw new ArgumentOutOfRangeException();

                data[index] = value;
            }
        }
    }
}
