using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session03
{
    internal class ConsoleHelper
    {
        public static void PrintList<T>(string name, List<T> list)
        {
            
            Console.WriteLine($" {name}: [{string.Join(",", list)}]");
        }
    }
}
