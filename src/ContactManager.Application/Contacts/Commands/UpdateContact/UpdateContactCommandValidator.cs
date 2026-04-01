using FluentValidation;

namespace ContactManager.Application.Contacts.Commands.UpdateContact;

public sealed class UpdateContactCommandValidator : AbstractValidator<UpdateContactCommand>
{
    public UpdateContactCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("O Id do contato é obrigatório.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome do contato é obrigatório.")
            .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.BirthDate)
            .LessThanOrEqualTo(DateTime.Today).WithMessage("A data de nascimento não pode ser maior que a data de hoje.")
            .Must(BeAtLeast18YearsOld).WithMessage("O contato deve ser maior de idade.")
            .Must(NotBeZeroAge).WithMessage("A idade não pode ser igual a 0.");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("O sexo informado é inválido.");
    }

    private static bool BeAtLeast18YearsOld(DateTime birthDate)
    {
        var age = CalculateAge(birthDate);
        return age >= 18;
    }

    private static bool NotBeZeroAge(DateTime birthDate)
    {
        var age = CalculateAge(birthDate);
        return age != 0;
    }

    private static int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age))
            age--;
        return age;
    }
}
