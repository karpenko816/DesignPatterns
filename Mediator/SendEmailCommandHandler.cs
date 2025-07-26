using Mediator.Mediator;
using Mediator.TestServices;

namespace Mediator
{
    public class SendEmailCommandHandler(IEmailService emailService, IAuditService auditService)
        : IRequestHandler<SendEmailCommand, bool>
    {
        public Task<bool> Handle(SendEmailCommand request, CancellationToken cancellationToken)
        {
            emailService.DoWork();
            auditService.DoWork();

            return Task.FromResult(true);
        }
    }
}
