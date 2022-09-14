// See https://aka.ms/new-console-template for more information
namespace TailAndHeadRecursion
{
    class Recursion
    {
        public void calculate(int n)
        {
            if(n>0)
            {
                calculate(n - 1);
                int k = n * n;
                Console.WriteLine(k);
            }
        }
        
        static void Main(string[] args)
        {
            Recursion r = new Recursion();
            r.calculate(4);
            Console.ReadKey();
        }
    }
}
