using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactory
{
    internal class EnglishTranslator
        : ITranslator
    {
        public string TranslateMessage(string message)
        {
            return "Translated to english " + message;
        }
    }
}
