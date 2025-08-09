using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_11_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[10];
            int[] ages = new int[10];

            Console.WriteLine(" Voter Eligibility and Categorization\n");

            for(int i = 0; i < names.Length; i++)
            {
                Console.Write("Enter name: ");
                names[i] = Console.ReadLine();
                Console.Write("Enter age: ");
                ages[i] = int.Parse(Console.ReadLine());
                if (ages[i] < 18)
                {
                    Console.WriteLine($"{names[i]} is not eligible to vote.");
                }
                else if (ages[i] >= 18 && ages[i] <= 35)
                {
                    Console.WriteLine($"{names[i]} is a young voter.");
                }
                else if (ages[i] > 35 && ages[i] <= 60)
                {
                    Console.WriteLine($"{names[i]} is a middle-aged voter.");
                }
                else
                {
                    Console.WriteLine($"{names[i]} is a senior voter.");
                }
            }

        }
    }
}
