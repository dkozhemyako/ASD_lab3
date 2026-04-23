using System;

public class BinarySearchTree
{
    private TreeNode root;

    public BinarySearchTree()
    {
        root = null;
    }

    public bool IsEmpty()
    {
        return root == null;
    }

    public bool Insert(Student student)
    {
        if (student == null) throw new ArgumentException("student is null");

        if (root == null)
        {
            root = new TreeNode(student);
            return true;
        }

        string newKey = student.GetKey();

        TreeNode currentNode = root;

        while (true)
        {
            string currentKey = currentNode.Value.GetKey();
            int comparison = string.Compare(newKey, currentKey, StringComparison.Ordinal);

            if (comparison == 0)
            {
                return false;
            }
            else if (comparison < 0)
            {
              
                if (currentNode.Left == null)
                {
                    currentNode.Left = new TreeNode(student);
                    return true;
                }

                currentNode = currentNode.Left;
            }
            else
            {
              
                if (currentNode.Right == null)
                {
                    currentNode.Right = new TreeNode(student);
                    return true;
                }

                currentNode = currentNode.Right;
            }
        }
    }

    public void PrintBreadthFirstTable()
    {
        if (root == null)
        {
            Console.WriteLine("Tree is empty.");
            return;
        }

        PrintTableHeader();

        SimpleQueue queue = new SimpleQueue();
        queue.Enqueue(root);

        while (!queue.IsEmpty())
        {
            TreeNode node = queue.Dequeue();

            PrintStudentRow(node.Value);

            if (node.Left != null) queue.Enqueue(node.Left);
            if (node.Right != null) queue.Enqueue(node.Right);
        }
    }

    private void PrintTableHeader()
    {
        Console.WriteLine("-----------------------------------------------------------------------------------------------");
        Console.WriteLine("| Last name        | First name       | Course | Student card     | Gender | Residence        |");
        Console.WriteLine("-----------------------------------------------------------------------------------------------");
    }

    private void PrintStudentRow(Student student)
    {

        Console.WriteLine(
            "| " + PadRight(student.LastName, 15) +
            " | " + PadRight(student.FirstName, 15) +
            " | " + PadLeft(student.Course.ToString(), 6) +
            " | " + PadRight(student.StudentCardNumber, 15) +
            " | " + PadRight(student.Gender, 6) +
            " | " + PadRight(student.Residence, 16) +
            " |"
        );
    }

    private string PadRight(string text, int width)
    {
        if (text == null) text = "";
        if (text.Length >= width) return text.Substring(0, width);
        return text + new string(' ', width - text.Length);
    }

    private string PadLeft(string text, int width)
    {
        if (text == null) text = "";
        if (text.Length >= width) return text.Substring(0, width);
        return new string(' ', width - text.Length) + text;
    }

    private class SimpleQueue
    {
        private QueueNode head;
        private QueueNode tail;

        public SimpleQueue()
        {
            head = null;
            tail = null;
        }

        public bool IsEmpty()
        {
            return head == null;
        }

        public void Enqueue(TreeNode value)
        {
            QueueNode newNode = new QueueNode(value);

            if (tail == null)
            {
                head = newNode;
                tail = newNode;
                return;
            }

            tail.Next = newNode;
            tail = newNode;
        }

        public TreeNode Dequeue()
        {
            if (head == null) throw new InvalidOperationException("Queue is empty");

            TreeNode value = head.Value;
            head = head.Next;

            if (head == null)
            {
                tail = null;
            }

            return value;
        }

        private class QueueNode
        {
            public TreeNode Value;
            public QueueNode Next;

            public QueueNode(TreeNode value)
            {
                Value = value;
                Next = null;
            }
        }
    }
}