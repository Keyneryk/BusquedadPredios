using System;
using System.Collections.Generic;

namespace BusquedaPredios
{
    public static class SortingAlgorithms
    {
        // Algoritmo Hoare QuickSort (para manejar duplicados)
        public static void HoareQuickSort<T>(List<T> list, Func<T, IComparable> keySelector)
        {
            if (list.Count <= 1) return;
            QuickSortHoare(list, 0, list.Count - 1, keySelector);
        }

        private static void QuickSortHoare<T>(List<T> list, int low, int high, Func<T, IComparable> keySelector)
        {
            if (low < high)
            {
                int partitionIndex = PartitionHoare(list, low, high, keySelector);
                QuickSortHoare(list, low, partitionIndex, keySelector);
                QuickSortHoare(list, partitionIndex + 1, high, keySelector);
            }
        }

        private static int PartitionHoare<T>(List<T> list, int low, int high, Func<T, IComparable> keySelector)
        {
            IComparable pivot = keySelector(list[(low + high) / 2]);
            int i = low - 1;
            int j = high + 1;

            while (true)
            {
                do { i++; } while (keySelector(list[i]).CompareTo(pivot) < 0);
                do { j--; } while (keySelector(list[j]).CompareTo(pivot) > 0);

                if (i >= j) return j;

                var temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
    }
}