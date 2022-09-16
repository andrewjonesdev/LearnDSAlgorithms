namespace QueuesUsingArrays
{
    class QueuesArray
    {
        int[] data;
        int front;
        int rear;
        int size;

        public QueuesArray(int n)
        {
            data = new int[n];
            front = 0;
            rear = 0;
            size = 0;
        }

        public int length()
        {
            return size;
        }

        public bool isEmpty()
        {
            return size == 0;
        }

        public bool isFull()
        {
            return size == data.Length;
        }

        public void enqueue(int e)
        {
            if (isFull())
            {
                Console.WriteLine("Queue is Full");
                return;
            }
            else
            {
                data[rear++] = e;
                size++;
            }
        }

        public int dequeue()
        {
            if (isEmpty())
            {
                Console.WriteLine("Queue is Empty");
                return -1;
            }
            else
            {
                int e = data[front];
                front++;
                size--;
                return e;
            }
        }

        public int first()
        {
            if (isEmpty())
            {
                Console.WriteLine("Queue is Empty/Underflow");
                return -1;
            }
            else
            {
                int e = data[front];
                return e;
            }
        }

        public void display()
        {
            for (int i = front; i < rear; i++)
            {
                Console.Write($"{data[i]} -- ");
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            QueuesArray q = new QueuesArray(10);
            q.enqueue(5);
            q.enqueue(3);
            q.display();
            Console.WriteLine($"Size: {q.length()}");
            Console.WriteLine($"Element Dequeued: {q.dequeue()}");
            Console.WriteLine($"IsEmpty: {q.isEmpty()}");
            Console.WriteLine($"IsFull: {q.isFull()}");
            q.display();
            Console.WriteLine($"Size: {q.length()}");
            Console.WriteLine($"Element Dequeued: {q.dequeue()}");
            Console.WriteLine($"IsEmpty: {q.isEmpty()}");
            Console.WriteLine($"IsFull: {q.isFull()}");
            q.enqueue(7);
            q.enqueue(9);
            q.enqueue(4);
            q.display();
            Console.WriteLine($"Size: {q.length()}");
            Console.WriteLine($"Element in Front: {q.first()}");
            q.display();
            Console.WriteLine($"Size: {q.length()}");
            //for (int i = q.length() - 1; i < q.data.Length; i++)
            //{
            //    q.enqueue(i);
            //}
            //q.display();
            //Console.WriteLine($"Size: {q.length()}");
            //Console.WriteLine($"IsEmpty: {q.isEmpty()}");
            //Console.WriteLine($"IsFull: {q.isFull()}");
            //Console.WriteLine($"Element in Front: {q.first()}");
            //q.display();
            //Console.WriteLine($"Size: {q.length()}");
            Console.ReadKey();
        }
    }
}