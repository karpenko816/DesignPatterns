using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal class NewPrinter
        : INewPrinter
    {
        public void PrintMessage()
        {
            Console.WriteLine("Print message in the new way");
        }
    }
}
