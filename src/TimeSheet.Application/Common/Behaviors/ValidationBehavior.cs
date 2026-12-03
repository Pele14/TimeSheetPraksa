using FluentValidation;
using MediatR;

namespace TimeSheet.Application.Common.Behaviors;


public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> Validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        Validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!Validators.Any())
            return await next();


        var context = new ValidationContext<TRequest>(request);

        var results = await Task.WhenAll(Validators
        .Select(v => v.ValidateAsync(context, cancellationToken)));

        var failure = results
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failure.Count() > 0)
            throw new ValidationException(failure);

        return await next();


    }




}