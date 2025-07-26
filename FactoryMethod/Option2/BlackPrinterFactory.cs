namespace FactoryMethod.Option2
{
    // Concrete factory for concrete object type
    internal class BlackPrinterFactory
        : IPrinterFactory
    {
        public IPrinter Create()
        {
            return new BlackPrinter();
        }
    }
}
