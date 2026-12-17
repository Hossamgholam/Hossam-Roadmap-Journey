using System;
using System.Collections.Generic;
using System.Data;

namespace TreeDS
{
    #region Lesson - Tree Data Structure

    /*
     * ==================== What is it? ====================
     *
     * Tree:
     * A non-linear hierarchical data structure made of nodes.
     *
     * General Tree:
     * A tree where each node can have any number of children.
     *
     * Node:
     * Contains data and references to its children.
     *
     * Root:
     * The first/top node of the tree.
     *
     * Parent:
     * A node that has one or more children.
     *
     * Child:
     * A node directly connected below a parent.
     *
     * Siblings:
     * Nodes that have the same parent.
     *
     * Ancestor:
     * A node on the path from the root to another node.
     *
     * Descendant:
     * A node below another node in the hierarchy.
     *
     * Leaf:
     * A node that has no children.
     *
     * Internal Node:
     * A node that has at least one child.
     *
     * Edge:
     * The connection between a parent and a child.
     *
     *
     * ==================== Why use it? ====================
     *
     * Trees represent hierarchical relationships.
     *
     * Examples:
     *
     * - File systems
     * - Company organizational structures
     * - Family trees
     * - XML / HTML documents
     * - Abstract Syntax Trees (ASTs)
     *
     *
     * ==================== Important Characteristics ====================
     *
     * - A tree starts from a root.
     * - Each child belongs to a parent in the hierarchy.
     * - A node can have multiple children in a general tree.
     * - A leaf has no children.
     * - A subtree is a node together with its descendants.
     * - A tree can be traversed recursively.
     *
     *
     * ==================== Think ====================
     *
     * Hierarchy
     *     ↓
     * Root
     *     ↓
     * Parent → Children
     *     ↓
     * Subtrees
     *     ↓
     * Leaves
     *
     *
     * Tree
     *     ↓
     * Node
     *     ↓
     * Data + Children
     *     ↓
     * Recursion
     *     ↓
     * Visit every node
     */

    #region Coding

    //// ============================================================
    //// 1. Node<T>
    //// ============================================================

    //public class Node<T>
    //{
    //    public T Data { get; set; }

    //    public List<Node<T>> Childern { get; set; }

    //    public Node(T value)
    //    {
    //        Data = value;
    //        Childern = new List<Node<T>>();
    //    }

    //    public void AddChildern(Node<T> childern)
    //    {
    //        Childern.Add(childern);
    //    }

    //    public Node<T> Find(T Value)
    //    {
    //        // Check the current node.
    //        if (EqualityComparer<T>.Default.Equals(Value, Data))
    //        {
    //            return this;
    //        }

    //        // Search through the children and their subtrees.
    //        foreach (var child in Childern)
    //        {
    //            var found = child.Find(Value);

    //            if (found != null)
    //            {
    //                return found;
    //            }
    //        }

    //        // The value does not exist in this subtree.
    //        return null;
    //    }
    //}


    //// ============================================================
    //// 2. Tree<T>
    //// ============================================================

    //public class Tree<T>
    //{
    //    public Node<T> Root { get; private set; }

    //    public Tree(T rootData)
    //    {
    //        Root = new Node<T>(rootData);
    //    }

    //    public Node<T> Find(T Value)
    //    {
    //        return Root.Find(Value);
    //    }

    //    public void PrintTree(string indent = "")
    //    {
    //        PrintTree(Root, indent);
    //    }

    //    public static void PrintTree<TNode>(
    //        Node<TNode> root,
    //        string indent = "")
    //    {
    //        if (root == null)
    //        {
    //            return;
    //        }

    //        Console.WriteLine(indent + root.Data);

    //        foreach (var node in root.Childern)
    //        {
    //            PrintTree(node, indent + "  ");
    //        }
    //    }
    //}


    //// ============================================================
    //// 3. Person Class
    //// ============================================================

    //public class Person
    //{
    //    public string Name { get; set; }

    //    public Person(string name)
    //    {
    //        Name = name;
    //    }
    //}


    //// ============================================================
    //// 4. Print a Tree of Person Objects
    //// ============================================================

    //public static class PersonTreePrinter
    //{
    //    public static void PrintTree(
    //        Node<Person> root,
    //        string indent = "")
    //    {
    //        if (root == null)
    //        {
    //            return;
    //        }

    //        Console.WriteLine(indent + root.Data.Name);

    //        foreach (var node in root.Childern)
    //        {
    //            PrintTree(node, indent + "  ");
    //        }
    //    }
    //}


    // ====================================================;.========
    // 5. Usage Examples
    // ============================================================

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        #region Company Tree Using Tree<T>

    //        //Tree<string> companyName = new Tree<string>("CEO");

    //        //Node<string> finance = new Node<string>("CFO");
    //        //Node<string> programmer = new Node<string>("CTO");
    //        //Node<string> marketing = new Node<string>("CMO");

    //        //companyName.Root.AddChildern(finance);
    //        //companyName.Root.AddChildern(programmer);
    //        //companyName.Root.AddChildern(marketing);

    //        //finance.AddChildern(new Node<string>("Accounting"));

    //        //programmer.AddChildern(new Node<string>("Programmer"));
    //        //programmer.AddChildern(new Node<string>("UI/UX Designer"));

    //        //marketing.AddChildern(new Node<string>("Social Media Manager"));

    //        //companyName.PrintTree();

    //        //Console.WriteLine("--------------------------------");

    //        //if (companyName.Find("Accounting") != null)
    //        //{
    //        //    Console.WriteLine("Found");
    //        //}
    //        //else
    //        //{
    //        //    Console.WriteLine("Not found");
    //        //}

