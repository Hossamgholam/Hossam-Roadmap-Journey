
using System;
using System.Collections.Generic;

namespace BinaryTreeDS
{
    #region Lesson - Binary Tree

    /*
     * ==================== What is it? ====================
     *
     * Binary Tree:
     * A non-linear hierarchical data structure where each
     * node has at most two children.
     *
     * Each node can have:
     * - No children
     * - One child
     * - Two children
     *
     * The two children are commonly called:
     * - Left Child
     * - Right Child
     *
     * Root:
     * The first node in the tree.
     *
     * Leaf:
     * A node that has no children.
     *
     * Internal Node:
     * A node that has at least one child.
     *
     * Subtree:
     * A node and all its descendants.
     *
     * Height:
     * The number of edges on the longest path from a node
     * to a leaf. (Conventions may differ for empty trees.)
     *
     *
     * ==================== Why use it? ====================
     *
     * - Decision Trees
     * - Expression Trees
     * - Balanced Trees (AVL, Red-Black)
     * - Routing Algorithms
     * - Graphical Rendering (BSP)
     * - Binary Search Trees (BST)
     *
     *
     * ==================== Types of Binary Trees ====================
     *
     * 1. Full Binary Tree:
     *    Every node has either 0 or 2 children.
     *
     * 2. Complete Binary Tree:
     *    All levels are completely filled except possibly
     *    the last level, which is filled from left to right.
     *
     * 3. Perfect Binary Tree:
     *    Every internal node has 2 children, and all leaves
     *    are at the same depth.
     *
     * 4. Balanced Binary Tree:
     *    The heights of the left and right subtrees remain
     *    close to each other.
     *
     *    In the common AVL definition, their difference
     *    is at most 1 at every node.
     *
     * 5. Degenerate Binary Tree:
     *    Every internal node has only one child.
     *
     *
     * ==================== Important Operations ====================
     *
     * - Insert
     * - Search
     * - Print
     * - PreOrder Traversal
     * - InOrder Traversal
     * - PostOrder Traversal
     *
     *
     * ==================== Tree Traversal ====================
     *
     * Traversal means visiting all nodes in a specific order.
     *
     * 1. PreOrder:
     *    Root → Left → Right
     *
     *    Useful for:
     *    - Creating a copy of a tree
     *    - Expression tree processing
     *
     * 2. InOrder:
     *    Left → Root → Right
     *
     *    Useful for:
     *    - Getting sorted values from a Binary Search Tree
     *
     * 3. PostOrder:
     *    Left → Right → Root
     *
     *    Useful for:
     *    - Deleting a tree
     *    - Processing children before their parent
     *
     *
     * ==================== Think ====================
     *
     * Binary Tree
     *      |
     *      └── Node
     *           |
     *           ├── Value
     *           ├── Left
     *           └── Right
     *
     * Traversal:
     *
     * PreOrder  = Root → Left → Right
     * InOrder   = Left → Root → Right
     * PostOrder = Left → Right → Root
     *
     */

    #region Coding

    // ============================================================
    // 1. Node<T>
    // ============================================================

    public class Node<T>
    {
        public T Value { get; set; }

        public Node<T> Right { get; set; }

        public Node<T> Left { get; set; }

        public Node(T value)
        {
            Value = value;
            Right = null;
            Left = null;
        }
    }


    // ============================================================
    // 2. BinaryTree<T>
    // ============================================================

    public class BinaryTree<T>
    {
        public Node<T> Root { get; set; }

        public BinaryTree()
        {
            Root = null;
        }


        // --------------------------------------------------------
        // Insert - Level Order Insertion
        // --------------------------------------------------------

        public void Insert(T Value)
        {
            Node<T> newNode = new Node<T>(Value);

            if (Root == null)
            {
                Root = newNode;
                return;
            }

            Queue<Node<T>> queue = new Queue<Node<T>>();

            queue.Enqueue(Root);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (current.Left == null)
                {
                    current.Left = newNode;
                    break;
                }
                else
                {
                    queue.Enqueue(current.Left);
                }

                if (current.Right == null)
                {
                    current.Right = newNode;
                    break;
                }
                else
                {
                    queue.Enqueue(current.Right);
                }
            }
        }


        // --------------------------------------------------------
        // Print Tree
        // --------------------------------------------------------

        public void Print()
        {
            PrintNode(Root, 0);
        }

        private void PrintNode(Node<T> Root, int space)
        {
            int count = 10;

            if (Root == null)
            {
                return;
            }

            space += count;

            PrintNode(Root.Right, space);

            Console.WriteLine();

            for (int i = 0; i < space; i++)
            {
                Console.Write(" ");
            }

            Console.WriteLine(Root.Value);

            PrintNode(Root.Left, space);
        }


        // --------------------------------------------------------
        // PreOrder Traversal
        // Root → Left → Right
        // --------------------------------------------------------

        private void PreOrderTraversal(Node<T> node)
        {
            if (node != null)
            {
                Console.Write(node.Value + " ");

                PreOrderTraversal(node.Left);

                PreOrderTraversal(node.Right);
            }
        }

