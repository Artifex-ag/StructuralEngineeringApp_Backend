namespace Domain.Common
{
	public static class ResultExtensions
	{
		// Transform the value if successful
		public static Result<TOut> Map<TIn, TOut>(
			this Result<TIn> result,
			Func<TIn, TOut> mapper)
		{
			return result.IsSuccess
				? Result<TOut>.Success(mapper(result.Value))
				: Result<TOut>.Failure(result.Error);
		}

		// Chain operations that return Results
		public static Result<TOut> Bind<TIn, TOut>(
			this Result<TIn> result,
			Func<TIn, Result<TOut>> binder)
		{
			return result.IsSuccess
				? binder(result.Value)
				: Result<TOut>.Failure(result.Error);
		}

		// Handle both success and failure cases
		public static TOut Match<TIn, TOut>(
			this Result<TIn> result,
			Func<TIn, TOut> onSuccess,
			Func<Error, TOut> onFailure)
		{
			return result.IsSuccess
				? onSuccess(result.Value)
				: onFailure(result.Error);
		}

		// Execute action on success
		public static Result<T> Tap<T>(
			this Result<T> result,
			Action<T> action)
		{
			if (result.IsSuccess)
				action(result.Value);
			return result;
		}

		// Convert Result to Result<T>
		public static Result<T> ToResult<T>(this Result result, T value)
		{
			return result.IsSuccess
				? Result<T>.Success(value)
				: Result<T>.Failure(result.Error);
		}
	}
}
