using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08.part02
{
    public static class SortAlgorithms
    {
        public static void SelectionSort(int[] numbers)
        {
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < numbers.Length; j++)
                {
                    if (numbers[j] < numbers[minIndex]) minIndex = j;
                }
                (numbers[i], numbers[minIndex]) = (numbers[minIndex], numbers[i]); // Swap
            }
        }
    }
}
