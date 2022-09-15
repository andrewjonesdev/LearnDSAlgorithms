using System.Globalization;

namespace MergeSort
{
    class Sort
    {
        public void mergesort(int[] A, int left, int right)
        {
            if (left < right)
            {
                int mid = (left + right)/2;
                mergesort(A, left, mid);
                mergesort(A, mid+1, right);
                merge(A, left, mid, right);
            }
        }

        public void merge(int[] A, int left, int mid, int right)
        {
            int i = left;
            int j = mid + 1;
            int k = left;
            int[] B = new int[right+1];

            while(i<=mid && j <= right)
            {
                if(A[i] < A[j])
                {
                    B[k++] = A[i++];
                }
                else
                {
                    B[k++] = A[j++];
                }
            }
            while (i <= mid)
            {
                B[k++] = A[i++];
            }
            while (j <= right)
            {
                B[k++] = A[j++];
            }
            for(int m = left; m<right+1; m++)
            {
                A[m] = B[m];
            }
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
            s.mergesort(A, 0, A.Length-1);
            Console.WriteLine("Sorted Array: ");
            s.display(A, A.Length);
            Console.ReadKey();

        }
    }
}