    //        //if (companyName.Find("CEO") != null)
    //        //{
    //        //    Console.WriteLine("Found");
    //        //}
    //        //else
    //        //{
    //        //    Console.WriteLine("Not found");
    //        //}

    //        #endregion


    //        #region Company Tree Without Tree<T>

    //        //Node<string> company = new Node<string>("CEO");

    //        //Node<string> cfo = new Node<string>("CFO");
    //        //Node<string> cto = new Node<string>("CTO");
    //        //Node<string> cmo = new Node<string>("CMO");

    //        //Node<string> accounting = new Node<string>("Accounting");
    //        //Node<string> programmerNode = new Node<string>("Programmer");
    //        //Node<string> uiUxDesigner = new Node<string>("UI/UX Designer");
    //        //Node<string> socialMediaManager =
    //        //    new Node<string>("Social Media Manager");

    //        //company.AddChildern(cfo);
    //        //company.AddChildern(cto);
    //        //company.AddChildern(cmo);

    //        //cfo.AddChildern(accounting);

    //        //cto.AddChildern(programmerNode);
    //        //cto.AddChildern(uiUxDesigner);

    //        //cmo.AddChildern(socialMediaManager);

    //        //Tree<string>.PrintTree(company);

    //        #endregion


    //        #region Family Tree Using Person

    //        Node<Person> father =new Node<Person>(new Person("El_Sayad"));

    //        Node<Person> son1 =new Node<Person>(new Person("Sami"));

    //        Node<Person> daughter = new Node<Person>(new Person("Sanaa"));

    //        Node<Person> son2 =new Node<Person>(new Person("Hossam"));

    //        Node<Person> daughterOfSon1 = new Node<Person>(new Person("Sama"));

    //        Node<Person> sonOfSon1 =new Node<Person>(new Person("Saif"));

    //        Node<Person> anotherSonOfSon1 = new Node<Person>(new Person("Sufyan"));

    //        Node<Person> daughterOfDaughter =new Node<Person>(new Person("Aliya"));

    //        Node<Person> son1OfDaughter =new Node<Person>(new Person("Mohamed"));

    //        Node<Person> son2OfDaughter = new Node<Person>(new Person("Abu Bakr"));

    //        father.AddChildern(son1);
    //        father.AddChildern(daughter);
    //        father.AddChildern(son2);

    //        son1.AddChildern(daughterOfSon1);
    //        son1.AddChildern(sonOfSon1);
    //        son1.AddChildern(anotherSonOfSon1);

    //        daughter.AddChildern(daughterOfDaughter);
    //        daughter.AddChildern(son1OfDaughter);
    //        daughter.AddChildern(son2OfDaughter);

    //        PersonTreePrinter.PrintTree(father);

    //        #endregion




    //        #region Practice

    //        /*
    //         * ==================== Tree Practice ====================
    //         *
    //         * 5 real-life scenarios.
    //         *
    //         * Solve them using what you have learned so far.
    //         *
    //         * Decide how to represent the data and how to organize
    //         * the nodes. No implementation steps are provided.
    //         */


    //        // ============================================================
    //        // Q1 - Company Organizational Structure
    //        // ============================================================

    //        /*
    //         * A company has this structure:
    //         *
    //         * CEO
    //         * ├── HR Manager
    //         * │   ├── Recruiter
    //         * │   └── Training Specialist
    //         * ├── IT Manager
    //         * │   ├── Developer
    //         * │   └── Network Engineer
    //         * └── Sales Manager
    //         *     └── Sales Representative
    //         *
    //         * Requirements:
    //         *
    //         * - Represent the company hierarchy.
    //         * - Print the hierarchy in an indented format.
    //         * - Search for "Network Engineer".
    //         * - Search for a job title that does not exist.
    //         *
    //         * The output should make the parent-child relationships clear.
    //         */
    //        Tree<string> Company = new Tree<string>("CEO");

    //        Node<string> HRManager = new Node<string>("IT Manager");
    //        Node<string> ITManager = new Node<string>("HR Manager");
    //        Node<string> SalesManger = new Node<string>("Sales Manager");

    //        Node<string> Recruiter = new Node<string>("Recruiter");
    //        Node<string> TrainingSpecialist = new Node<string>("Training Specialist");

    //        Node<string> Developer = new Node<string>("Developer");
    //        Node<string> NetworkEngineer = new Node<string>("Network Engineer");

    //        Node<string> SalesRepresentative = new Node<string>("Sales Representative");



    //        Company.Root.AddChildern(HRManager);
    //        Company.Root.AddChildern(ITManager);
    //        Company.Root.AddChildern(SalesManger);

    //        HRManager.AddChildern(Recruiter);



    //        // ============================================================
    //        // Q2 - File System
    //        // ============================================================

    //        /*
    //         * You are representing a simple file system.
    //         *
    //         * The root folder is "C:".
    //         *
    //         * Its folders include:
    //         *
    //         * C:
    //         * ├── Projects
    //         * │   ├── DVLD
    //         * │   └── TreeDS
    //         * ├── Documents
    //         * │   └── CV
    //         * └── Pictures
    //         *
    //         * Requirements:
    //         *
    //         * - Represent the folder hierarchy.
    //         * - Print every folder in the hierarchy.
    //         * - Search for the "DVLD" folder.
    //         * - Search for a folder that does not exist.
    //         *
    //         * For this exercise, folders are the only items you need
    //         * to represent. You do not need to access the real disk.
    //         */


    //        // ============================================================
    //        // Q3 - University Department
    //        // ============================================================

