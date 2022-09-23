namespace QueuesUsingLinkedListForBinaryTree
{
    public class QNode
    {
        public Object? element;
        public QNode? next;

        public QNode(Object? element, QNode? next = null)
        {
            this.element = element;
            this.next = next;
        }
    }
    public class QueuesLinked
    {
        private QNode? front;
        private QNode? rear;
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

        public void enqueue(Object e)
        {
            QNode newest = new QNode(e);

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

        public Object dequeue()
        {
            if (isEmpty())
            {
                Console.WriteLine("List is empty");
                return -1;
            }
            else
            {
                Object e = front.element;
                front = front.next;
                size--;
                if (isEmpty())
                {
                    rear = null;
                }
                return e;
            }
        }

        public Object first()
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
            QNode p = front;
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