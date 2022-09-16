namespace DeleteElementAnywhereInLinkedList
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
    class DeQueueLinked
    {
        private Node? front;
        private Node? rear;
        private int size;

        public DeQueueLinked()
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

        public void addFirst(int e)
        {
            Node newest = new Node(e);
            if (isEmpty())
            {
                front = newest;
                rear = newest;
            }
            else
            {
                newest.next = front;
                front = newest;
            }
            size++;
        }

        public void addLast(int e)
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

        public int removeFirst()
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

        public int removeLast()
        {
            if (isEmpty())
            {
                Console.WriteLine("List is empty");
                return -1;
            }
            else
            {
                Node p = front;
                int i = 1;
                while (i++ < length() - 1)
                {
                    p = p.next;
                }
                rear = p;
                p = p.next;
                int e = p.element;
                rear.next = null;
                size--;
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
        public int last()
        {
            if (isEmpty())
            {
                Console.WriteLine("List is empty");
                return -1;
            }
            else
            {
                return rear.element;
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
            DeQueueLinked l = new DeQueueLinked();
            l.addLast(7);
            l.addLast(4);
            l.addLast(12);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            l.addLast(8);
            l.addLast(3);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            l.addFirst(15);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            l.addFirst(25);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            int element = l.removeFirst();
            Console.WriteLine($"Removed Element: {element}");
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            element = l.removeLast();
            Console.WriteLine($"Removed Element: {element}");
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            element = l.first();
            Console.WriteLine($"First Element: {element}");
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            element = l.last();
            Console.WriteLine($"Last Element: {element}");
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            Console.ReadKey();
        }
    }
}