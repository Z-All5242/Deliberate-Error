// See https://aka.ms/new-console-template for more information
using System;

namespace DeliberateErrorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, world!");

            // Deliberate error: misspelled method name
            PrintMessag("This will cause a compile-time error.");
            // Check for reason the error occured
            // The method name 'PrintMessag' is misspelled; it should be 'PrintMessage'.
            // The compiler will not recognize 'PrintMessag' as a valid method, leading to a compile-time error.
            // To fix the error, correct the method name to 'PrintMessage'.
        }

        static void PrintMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}

