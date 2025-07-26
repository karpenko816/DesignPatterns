namespace FactoryMethod.Option2
{
    // Concrete factory for concrete object type
    internal class ColourPrinterFactory
        : IPrinterFactory
    {
        public IPrinter Create()
        {
            return new ColourPrinter();
        }
    }
}
