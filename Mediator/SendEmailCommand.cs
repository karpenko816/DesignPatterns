using Mediator.Mediator;

namespace Mediator
{
    public record SendEmailCommand()
        : IRequest<bool>;
}
