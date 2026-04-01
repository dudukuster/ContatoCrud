using ContactManager.Application.Contacts.Commands.CreateContact;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Enums;
using ContactManager.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace ContactManager.Application.Tests.Handlers;

public class CreateContactCommandHandlerTests
{
    private readonly IContactRepository _repository;
    private readonly CreateContactCommandHandler _handler;

    public CreateContactCommandHandlerTests()
    {
        _repository = Substitute.For<IContactRepository>();
        _handler = new CreateContactCommandHandler(_repository);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldReturnSuccessResult()
    {
        // Arrange
        var command = new CreateContactCommand("João Silva", DateTime.Today.AddYears(-25), Gender.Masculino);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Name.Should().Be("João Silva");
        result.Data.Gender.Should().Be(Gender.Masculino);
        result.Data.Age.Should().Be(25);
        result.Data.IsActive.Should().BeTrue();
        result.StatusMessage.Should().Be("Contato criado com sucesso.");

        await _repository.Received(1).AddAsync(Arg.Any<Contact>(), Arg.Any<CancellationToken>());
        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
