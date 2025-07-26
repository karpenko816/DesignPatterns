namespace FactoryMethod.Option1
{
    // Interface could be used in DI
    internal interface IPaymentServiceFactory
    {
        IPaymentService Create(string paymentMethod);
    }
}
