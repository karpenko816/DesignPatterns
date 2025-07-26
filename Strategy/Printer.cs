using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal class Printer
    {
        private IPrintStrategy _strategy;

        public Printer(IPrintStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetPrintStrategy(IPrintStrategy printStrategy)
        {
            _strategy = printStrategy;
        }

        public void PrintDocument()
        {
            _strategy.Print();
        }
    }
}
