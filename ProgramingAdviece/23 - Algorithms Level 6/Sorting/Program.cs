using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        /*
         * what is Bubble sort?
           *is a simple sorting algorithm that repeatedly steps through the list, compares adjacent elements and swaps
           *time complexity: O(n^2)
           *
         * */

        public static void BubbleSort(int[] array)
        {
            int lenght=array.Length;
            for(int i = 0; i<lenght-1; i++)
            {
                for(int j = 0; j<lenght-i-1; j++)
                {
                    if (array[j]>array[j+1])
                    {
                        (array[j], array[j+1])=(array[j+1],array[j]);
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            int[] array = { 32, 2, 45, 12, 10, 70, 55, 34 };
            Console.WriteLine("=======================================");
            Console.WriteLine("             array befor sorting       ");
            Console.WriteLine("=======================================");
            foreach (int i in array)
            {
                Console.Write(i+" ,");
            }

            BubbleSort(array);

            Console.WriteLine("\n=======================================");
            Console.WriteLine("             array after sorting       ");
            Console.WriteLine("=========================================");
            foreach (int i in array)
            {
                Console.Write(i+" ,");
            }

        }
    }
}
