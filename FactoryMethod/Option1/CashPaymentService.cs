namespace FactoryMethod.Option1
{
    internal class CashPaymentService
        : IPaymentService
    {
        public void MakePayment(decimal amount)
            => Console.WriteLine("Pay cash " + amount);
    }
}
