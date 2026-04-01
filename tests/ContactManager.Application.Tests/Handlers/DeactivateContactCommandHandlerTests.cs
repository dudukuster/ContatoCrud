using ContactManager.Application.Common.Exceptions;
using ContactManager.Application.Contacts.Commands.DeactivateContact;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Enums;
using ContactManager.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace ContactManager.Application.Tests.Handlers;

public class DeactivateContactCommandHandlerTests
{
    private readonly IContactRepository _repository;
    private readonly DeactivateContactCommandHandler _handler;

    public DeactivateContactCommandHandlerTests()
    {
        _repository = Substitute.For<IContactRepository>();
        _handler = new DeactivateContactCommandHandler(_repository);
    }

    [Fact]
    public async Task Handle_WithExistingContact_ShouldReturnSuccessResult()
    {
        // Arrange
        var contact = new Contact("João", DateTime.Today.AddYears(-25), Gender.Masculino);
        _repository.GetActiveByIdAsync(contact.Id, Arg.Any<CancellationToken>())
            .Returns(contact);

        // Act
        var result = await _handler.Handle(new DeactivateContactCommand(contact.Id), CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeTrue();
        result.StatusMessage.Should().Be("Contato desativado com sucesso.");
        contact.IsActive.Should().BeFalse();
        _repository.Received(1).Update(contact);
        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNonExistingContact_ShouldThrowNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        _repository.GetActiveByIdAsync(id, Arg.Any<CancellationToken>())
            .Returns((Contact?)null);

        // Act
        var act = () => _handler.Handle(new DeactivateContactCommand(id), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }
}
