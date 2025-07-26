namespace Decorator
{
    //    Decorator — позволяет динамически добавлять объектам новую функциональность, оборачивая их в полезные «обёртки»
    //без изменения базового класса.
    internal class Program
    {
        static void Main(string[] args)
        {
            // Decorator
            ClientCode(new PrinterLoggingDecorator(new Printer()));
        }

        // We use printer decorated with logging
        static void ClientCode(IPrinter printer)
        {
            printer.Print();
        }
    }
}
