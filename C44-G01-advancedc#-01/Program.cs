using System;
using System.Collections;
using System.Collections.Generic;

namespace ConsoleAppTasks
{
    class Program
    {
        static void Main(string[] args)
        {
            
        }

        #region Task 2: Generic Range<T> Class
        public class Range<T> where T : IComparable<T>
        {
            private T min;
            private T max;

            public Range(T min, T max)
            {
                if (min.CompareTo(max) > 0)
                    throw new ArgumentException("Minimum should be less than or equal to Maximum");

                this.min = min;
                this.max = max;
            }

            public bool IsInRange(T value)
            {
                return value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0;
            }

            public dynamic Length()
            {
               
                return (dynamic)max - (dynamic)min;
            }
        }
        #endregion

        #region Task 3: Reverse ArrayList In-Place
        public static void ReverseArrayList(ArrayList list)
        {
            int left = 0;
            int right = list.Count - 1;
            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;
                left++;
                right--;
            }
        }
        #endregion

        #region Task 4: Get Even Numbers from List
        public static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> evens = new List<int>();
            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                {
                    evens.Add(number);
                }
            }
            return evens;
        }
        #endregion

        #region Task 5: FixedSizeList<T>
        public class FixedSizeList<T>
        {
            private T[] items;
            private int count;

            public FixedSizeList(int capacity)
            {
                if (capacity <= 0)
                    throw new ArgumentException("Capacity must be greater than 0");
                items = new T[capacity];
                count = 0;
            }

            public void Add(T item)
            {
                if (count >= items.Length)
                    throw new InvalidOperationException("List is full");
                items[count++] = item;
            }

            public T Get(int index)
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException("Invalid index");
                return items[index];
            }
        }
        #endregion

        #region Task 6: First Non-Repeated Character
        public static int FirstNonRepeatedCharIndex(string input)
        {
            Dictionary<char, int> count = new Dictionary<char, int>();
            foreach (char c in input)
            {
                if (count.ContainsKey(c))
                    count[c]++;
                else
                    count[c] = 1;
            }

            for (int i = 0; i < input.Length; i++)
            {
                if (count[input[i]] == 1)
                    return i;
            }

            return -1;
        }
        #endregion
    }
}