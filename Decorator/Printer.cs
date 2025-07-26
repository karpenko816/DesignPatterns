using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    internal class Printer
        : IPrinter
    {
        // We need to extend this method woth logging, nut we can not modify this code
        // We need to create decorator
        public void Print()
        {
            Console.WriteLine("PrintMessage");
        }
    }
}
