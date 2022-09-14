// See https://aka.ms/new-console-template for more information
namespace FactorialRecursion
{
    class Factorial
    {
        public int factorialnitteration(int n)
        {
            int total = 1;
            int i = 1;
            while (i <= n)
            {
                total *= i++;
            }
            return total;
        }
        public int factorialnrecursion(int n)
        {
            if (n == 1)
            {
                return 1;
            }
            return factorialnrecursion(n - 1) * n;
        }
        static void Main(string[] args)
        {
            Factorial f = new Factorial();
            Console.WriteLine($"Factorial: {f.factorialnitteration(5)}");
            Console.WriteLine($"Factorial: {f.factorialnrecursion(5)}");
            Console.ReadKey();
        }
    }
}