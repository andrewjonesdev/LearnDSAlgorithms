using System.Security.Cryptography.X509Certificates;

namespace LinearSearch
{
    class Search
    {
        public int linearsearch(int[] a, int n, int key)
        {
            for(int i = 0; i<n; i++)
            {
                if(a[i] == key)
                {
                    return i;
                }
            }
            return -1;
        }
        static void Main(string[] args)
        {
            int[] a = { 1, 2, 7, 10, 9 };

            Search s = new Search();
            int n = 7;
            Console.WriteLine($"{n} is element number #{s.linearsearch(a, a.Length, n)} in the array");
            Console.ReadKey();
        }
    }
}