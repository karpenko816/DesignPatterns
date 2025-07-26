
namespace FactoryMethod.Option2
{
    internal class BlackPrinter
        : IPrinter
    {
        public void Print(string message)
        {
            Console.WriteLine("Black " + message);
        }
    }
}
