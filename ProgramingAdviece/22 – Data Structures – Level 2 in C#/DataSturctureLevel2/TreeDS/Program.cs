using System;
using System.Collections.Generic;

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

    // ============================================================
    // 1. Node<T>
    // ============================================================

    public class Node<T>
    {
        public T Data { get; set; }

        public List<Node<T>> Childern { get; set; }

        public Node(T value)
        {
            Data = value;
            Childern = new List<Node<T>>();
        }

        public void AddChildern(Node<T> childern)
        {
            Childern.Add(childern);
        }

        public Node<T> Find(T Value)
        {
            // Check the current node.
            if (EqualityComparer<T>.Default.Equals(Value, Data))
            {
                return this;
            }

            // Search through the children and their subtrees.
            foreach (var child in Childern)
            {
                var found = child.Find(Value);

                if (found != null)
                {
                    return found;
                }
            }

            // The value does not exist in this subtree.
            return null;
        }
    }


    // ============================================================
    // 2. Tree<T>
    // ============================================================

    public class Tree<T>
    {
        public Node<T> Root { get; private set; }

        public Tree(T rootData)
        {
            Root = new Node<T>(rootData);
        }

        public Node<T> Find(T Value)
        {
            return Root.Find(Value);
        }

        public void PrintTree(string indent = "")
        {
            PrintTree(Root, indent);
        }

        public static void PrintTree<TNode>(
            Node<TNode> root,
            string indent = "")
        {
            if (root == null)
            {
                return;
            }

            Console.WriteLine(indent + root.Data);

            foreach (var node in root.Childern)
            {
                PrintTree(node, indent + "  ");
            }
        }
    }


    // ============================================================
    // 3. Person Class
    // ============================================================

    public class Person
    {
        public string Name { get; set; }

        public Person(string name)
        {
            Name = name;
        }
    }


    // ============================================================
    // 4. Print a Tree of Person Objects
    // ============================================================

    public static class PersonTreePrinter
    {
        public static void PrintTree(
            Node<Person> root,
            string indent = "")
        {
            if (root == null)
            {
                return;
            }

            Console.WriteLine(indent + root.Data.Name);

            foreach (var node in root.Childern)
            {
                PrintTree(node, indent + "  ");
            }
        }
    }


    // ====================================================;.========
    // 5. Usage Examples
    // ============================================================

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Company Tree Using Tree<T>

            //Tree<string> companyName = new Tree<string>("CEO");

            //Node<string> finance = new Node<string>("CFO");
            //Node<string> programmer = new Node<string>("CTO");
            //Node<string> marketing = new Node<string>("CMO");

            //companyName.Root.AddChildern(finance);
            //companyName.Root.AddChildern(programmer);
            //companyName.Root.AddChildern(marketing);

            //finance.AddChildern(new Node<string>("Accounting"));

            //programmer.AddChildern(new Node<string>("Programmer"));
            //programmer.AddChildern(new Node<string>("UI/UX Designer"));

            //marketing.AddChildern(new Node<string>("Social Media Manager"));

            //companyName.PrintTree();

            //Console.WriteLine("--------------------------------");

            //if (companyName.Find("Accounting") != null)
            //{
            //    Console.WriteLine("Found");
            //}
            //else
            //{
            //    Console.WriteLine("Not found");
            //}

            //if (companyName.Find("CEO") != null)
            //{
            //    Console.WriteLine("Found");
            //}
            //else
            //{
            //    Console.WriteLine("Not found");
            //}

            #endregion


            #region Company Tree Without Tree<T>

            //Node<string> company = new Node<string>("CEO");

            //Node<string> cfo = new Node<string>("CFO");
            //Node<string> cto = new Node<string>("CTO");
            //Node<string> cmo = new Node<string>("CMO");

            //Node<string> accounting = new Node<string>("Accounting");
            //Node<string> programmerNode = new Node<string>("Programmer");
            //Node<string> uiUxDesigner = new Node<string>("UI/UX Designer");
            //Node<string> socialMediaManager =
            //    new Node<string>("Social Media Manager");

            //company.AddChildern(cfo);
            //company.AddChildern(cto);
            //company.AddChildern(cmo);

            //cfo.AddChildern(accounting);

            //cto.AddChildern(programmerNode);
            //cto.AddChildern(uiUxDesigner);

            //cmo.AddChildern(socialMediaManager);

            //Tree<string>.PrintTree(company);

            #endregion


            #region Family Tree Using Person

            Node<Person> father =new Node<Person>(new Person("El_Sayad"));

            Node<Person> son1 =new Node<Person>(new Person("Sami"));

            Node<Person> daughter = new Node<Person>(new Person("Sanaa"));

            Node<Person> son2 =new Node<Person>(new Person("Hossam"));

            Node<Person> daughterOfSon1 = new Node<Person>(new Person("Sama"));

            Node<Person> sonOfSon1 =new Node<Person>(new Person("Saif"));

            Node<Person> anotherSonOfSon1 = new Node<Person>(new Person("Sufyan"));

            Node<Person> daughterOfDaughter =new Node<Person>(new Person("Aliya"));

            Node<Person> son1OfDaughter =new Node<Person>(new Person("Mohamed"));

            Node<Person> son2OfDaughter = new Node<Person>(new Person("Abu Bakr"));

            father.AddChildern(son1);
            father.AddChildern(daughter);
            father.AddChildern(son2);

            son1.AddChildern(daughterOfSon1);
            son1.AddChildern(sonOfSon1);
            son1.AddChildern(anotherSonOfSon1);

            daughter.AddChildern(daughterOfDaughter);
            daughter.AddChildern(son1OfDaughter);
            daughter.AddChildern(son2OfDaughter);

            PersonTreePrinter.PrintTree(father);

            #endregion




            #region Practice

            /*
             * ==================== Tree Practice ====================
             *
             * 5 real-life scenarios.
             *
             * Solve them using what you have learned so far.
             *
             * Decide how to represent the data and how to organize
             * the nodes. No implementation steps are provided.
             */


            // ============================================================
            // Q1 - Company Organizational Structure
            // ============================================================

            /*
             * A company has this structure:
             *
             * CEO
             * ├── HR Manager
             * │   ├── Recruiter
             * │   └── Training Specialist
             * ├── IT Manager
             * │   ├── Developer
             * │   └── Network Engineer
             * └── Sales Manager
             *     └── Sales Representative
             *
             * Requirements:
             *
             * - Represent the company hierarchy.
             * - Print the hierarchy in an indented format.
             * - Search for "Network Engineer".
             * - Search for a job title that does not exist.
             *
             * The output should make the parent-child relationships clear.
             */
            Tree<string> Company = new Tree<string>("CEO");

            Node<string> HRManager = new Node<string>("IT Manager");
            Node<string> ITManager = new Node<string>("HR Manager");
            Node<string> SalesManger = new Node<string>("Sales Manager");

            Node<string> Recruiter = new Node<string>("Recruiter");
            Node<string> TrainingSpecialist = new Node<string>("Training Specialist");

            Node<string> Developer = new Node<string>("Developer");
            Node<string> NetworkEngineer = new Node<string>("Network Engineer");

            Node<string> SalesRepresentative = new Node<string>("Sales Representative");



            Company.Root.AddChildern(HRManager);
            Company.Root.AddChildern(ITManager);
            Company.Root.AddChildern(SalesManger);

            HRManager.AddChildern(Recruiter);



            // ============================================================
            // Q2 - File System
            // ============================================================

            /*
             * You are representing a simple file system.
             *
             * The root folder is "C:".
             *
             * Its folders include:
             *
             * C:
             * ├── Projects
             * │   ├── DVLD
             * │   └── TreeDS
             * ├── Documents
             * │   └── CV
             * └── Pictures
             *
             * Requirements:
             *
             * - Represent the folder hierarchy.
             * - Print every folder in the hierarchy.
             * - Search for the "DVLD" folder.
             * - Search for a folder that does not exist.
             *
             * For this exercise, folders are the only items you need
             * to represent. You do not need to access the real disk.
             */


            // ============================================================
            // Q3 - University Department
            // ============================================================

            /*
             * A university has departments, and each department has
             * courses.
             *
             * The hierarchy is:
             *
             * University
             * ├── Computer Science
             * │   ├── Data Structures
             * │   └── Database
             * └── Information Systems
             *     ├── Systems Analysis
             *     └── Networking
             *
             * Requirements:
             *
             * - Represent this hierarchy.
             * - Print the complete hierarchy.
             * - Search for "Database".
             * - If found, display the matching node's data.
             *
             * Consider what the search operation should return when
             * a matching node exists and when it does not.
             */


            // ============================================================
            // Q4 - Family Tree
            // ============================================================

            /*
             * A family has the following relationships:
             *
             * Grandfather: Salim
             * Children: Faraj, ElSayad, Zinat
             *
             * Faraj has children: Dalia, Noura.
             *
             * ElSayad has children: Sami, Sanaa, Hossam.
             *
             * Zinat has children: Hany, Fawzia.
             *
             * Requirements:
             *
             * - Represent the family hierarchy.
             * - Print the family tree.
             * - Search for "Hossam".
             * - Search for "Dalia".
             * - Search for a person who is not in the tree.
             *
             * Use the Person class or another representation you
             * consider appropriate based on the requirements.
             */


            // ============================================================
            // Q5 - Product Categories
            // ============================================================

            /*
             * An online store organizes products into categories:
             *
             * Store
             * ├── Electronics
             * │   ├── Computers
             * │   │   ├── Laptop
             * │   │   └── Desktop
             * │   └── Phones
             * └── Clothing
             *     ├── Shirts
             *     └── Shoes
             *
             * Requirements:
             *
             * - Represent the category hierarchy.
             * - Print the complete hierarchy.
             * - Search for "Laptop".
             * - Search for "Clothing".
             * - Search for a category or product that does not exist.
             *
             * The hierarchy must support categories with different
             * numbers of children.
             */


            #endregion


            #region Mistakes

            /*
             * ==================== 1. Naming and Spelling ====================
             *
             * Your original names:
             *
             * Childern  → Children
             * AddChildern → AddChildren
             * printTree → PrintTree
             *
             * C# naming convention:
             *
             * - Classes and methods: PascalCase
             * - Properties: PascalCase
             * - Local variables: camelCase
             *
             * These spelling mistakes do not usually prevent the code
             * from compiling, but correct naming improves readability.
             *
             *
             * ==================== 2. Search Values Must Match ====================
             *
             * Your code searched for:
             *
             *     CompanyName.Find("accunting")
             *
             * But the stored node was:
             *
             *     "accounting"
             *
             * The search returns null because the strings differ.
             * A spelling mismatch can look like a search algorithm bug.
             *
             *
             * ==================== 3. Generic Equality ====================
             *
             * EqualityComparer<T>.Default.Equals(Value, Data)
             *
             * This allows the search to compare values of generic type T.
             *
             * For strings, it compares string values.
             *
             * For custom classes, the default behavior normally compares
             * object references unless the class implements suitable
             * equality behavior.
             *
             * Your Person class does not currently define value equality.
             * Therefore, searching a tree of Person nodes by passing a
             * newly created Person with the same name will not necessarily
             * find the stored person.
             *
             * Your current example avoids this because it searches
             * strings in the company tree.
             *
             *
             * ==================== 4. Null Handling ====================
             *
             * Find returns null when the value is not found.
             *
             * Before accessing a returned node's Data, check whether
             * the returned node is null.
             *
             * The tree's print method should also handle a null root
             * if it may be called with one.
             *
             *
             * ==================== 5. Recursive Traversal ====================
             *
             * Your Find method:
             *
             * 1. Checks the current node.
             * 2. Searches each child recursively.
             * 3. Returns the first matching node.
             * 4. Returns null if no match exists in that subtree.
             *
             * Your PrintTree method follows a similar recursive pattern:
             *
             * 1. Prints the current node.
             * 2. Visits each child.
             * 3. Increases the indentation at each level.
             *
             *
             * ==================== 6. Tree<T> vs Node<T> ====================
             *
             * Tree<T> owns the root and provides operations starting
             * from that root.
             *
             * Node<T> represents one node and its child nodes.
             *
             * Your two company examples demonstrate both approaches:
             *
             * - Using Tree<T> as the entry point.
             * - Building a hierarchy directly from Node<T>.
             *
             * Both can represent the hierarchy, but Tree<T> provides
             * a convenient place for operations on the complete tree.
             *
             *
             * ==================== 7. Important Design Limitation ====================
             *
             * Childern is publicly settable:
             *
             *     public List<Node<T>> Childern { get; set; }
             *
             * This allows outside code to replace the child list.
             * It also allows the same node to be attached to multiple
             * parents or a node to be added as its own descendant.
             *
             * Those cases can violate the intended tree structure or
             * create infinite recursion during printing and searching.
             *
             * For this beginner implementation, be careful when adding
             * nodes. Later, you can improve the design by controlling
             * how child nodes are added.
             *
             *
             * ==================== 8. Complexity ====================
             *
             * Finding a value may require visiting every node.
             *
             * If there are N nodes:
             *
             * - Search: O(N) in the worst case.
             * - Printing: O(N), because every node is printed once.
             *
             * The current Find method returns the first matching node.
             * If duplicate values exist, later matches are not returned.
             *
             *
             * ==================== 9. Unused Usings ====================
             *
             * Your original code imported several namespaces that were
             * not needed by the shown implementation:
             *
             * - System.ComponentModel.Design
             * - System.Runtime.InteropServices
             * - System.Text
             * - System.Threading.Tasks
             *
             * Keep only the namespaces required by the code.
             */

            #endregion

        }
    }

    #endregion



    #endregion
}