    //        /*
    //         * A university has departments, and each department has
    //         * courses.
    //         *
    //         * The hierarchy is:
    //         *
    //         * University
    //         * ├── Computer Science
    //         * │   ├── Data Structures
    //         * │   └── Database
    //         * └── Information Systems
    //         *     ├── Systems Analysis
    //         *     └── Networking
    //         *
    //         * Requirements:
    //         *
    //         * - Represent this hierarchy.
    //         * - Print the complete hierarchy.
    //         * - Search for "Database".
    //         * - If found, display the matching node's data.
    //         *
    //         * Consider what the search operation should return when
    //         * a matching node exists and when it does not.
    //         */


    //        // ============================================================
    //        // Q4 - Family Tree
    //        // ============================================================

    //        /*
    //         * A family has the following relationships:
    //         *
    //         * Grandfather: Salim
    //         * Children: Faraj, ElSayad, Zinat
    //         *
    //         * Faraj has children: Dalia, Noura.
    //         *
    //         * ElSayad has children: Sami, Sanaa, Hossam.
    //         *
    //         * Zinat has children: Hany, Fawzia.
    //         *
    //         * Requirements:
    //         *
    //         * - Represent the family hierarchy.
    //         * - Print the family tree.
    //         * - Search for "Hossam".
    //         * - Search for "Dalia".
    //         * - Search for a person who is not in the tree.
    //         *
    //         * Use the Person class or another representation you
    //         * consider appropriate based on the requirements.
    //         */


    //        // ============================================================
    //        // Q5 - Product Categories
    //        // ============================================================

    //        /*
    //         * An online store organizes products into categories:
    //         *
    //         * Store
    //         * ├── Electronics
    //         * │   ├── Computers
    //         * │   │   ├── Laptop
    //         * │   │   └── Desktop
    //         * │   └── Phones
    //         * └── Clothing
    //         *     ├── Shirts
    //         *     └── Shoes
    //         *
    //         * Requirements:
    //         *
    //         * - Represent the category hierarchy.
    //         * - Print the complete hierarchy.
    //         * - Search for "Laptop".
    //         * - Search for "Clothing".
    //         * - Search for a category or product that does not exist.
    //         *
    //         * The hierarchy must support categories with different
    //         * numbers of children.
    //         */


    //        #endregion


    //        #region Mistakes

    //        /*
    //         * ==================== 1. Naming and Spelling ====================
    //         *
    //         * Your original names:
    //         *
    //         * Childern  → Children
    //         * AddChildern → AddChildren
    //         * printTree → PrintTree
    //         *
    //         * C# naming convention:
    //         *
    //         * - Classes and methods: PascalCase
    //         * - Properties: PascalCase
    //         * - Local variables: camelCase
    //         *
    //         * These spelling mistakes do not usually prevent the code
    //         * from compiling, but correct naming improves readability.
    //         *
    //         *
    //         * ==================== 2. Search Values Must Match ====================
    //         *
    //         * Your code searched for:
    //         *
    //         *     CompanyName.Find("accunting")
    //         *
    //         * But the stored node was:
    //         *
    //         *     "accounting"
    //         *
    //         * The search returns null because the strings differ.
    //         * A spelling mismatch can look like a search algorithm bug.
    //         *
    //         *
    //         * ==================== 3. Generic Equality ====================
    //         *
    //         * EqualityComparer<T>.Default.Equals(Value, Data)
    //         *
    //         * This allows the search to compare values of generic type T.
    //         *
    //         * For strings, it compares string values.
    //         *
    //         * For custom classes, the default behavior normally compares
    //         * object references unless the class implements suitable
    //         * equality behavior.
    //         *
    //         * Your Person class does not currently define value equality.
    //         * Therefore, searching a tree of Person nodes by passing a
    //         * newly created Person with the same name will not necessarily
    //         * find the stored person.
    //         *
    //         * Your current example avoids this because it searches
    //         * strings in the company tree.
    //         *
    //         *
    //         * ==================== 4. Null Handling ====================
    //         *
    //         * Find returns null when the value is not found.
    //         *
    //         * Before accessing a returned node's Data, check whether
    //         * the returned node is null.
    //         *
    //         * The tree's print method should also handle a null root
    //         * if it may be called with one.
    //         *
    //         *
    //         * ==================== 5. Recursive Traversal ====================
    //         *
    //         * Your Find method:
    //         *
    //         * 1. Checks the current node.
    //         * 2. Searches each child recursively.
    //         * 3. Returns the first matching node.
    //         * 4. Returns null if no match exists in that subtree.
    //         *
    //         * Your PrintTree method follows a similar recursive pattern:
    //         *
    //         * 1. Prints the current node.
    //         * 2. Visits each child.
    //         * 3. Increases the indentation at each level.
    //         *
    //         *
    //         * ==================== 6. Tree<T> vs Node<T> ====================
    //         *
    //         * Tree<T> owns the root and provides operations starting
    //         * from that root.
    //         *
    //         * Node<T> represents one node and its child nodes.
    //         *
    //         * Your two company examples demonstrate both approaches:
    //         *
    //         * - Using Tree<T> as the entry point.
    //         * - Building a hierarchy directly from Node<T>.
    //         *
    //         * Both can represent the hierarchy, but Tree<T> provides
    //         * a convenient place for operations on the complete tree.
    //         *
    //         *
    //         * ==================== 7. Important Design Limitation ====================
    //         *
    //         * Childern is publicly settable:
    //         *
    //         *     public List<Node<T>> Childern { get; set; }
    //         *
    //         * This allows outside code to replace the child list.
    //         * It also allows the same node to be attached to multiple
    //         * parents or a node to be added as its own descendant.
    //         *
    //         * Those cases can violate the intended tree structure or
    //         * create infinite recursion during printing and searching.
    //         *
    //         * For this beginner implementation, be careful when adding
    //         * nodes. Later, you can improve the design by controlling
    //         * how child nodes are added.
    //         *
    //         *
    //         * ==================== 8. Complexity ====================
    //         *
    //         * Finding a value may require visiting every node.
    //         *
    //         * If there are N nodes:
    //         *
    //         * - Search: O(N) in the worst case.
    //         * - Printing: O(N), because every node is printed once.
    //         *
    //         * The current Find method returns the first matching node.
    //         * If duplicate values exist, later matches are not returned.
    //         *
    //         *
    //         * ==================== 9. Unused Usings ====================
    //         *
    //         * Your original code imported several namespaces that were
    //         * not needed by the shown implementation:
    //         *
    //         * - System.ComponentModel.Design
    //         * - System.Runtime.InteropServices
    //         * - System.Text
    //         * - System.Threading.Tasks
    //         *
    //         * Keep only the namespaces required by the code.
    //         */

