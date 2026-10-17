using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IComparable
{
    public class Person : IComparable<Person>
    {
        public string Name { get; set; }
        public int age {  get; set; }
        public int CompareTo(Person other)
        {
            if(other == null) return 1;

            //return 1  instance is greater than other instance
            //return 0 instance is equal to other instance
            //return -1 instance is less than other instance
            return this.age.CompareTo(other.age);
        }
        public override string ToString()
        {
            return ($"My Name is {Name} And My Age is {age}");
        }
    }
    internal class Program
    {
        /*
         * IComparable is interface in system namespace .
         * it provides a way to comparing objects of a class.
       */
        static void Main(string[] args)
        {

            List<Person> list = new List<Person>
            {
                new Person{Name="Salah", age=35},
                new Person{Name="Ali" , age=23},
                new Person{Name ="hossam",age=22}

            };
            Console.WriteLine("======List before Sort=========");
            foreach (Person p in list)
            {
                Console.WriteLine(p.ToString());
            }
            Console.WriteLine("=====list aFter Sort===========");
            list.Sort();
            foreach (Person p in list)
            {
                Console.WriteLine(p.ToString());
            }


        }
    }
}
