using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseLib
{
    internal class PartNotFoundException : Exception
    {
        public PartNotFoundException(string message) : base(message) { 
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
