namespace StacksUsingLinkedList
{
    public class Node
    {
        public int element;
        public Node? next;

        public Node(int element, Node? next = null)
        {
            this.element = element;
            this.next = next;
        }
    }
    class StacksLinked
    {
        private Node? top;
        private int size;

        public StacksLinked()
        {
            top = null;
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

        public void push(int e)
        {
            Node newest = new Node(e);
            if (isEmpty())
            {
                top = newest;
            }
            else
            {
                newest.next = top;
                top = newest;
            }
            size++;
        }

        public int pop()
        {
            if (isEmpty())
            {
                Console.WriteLine("Stack is empty");
                return -1;
            }
            else
            {
                int e = top.element;
                top = top.next;
                size--;
                return e;
            }
        }

        public int peek()
        {
            if (isEmpty())
            {
                Console.WriteLine("Stack is empty");
                return -1;
            }
            else
            {
                return top.element;
            }
        }

        public void display()
        {
            Node p = top;
            while (p != null)
            {
                Console.Write($"{p.element} --> ");
                p = p.next;
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            StacksLinked s = new StacksLinked();
            s.push(5);
            s.push(3);
            s.display();
            Console.WriteLine($"Size: {s.length()}");
            Console.WriteLine($"Element Popped: {s.pop()}");
            Console.WriteLine($"IsEmpty: {s.isEmpty()}");
            s.display();
            Console.WriteLine($"Size: {s.length()}");
            Console.WriteLine($"Element Popped: {s.pop()}");
            Console.WriteLine($"IsEmpty: {s.isEmpty()}");
            s.push(7);
            s.push(9);
            s.display();
            Console.WriteLine($"Size: {s.length()}");
            Console.WriteLine($"Element on Top: {s.peek()}");
            s.display();
            Console.WriteLine($"Size: {s.length()}");
            Console.WriteLine($"IsEmpty: {s.isEmpty()}");
            Console.ReadKey();
        }
    }
}