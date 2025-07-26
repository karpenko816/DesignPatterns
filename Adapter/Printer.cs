using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal class Printer
        : IPrinter
    {
        public void Print()
        {
            Console.WriteLine("Print message in the old way");
        }
    }
}