    //        #endregion

    //    }
    //}

    #endregion



    #endregion

    #region Lesson - Binary Tree

    ///*
    // * ==================== What is it? ====================
    // *
    // * Binary Tree:
    // * A non-linear hierarchical data structure where each
    // * node has at most two children.
    // *
    // * Each node can have:
    // * - No children
    // * - One child
    // * - Two children
    // *
    // * The two children are commonly called:
    // * - Left Child
    // * - Right Child
    // *
    // * Root:
    // * The first node in the tree.
    // *
    // * Leaf:
    // * A node that has no children.
    // *
    // * Internal Node:
    // * A node that has at least one child.
    // *
    // * Subtree:
    // * A node and all its descendants.
    // *
    // * Height:
    // * The number of edges on the longest path from a node
    // * to a leaf. (Conventions may differ for empty trees.)
    // *
    // *
    // * ==================== Why use it? ====================
    // *
    // * - Decision Trees
    // * - Expression Trees
    // * - Balanced Trees (AVL, Red-Black)
    // * - Routing Algorithms
    // * - Graphical Rendering (BSP)
    // * - Binary Search Trees (BST)
    // *
    // *
    // * ==================== Types of Binary Trees ====================
    // *
    // * 1. Full Binary Tree:
    // *    Every node has either 0 or 2 children.
    // *
    // * 2. Complete Binary Tree:
    // *    All levels are completely filled except possibly
    // *    the last level, which is filled from left to right.
    // *
    // * 3. Perfect Binary Tree:
    // *    Every internal node has 2 children, and all leaves
    // *    are at the same depth.
    // *
    // * 4. Balanced Binary Tree:
    // *    The heights of the left and right subtrees remain
    // *    close to each other.
    // *
    // *    In the common AVL definition, their difference
    // *    is at most 1 at every node.
    // *
    // * 5. Degenerate Binary Tree:
    // *    Every internal node has only one child.
    // *
    // *
    // * ==================== Important Operations ====================
    // *
    // * - Insert
    // * - Search
    // * - Print
    // * - PreOrder Traversal
    // * - InOrder Traversal
    // * - PostOrder Traversal
    // *
    // *
    // * ==================== Tree Traversal ====================
    // *
    // * Traversal means visiting all nodes in a specific order.
    // *
    // * 1. PreOrder:
    // *    Root → Left → Right
    // *
    // *    Useful for:
    // *    - Creating a copy of a tree
    // *    - Expression tree processing
    // *
    // * 2. InOrder:
    // *    Left → Root → Right
    // *
    // *    Useful for:
    // *    - Getting sorted values from a Binary Search Tree
    // *
    // * 3. PostOrder:
    // *    Left → Right → Root
    // *
    // *    Useful for:
    // *    - Deleting a tree
    // *    - Processing children before their parent
    // *
    // *
    // * ==================== Think ====================
    // *
    // * Binary Tree
    // *      |
    // *      └── Node
    // *           |
    // *           ├── Value
    // *           ├── Left
    // *           └── Right
    // *
    // * Traversal:
    // *
    // * PreOrder  = Root → Left → Right
    // * InOrder   = Left → Root → Right
    // * PostOrder = Left → Right → Root
    // *
    // */

    //#region Coding

    //// ============================================================
    //// 1. Node<T>
    //// ============================================================

    //public class Node<T>
    //{
    //    public T Value { get; set; }

    //    public Node<T> Right { get; set; }

    //    public Node<T> Left { get; set; }

    //    public Node(T value)
    //    {
    //        Value = value;
    //        Right = null;
    //        Left = null;
    //    }
    //}


    //// ============================================================
    //// 2. BinaryTree<T>
    //// ============================================================

    //public class BinaryTree<T>
    //{
    //    public Node<T> Root { get; set; }

    //    public BinaryTree()
    //    {
    //        Root = null;
    //    }


    //    // --------------------------------------------------------
    //    // Insert - Level Order Insertion
    //    // --------------------------------------------------------

    //    public void Insert(T Value)
    //    {
    //        Node<T> newNode = new Node<T>(Value);

    //        if (Root == null)
    //        {
    //            Root = newNode;
    //            return;
    //        }

    //        Queue<Node<T>> queue = new Queue<Node<T>>();

    //        queue.Enqueue(Root);

    //        while (queue.Count > 0)
    //        {
    //            var current = queue.Dequeue();

