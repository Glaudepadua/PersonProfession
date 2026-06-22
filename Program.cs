using System;

namespace PersonProfession
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter a person's name to get their profession: ");
            string name = Console.ReadLine().Trim();

            People people = new People();
            string result = people.FindPerson(name);

            Console.WriteLine(result);
        }
    }
}