using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactory
{
    internal class EnglishMessageProcessorFactory
        : IMessageProcessorFactory
    {
        public IEmailSender CreateEmailSender()
        {
            return new EnglishEmailSender();
        }

        public IPrinter CreatePrinter()
        {
            return new EnglishPrinter();
        }

        public ITranslator CreateTranslator()
        {
            return new EnglishTranslator();
        }
    }
}
