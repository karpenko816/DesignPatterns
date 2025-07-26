namespace FactoryMethod.Option1
{
    internal class CardPaymentService
        : IPaymentService
    {
        public void MakePayment(decimal amount)
            => Console.WriteLine("Pay card " + amount);
    }
}
