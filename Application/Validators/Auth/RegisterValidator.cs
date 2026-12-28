using Application.Common.Interfaces;
using Application.CQRS.Commands.Auth;
using FluentValidation;

namespace Application.Validators.Auth
{
	public class RegisterValidator : AbstractValidator<RegisterCommand>
	{
		// Константа с диапазонами латинских букв (исключая математические символы × и ÷ из Latin-1)
		private const string LatinLetters = @"A-Za-z\u00C0-\u00D6\u00D8-\u00F6\u00F8-\u024F";

		public RegisterValidator(IMailRouteChecker dns, IEmailVerifier verifier)
		{
			RuleFor(x => x.Email)
				.Cascade(CascadeMode.Stop)
				.NotEmpty().WithMessage("Введите адрес электронной почты (email)")
				.EmailAddress().WithMessage("Введите корректный email");
			//.MustAsync((email, ct) => dns.HasMailRouteAsync(email, ct))
			//	.WithMessage("Введите корректный email")
			//.MustAsync((email, ct) => verifier.IsDeliverableAsync(email, ct))
			//	.WithMessage("Введите корректный email");

			RuleFor(x => x.Password)
				.NotEmpty().WithMessage("Введите пароль")
				.MinimumLength(15).WithMessage("Пароль должен быть не короче 15 символов")
				.MaximumLength(64).WithMessage("Пароль должен быть не длиннее 64 символов");

			RuleFor(x => x.FirstName)
				.Cascade(CascadeMode.Stop)
				.NotEmpty().WithMessage("Введите имя пользователя")
				.MinimumLength(2).WithMessage("Имя слишком короткое")
				.MaximumLength(30).WithMessage("Имя слишком длинное")
				.Matches($@"^([{LatinLetters}]+([-\s'][{LatinLetters}]+)*|\p{{IsCyrillic}}+([-\s']\p{{IsCyrillic}}+)*)$").WithMessage("Имя должно состоять только из букв кириллицы или только латиницы (допускаются пробел, дефис и апостроф)");

			RuleFor(x => x.LastName)
				.Cascade(CascadeMode.Stop)
				.NotEmpty().WithMessage("Введите фамилию")
				.MinimumLength(2).WithMessage("Фамилия слишком короткая")
				.MaximumLength(30).WithMessage("Фамилия слишком длинная")
				.Matches($@"^([{LatinLetters}]+([-\s'][{LatinLetters}]+)*|\p{{IsCyrillic}}+([-\s']\p{{IsCyrillic}}+)*)$").WithMessage("Фамилия должна состоять только из букв кириллицы или только латиницы (допускаются пробел, дефис и апостроф)");

		}
	}
}
