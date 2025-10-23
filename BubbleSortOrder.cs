
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BubbleSort
{
    public class BubbleSortOrder
    {
        public static T[] Sort<T>(T[] array, bool ascending = true)
            where T : IComparable
        {
            int n = array.Length;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (ascending ?
                        array[j].CompareTo(array[j + 1]) > 0 :
                        array[j].CompareTo(array[j + 1]) < 0)
                    {
                        Swap(array, j, j + 1);
                    }
                }
            }
            return array;
        }

        private static void Swap<T>(T[] array, int first, int second)
        {
            T temp = array[first];
            array[first] = array[second];
            array[second] = temp;
        }
    }
}
