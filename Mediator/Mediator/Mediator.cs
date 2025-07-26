namespace Mediator.Mediator
{
    public class Mediator
        : IMediator
    {
        private readonly IServiceProvider _serviceProvider;

        public Mediator(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            var requestType = request.GetType();
            var responseType = typeof(TResponse);
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);

            var handler = _serviceProvider.GetService(handlerType);

            if (handler == null)
                throw new InvalidOperationException($"Handler not found for {request.GetType().Name}");

            var method = handlerType.GetMethod("Handle");

            return (Task<TResponse>)method!.Invoke(handler, [request, cancellationToken])!;
        }
    }
}
