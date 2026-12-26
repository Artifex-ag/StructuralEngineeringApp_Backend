using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace WebApplication.Controllers
{
	[ApiController] // переводит роутинг в режим АПИ
	[Route("[controller]")] // в роутинге убирает суффикс controller у класса контроллера
	public class BaseApiController : ControllerBase
	{
		protected readonly IMediator _mediator;

		public BaseApiController(IMediator mediator)
		{
			_mediator = mediator;
		}

	}
}
