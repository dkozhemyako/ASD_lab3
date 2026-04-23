using System;

class Program
{
    static void Main()
    {
        BinarySearchTree tree = new BinarySearchTree();

        // Додаємо елементи (студентів) у дерево
        tree.Insert(new Student("Ivanenko", "Oleh", 2, "ST-1005", "M", "Kyiv"));
        tree.Insert(new Student("Petrenko", "Iryna", 1, "ST-1002", "F", "Lviv"));
        tree.Insert(new Student("Shevchenko", "Andrii", 3, "ST-1010", "M", "Odesa"));
        tree.Insert(new Student("Koval", "Sofiia", 2, "ST-1001", "F", "Kharkiv"));
        tree.Insert(new Student("Bondar", "Maksym", 4, "ST-1007", "M", "Dnipro"));
        tree.Insert(new Student("Melnyk", "Olena", 1, "ST-1003", "F", "Poltava"));

        Console.WriteLine("Binary Search Tree (Breadth-First Traversal):");
        tree.PrintBreadthFirstTable();
    }
}