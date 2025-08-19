using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace Assignment04_Advanced_C_.Classes
    {
        public class MyList<T>
        {
            private T[] items;
            private int count;

            public MyList()
            {
                items = new T[4]; // initial capacity
                count = 0;
            }

            // Add element
            public void Add(T item)
            {
                if (count == items.Length)
                {
                    Array.Resize(ref items, items.Length * 2); // grow array
                }
                items[count++] = item;
            }

            public int Count => count;

            // Exists
            public bool Exists(Predicate<T> match)
            {
                for (int i = 0; i < count; i++)
                    if (match(items[i])) return true;
                return false;
            }

            // Find
            public T Find(Predicate<T> match)
            {
                for (int i = 0; i < count; i++)
                    if (match(items[i])) return items[i];
                return default(T);
            }

            // FindAll
            public MyList<T> FindAll(Predicate<T> match)
            {
                MyList<T> result = new MyList<T>();
                for (int i = 0; i < count; i++)
                    if (match(items[i])) result.Add(items[i]);
                return result;
            }

            // FindIndex
            public int FindIndex(Predicate<T> match)
            {
                for (int i = 0; i < count; i++)
                    if (match(items[i])) return i;
                return -1;
            }

            // FindLast
            public T FindLast(Predicate<T> match)
            {
                for (int i = count - 1; i >= 0; i--)
                    if (match(items[i])) return items[i];
                return default(T);
            }

            // FindLastIndex
            public int FindLastIndex(Predicate<T> match)
            {
                for (int i = count - 1; i >= 0; i--)
                    if (match(items[i])) return i;
                return -1;
            }

            // ForEach
            public void ForEach(Action<T> action)
            {
                for (int i = 0; i < count; i++)
                    action(items[i]);
            }

            // TrueForAll
            public bool TrueForAll(Predicate<T> match)
            {
                for (int i = 0; i < count; i++)
                    if (!match(items[i])) return false;
                return true;
            }
        }

        // ==== Testing Part 2 ====
        class TestMyList
        {
            static void Main()
            {
                MyList<int> numbers = new MyList<int>();
                numbers.Add(10);
                numbers.Add(20);
                numbers.Add(30);
                numbers.Add(40);

                Console.WriteLine("Exists (>25): " + numbers.Exists(x => x > 25));
                Console.WriteLine("Find (>15): " + numbers.Find(x => x > 15));
                Console.WriteLine("FindIndex (30): " + numbers.FindIndex(x => x == 30));
                Console.WriteLine("FindLast (<35): " + numbers.FindLast(x => x < 35));
                Console.WriteLine("FindLastIndex (<35): " + numbers.FindLastIndex(x => x < 35));

                Console.WriteLine("\nFindAll (>15):");
                var result = numbers.FindAll(x => x > 15);
                result.ForEach(x => Console.WriteLine(x));

                Console.WriteLine("\nForEach:");
                numbers.ForEach(x => Console.WriteLine(x));

                Console.WriteLine("\nTrueForAll (>5): " + numbers.TrueForAll(x => x > 5));
            }
        }
    }

