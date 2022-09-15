namespace InsertElementAtBeginningOfDoublyLinkedList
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
            Console.ReadKey();
        }
    }
}