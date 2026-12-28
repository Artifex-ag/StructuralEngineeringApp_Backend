using Application.Common.Interfaces;
using Application.CQRS.Commands.Auth;
using FluentValidation;

namespace Application.Validators.Auth
{
	public class LoginValidator : AbstractValidator<LoginCommand>
	{
		public LoginValidator(IMailRouteChecker dns, IEmailVerifier verifier)
		{
			RuleFor(x => x.Email)
				.Cascade(CascadeMode.Stop)
				.NotEmpty().WithMessage("Введите адрес электронной почты (email)")
				.EmailAddress().WithMessage("Не правильно введен email либо пароль");
			//.MustAsync((email, ct) => dns.HasMailRouteAsync(email, ct))
			//	.WithMessage("Не правильно введен email либо пароль")
			//.MustAsync((email, ct) => verifier.IsDeliverableAsync(email, ct))
			//	.WithMessage("Не правильно введен email либо пароль");

			RuleFor(x => x.Password)
				.NotEmpty().WithMessage("Введите пароль")
				.MinimumLength(15).WithMessage("Не правильно введен email либо пароль")
				.MaximumLength(64).WithMessage("Не правильно введен email либо пароль");
		}
	}
}
