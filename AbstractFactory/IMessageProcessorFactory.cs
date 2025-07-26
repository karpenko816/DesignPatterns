using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactory
{
    internal interface IMessageProcessorFactory
    {
        IEmailSender CreateEmailSender();

        IPrinter CreatePrinter();

        ITranslator CreateTranslator();
    }
}
