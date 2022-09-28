using DeleteFunctionHeaps;

namespace HeapSort
{
    class Sort
    {
        public void heapsort(int[] A, int n)
        {
            Heap h = new Heap();
            for(int i=0; i<n; i++)
            {
                h.insert(A[i]);
            }
            int k = n - 1;
            for(int i=0; i<n; i++)
            {
                A[k--] = h.deletemax();
            }
        }

        public void display(int[] A, int n)
        {
            for(int i = 0; i < n; i++)
            {
               Console.Write($"{A[i]} "); 
            }
            Console.WriteLine();
        }
        static void Main(String[] args)
        {
            Sort sort = new Sort();
            int[] A = { 63, 250, 835, 947, 651, 28 };
            Console.WriteLine("Original Array");
            sort.display(A, A.Length);
            sort.heapsort(A, A.Length);
            Console.WriteLine("Sorted Array");
            sort.display(A, A.Length);
            Console.ReadKey();
        }
    }
}