using FluentValidation;

namespace LogAPI.DTOs.Validators;

public sealed class SocietyLogCreateDtoValidator : AbstractValidator<SocietyLogCreateDto>
{
    public SocietyLogCreateDtoValidator()
    {
        RuleFor(log => log.EndPoint)
            .NotEmpty()
            .MaximumLength(2048);

        RuleFor(log => log.Request)
            .NotNull();

        RuleFor(log => log.Response)
            .NotNull();

        RuleFor(log => log.Ip)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(log => log.UpdateBy)
            .MaximumLength(100);

        RuleFor(log => log.HttpBurp)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(log => log.Method)
            .NotEmpty()
            .MaximumLength(20);
    }
}
