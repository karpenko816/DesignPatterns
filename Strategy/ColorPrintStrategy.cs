using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal class ColorPrintStrategy
        : IPrintStrategy
    {
        public void Print()
        {
            Console.WriteLine("Colourful printing");
        }
    }
}