    //            if (current.Left == null)
    //            {
    //                current.Left = newNode;
    //                break;
    //            }
    //            else
    //            {
    //                queue.Enqueue(current.Left);
    //            }

    //            if (current.Right == null)
    //            {
    //                current.Right = newNode;
    //                break;
    //            }
    //            else
    //            {
    //                queue.Enqueue(current.Right);
    //            }
    //        }
    //    }


    //    // --------------------------------------------------------
    //    // Print Tree
    //    // --------------------------------------------------------

    //    public void Print()
    //    {
    //        PrintNode(Root, 0);
    //    }

    //    private void PrintNode(Node<T> Root, int space)
    //    {
    //        int count = 10;

    //        if (Root == null)
    //        {
    //            return;
    //        }

    //        space += count;

    //        PrintNode(Root.Right, space);

    //        Console.WriteLine();

    //        for (int i = 0; i < space; i++)
    //        {
    //            Console.Write(" ");
    //        }

    //        Console.WriteLine(Root.Value);

    //        PrintNode(Root.Left, space);
    //    }


    //    // --------------------------------------------------------
    //    // PreOrder Traversal
    //    // Root → Left → Right
    //    // --------------------------------------------------------

    //    private void PreOrderTraversal(Node<T> node)
    //    {
    //        if (node != null)
    //        {
    //            Console.Write(node.Value + " ");

    //            PreOrderTraversal(node.Left);

    //            PreOrderTraversal(node.Right);
    //        }
    //    }

    //    public void PreOrder()
    //    {
    //        PreOrderTraversal(Root);
    //        Console.WriteLine();
    //    }


    //    // --------------------------------------------------------
    //    // PostOrder Traversal
    //    // Left → Right → Root
    //    // --------------------------------------------------------

    //    private void PostOrderTraversal(Node<T> node)
    //    {
    //        if (node != null)
    //        {
    //            PostOrderTraversal(node.Left);

    //            PostOrderTraversal(node.Right);

    //            Console.Write(node.Value + " ");
    //        }
    //    }

    //    public void PostOrder()
    //    {
    //        PostOrderTraversal(Root);
    //        Console.WriteLine();
    //    }


    //    // --------------------------------------------------------
    //    // InOrder Traversal
    //    // Left → Root → Right
    //    // --------------------------------------------------------

    //    private void InOrderTraversal(Node<T> node)
    //    {
    //        if (node != null)
    //        {
    //            InOrderTraversal(node.Left);

    //            Console.Write(node.Value + " ");

    //            InOrderTraversal(node.Right);
    //        }
    //    }

    //    public void InOrder()
    //    {
    //        InOrderTraversal(Root);
    //        Console.WriteLine();
    //    }
    //}

    //#endregion


    //#region Usage

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        BinaryTree<int> tree = new BinaryTree<int>();

    //        tree.Insert(2);
    //        tree.Insert(3);
    //        tree.Insert(4);
    //        tree.Insert(5);
    //        tree.Insert(6);
    //        tree.Insert(22);
    //        tree.Insert(33);

    //        tree.Print();

    //        // Root → Left → Right
    //        Console.WriteLine("PreOrder Traversal: (Root, Left, Right)");
    //        tree.PreOrder();

    //        // Left → Right → Root
    //        Console.WriteLine("PostOrder Traversal: (Left, Right, Root)");
    //        tree.PostOrder();

    //        // Left → Root → Right
    //        Console.WriteLine("InOrder Traversal: (Left, Root, Right)");
    //        tree.InOrder();
    //        #region Practice

    //        /*
    //         * ==================== Binary Tree Practice ====================
    //         *
    //         * 5 real-life scenarios.
    //         *
    //         * Decide how to represent the tree and how to solve
    //         * each problem.
    //         *
    //         * No method signatures or implementation steps are provided.
    //         */


    //        // ============================================================
    //        // Q1 - Company Decision Tree
    //        // ============================================================

    //        /*
    //         * A company uses a decision system to determine whether
    //         * an employee can receive a promotion.
    //         *
    //         * The decision structure is:
    //         *
    //         *                    Eligible?
    //         *                   /         \
    //         *                 Yes          No
    //         *                /               \
    //         *          Experience?          Reject
    //         *           /      \
    //         *         Yes       No
    //         *         /          \
    //         *      Promote     Training
    //         *
    //         * Requirements:
    //         *
    //         * - Represent this decision structure.
    //         * - Print the complete tree.
    //         * - Display the nodes in PreOrder.
    //         * - Display the nodes in InOrder.
    //         * - Display the nodes in PostOrder.
    //         *
    //         * Think about why the order of visiting nodes matters
    //         * when representing a decision process.
    //         */

    //        BinaryTree<string> binaryTree = new BinaryTree<string>();
    //        binaryTree.Insert("Eligible");
    //        binaryTree.Insert("Experience");
    //        binaryTree.Insert("Reject");
    //        binaryTree.Insert("Promote");
    //        binaryTree.Insert("Training");

    //        binaryTree.Print();

    //        // Root → Left → Right
    //        Console.WriteLine("PreOrder Traversal: (Root, Left, Right)");
    //        binaryTree.PreOrder();

    //        // Left → Right → Root
    //        Console.WriteLine("PostOrder Traversal: (Left, Right, Root)");
    //        binaryTree.PostOrder();

    //        // Left → Root → Right
    //        Console.WriteLine("InOrder Traversal: (Left, Root, Right)");
    //        binaryTree.InOrder();

    //        // ============================================================
    //        // Q2 - Mathematical Expression Tree
    //        // ============================================================

