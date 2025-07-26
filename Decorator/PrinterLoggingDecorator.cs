using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    internal class PrinterLoggingDecorator
        : IPrinter
    {
        private readonly IPrinter _printer;

        public PrinterLoggingDecorator(IPrinter printer)
        {
            _printer = printer;
        }
        public void Print()
        {
            Console.WriteLine("Logging: printer gonna print the message. Time: " + DateTime.UtcNow);
            _printer.Print();
        }
    }
}
