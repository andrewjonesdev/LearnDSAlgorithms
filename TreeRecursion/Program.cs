// See https://aka.ms/new-console-template for more information
namespace TreeRecursion
{
    class Recursion
    {
        public void calculate(int n)
        {
            if (n > 0)
            {
                calculate(n - 1);
                int k = n * n;
                Console.WriteLine(k);
                calculate(n-1);
            }
        }

        static void Main(string[] args)
        {
            Recursion r = new Recursion();
            r.calculate(3);
            Console.ReadKey();
        }
    }
}