    //        /*
    //         * A calculator needs to represent this expression:
    //         *
    //         *                 +
    //         *               /   \
    //         *              *     5
    //         *             / \
    //         *            3   2
    //         *
    //         * The expression is:
    //         *
    //         *      (3 * 2) + 5
    //         *
    //         * Requirements:
    //         *
    //         * - Represent the expression as a binary tree.
    //         * - Display its PreOrder traversal.
    //         * - Display its InOrder traversal.
    //         * - Display its PostOrder traversal.
    //         * - Determine which traversal produces the postfix
    //         *   representation of the expression.
    //         *
    //         * You do not need to build a complete calculator.
    //         */
    //        Console.WriteLine("================================");
    //        Console.WriteLine("=====Question 2=================");
    //        Console.WriteLine("================================");
    //        BinaryTree<char> Expression = new BinaryTree<char>();
    //        Expression.Insert('+');
    //        Expression.Insert('*');
    //        Expression.Insert('5');
    //        Expression.Insert('3');
    //        Expression.Insert('2');

    //        Expression.Print();

    //        // Root → Left → Right
    //        Console.WriteLine("PreOrder Traversal: (Root, Left, Right)");
    //        Expression.PreOrder();

    //        // Left → Right → Root
    //        Console.WriteLine("PostOrder Traversal: (Left, Right, Root)");
    //        Expression.PostOrder();

    //        // Left → Root → Right
    //        Console.WriteLine("InOrder Traversal: (Left, Root, Right)");
    //        Expression.InOrder();


    //        // ============================================================
    //        // Q3 - Customer Service Decision System
    //        // ============================================================

    //        /*
    //         * A customer service system asks two questions:
    //         *
    //         * 1. Is the customer a premium customer?
    //         * 2. Is the issue urgent?
    //         *
    //         * Depending on the answers, the system chooses one
    //         * of these actions:
    //         *
    //         * - Premium support
    //         * - Normal support
    //         * - Emergency support
    //         * - Standard queue
    //         *
    //         * Requirements:
    //         *
    //         * - Design a binary decision tree for this scenario.
    //         * - Represent it in code.
    //         * - Print its structure.
    //         * - Traverse it using all three traversal orders.
    //         *
    //         * Decide where each question and result should appear
    //         * in the hierarchy.
    //         */


    //        // ============================================================
    //        // Q4 - Binary Tree Shape Analyzer
    //        // ============================================================

    //        /*
    //         * A system receives a binary tree representing a hierarchy.
    //         *
    //         * It needs to identify whether the tree satisfies these
    //         * structural properties:
    //         *
    //         * - Full Binary Tree
    //         * - Complete Binary Tree
    //         * - Perfect Binary Tree
    //         * - Degenerate Binary Tree
    //         *
    //         * Requirements:
    //         *
    //         * - Build different small trees to represent these cases.
    //         * - Examine their node structures.
    //         * - Explain why each tree does or does not satisfy
    //         *   each property.
    //         *
    //         * You do not need to build an advanced automatic analyzer.
    //         * Focus on understanding the structural differences.
    //         */


    //        // ============================================================
    //        // Q5 - Organization of a Binary Search Tree
    //        // ============================================================

    //        /*
    //         * A store wants to organize product IDs in a way that
    //         * makes searching easier.
    //         *
    //         * Product IDs:
    //         *
    //         *      50, 30, 70, 20, 40, 60, 80
    //         *
    //         * Requirements:
    //         *
    //         * - Build a tree in which smaller values belong to the
    //         *   left side and larger values belong to the right side.
    //         * - Print the tree structure.
    //         * - Display all three traversal orders.
    //         * - Observe the result of InOrder traversal.
    //         *
    //         * Compare this tree with the insertion approach used
    //         * in your current BinaryTree class.
    //         *
    //         * Decide whether the two insertion approaches produce
    //         * the same structure for these values.
    //         */


    //        #endregion
    //    }
    //}

    //#endregion





    //#region Mistakes

    ///*
    // * ==================== 1. Left Spelling ====================
    // *
    // * Your original property:
    // *
    // *     Lift
    // *
    // * Correct:
    // *
    // *     Left
    // *
    // * This is a naming issue, not a logic issue.
    // *
    // *
    // * ==================== 2. Binary Tree vs BST ====================
    // *
    // * Your Insert method uses a Queue to find the first
    // * available position level by level.
    // *
    // * This creates a Complete Binary Tree shape.
    // *
    // * It does NOT create a Binary Search Tree.
    // *
    // * A Binary Search Tree has an ordering rule:
    // *
    // * - Smaller values go to the left.
    // * - Larger values go to the right.
    // *
    // * Your current insertion does not compare values at all.
    // *
    // *
    // * ==================== 3. Traversal Output ====================
    // *
    // * You used:
    // *
    // *     Console.WriteLine(...)
    // *
    // * This prints each node on a separate line.
    // *
    // * If you want all values on one line, use:
    // *
    // *     Console.Write(node.Value + " ");
    // *
    // * The traversal order itself in your original code
    // * was correct.
    // *
    // *
    // * ==================== 4. Naming Conventions ====================
    // *
    // * Prefer:
    // *
    // *     Print()
    // *     PrintNode()
    // *     PreOrderTraversal()
    // *     InOrderTraversal()
    // *
    // * C# convention:
    // *
    // * - Methods and properties: PascalCase
    // * - Variables and parameters: camelCase
    // *
    // *
    // * ==================== 5. Root Property ====================
    // *
    // * Your original Root property:
    // *
    // *     public Node<T> Root { get; set; }
    // *
    // * This allows external code to replace the root.
    // *
    // * If you want the tree to control its root, consider
    // * restricting the setter.
    // *
    // *
    // * ==================== 6. Recursive Traversal ====================
    // *
    // * Your traversal methods correctly use recursion.
    // *
    // * Each method:
    // *
    // * 1. Checks whether the current node is null.
    // * 2. Visits the current node or its children
    // *    according to the traversal order.
    // * 3. Calls itself for the left and right subtrees.
    // *
    // * The order of these operations is what distinguishes
    // * PreOrder, InOrder, and PostOrder.
    // *
    // *
    // * ==================== 7. Print Method ====================
    // *
    // * Your PrintNode method visits:
    // *
    // * Right → Root → Left
    // *
    // * This is intentional for displaying the tree sideways.
    // *
    // * It does not mean that your InOrder traversal is
    // * Right → Root → Left.
    // *
    // *
    // * ==================== 8. Complexity ====================
    // *
    // * For a tree with N nodes:
    // *
    // * - PreOrder traversal: O(N)
    // * - InOrder traversal: O(N)
    // * - PostOrder traversal: O(N)
    // * - Printing: O(N)
    // *
    // * Your level-order Insert may visit many existing nodes
    // * before finding an empty position.
    // *
    // * Its time complexity is O(N) in the worst case.
    // *
    // * The Queue requires additional memory proportional
    // * to the number of nodes at a level: O(N) worst case.
    // *
    // *
    // * ==================== 9. Balanced Tree Definition ====================
    // *
    // * Your note says:
    // *
    // * "height of left and right subtree differ by 1"
    // *
    // * More precisely, for an AVL tree, the absolute difference
    // * between the heights of the left and right subtrees
    // * must be at most 1 at every node.
    // *
    // * A balanced tree in general can have other definitions.
    // */

