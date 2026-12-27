using Domain.Common;
using FluentValidation;
using MediatR;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
	: IPipelineBehavior<TRequest, TResponse>
	where TRequest : class
	where TResponse : Result
{
	public async Task<TResponse> Handle(
		TRequest request,
		RequestHandlerDelegate<TResponse> next,
		CancellationToken cancellationToken)
	{
		// Only validate if at least one validator exists for this request type.
		if (validators.Any())
		{
			var context = new ValidationContext<TRequest>(request);

			var results = await Task.WhenAll(
				validators.Select(v => v.ValidateAsync(context, cancellationToken)));

			var failures = results
				.SelectMany(r => r.Errors)
				.Where(f => f is not null)
				.ToList();

			if (failures.Count > 0)
			{
				// Склеиваем все сообщения об ошибках в одну строку (так как ваш Result принимает один Error)
				var errors = string.Join("; ", failures.Select(f => f.ErrorMessage));

				var validationError = Error.Validation("Validation.Error", errors);

				return CreateValidationResult(validationError);
			}
		}

		return await next(cancellationToken);
	}

	private static TResponse CreateValidationResult(Error error)
	{
		// Если хендлер возвращает просто Result (без значения, например при обновлении/удалении)
		if (typeof(TResponse) == typeof(Result))
		{
			return (TResponse)Result.Failure(error);
		}

		// Если хендлер возвращает Result<TValue> (например Result<Guid> при регистрации)
		// Находим статический метод Result<TValue>.Failure(Error) и вызываем его
		var failureMethod = typeof(TResponse)
			.GetMethod(nameof(Result.Failure), [typeof(Error)]);

		return (TResponse)failureMethod!.Invoke(null, [error])!;
	}
}