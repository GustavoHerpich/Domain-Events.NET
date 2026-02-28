using Application.Abstractions.Messaging;

using Microsoft.Extensions.Logging;

using SharedKernel;

namespace Application.Abstractions.Behaviors;

internal static class LoggingDecorator
{
    private const string StartedMessage = "Iniciando request {RequestName}";
    private const string SuccessMessage = "Request {RequestName} concluido com sucesso";
    private const string FailureMessage =
        "Request {RequestName} falhou. ErrorCode: {ErrorCode}. ErrorDescription: {ErrorDescription}. Contexto: {@Request}";

    internal sealed class CommandHandler<TCommand, TResponse>(
        ICommandHandler<TCommand, TResponse> innerHandler,
        ILogger<CommandHandler<TCommand, TResponse>> logger)
        : ICommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        public Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken) =>
            HandleWithLogging(command, cancellationToken, innerHandler.Handle, logger);
    }

    internal sealed class CommandBaseHandler<TCommand>(
        ICommandHandler<TCommand> innerHandler,
        ILogger<CommandBaseHandler<TCommand>> logger)
        : ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        public Task<Result> Handle(TCommand command, CancellationToken cancellationToken) =>
            HandleWithLogging(command, cancellationToken, innerHandler.Handle, logger);
    }

    internal sealed class QueryHandler<TQuery, TResponse>(
        IQueryHandler<TQuery, TResponse> innerHandler,
        ILogger<QueryHandler<TQuery, TResponse>> logger)
        : IQueryHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
        public Task<Result<TResponse>> Handle(TQuery query, CancellationToken cancellationToken) =>
            HandleWithLogging(query, cancellationToken, innerHandler.Handle, logger);
    }

    private static async Task<TResult> HandleWithLogging<TRequest, TResult>(
        TRequest request,
        CancellationToken cancellationToken,
        Func<TRequest, CancellationToken, Task<TResult>> next,
        ILogger logger)
        where TResult : Result
    {
        string requestName = typeof(TRequest).Name;

        logger.LogInformation(StartedMessage, requestName);

        TResult result = await next(request, cancellationToken);

        return LogCompletion(request, requestName, result, logger);
    }

    private static TResult LogCompletion<TRequest, TResult>(
        TRequest request,
        string requestName,
        TResult result,
        ILogger logger)
        where TResult : Result
    {
        return result.Match(
            onSuccess: () =>
            {
                logger.LogInformation(SuccessMessage, requestName);
                return result;
            },
            onFailure: error =>
            {
                using IDisposable? scope = logger.BeginScope(new Dictionary<string, object?>
                {
                    ["RequestName"] = requestName,
                    ["RequestType"] = typeof(TRequest).FullName,
                    ["ErrorCode"] = error.Code
                });

                logger.LogError(
                    FailureMessage,
                    requestName,
                    error.Code,
                    error.Description,
                    request);

                return result;
            });
    }
}