    //#endregion

    #endregion



    internal class Program
    {
        /*
         * what is Heap?
           *  is special tree-based  that satisfies heap property(max-heap ,min-heap)
           *  
         
         * type of heaps (binary heap)
           *max heap => root is largest element ,every parent element is greater then or equalt to its childern
           *min heap => root is smallest element, every parent elelment is smaller then or equal to its childern.
         
         * application:
           *priority queue
           *heap sort
           
         *efficiency of access an organizaiton
           *constant time to access smallest or largest element o(1)
           *insertion and delete in it take o(log n)
           
         *heap operations
           *insert 
           *heapifup
           *peek
           *extract min
           *heapifyDown
         *
         * */

        /*
         * what is priority Queue?
           * is type of DS where Each element is associated with Prioriyt 
           * element processed based this prioryt not just order of insertion
         * */

        public class MinHeap
        {
            private List<int> heap = new List<int>();

            private void HeapifyUp(int index)
            {
                while (index>0)
                {
                    int ParentIndex = (index-1)/2;

                    if (heap[ParentIndex]<=heap[index])
                    {

                        break;
                    }
                    // we swap because parentINdex not content minvalue 
                    (heap[ParentIndex], heap[index])=(heap[index], heap[ParentIndex]);

                    //we do not end loop untill insuer that knew value that in parent is in correct place
                    index=ParentIndex;
                }
            }
            public void Insert(int Value)
            {
                heap.Add(Value);

                HeapifyUp(heap.Count-1);
            }


            public int Peek()
            {
                if (heap.Count==0)
                {
                    throw new InvalidOperationException("Heap is empty");
                }
                return heap[0];
            }


            private void HeapifyDown(int index)
            {
                while (index<heap.Count)
                {

                    int leftChildIndex = 2*index+1;
                    int RightChildIndex=2*index+2;

                    int SmailestIndex = index;

                    if (leftChildIndex<heap.Count&&heap[leftChildIndex]<heap[SmailestIndex])
                    {
                        SmailestIndex=leftChildIndex;
                    }
                    if (RightChildIndex<heap.Count&&heap[RightChildIndex]<heap[SmailestIndex])
                    {
                        SmailestIndex=RightChildIndex;
                    }
                    if (SmailestIndex==index)
                    {
                        break;
                    }

                    (heap[SmailestIndex], heap[index])=(heap[index], heap[SmailestIndex]);

                    index=SmailestIndex;
                }
            }
            public int ExtractMin()
            {
                int MinValue = heap[0];

                heap[0]=heap[heap.Count-1];

                heap.RemoveAt(heap.Count-1);

                HeapifyDown(0);

                return MinValue;
            }


            public void PrintMinHeap()
            {
                foreach (int i in heap)
                {
                    Console.Write($"{i} ");
                }
                Console.WriteLine();
            }
        }
        public class MaxHeap
        {
            private List<int> Heap = new List<int>();


            private void HeapifyUp(int index)
            {
                while (index>0)
                {
                    int ParentIndex = (index-1)/2;

                    if (Heap[ParentIndex]>=Heap[index]) break;

                    (Heap[ParentIndex], Heap[index])=(Heap[index], Heap[ParentIndex]);

                    index = ParentIndex;

                }
            }
            public void Insert(int Value)
            {
                Heap.Add(Value);

                HeapifyUp(Heap.Count-1);
            }

            public int Peek()
            {
                if (Heap.Count==0) throw new InvalidOperationException("heap is empty:");

                return Heap[0];
            }


