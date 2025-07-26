using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    // Adapter to use functionality of the new printer, but look as old printer
    internal class PrinterAdapter
        : IPrinter
    {
        private readonly INewPrinter _newPrinter;

        // Could bew DI
        public PrinterAdapter(INewPrinter newPrinter)
        {
            _newPrinter = newPrinter;
        }
        public void Print()
        {
            _newPrinter.PrintMessage();
        }
    }
}
