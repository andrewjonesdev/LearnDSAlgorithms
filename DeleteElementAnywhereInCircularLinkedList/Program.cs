namespace DeleteElementAtEndOfCircularLinkedList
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
    class CircularLinkedList
    {
        private Node? head;
        private Node? tail;
        private int size;

        public CircularLinkedList()
        {
            head = null;
            tail = null;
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
                newest.next = newest;
                head = newest;
            }
            else
            {
                tail.next = newest;
                newest.next = head;
                head = newest;
            }
            size++;
        }

        public void addAny(int e, int position)
        {
            if (position <= 0 || position >= size)
            {
                Console.WriteLine("Invalid Position");
                return;
            }
            Node newest = new Node(e);
            Node p = head;
            int i = 1;
            while (i++ < position - 1)
            {
                p = p.next;
            }
            newest.next = p.next;
            p.next = newest;
            size++;

        }

        public void addLast(int e)
        {
            Node newest = new Node(e);
            if (isEmpty())
            {
                newest.next = newest;
                head = newest;
            }
            else
            {
                newest.next = tail.next;
                tail.next = newest;
            }
            tail = newest;
            size++;
        }

        public int removeFirst()
        {
            if (isEmpty())
            {
                Console.WriteLine("Circular List is empty");
                return -1;
            }
            else
            {
                int e = head.element;
                tail.next = head.next;
                head = head.next;
                size--;
                if (isEmpty())
                {
                    head = null;
                    tail = null;
                }
                return e;
            }
        }

        public int removeAny(int position)
        {
            if (position <= 0 || position >= size)
            {
                Console.WriteLine("Invalid Position");
                return -1;
            }
            else if (isEmpty())
            {
                Console.WriteLine("List is empty");
                return -1;
            }
            else
            {
                Node p = head;
                int i = 1;
                while (i++ < position - 1)
                {
                    p = p.next;
                }
                int e = p.next.element;
                p.next = p.next.next;
                size--;
                return e;
            }
        }

        public int removeLast()
        {
            if (isEmpty())
            {
                Console.WriteLine("Circular List is empty");
                return -1;
            }
            else
            {
                Node p = head;
                int i = 1;
                while (i++ < length() - 1)
                {
                    p = p.next;
                }
                tail = p;
                p = p.next;
                tail.next = head;
                int e = p.element;
                size--;
                return e;
            }
        }

        public void display()
        {
            Node p = head;
            int i = 0;
            while (i++ < length())
            {
                Console.Write($"{p.element} --> ");
                p = p.next;
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            CircularLinkedList l = new CircularLinkedList();
            l.addLast(7);
            l.addLast(4);
            l.addLast(12);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            l.addLast(8);
            l.addLast(3);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            l.addFirst(1);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            l.addFirst(35);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            l.addAny(15, 3);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            l.addAny(58, 7);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            l.addAny(99, 82);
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
            element = l.removeAny(3);
            Console.WriteLine($"Removed Element: {element}");
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            element = l.removeAny(40);
            Console.WriteLine($"Removed Element: {element}");
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            Console.ReadKey();
        }
    }
}