            private void HeapifyDown(int index)
            {
                while (index<Heap.Count)
                {
                    int leftChildIndex = 2*index+1;
                    int RightChildIndex = 2*index+2;

                    int maxIndex = index;

                    if (leftChildIndex<Heap.Count&&Heap[leftChildIndex]>Heap[maxIndex])
                    {
                        maxIndex = leftChildIndex;
                    }
                    if (RightChildIndex<Heap.Count&&Heap[RightChildIndex]>Heap[maxIndex])
                    {
                        maxIndex =RightChildIndex;
                    }

                    if (maxIndex==index)
                    {
                        break;
                    }

                    (Heap[maxIndex], Heap[index])=(Heap[index], Heap[maxIndex]);

                    index = maxIndex;
                }
            }
            public int ExtractMax()
            {
                int maxValue = Heap[0];

                Heap[0]=Heap[Heap.Count-1];

                Heap.RemoveAt(Heap.Count-1);

                HeapifyDown(0);

                return maxValue;


            }

            public void PrintMinHeap()
            {
                foreach (int i in Heap)
                {
                    Console.Write($"{i} ");
                }
                Console.WriteLine();
            }
        }

        public class PriorityQueueNode
        {
            public string Name { get; set; }
            public int Priority { get; set; }
            public PriorityQueueNode(string name, int priority)
            {
                Name=name;
                Priority=priority;
            }
        }
        public class HeapPriorityQueue
        {
            public List<PriorityQueueNode> HeapPriority=new List<PriorityQueueNode>();


            private void HeapifyUp(int index)
            {
                while (index>0)
                {
                    int ParentIndex=(index-1)/2;

                    if (HeapPriority[ParentIndex].Priority<=HeapPriority[index].Priority) break;

                    (HeapPriority[ParentIndex], HeapPriority[index])=
                        (HeapPriority[index], HeapPriority[ParentIndex]);

                    index=ParentIndex;
                }
            }
            public void Insert(string name,int priority)
            {
                PriorityQueueNode Node=new PriorityQueueNode(name,priority);

                HeapPriority.Add(Node);

                HeapifyUp(HeapPriority.Count-1);
            }


            public PriorityQueueNode Peek()
            {
                if(HeapPriority.Count==0) throw new InvalidOperationException("heap is empty");
                return HeapPriority[0];
            }

            private void HeapifyDown(int index)
            {
                while (index<HeapPriority.Count)
                {
                    int leftChildIndex = 2*index+1;
                    int RightChildIndex=2*index+2;

                    int MinPeriority = index;

                    if (leftChildIndex<HeapPriority.Count&&HeapPriority[leftChildIndex].Priority<HeapPriority[MinPeriority].Priority)
                    {
                        MinPeriority=leftChildIndex;
                    }
                    if (RightChildIndex<HeapPriority.Count&&HeapPriority[RightChildIndex].Priority<HeapPriority[MinPeriority].Priority)
                    {
                        MinPeriority=RightChildIndex;
                    }
                    if (MinPeriority==index) break;

                    (HeapPriority[MinPeriority], HeapPriority[index])=
                        (HeapPriority[index], HeapPriority[MinPeriority]);

                    index=MinPeriority;

                }
            }
            public PriorityQueueNode ExtractMin()
            {
                if (HeapPriority.Count==0) throw new InvalidOperationException("heap is empty");

                PriorityQueueNode MinPriority = HeapPriority[0];

                HeapPriority[0]=HeapPriority[HeapPriority.Count-1];

                HeapPriority.RemoveAt(HeapPriority.Count-1);

                HeapifyDown(0);

                return MinPriority;
            }


        }
        static void Main(string[] args)
        {
            #region minHeap
            //MinHeap heap = new MinHeap();
            //heap.Insert(2);
            //heap.Insert(31);
            //heap.Insert(15);
            //heap.Insert(7);
            //heap.Insert(11);

            //heap.PrintMinHeap();


            //Console.WriteLine($"the min heap values is {heap.Peek()}");

            //Console.WriteLine($"extract min values from heap:{heap.ExtractMin()}");
            

            //Console.WriteLine("the heap after Heapyfidown:");
            //heap.PrintMinHeap();


            #endregion 

            Console.WriteLine("=================================");

            #region maxHeap
            //MaxHeap xheap = new MaxHeap();
            //xheap.Insert(2);
            //xheap.Insert(31);
            //xheap.Insert(15);
            //xheap.Insert(7);
            //xheap.Insert(11);

            //xheap.PrintMinHeap();


            //Console.WriteLine($"the min heap values is {xheap.Peek()}");

            //Console.WriteLine($"extract min values from heap:{xheap.ExtractMax()}");


            //Console.WriteLine("the heap after Heapyfidown:");
            //xheap.PrintMinHeap();
            #endregion


            #region PeriorityQueue
            HeapPriorityQueue priorityQueue = new HeapPriorityQueue();
            priorityQueue.Insert("task1", 5);
            priorityQueue.Insert("task2", 3);
            priorityQueue.Insert("task3", 4);
            priorityQueue.Insert("task4", 1);
            priorityQueue.Insert("task5", 2);

            Console.WriteLine($"the largest taske priority Name {priorityQueue.Peek().Name} and priority {priorityQueue.Peek().Priority}");

            Console.WriteLine("===task prioroyt====");
            var item=priorityQueue.ExtractMin();
            Console.WriteLine($" taske Name {item.Name} and priority {item.Priority}");
            var item1 = priorityQueue.ExtractMin();
            Console.WriteLine($" taske Name {item1.Name} and priority {item1.Priority}");
            var item2 = priorityQueue.ExtractMin();
            Console.WriteLine($" taske Name {item2.Name} and priority {item2.Priority}");
            var item3 = priorityQueue.ExtractMin();
            Console.WriteLine($" taske Name {item3.Name} and priority {item3.Priority}");
            var item4 = priorityQueue.ExtractMin();
            Console.WriteLine($" taske Name {item4.Name} and priority {item4.Priority}");



            #endregion


        }

    }
}
