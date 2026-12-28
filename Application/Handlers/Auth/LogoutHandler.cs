using Application.Common.Interfaces;
using Application.CQRS.Commands.Auth;
using Domain.Common;
using Domain.Interfaces;
using Domain.Interfaces.Repositories.Auth;
using MediatR;

namespace Application.Handlers.Auth
{
	public class LogoutHandler : IRequestHandler<LogoutCommand, Result>
	{
		private readonly IRefreshTokenReadRepository _refreshTokenReadRepository;
		private readonly IUnitOfWork<IAuthDbContext> _unitOfWork;

		public LogoutHandler(IRefreshTokenReadRepository refreshTokenReadRepository,
							IUnitOfWork<IAuthDbContext> unitOfWork)
		{
			_refreshTokenReadRepository = refreshTokenReadRepository;
			_unitOfWork = unitOfWork;
		}

		public async Task<Result> Handle(LogoutCommand command, CancellationToken token)
		{
			var storedToken = await _refreshTokenReadRepository
				.GetByTokenAsync(command.RefreshToken, token);

			if (storedToken is not null && !storedToken.IsRevoked)
			{
				storedToken.IsRevoked = true;
				await _unitOfWork.SaveAsync(token);
			}

			return Result.Success();
		}
	}
}
