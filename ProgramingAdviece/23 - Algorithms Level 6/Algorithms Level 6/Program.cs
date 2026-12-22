using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algorithms_Level_6
{
    /*
     * linear search:
       *is a simple search algorithm that checks every element in a list until it finds the target value or reaches the end of the list.
       *time complexity: O(n)
     * */

    /*
     * Binary Search:
       *is Divide and Conquer Algorithm that finds the position of a target value within a sorted array.
       *time complexity: O(log n)
     * */
    internal class Program
    {
        static int LinearSearch(int[] array, int Value)
        {
            int index = -1;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i]==Value)
                {
                    index = i; break;
                }
            }
            return index;
        }

        static int BinarySearch(int[] SortingArray, int Value)
        {
            int Start = 0;
            int End = SortingArray.Length-1;
            
            int index=-1;
            while (Start<=End)
            {
                int Mid=Start+(End-Start)/2;
                if (SortingArray[Mid] == Value) {
                    index=Mid;
                    break;
                }
                if (Value<SortingArray[Mid])
                {
                    End=Mid-1;
                }
                if (Value>SortingArray[Mid])
                {
                    Start=Mid+1;
                }
            }
            return index;
        }

        static void Main(string[] args)
        {
            #region Linear Search
            //int[] array = { 2, 4, 232, 44, 54, 22, 43, 12, 10 };
            //int value;
            //string input;
            //do
            //{

            //    Console.WriteLine("please inter value to Search:");
            //    if (!int.TryParse(Console.ReadLine(), out value))
            //    {
            //        Console.WriteLine("pleas inter interger value:");

            //    }
            //    else
            //    {
            //        Console.WriteLine("--------------");
            //        foreach (int i in array)
            //        {
            //            Console.Write(i+" ");
            //        }
            //        Console.WriteLine();


            //        int result = LinearSearch(array, value);

            //        if (result==-1)
            //        {
            //            Console.WriteLine("The Element Not Found!\n");
            //        }
            //        else
            //        {
            //            Console.WriteLine($"The element {value} found at index {result}:\n");
            //        }

            //    }

            //    Console.WriteLine("---------------------------------------------------");
            //    Console.WriteLine("Do you want to search again? (y/n)");
            //     input = Console.ReadLine();
            //    Console.WriteLine("---------------------------------------------------");
            //} while (input.ToLower() == "y");

            #endregion

            #region Binary Search
            int[] SortedArray = { 22, 25, 37, 41, 45, 46, 49, 51, 55, 58, 70, 80, 82, 90, 95 };

            foreach (int i in SortedArray)
            {
                Console.Write(i + " ");
            }
            
            int value;
            do
            {
                Console.WriteLine("\n_______________________________________________________________________");
                Console.Write("\nPlease inter value you want to search on array:");value=int.Parse(Console.ReadLine());
                int index = BinarySearch(SortedArray, value);
                if (index ==-1)
                {
                    Console.WriteLine("The value not Exsit in Array");
                }
                else
                {
                    Console.WriteLine($"The Value Is Exsit in index:{index}");
                }

                Console.Write($"\nDo you want to repeate serche:");
            } while (Console.ReadLine().ToLower()=="y");
            #endregion
        }
    }
}
