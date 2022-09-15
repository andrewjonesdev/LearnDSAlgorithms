namespace DeleteElementAnywhereInDoublyLinkedList
{
    public class Node
    {
        public int element;
        public Node? next;
        public Node? previous;

        public Node(int element, Node? next = null, Node? previous = null)
        {
            this.element = element;
            this.next = next;
            this.previous = previous;
        }
    }
    class DoublyLinkedList
    {
        private Node? head;
        private Node? tail;
        private int size;

        public DoublyLinkedList()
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
                head = newest;
                tail = newest;
            }
            else
            {
                newest.next = head;
                head.previous = newest;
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
            if (size / 2 >= position)
            {
                int i = 1;
                while (i++ < position - 1)
                {
                    p = p.next;
                }
            }
            else
            {
                p = tail;
                int i = size;
                while (i-- > position - 1)
                {
                    p = p.previous;
                }

            }
            newest.next = p.next;
            p.next.previous = newest;
            p.next = newest;
            newest.previous = p;
            size++;
        }

        public void addLast(int e)
        {
            Node newest = new Node(e);

            if (isEmpty())
            {
                head = newest;
            }
            else
            {
                tail.next = newest;
                newest.previous = tail;
            }
            tail = newest;
            size++;
        }

        public int removeFirst()
        {
            if (isEmpty())
            {
                Console.WriteLine("List is empty");
                return -1;
            }
            int e = head.element;
            head = head.next;
            head.previous = null;
            size--;
            if (isEmpty())
            {
                tail = null;
            }
            return e;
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
                if (size / 2 >= position)
                {
                    int i = 1;
                    while (i++ < position - 1)
                    {
                        p = p.next;
                    }
                }
                else
                {
                    p = tail;
                    int i = size;
                    while (i-- > position - 1)
                    {
                        p = p.previous;
                    }

                }
                int e = p.next.element;
                p.next = p.next.next;
                p.next.previous = p;
                size--;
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
            int e = tail.element;
            tail = tail.previous;
            tail.next = null;
            size--;
            return e;
        }

        public void display()
        {
            Node p = head;
            while (p != null)
            {
                Console.Write($"{p.element} --> ");
                p = p.next;
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            DoublyLinkedList l = new DoublyLinkedList();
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
            l.addAny(20, 3);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            l.addAny(40, 6);
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            l.addAny(50, 60);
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
            element = l.removeAny(5);
            Console.WriteLine($"Removed Element: {element}");
            l.display();
            Console.WriteLine($"Size: {l.length()}");
            Console.ReadKey();
        }
    }
}