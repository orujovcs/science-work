using Application.Common.Constants;
using Application.Common.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Application.Common.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators) => _validators = validators;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (_validators.Any())
        {
            var ctx = new ValidationContext<TRequest>(request);
            ValidationResult[] results = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(ctx, ct)));
            var failures = results
                .SelectMany(r => r.Errors)
                .Where(e => e is not null && e.ErrorCode == ErrorCodeConstants.APPLICATION_ERROR).ToList();

            if (failures.Any())
                throw new AppValidationException(failures);
        }

        return await next();
    }
}
