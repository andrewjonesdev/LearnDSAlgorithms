namespace StacksUsingArrays
{
    class StacksArray
    {
        int[] data;
        int top;

        public StacksArray(int n)
        {
            data = new int[n];
            top = 0;
        }

        public int length()
        {
            return top;
        }

        public bool isEmpty()
        {
            return top == 0;
        }

        public bool isFull()
        {
            return top == data.Length;
        }

        public void push(int e)
        {
            if (isFull())
            {
                Console.WriteLine("Stack is Full/Overflow");
                return;
            }
            else
            {
                data[top++] = e;
            }
        }

        public int pop()
        {
            if (isEmpty())
            {
                Console.WriteLine("Stack is Empty/Underflow");
                return -1;
            }
            else
            {
                int e = data[--top];
                return e;
            }
        }

        public int peek()
        {
            if (isEmpty())
            {
                Console.WriteLine("Stack is Empty/Underflow");
                return -1;
            }
            else
            {
                int e = data[top-1];
                return e;
            }
        }

        public void display()
        {
            for(int i = 0; i < top; i++)
            {
                Console.Write($"{data[i]} -- ");
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            StacksArray s = new StacksArray(10);
            s.push(5);
            s.push(3);
            s.display();
            Console.WriteLine($"Size: {s.length()}");
            Console.WriteLine($"Element Popped: {s.pop()}");
            Console.WriteLine($"IsEmpty: {s.isEmpty()}");
            Console.WriteLine($"IsFull: {s.isFull()}");
            s.display();
            Console.WriteLine($"Size: {s.length()}");
            Console.WriteLine($"Element Popped: {s.pop()}");
            Console.WriteLine($"IsEmpty: {s.isEmpty()}");
            Console.WriteLine($"IsFull: {s.isFull()}");
            s.push(7);
            s.push(9);
            s.display();
            Console.WriteLine($"Size: {s.length()}");
            Console.WriteLine($"Element on Top: {s.peek()}");
            s.display();
            Console.WriteLine($"Size: {s.length()}");
            for(int i = s.length() -1; i < s.data.Length; i++)
            {
                s.push(i);
            }
            s.display();
            Console.WriteLine($"Size: {s.length()}");
            Console.WriteLine($"IsEmpty: {s.isEmpty()}");
            Console.WriteLine($"IsFull: {s.isFull()}");
            Console.WriteLine($"Element on Top: {s.peek()}");
            s.display();
            Console.WriteLine($"Size: {s.length()}");
            Console.ReadKey();
        }
    }
}