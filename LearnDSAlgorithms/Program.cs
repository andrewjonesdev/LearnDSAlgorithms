// See https://aka.ms/new-console-template for more information
namespace Recursion
{
    class Recusrsion
    {
        public void calculateiterative(int n)
        {
            while (n > 0)
            {
                int k = n * n;
                Console.WriteLine(k);
                n = n - 1;
            }
        }
        public void calculaterecursive(int n)
        {
            if (n > 0)
            {
                int k = n * n;
                Console.WriteLine(k);
                calculaterecursive(n - 1);
            }
        }
        static void Main(string[] args)
        {
            Recusrsion r = new Recusrsion();
            //r.calculateiterative(4);
            r.calculaterecursive(4);
            Console.ReadKey();
        }
    }
}