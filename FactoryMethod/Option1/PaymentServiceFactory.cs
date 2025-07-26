namespace FactoryMethod.Option1
{
    // The factory method decides what implementation to give back according to the input from outside
    // The creation logic is incapsulated
    internal class PaymentServiceFactory
        : IPaymentServiceFactory
    {
        public IPaymentService Create(string paymentMethod)
        {
            IPaymentService service = paymentMethod.ToLower() switch
            {
                "card" => new CardPaymentService(),
                "cash" => new CashPaymentService(),
                _ => throw new ArgumentException("Invalid payment method")
            };

            return service;
        }
    }
}