        public void PreOrder()
        {
            PreOrderTraversal(Root);
            Console.WriteLine();
        }


        // --------------------------------------------------------
        // PostOrder Traversal
        // Left → Right → Root
        // --------------------------------------------------------

        private void PostOrderTraversal(Node<T> node)
        {
            if (node != null)
            {
                PostOrderTraversal(node.Left);

                PostOrderTraversal(node.Right);

                Console.Write(node.Value + " ");
            }
        }

        public void PostOrder()
        {
            PostOrderTraversal(Root);
            Console.WriteLine();
        }


        // --------------------------------------------------------
        // InOrder Traversal
        // Left → Root → Right
        // --------------------------------------------------------

        private void InOrderTraversal(Node<T> node)
        {
            if (node != null)
            {
                InOrderTraversal(node.Left);

                Console.Write(node.Value + " ");

                InOrderTraversal(node.Right);
            }
        }

        public void InOrder()
        {
            InOrderTraversal(Root);
            Console.WriteLine();
        }
    }

    #endregion


    #region Usage

    internal class Program
    {
        static void Main(string[] args)
        {
            BinaryTree<int> tree = new BinaryTree<int>();

            tree.Insert(2);
            tree.Insert(3);
            tree.Insert(4);
            tree.Insert(5);
            tree.Insert(6);
            tree.Insert(22);
            tree.Insert(33);

            tree.Print();

            // Root → Left → Right
            Console.WriteLine("PreOrder Traversal: (Root, Left, Right)");
            tree.PreOrder();

            // Left → Right → Root
            Console.WriteLine("PostOrder Traversal: (Left, Right, Root)");
            tree.PostOrder();

            // Left → Root → Right
            Console.WriteLine("InOrder Traversal: (Left, Root, Right)");
            tree.InOrder();
            #region Practice

            /*
             * ==================== Binary Tree Practice ====================
             *
             * 5 real-life scenarios.
             *
             * Decide how to represent the tree and how to solve
             * each problem.
             *
             * No method signatures or implementation steps are provided.
             */


            // ============================================================
            // Q1 - Company Decision Tree
            // ============================================================

            /*
             * A company uses a decision system to determine whether
             * an employee can receive a promotion.
             *
             * The decision structure is:
             *
             *                    Eligible?
             *                   /         \
             *                 Yes          No
             *                /               \
             *          Experience?          Reject
             *           /      \
             *         Yes       No
             *         /          \
             *      Promote     Training
             *
             * Requirements:
             *
             * - Represent this decision structure.
             * - Print the complete tree.
             * - Display the nodes in PreOrder.
             * - Display the nodes in InOrder.
             * - Display the nodes in PostOrder.
             *
             * Think about why the order of visiting nodes matters
             * when representing a decision process.
             */

             BinaryTree<string> binaryTree = new BinaryTree<string>();
            binaryTree.Insert("Eligible");
            binaryTree.Insert("Experience");
            binaryTree.Insert("Reject");
            binaryTree.Insert("Promote");
            binaryTree.Insert("Training");

            binaryTree.Print();

            // Root → Left → Right
            Console.WriteLine("PreOrder Traversal: (Root, Left, Right)");
            binaryTree.PreOrder();

            // Left → Right → Root
            Console.WriteLine("PostOrder Traversal: (Left, Right, Root)");
            binaryTree.PostOrder();

            // Left → Root → Right
            Console.WriteLine("InOrder Traversal: (Left, Root, Right)");
            binaryTree.InOrder();

            // ============================================================
            // Q2 - Mathematical Expression Tree
            // ============================================================

            /*
             * A calculator needs to represent this expression:
             *
             *                 +
             *               /   \
             *              *     5
             *             / \
             *            3   2
             *
             * The expression is:
             *
             *      (3 * 2) + 5
             *
             * Requirements:
             *
             * - Represent the expression as a binary tree.
             * - Display its PreOrder traversal.
             * - Display its InOrder traversal.
             * - Display its PostOrder traversal.
             * - Determine which traversal produces the postfix
             *   representation of the expression.
             *
             * You do not need to build a complete calculator.
             */
            Console.WriteLine("================================");
            Console.WriteLine("=====Question 2=================");
            Console.WriteLine("================================");
            BinaryTree<char> Expression=new BinaryTree<char>();
            Expression.Insert('+');
            Expression.Insert('*');
            Expression.Insert('5');
            Expression.Insert('3');
            Expression.Insert('2');

            Expression.Print();

            // Root → Left → Right
            Console.WriteLine("PreOrder Traversal: (Root, Left, Right)");
            Expression.PreOrder();

            // Left → Right → Root
            Console.WriteLine("PostOrder Traversal: (Left, Right, Root)");
            Expression.PostOrder();

            // Left → Root → Right
            Console.WriteLine("InOrder Traversal: (Left, Root, Right)");
            Expression.InOrder();


            // ============================================================
            // Q3 - Customer Service Decision System
            // ============================================================

            /*
             * A customer service system asks two questions:
             *
             * 1. Is the customer a premium customer?
             * 2. Is the issue urgent?
             *
             * Depending on the answers, the system chooses one
             * of these actions:
             *
             * - Premium support
             * - Normal support
             * - Emergency support
             * - Standard queue
             *
             * Requirements:
             *
             * - Design a binary decision tree for this scenario.
             * - Represent it in code.
             * - Print its structure.
             * - Traverse it using all three traversal orders.
             *
             * Decide where each question and result should appear
             * in the hierarchy.
             */


            // ============================================================
            // Q4 - Binary Tree Shape Analyzer
            // ============================================================

            /*
             * A system receives a binary tree representing a hierarchy.
             *
             * It needs to identify whether the tree satisfies these
             * structural properties:
             *
             * - Full Binary Tree
             * - Complete Binary Tree
             * - Perfect Binary Tree
             * - Degenerate Binary Tree
             *
             * Requirements:
             *
             * - Build different small trees to represent these cases.
             * - Examine their node structures.
             * - Explain why each tree does or does not satisfy
             *   each property.
             *
             * You do not need to build an advanced automatic analyzer.
             * Focus on understanding the structural differences.
             */


            // ============================================================
            // Q5 - Organization of a Binary Search Tree
            // ============================================================

            /*
             * A store wants to organize product IDs in a way that
             * makes searching easier.
             *
             * Product IDs:
             *
             *      50, 30, 70, 20, 40, 60, 80
             *
             * Requirements:
             *
             * - Build a tree in which smaller values belong to the
             *   left side and larger values belong to the right side.
             * - Print the tree structure.
             * - Display all three traversal orders.
             * - Observe the result of InOrder traversal.
             *
             * Compare this tree with the insertion approach used
             * in your current BinaryTree class.
             *
             * Decide whether the two insertion approaches produce
             * the same structure for these values.
             */


            #endregion
        }
    }

    #endregion





    #region Mistakes

    /*
     * ==================== 1. Left Spelling ====================
     *
     * Your original property:
     *
     *     Lift
     *
     * Correct:
     *
     *     Left
     *
     * This is a naming issue, not a logic issue.
     *
     *
     * ==================== 2. Binary Tree vs BST ====================
     *
     * Your Insert method uses a Queue to find the first
     * available position level by level.
     *
     * This creates a Complete Binary Tree shape.
     *
     * It does NOT create a Binary Search Tree.
     *
     * A Binary Search Tree has an ordering rule:
     *
     * - Smaller values go to the left.
     * - Larger values go to the right.
     *
     * Your current insertion does not compare values at all.
     *
     *
     * ==================== 3. Traversal Output ====================
     *
     * You used:
     *
     *     Console.WriteLine(...)
     *
     * This prints each node on a separate line.
     *
     * If you want all values on one line, use:
     *
     *     Console.Write(node.Value + " ");
     *
     * The traversal order itself in your original code
     * was correct.
     *
     *
     * ==================== 4. Naming Conventions ====================
     *
     * Prefer:
     *
     *     Print()
     *     PrintNode()
     *     PreOrderTraversal()
     *     InOrderTraversal()
     *
     * C# convention:
     *
     * - Methods and properties: PascalCase
     * - Variables and parameters: camelCase
     *
     *
     * ==================== 5. Root Property ====================
     *
     * Your original Root property:
     *
     *     public Node<T> Root { get; set; }
     *
     * This allows external code to replace the root.
     *
     * If you want the tree to control its root, consider
     * restricting the setter.
     *
     *
     * ==================== 6. Recursive Traversal ====================
     *
     * Your traversal methods correctly use recursion.
     *
     * Each method:
     *
     * 1. Checks whether the current node is null.
     * 2. Visits the current node or its children
     *    according to the traversal order.
     * 3. Calls itself for the left and right subtrees.
     *
     * The order of these operations is what distinguishes
     * PreOrder, InOrder, and PostOrder.
     *
     *
     * ==================== 7. Print Method ====================
     *
     * Your PrintNode method visits:
     *
     * Right → Root → Left
     *
     * This is intentional for displaying the tree sideways.
     *
     * It does not mean that your InOrder traversal is
     * Right → Root → Left.
     *
     *
     * ==================== 8. Complexity ====================
     *
     * For a tree with N nodes:
     *
     * - PreOrder traversal: O(N)
     * - InOrder traversal: O(N)
     * - PostOrder traversal: O(N)
     * - Printing: O(N)
     *
     * Your level-order Insert may visit many existing nodes
     * before finding an empty position.
     *
     * Its time complexity is O(N) in the worst case.
     *
     * The Queue requires additional memory proportional
     * to the number of nodes at a level: O(N) worst case.
     *
     *
     * ==================== 9. Balanced Tree Definition ====================
     *
     * Your note says:
     *
     * "height of left and right subtree differ by 1"
     *
     * More precisely, for an AVL tree, the absolute difference
     * between the heights of the left and right subtrees
     * must be at most 1 at every node.
     *
     * A balanced tree in general can have other definitions.
     */

    #endregion

    #endregion
}
