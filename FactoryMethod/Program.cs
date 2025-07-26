using FactoryMethod.Option1;
using FactoryMethod.Option2;

namespace FactoryMethod
{
    // Factory Method(Фабричный метод) — это порождающий паттерн, который определяет общий
    // интерфейс для создания объектов, но позволяет подклассам изменять тип создаваемых объектов.

    // Позволяет инкапсулировать логику выбора и создания нужной реализации в рантайме,
    // когда ты не знаешь заранее, какой именно объект тебе нужен.

    // var builder = WebApplication.CreateBuilder(args);
    // LoggerFactory.CreateLogger()
    internal class Program
    {
        static void Main(string[] args)
        {
            // USE FACTORY WHEN YOU NEED TO INCAPSULATE THE CREATION LOGIC

            // Option1 usage

            // We do not know what service to use now, it will be 
            // decided inside the factory
            Console.WriteLine("How do you want to pay? Type \"cash\" or \"card\"");
            var command = Console.ReadLine();

            // DI could be used
            IPaymentServiceFactory paymentServiceFactory = new PaymentServiceFactory();

            // We do not need if else here, decision will be made inside factory
            // We can change the factory implementation or change the whole factory (DI) without
            // Changing the client code
            var paymentService = paymentServiceFactory.Create(command!);
            paymentService.MakePayment(100);

            // Option2 usage

            // Factory could be changed in DI
            // Creation logic is incapsulated
            Print(new BlackPrinterFactory());
            Print(new ColourPrinterFactory());
        }

        // We can create objects, having logic of the creation outside. Clent does not know about it
        static void Print(IPrinterFactory printerFactory)
        {
            var printer = printerFactory.Create();
            printer.Print("My message");
        }
    }
}
