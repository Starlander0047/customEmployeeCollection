using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace customEmployeeCollection
{
    internal class MyCollection<T> where T : Employee
    {
        private T[] items;
        private int count;
        private int capacity;
        private readonly int sizeIncrement = 10;
        private readonly int defaultCapacity = 10;

        public int Count { get { return count; } }
        public int Capacity { get { return capacity; } }

        public MyCollection()
        {
            capacity = defaultCapacity;
            count = 0;
            items = new T[capacity];
        }
        public MyCollection(int size)
        {
            capacity = size;
            count = 0;
            items = new T[capacity];
        }
        public void Add(T item)
        {
            if (count == capacity) IncreaseCapacity();

            items[count] = item;
            count++;
        }
        public void Insert(int ind, T item)
        {
            if (count == capacity) IncreaseCapacity();

            try
            {
                if (ind < 0 || ind > count) throw new IndexOutOfRangeException("Index Out of Range!");

                for(int i=count; i>ind; i--) items[i] = items[i - 1];
                items[ind] = item;
                count++;

            } catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public bool Remove(T item)
        {
            int ind = -1;
            for(int i=0; i<count; i++)
            {
                if (items[i].EmpID == item.EmpID)
                {
                    ind = i;
                    break;
                }
            }
            if (ind == -1) return false;
            RemoveAt(ind);
            return true;
        }
        public void RemoveAt(int ind)
        {
            try
            {
                if (ind < 0 || ind >= count) throw new IndexOutOfRangeException("Index Out of Range!");

                for (int i=ind; i<count-1 ;i++) items[i] = items[i + 1];
                count--;
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public T? Get(int ind)
        {
            try
            {
                if (ind < 0 || ind >= count) throw new IndexOutOfRangeException("Index Out of Range!");
                return items[ind];
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public void Clear()
        {
            count = 0;
            capacity = defaultCapacity;
            items = new T[capacity];
        }




        // Helper Functions Made By Me For Class
        private void IncreaseCapacity()
        {
            capacity += sizeIncrement;
            T[] newItems = new T[capacity];
            items.CopyTo(newItems, 0);
            items = newItems;
        }
    }
}
