using ContactManager.Domain.Entities;
using ContactManager.Domain.Enums;
using ContactManager.Domain.Exceptions;
using FluentAssertions;

namespace ContactManager.Domain.Tests;

public class ContactTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateContact()
    {
        // Arrange
        var birthDate = DateTime.Today.AddYears(-25);

        // Act
        var contact = new Contact("João Silva", birthDate, Gender.Masculino);

        // Assert
        contact.Name.Should().Be("João Silva");
        contact.BirthDate.Should().Be(birthDate);
        contact.Gender.Should().Be(Gender.Masculino);
        contact.IsActive.Should().BeTrue();
        contact.Age.Should().Be(25);
        contact.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowDomainException()
    {
        // Arrange
        var birthDate = DateTime.Today.AddYears(-25);

        // Act
        var act = () => new Contact("", birthDate, Gender.Masculino);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("O nome do contato é obrigatório.");
    }

    [Fact]
    public void Create_WithFutureBirthDate_ShouldThrowDomainException()
    {
        // Arrange
        var futureBirthDate = DateTime.Today.AddDays(1);

        // Act
        var act = () => new Contact("João", futureBirthDate, Gender.Masculino);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("A data de nascimento não pode ser maior que a data de hoje.");
    }

    [Fact]
    public void Create_WithMinorAge_ShouldThrowDomainException()
    {
        // Arrange
        var birthDate = DateTime.Today.AddYears(-17);

        // Act
        var act = () => new Contact("João", birthDate, Gender.Masculino);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("O contato deve ser maior de idade.");
    }

    [Fact]
    public void Create_WithZeroAge_ShouldThrowDomainException()
    {
        // Arrange
        var birthDate = DateTime.Today;

        // Act
        var act = () => new Contact("João", birthDate, Gender.Masculino);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("A idade não pode ser igual a 0.");
    }

    [Fact]
    public void Age_ShouldBeCalculatedAtRuntime()
    {
        // Arrange
        var birthDate = DateTime.Today.AddYears(-30);

        // Act
        var contact = new Contact("Maria", birthDate, Gender.Feminino);

        // Assert
        contact.Age.Should().Be(30);
    }

    [Fact]
    public void Update_WithValidData_ShouldUpdateContact()
    {
        // Arrange
        var contact = new Contact("João", DateTime.Today.AddYears(-25), Gender.Masculino);
        var newBirthDate = DateTime.Today.AddYears(-30);

        // Act
        contact.Update("Maria Silva", newBirthDate, Gender.Feminino);

        // Assert
        contact.Name.Should().Be("Maria Silva");
        contact.BirthDate.Should().Be(newBirthDate);
        contact.Gender.Should().Be(Gender.Feminino);
    }

    [Fact]
    public void Deactivate_WhenActive_ShouldSetIsActiveFalse()
    {
        // Arrange
        var contact = new Contact("João", DateTime.Today.AddYears(-25), Gender.Masculino);

        // Act
        contact.Deactivate();

        // Assert
        contact.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Deactivate_WhenAlreadyInactive_ShouldThrowDomainException()
    {
        // Arrange
        var contact = new Contact("João", DateTime.Today.AddYears(-25), Gender.Masculino);
        contact.Deactivate();

        // Act
        var act = () => contact.Deactivate();

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("O contato já está desativado.");
    }

    [Fact]
    public void Create_With18Years_ShouldCreateSuccessfully()
    {
        // Arrange
        var birthDate = DateTime.Today.AddYears(-18);

        // Act
        var contact = new Contact("João", birthDate, Gender.Masculino);

        // Assert
        contact.Age.Should().Be(18);
    }
}
