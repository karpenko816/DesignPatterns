namespace FactoryMethod.Option2
{
    internal class ColourPrinter
        : IPrinter
    {
        public void Print(string message)
        {
            Console.WriteLine("Color " + message);
        }
    }
}
