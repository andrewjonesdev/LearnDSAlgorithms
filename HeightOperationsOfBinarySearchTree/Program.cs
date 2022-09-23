
using QueuesUsingLinkedListForBinaryTree;

namespace HeightOperationsOfBinarySearchTree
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
        public Node insert(Node temproot, int e)
        {
            Node temp = null;
            if (temproot != null)
            {
                if (e < temproot.element)
                {
                    temproot.left = insert(temproot.left, e);
                }
                else if (e > temproot.element)
                {
                    temproot.right = insert(temproot.right, e);
                }
            }
            else
            {
                Node n = new Node(e);
                temproot = n;
            }
            return temproot;
        }

        public bool delete(int e)
        {
            Node parent = root;
            Node parentsparent = null;
            while (parent != null && parent.element != e)
            {
                parentsparent = parent;
                if (e < parent.element)
                {
                    parent = parent.left;
                }
                else
                {
                    parent = parent.right;
                }
            }
            if (parent == null)
            {
                return false;
            }
            if (parent.left != null && parent.right != null)
            {
                Node s = parent.left;
                Node parentS = parent;
                while (s.right != null)
                {
                    parentS = s;
                    s = s.right;
                }
                parent.element = s.element;
                parent = s;
                parentsparent = parentS;
            }
            Node c = null;
            if (parent.left != null)
            {
                c = parent.left;
            }
            else
            {
                c = parent.right;
            }
            if (parent == root)
            {
                root = null;
            }
            else
            {
                if (parent == parentsparent.left)
                {
                    parentsparent.left = c;
                }
                else
                {
                    parentsparent.right = c;
                }
            }
            return true;
        }

        public int count(Node temproot)
        {
            if (temproot != null)
            {
                int x = count(temproot.left);
                int y = count(temproot.right);
                return x + y + 1;
            }
            return 0;
        }
        public int height(Node temproot)
        {
            if (temproot != null)
            {
                int x = height(temproot.left);
                int y = height(temproot.right);
                if (x > y)
                {
                    return x + 1;
                }
                else
                {
                    return y + 1;
                }
            }
            return 0;
        }

        public void inorder(Node temproot)
        {
            if (temproot != null)
            {
                inorder(temproot.left);
                Console.Write($"{temproot.element} ");
                inorder(temproot.right);
            }
        }

        public void preorder(Node temproot)
        {
            if (temproot != null)
            {
                Console.Write($"{temproot.element} ");
                preorder(temproot.left);
                preorder(temproot.right);
            }
        }

        public void postorder(Node temproot)
        {
            if (temproot != null)
            {
                postorder(temproot.left);
                postorder(temproot.right);
                Console.Write($"{temproot.element} ");
            }
        }
        public void levelorder()
        {
            QueuesLinked q = new QueuesLinked();
            Node temproot = root;
            Console.Write($"{temproot.element} ");
            q.enqueue(temproot);
            while (!q.isEmpty())
            {
                temproot = (Node)q.dequeue();
                if (temproot.left != null)
                {
                    Console.Write($"{temproot.left.element} ");
                    q.enqueue(temproot.left);
                }
                if (temproot.right != null)
                {
                    Console.Write($"{temproot.right.element} ");
                    q.enqueue(temproot.right);
                }
            }
        }

        public bool search(Node temproot, int key)
        {
            if (temproot != null)
            {
                if (key == temproot.element)
                {
                    return true;
                }
                else if (key < temproot.element)
                {
                    return search(temproot.left, key);
                }
                else if (key > temproot.element)
                {
                    return search(temproot.right, key);
                }
            }
            return false;
        }

        static void Main(string[] args)
        {
            BinarySearchTree B = new BinarySearchTree();
            B.root = B.insert(B.root, 50);
            Console.WriteLine($"The number of Nodes in the Binary Search Tree is {B.count(B.root)}");
            Console.WriteLine($"The height of the Binary Search Tree is {B.height(B.root)-1}");
            B.insert(B.root, 30);
            B.insert(B.root, 80);
            Console.WriteLine($"The number of Nodes in the Binary Search Tree is {B.count(B.root)}");
            Console.WriteLine($"The height of the Binary Search Tree is {B.height(B.root)-1}");
            B.insert(B.root, 10);
            B.insert(B.root, 40);
            B.insert(B.root, 60);
            B.insert(B.root, 90);
            Console.WriteLine("Inorder Traversal ");
            B.inorder(B.root);
            Console.WriteLine();
            Console.WriteLine("Preorder Traversal ");
            B.preorder(B.root);
            Console.WriteLine();
            Console.WriteLine("Postorder Traversal ");
            B.postorder(B.root);
            Console.WriteLine();
            Console.WriteLine("Level Order Traversal ");
            B.levelorder();
            Console.WriteLine();
            int searchFor = 60;
            Console.WriteLine($"Search Result {searchFor}: {B.search(B.root, searchFor)}");
            searchFor = 20;
            Console.WriteLine($"Search Result {searchFor}: {B.search(B.root, searchFor)}");
            Console.WriteLine($"The number of Nodes in the Binary Search Tree is {B.count(B.root)}");
            Console.WriteLine($"The height of the Binary Search Tree is {B.height(B.root)-1}");
            searchFor = 50;
            Console.WriteLine($"Delete Result {searchFor}: {B.delete(searchFor)}");
            Console.WriteLine("Inorder Traversal ");
            B.inorder(B.root);
            Console.WriteLine();
            Console.WriteLine("Preorder Traversal ");
            B.preorder(B.root);
            Console.WriteLine();
            Console.WriteLine("Postorder Traversal ");
            B.postorder(B.root);
            Console.WriteLine();
            Console.WriteLine("Level Order Traversal ");
            B.levelorder();
            Console.WriteLine();
            Console.WriteLine($"The number of Nodes in the Binary Search Tree is {B.count(B.root)}");
            Console.WriteLine($"The height of the Binary Search Tree is {B.height(B.root)-1}");
            Console.ReadKey();
        }
    }
}