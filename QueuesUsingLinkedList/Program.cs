namespace QueuesUsingLinkedList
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
    class QueuesLinked
    {
        private Node? front;
        private Node? rear;
        private int size;

        public QueuesLinked()
        {
            front = null;
            rear = null;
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

        public void enqueue(int e)
        {
            Node newest = new Node(e);

            if (isEmpty())
            {
                front = newest;
            }
            else
            {
                rear.next = newest;
            }
            rear = newest;
            size++;
        }

        public int dequeue()
        {
            if (isEmpty())
            {
                Console.WriteLine("List is empty");
                return -1;
            }
            else
            {
                int e = front.element;
                front = front.next;
                size--;
                if (isEmpty())
                {
                    rear = null;
                }
                return e;
            }
        }

        public int first()
        {
            if (isEmpty())
            {
                Console.WriteLine("List is empty");
                return -1;
            }
            else
            {
                return front.element;
            }
        }

        public void display()
        {
            Node p = front;
            while (p != null)
            {
                Console.Write($"{p.element} --> ");
                p = p.next;
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            QueuesLinked q = new QueuesLinked();
            q.enqueue(5);
            q.enqueue(3);
            q.display();
            Console.WriteLine($"Size: {q.length()}");
            Console.WriteLine($"Element Dequeued: {q.dequeue()}");
            Console.WriteLine($"IsEmpty: {q.isEmpty()}");
            q.display();
            Console.WriteLine($"Size: {q.length()}");
            Console.WriteLine($"Element Dequeued: {q.dequeue()}");
            Console.WriteLine($"IsEmpty: {q.isEmpty()}");
            q.enqueue(7);
            q.enqueue(9);
            q.enqueue(4);
            q.display();
            Console.WriteLine($"Size: {q.length()}");
            Console.WriteLine($"Element in Front: {q.first()}");
            q.display();
            Console.WriteLine($"Size: {q.length()}");
            Console.ReadKey();
        }
    }
}