using ContactManager.Application.Contacts.Commands.CreateContact;
using ContactManager.Domain.Enums;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace ContactManager.Application.Tests.Validators;

public class CreateContactCommandValidatorTests
{
    private readonly CreateContactCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ShouldNotHaveErrors()
    {
        var command = new CreateContactCommand("João Silva", DateTime.Today.AddYears(-25), Gender.Masculino);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyName_ShouldHaveError()
    {
        var command = new CreateContactCommand("", DateTime.Today.AddYears(-25), Gender.Masculino);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_WithFutureBirthDate_ShouldHaveError()
    {
        var command = new CreateContactCommand("João", DateTime.Today.AddDays(1), Gender.Masculino);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.BirthDate);
    }

    [Fact]
    public void Validate_WithMinorAge_ShouldHaveError()
    {
        var command = new CreateContactCommand("João", DateTime.Today.AddYears(-17), Gender.Masculino);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.BirthDate)
            .WithErrorMessage("O contato deve ser maior de idade.");
    }

    [Fact]
    public void Validate_WithNameTooLong_ShouldHaveError()
    {
        var longName = new string('A', 201);
        var command = new CreateContactCommand(longName, DateTime.Today.AddYears(-25), Gender.Masculino);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }
}
