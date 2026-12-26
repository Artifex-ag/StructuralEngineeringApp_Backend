using Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication.Extensions
{
	public static class ResultControllerExtensions
	{
		public static IActionResult ToActionResult<T>(this Result<T> result)
		{
			if (result.IsSuccess)
				return new OkObjectResult(result.Value);

			var (statusCode, title) = result.Error switch
			{
				NotFoundError => (StatusCodes.Status404NotFound, "Not Found"),
				ValidationError => (StatusCodes.Status400BadRequest, "Bad Request"),
				ConflictError => (StatusCodes.Status409Conflict, "Conflict"),
				UnauthorizedError => (StatusCodes.Status401Unauthorized, "Unauthorized"),
				_ => (StatusCodes.Status400BadRequest, "Bad Request")
			};

			return new ObjectResult(new ProblemDetails
			{
				Status = statusCode,
				Title = title,
				Detail = result.Error.Description,
				Extensions = { ["errorCode"] = result.Error.Code }
			})
			{
				StatusCode = statusCode
			};
		}
	}
}
