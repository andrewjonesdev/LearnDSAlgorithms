namespace DeleteFunctionHeaps
{

    public class Heap
    {
        int[] data;
        int maxsize;
        int currentsize;

        public Heap()
        {
            maxsize = 10;
            data = new int[maxsize];
            currentsize = 0;
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = -1;
            }
        }
        public int length()
        {
            return currentsize;
        }

        public bool isEmpty()
        {
            return currentsize == 0;
        }

        public void insert(int e)
        {
            if (currentsize == maxsize)
            {
                Console.WriteLine("No Space in Heap");
                return;
            }
            int hi = ++currentsize;
            while (hi > 1 && e > data[hi / 2])
            {
                data[hi] = data[hi / 2];
                hi = hi / 2;
            }
            data[hi] = e;
        }

        public int deletemax()
        {
            if (currentsize == maxsize)
            {
                Console.WriteLine("No Space in Heap");
                return -1;
            }
            int e = data[1];
            data[1] = data[currentsize];
            data[currentsize--] = -1;
            int i = 1;
            int j = i * 2;
            while(j <= currentsize)
            {
                if (data[j] < data[j + 1])
                {
                    j++;
                }
                if (data[i] < data[j])
                {
                    int temp = data[i];
                    data[i] = data[j];
                    data[j] = temp;
                    i = j;
                    j = i * 2;
                }
                else
                {
                    break;
                }
            }
            return e;
        }

        public int max()
        {
            if (isEmpty())
            {
                Console.WriteLine("Heap is Empty");
                return -1;
            }
            return data[1];
        }

        public void display()
        {
            for (int i = 0; i < data.Length; i++)
            {
                Console.Write($"{data[i]} ");
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Heap h = new Heap();
            h.insert(25);
            h.insert(14);
            h.insert(2);
            h.insert(20);
            h.insert(10);
            h.display();
            h.insert(40);
            h.display();
            int element = h.deletemax();
            Console.WriteLine($"Element Deleted: {element}");
            h.display();
            Console.ReadKey();
        }

    }
}