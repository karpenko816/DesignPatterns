namespace Mediator.TestServices
{
    public class EmailService : IEmailService
    {
        public void DoWork()
        {
            Console.WriteLine("Sending emails");
        }
    }
}
