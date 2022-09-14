using System.Security.Cryptography.X509Certificates;

namespace BinarySearch
{
    class Search
    {
        public int binarysearchrecursion(int[] a,int key, int left, int right)
        {
            if (left <= right)
            {
                int middle = (right + left) / 2;

                if (key == a[middle])
                {
                    return middle;
                }
                else if (key < a[middle])
                {
                    return binarysearchrecursion(a, key, left, --middle);
                }
                else if (key > a[middle])
                {
                    return binarysearchrecursion(a, key, ++middle, right);
                }

            }
            return -1;
        }
        static void Main(string[] args)
        {
            int[] a = { 1, 2, 7, 9, 17, 35, 59, 97 };

            Search s = new Search();
            int n = 9;
            Console.WriteLine($"{n} is element number #{s.binarysearchrecursion(a, n, 0, a.Length-1)} in the array");
            Console.ReadKey();
        }
    }
}