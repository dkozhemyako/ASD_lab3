public class TreeNode
{
    private readonly Student value;

    public Student Value { get { return value; } }

    public TreeNode Left { get; set; }
    public TreeNode Right { get; set; }

    public TreeNode(Student student)
    {
        value = student;
        Left = null;
        Right = null;
    }
}