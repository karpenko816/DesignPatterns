using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactory
{
    internal class EnglishPrinter
        : IPrinter
    {
        public void Print(string message)
        {
            Console.WriteLine("Print english " + message);
        }
    }
}
