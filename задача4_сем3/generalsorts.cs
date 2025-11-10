using System;
using System.Collections.Generic;

namespace SortingAlgorithmsAnalyzer
{
    public static class GenericBubbleSort<T>
    {
        public static void Sort(T[] array, Comparison<T> comparison)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (comparison(array[j], array[j + 1]) > 0)
                    {
                        (array[j], array[j + 1]) = (array[j + 1], array[j]);
                    }
                }
            }
        }
    }

    public static class GenericInsertionSort<T>
    {
        public static void Sort(T[] array, Comparison<T> comparison)
        {
            for (int i = 1; i < array.Length; i++)
            {
                T key = array[i];
                int j = i - 1;

                while (j >= 0 && comparison(array[j], key) > 0)
                {
                    array[j + 1] = array[j];
                    j--;
                }
                array[j + 1] = key;
            }
        }
    }

    public static class GenericSelectionSort<T>
    {
        public static void Sort(T[] array, Comparison<T> comparison)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (comparison(array[j], array[minIndex]) < 0)
                    {
                        minIndex = j;
                    }
                }
                (array[i], array[minIndex]) = (array[minIndex], array[i]);
            }
        }
    }

    public static class GenericQuickSort<T>
    {
        public static void Sort(T[] array, Comparison<T> comparison)
        {
            Sort(array, 0, array.Length - 1, comparison);
        }

        private static void Sort(T[] array, int low, int high, Comparison<T> comparison)
        {
            if (low < high)
            {
                int pi = Partition(array, low, high, comparison);
                Sort(array, low, pi - 1, comparison);
                Sort(array, pi + 1, high, comparison);
            }
        }

        private static int Partition(T[] array, int low, int high, Comparison<T> comparison)
        {
            T pivot = array[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (comparison(array[j], pivot) < 0)
                {
                    i++;
                    (array[i], array[j]) = (array[j], array[i]);
                }
            }
            (array[i + 1], array[high]) = (array[high], array[i + 1]);
            return i + 1;
        }
    }

    public static class GenericMergeSort<T>
    {
        public static void Sort(T[] array, Comparison<T> comparison)
        {
            Sort(array, 0, array.Length - 1, comparison);
        }

        private static void Sort(T[] array, int left, int right, Comparison<T> comparison)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;
                Sort(array, left, mid, comparison);
                Sort(array, mid + 1, right, comparison);
                Merge(array, left, mid, right, comparison);
            }
        }

        private static void Merge(T[] array, int left, int mid, int right, Comparison<T> comparison)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            T[] leftArray = new T[n1];
            T[] rightArray = new T[n2];

            Array.Copy(array, left, leftArray, 0, n1);
            Array.Copy(array, mid + 1, rightArray, 0, n2);

            int i = 0, j = 0, k = left;

            while (i < n1 && j < n2)
            {
                if (comparison(leftArray[i], rightArray[j]) <= 0)
                {
                    array[k] = leftArray[i];
                    i++;
                }
                else
                {
                    array[k] = rightArray[j];
                    j++;
                }
                k++;
            }

            while (i < n1)
            {
                array[k] = leftArray[i];
                i++;
                k++;
            }

            while (j < n2)
            {
                array[k] = rightArray[j];
                j++;
                k++;
            }
        }
    }

    public static class GenericHeapSort<T>
    {
        public static void Sort(T[] array, Comparison<T> comparison)
        {
            int n = array.Length;

            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(array, n, i, comparison);

            for (int i = n - 1; i > 0; i--)
            {
                (array[0], array[i]) = (array[i], array[0]);
                Heapify(array, i, 0, comparison);
            }
        }

        private static void Heapify(T[] array, int n, int i, Comparison<T> comparison)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n && comparison(array[left], array[largest]) > 0)
                largest = left;

            if (right < n && comparison(array[right], array[largest]) > 0)
                largest = right;

            if (largest != i)
            {
                (array[i], array[largest]) = (array[largest], array[i]);
                Heapify(array, n, largest, comparison);
            }
        }
    }
}