using CreditLedger.Application.Abstractions.Messaging;
using CreditLedger.Application.Abstractions.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace CreditLedger.Application.Pipeline;

internal static class RequestPipelineRegistration
{
    public static IServiceCollection AddValidatedHandler<TRequest, TResponse, THandler, TValidator>(
        this IServiceCollection services)
        where THandler : class, IRequestHandler<TRequest, TResponse>
        where TValidator : class, IValidator<TRequest>
    {
        services.AddSingleton<IValidator<TRequest>, TValidator>();
        services.AddScoped<THandler>();
        services.AddScoped<IRequestHandler<TRequest, TResponse>>(provider =>
            new ValidationDecorator<TRequest, TResponse>(
                provider.GetRequiredService<THandler>(),
                provider.GetServices<IValidator<TRequest>>()));

        return services;
    }
}
