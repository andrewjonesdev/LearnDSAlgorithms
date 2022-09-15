namespace SearchElementInLinkedList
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
    class LinkedList
    {
        private Node? head;
        private Node? tail;
        private int size;

        public LinkedList()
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
                head = newest;
            }
            else
            {
                tail.next = newest;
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
            else
            {
                int e = head.element;
                head = head.next;
                size--;
                if (isEmpty())
                {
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
                Console.WriteLine("List is empty");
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
                int e = p.element;
                tail.next = null;
                size--;
                return e;
            }
        }
        
        public int search(int key)
        {
            if(isEmpty())
            {
                Console.WriteLine("List is empty");
                return -1;
            }
            else
            {
                Node p = head;
                int index = 0;
                while (p != null)
                {
                    if (p.element == key)
                    {
                        return index;
                    }
                    p= p.next;
                    index++;
                }
                return -1;
            }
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
            LinkedList l = new LinkedList();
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
            l.addAny(40, 5);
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
            int searching = 5;
            element = l.search(searching);
            Console.WriteLine($"Found Element {searching} at index {element}");
            searching = 40;
            element = l.search(searching);
            Console.WriteLine($"Found Element {searching} at index {element}");
            Console.ReadKey();
        }
    }
}