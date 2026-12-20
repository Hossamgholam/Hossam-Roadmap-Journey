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
        static void Main(string[] args)
        {
            int[] array = { 2, 4, 232, 44, 54, 22, 43, 12, 10 };
            int value;
            string input;
            do
            {

                Console.WriteLine("please inter value to Search:");
                if (!int.TryParse(Console.ReadLine(), out value))
                {
                    Console.WriteLine("pleas inter interger value:");

                }
                else
                {
                    Console.WriteLine("--------------");
                    foreach (int i in array)
                    {
                        Console.Write(i+" ");
                    }
                    Console.WriteLine();


                    int result = LinearSearch(array, value);

                    if (result==-1)
                    {
                        Console.WriteLine("The Element Not Found!\n");
                    }
                    else
                    {
                        Console.WriteLine($"The element {value} found at index {result}:\n");
                    }

                }

                Console.WriteLine("---------------------------------------------------");
                Console.WriteLine("Do you want to search again? (y/n)");
                 input = Console.ReadLine();
                Console.WriteLine("---------------------------------------------------");
            } while (input.ToLower() == "y");
        }
    }
}
