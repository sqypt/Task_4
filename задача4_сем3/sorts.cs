using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZedGraph;

namespace задача3
{
    public class BubbleSort
    {
        public static void Sort(int[] array)
        {
            int n = array.Length;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (array[j] > array[j + 1])
                        (array[j], array[j + 1]) = (array[j + 1], array[j]);
                }
            }
        }
    }

    public class ShakerSort
    {
        public static void Sort(int[] array)
        {
            int left = 0;
            int right = array.Length - 1;
            bool swapped = true;
            while (swapped)
            {
                swapped = false;
                for (int i = left; i < right; i++)
                {
                    if (array[i] > array[i + 1])
                    {
                        (array[i], array[i + 1]) = (array[i + 1], array[i]);
                        swapped = true;
                    }
                }
                right--;
                for (int i = right; i > left; i--)
                {
                    if (array[i] < array[i - 1])
                    {
                        (array[i], array[i - 1]) = (array[i - 1], array[i]);
                        swapped = true;
                    }
                }
                left++;
            }
        }
    }

    public class CombSort
    {
        public static void Sort(int[] array)
        {
            int n = array.Length;
            int gap = n;
            bool swapped = true;
            double shrink = 1.3;
            while (gap > 1 || swapped)
            {
                gap = Math.Max(1, (int)(gap / shrink));
                swapped = false;
                for (int i = 0; i + gap < n; i++)
                {
                    if (array[i] > array[i + gap])
                    {
                        (array[i], array[i + gap]) = (array[i + gap], array[i]);
                        swapped = true;
                    }
                }
            }
        }
    }

    public class InsertionSort
    {
        public static void Sort(int[] arrray)
        {
            for (int i = 1; i < arrray.Length; i++)
            {
                int key = arrray[i];
                int j = i - 1;
                while (j >= 0 && arrray[j] > key)
                {
                    arrray[j + 1] = arrray[j];
                    j--;
                }
                arrray[j + 1] = key;
            }
        }
    }

    public class ShellSort
    {
        public static void Sort(int[] array)
        {
            int n = array.Length;
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = array[i];
                    int j;
                    for (j = i; j >= gap && array[j - gap] > temp; j -= gap)
                    {
                        array[j] = array[j - gap];
                    }
                    array[j] = temp;
                }
            }
        }
    }

    public class TreeNode
    {
        public int Value;
        public TreeNode Left;
        public TreeNode Right;
        public TreeNode(int value)
        {
            Value = value;
            Left = Right = null;
        }
        public void Insert(int value)
        {
            if (value < Value)
            {
                if (Left == null)
                    Left = new TreeNode(value);
                else
                    Left.Insert(value);
            }
            else
            {
                if (Right == null)
                    Right = new TreeNode(value);
                else
                    Right.Insert(value);
            }
        }
        public void Traverse(List<int> result)
        {
            Left?.Traverse(result); //todo ?
            result.Add(Value);
            Right?.Traverse(result);
        }
    }

    public class TreeSort
    {
        public static void Sort(int[] array)
        {
            if (array.Length == 0)
                return;
            TreeNode root = new TreeNode(array[0]);
            for (int i = 1; i < array.Length; i++)
                root.Insert(array[i]);
            List<int> result = new List<int>(); // todo list
            root.Traverse(result);
            for (int i = 0; i < array.Length; i++)
                array[i] = result[i];
        }
    }

    public class GnomeSort
    {
        public static void Sort(int[] array)
        {
            int index = 0;
            int n = array.Length;
            while (index < n)
            {
                if (index == 0 || array[index] >= array[index - 1])
                    index++;
                else
                {
                    (array[index], array[index - 1]) = (array[index - 1], array[index]);
                    index--;
                }
            }
        }
    }

    public class SelectionSort
    {
        public static void Sort(int[] array)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (array[j] < array[minIndex])
                        minIndex = j;
                }
                (array[i], array[minIndex]) = (array[minIndex], array[i]);
            }
        }
    }

    public class HeapSort
    {
        public static void Sort(int[] array)
        {
            int n = array.Length;
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(array, n, i);
            for (int i = n - 1; i > 0; i--)
            {
                (array[0], array[i]) = (array[i], array[0]);
                Heapify(array, i, 0);
            }
        }
        private static void Heapify(int[] array, int n, int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;
            if (left < n && array[left] > array[largest])
                largest = left;
            if (right < n && array[right] > array[largest])
                largest = right;
            if (largest != i)
            {
                (array[i], array[largest]) = (array[largest], array[i]);
                Heapify(array, n, largest);
            }
        }
    }

    public class QuickSort
    {
        public static void Sort(int[] array)
        {
            Sort(array, 0, array.Length - 1);
        }
        private static void Sort(int[] array, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(array, low, high);
                Sort(array, low, pi - 1);
                Sort(array, pi + 1, high);
            }
        }
        private static int Partition(int[] array, int low, int high)
        {
            int pivot = array[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (array[j] < pivot)
                {
                    i++;
                    (array[i], array[j]) = (array[j], array[i]);
                }
            }
            (array[i + 1], array[high]) = (array[high], array[i + 1]);
            return i + 1;
        }
    }

    public class MergeSort
    {
        public static void Sort(int[] array)
        {
            Sort(array, 0, array.Length - 1);
        }
        private static void Sort(int[] array, int left, int right)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;
                Sort(array, left, mid);
                Sort(array, mid + 1, right);
                Merge(array, left, mid, right);
            }
        }
        private static void Merge(int[] array, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;
            int[] leftArray = new int[n1];
            int[] rightArray = new int[n2];
            // todo what
            Array.Copy(array, left, leftArray, 0, n1);
            Array.Copy(array, mid + 1, rightArray, 0, n2);
            int i = 0, j = 0, k = left;
            while (i < n1 && j < n2)
            {
                if (leftArray[i] <= rightArray[j])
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

    public class RadixSort
    {
        public static void Sort(int[] array)
        {
            if (array.Length == 0) return;

            int max = GetMax(array);

            for (int exp = 1; max / exp > 0; exp *= 10)
                CountSort(array, exp);
        }

        private static int GetMax(int[] array)
        {
            int max = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > max)
                    max = array[i];
            }
            return max;
        }

        private static void CountSort(int[] array, int exp)
        {
            int n = array.Length;
            int[] output = new int[n];
            int[] count = new int[10];

            for (int i = 0; i < n; i++)
                count[(array[i] / exp) % 10]++;

            for (int i = 1; i < 10; i++)
                count[i] += count[i - 1];

            for (int i = n - 1; i >= 0; i--)
            {
                output[count[(array[i] / exp) % 10] - 1] = array[i];
                count[(array[i] / exp) % 10]--;
            }

            for (int i = 0; i < n; i++)
                array[i] = output[i];
        }
    }

    public class BitonicSort
    {
        public static void Sort(int[] array)
        {
            BitonicSortArray(array, 0, array.Length, true);
        }

        private static void BitonicSortArray(int[] array, int low, int count, bool ascending)
        {
            if (count > 1)
            {
                int k = count / 2;
                BitonicSortArray(array, low, k, true);
                BitonicSortArray(array, low + k, k, false);
                BitonicMerge(array, low, count, ascending);
            }
        }

        private static void BitonicMerge(int[] array, int low, int count, bool ascending)
        {
            if (count > 1)
            {
                int k = count / 2;
                for (int i = low; i < low + k; i++)
                {
                    CompareAndSwap(array, i, i + k, ascending);
                }
                BitonicMerge(array, low, k, ascending);
                BitonicMerge(array, low + k, k, ascending);
            }
        }

        private static void CompareAndSwap(int[] array, int i, int j, bool ascending)
        {
            if ((array[i] > array[j] && ascending) || (array[i] < array[j] && !ascending))
            {
                (array[i], array[j]) = (array[j], array[i]);
            }
        }
    }
}
