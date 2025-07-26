namespace AbstractFactory
{
    // Abstract Factory — создаёт семейства связанных объектов, не привязываясь к их конкретным классам.
    // По сути это расширение фабричного метода, только фабрика создает не один тип, а имеет несколько методов
    // которые создают разные, тематически связанные, типы
    // В .NET — используется редко напрямую, но встречается в DI/опциях.
    internal class Program
    {
        // For example we have a message and we need to process the message. 
        // Message must be printed, sent via email, translated.
        // Depending on the country it must be processed by different services.
        static void Main(string[] args)
        {
            // Colud be DI
            ClientCode(new EnglishMessageProcessorFactory(), "my message");
        }

        // We can change implementation inside factory without changing the client code
        static void ClientCode(IMessageProcessorFactory factory, string message)
        {
            Console.WriteLine(factory.CreateTranslator().TranslateMessage(message));
            factory.CreatePrinter().Print(message);
            factory.CreateEmailSender().SendEmail(message);
        }
    }
}
