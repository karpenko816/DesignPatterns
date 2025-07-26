namespace Mediator.TestServices
{
    public class AuditService : IAuditService
    {
        public void DoWork()
        {
            Console.WriteLine("Doing audit");
        }
    }
}
