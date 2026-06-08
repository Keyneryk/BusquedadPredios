using System;
using System.Collections.Generic;

namespace BusquedaPredios
{
    public static class SearchAlgorithms
    {
        public static List<Predio> BinarySearch<T>(
            List<Predio> sortedList,
            Func<Predio, T> keySelector,
            T searchKey,
            Func<T, T, int> comparer)
        {
            List<Predio> results = new List<Predio>();
            int left = 0;
            int right = sortedList.Count - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                T midKey = keySelector(sortedList[mid]);
                int comparison = comparer(midKey, searchKey);

                if (comparison == 0)
                {
                    // Buscar todas las coincidencias (izquierda y derecha)
                    int i = mid;
                    while (i >= left && comparer(keySelector(sortedList[i]), searchKey) == 0)
                    {
                        results.Add(sortedList[i]);
                        i--;
                    }
                    i = mid + 1;
                    while (i <= right && comparer(keySelector(sortedList[i]), searchKey) == 0)
                    {
                        results.Add(sortedList[i]);
                        i++;
                    }
                    return results;
                }
                else if (comparison < 0)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return results;
        }
    }
}