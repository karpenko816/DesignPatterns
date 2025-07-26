namespace Adapter
{
    //    Адаптер(Adapter) — это структурный паттерн,
    //    который позволяет объектам с несовместимыми интерфейсами работать вместе.

    //🔥 Зачем нужен Адаптер?
    //Когда нужно интегрировать старый код с новым, но их интерфейсы не совместимы.

    //Когда вы используете внешнюю библиотеку, но её API не подходит под вашу систему.

    //Когда нужно унифицировать работу разных классов с одинаковой логикой, но разными методами.
    internal class Program
    {
        static void Main(string[] args)
        {
            SomeExistingClientCode(new PrinterAdapter(new NewPrinter()));
        }

        // Existing code where we need to use INewPrinter instead of old, but we do not want to change existing client code
        static void SomeExistingClientCode(IPrinter printer)
        {
            printer.Print();
        }
    }
}
