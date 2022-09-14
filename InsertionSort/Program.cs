namespace InsertionSort
{
    class Sort
    {
        public void insertionsort(int[] A, int n)
        {
            for (int i = 0; i < n; i++)
            {
                int currentvalue = A[i];
                int position = i;
                while (position > 0 && A[position-1] > currentvalue)
                {
                    A[position] = A[position-- - 1];
                }
                A[position] = currentvalue;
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
            s.insertionsort(A, 6);
            Console.WriteLine("Sorted Array: ");
            s.display(A, 6);
            Console.ReadKey();

        }
    }
}