
namespace InsertionInBinarySearchTree
{
    public class Node
    {
        public int element;
        public Node? left;
        public Node? right;

        public Node(int element, Node? left = null, Node? right = null)
        {
            this.element = element;
            this.left = left;
            this.right = right;
        }
    }
    class BinarySearchTree
    {
        Node root;
        public BinarySearchTree()
        {
            root = null;
        }
        public void insert(Node temproot, int e)
        {
            Node temp = null;
            while (temproot != null)
            {
                temp = temproot;
                if (e == temproot.element)
                {
                    return;
                }
                else if (e < temproot.element)
                {
                    temproot = temproot.left;
                }
                else if (e > temproot.element)
                {
                    temproot = temproot.right;
                }

            }
            Node n = new Node(e);
            if (root != null)
            {
                if (e < temp.element)
                {
                    temp.left = n;
                }
                else
                {
                    temp.right = n;
                }
            }
            else
            {
                root = n;
            }
        }
        public void inorder(Node temproot)
        {
            if(temproot != null)
            {
                inorder(temproot.left);
                Console.Write($"{temproot.element} ");
                inorder(temproot.right);
            }
        }


        static void Main(string[] args)
        {
            BinarySearchTree B = new BinarySearchTree();
            B.insert(B.root, 50);
            B.insert(B.root, 30);
            B.insert(B.root, 80);
            B.insert(B.root, 10);
            B.insert(B.root, 40);
            B.insert(B.root, 60);
            B.insert(B.root, 90);
            Console.WriteLine("Inorder Traversal ");
            B.inorder(B.root);
            Console.WriteLine();
            Console.ReadKey();
        }
    }
}