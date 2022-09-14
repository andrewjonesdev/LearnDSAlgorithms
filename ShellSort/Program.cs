using System.Globalization;

namespace ShellSort
{
    class Sort
    {
        public void shellsort(int[] A, int n)
        {
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int gapvalue = A[i];
                    int j = i - gap;
                    while (j >= 0 && A[j] > gapvalue)
                    {
                        A[j + gap] = A[j];
                        j = j - gap;
                    }
                    A[j + gap] = gapvalue;

                }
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
            s.display(A, 6);
            s.shellsort(A, 6);
            Console.WriteLine("Sorted Array: ");
            s.display(A, 6);
            Console.ReadKey();

        }
    }
}