using System.Globalization;

namespace QuickSort
{
    class Sort
    {
        public void quicksort(int[] A, int low, int high)
        {
            if (low < high)
            {
                int pivot = partition(A, low, high);
                quicksort(A, low, pivot-1);
                quicksort(A, pivot + 1, high);
                
            }
        }

        public int partition(int[] A, int low, int high)
        {
            int pivot = A[low];
            int i = low;
            int j = high;
            do
            {
                while (i <= j && A[i] <= pivot)
                {
                    i++;
                }
                while (i<=j && A[j] > pivot)
                {
                    j--;
                }
                if (i < j)
                {
                    swap(A, i, j);
                }
            }while (i < j);
            swap(A, low, j);
            return j;
        }

        public void swap(int[] A, int i, int j)
        {
            int temp = A[i];
            A[i] = A[j];
            A[j] = temp;
        }

        public void display(int[] A, int n)
        {


            for (int i = 0; i < n; i++)
            {
                Console.Write($"{A[i]} ");
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            Sort s = new Sort();
            int[] A = { 3, 4, 8, 9, 6, 2 };
            Console.WriteLine("Original Array: ");
            s.display(A, A.Length);
            s.quicksort(A, 0, A.Length - 1);
            Console.WriteLine("Sorted Array: ");
            s.display(A, A.Length);
            Console.ReadKey();

        }
    }
}