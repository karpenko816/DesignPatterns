using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactory
{
    internal class EnglishEmailSender
        : IEmailSender
    {
        public void SendEmail(string message)
        {
            Console.WriteLine("Send email with {0} with english address", message);
        }
    }
}
