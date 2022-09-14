// See https://aka.ms/new-console-template for more information
namespace SumOfNumbersRecursion
{
    class SumOfNumbers
    {
        public int sumn(int n)
        {
            return n * (n + 1) / 2;
        }
        public int sumnitteration(int n)
        {
            int total = 0;
            int i = 1;
            while(i <= n)
            {
                total += i++;
            }
            return total;
        }
        public int sumnrecursion(int n)
        {
            if (n == 0)
            {
                return 0;
            }
                return sumnrecursion(n - 1) + n;
        }
        static void Main(string[] args)
        {
            SumOfNumbers s = new SumOfNumbers();
            Console.WriteLine($"Sum: {s.sumn(10)}");
            Console.WriteLine($"Sum: {s.sumnitteration(10)}");
            Console.WriteLine($"Sum: {s.sumnrecursion(10)}");
            Console.ReadKey();
        }
    }
}