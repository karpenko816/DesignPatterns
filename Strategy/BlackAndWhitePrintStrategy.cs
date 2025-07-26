using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal class BlackAndWhitePrintStrategy
        : IPrintStrategy
    {
        public void Print()
        {
            Console.WriteLine("Black and white printing");
        }
    }
}
