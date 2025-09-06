//File Name:Lab 76
//Author: Eng. Hana Hesham
//Version: 1
//purpose: a C# console application that asks the user for their name and age.
//Date: 9\6

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab76
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name;
            int age;
            Console.WriteLine("Please Enter your name: ");
            name = Console.ReadLine();

            Console.WriteLine("Please Enter your age: ");
            age = int.Parse(Console.ReadLine());

            Console.WriteLine("Welcome " + name +", You are " + age + " years old.");
        }
    }
}
