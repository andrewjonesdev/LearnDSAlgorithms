using System.Security.Cryptography.X509Certificates;

namespace BinarySearch
{
    class Search
    {
        public int binarysearchiterative(int[] a, int n, int key)
        {
            int left = 0;
            int right = n - 1;
            while (left <= right)
            {
                int middle = (right + left)/2;

                if(key == a[middle])
                {
                    return middle;
                }
                else if (key < a[middle])
                {
                    right = --middle;
                }
                else if (key > a[middle])
                {
                    left = ++middle;
                }

            }
            return -1;
        }
        static void Main(string[] args)
        {
            int[] a = { 1, 2, 7, 9, 17, 35, 59, 97 };

            Search s = new Search();
            int n = 9;
            Console.WriteLine($"{n} is element number #{s.binarysearchiterative(a, a.Length, n)} in the array");
            Console.ReadKey();
        }
    }
}