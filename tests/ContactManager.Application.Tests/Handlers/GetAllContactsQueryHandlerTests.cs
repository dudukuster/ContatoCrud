using ContactManager.Application.Contacts.Queries.GetAllContacts;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Enums;
using ContactManager.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace ContactManager.Application.Tests.Handlers;

public class GetAllContactsQueryHandlerTests
{
    private readonly IContactRepository _repository;
    private readonly GetAllContactsQueryHandler _handler;

    public GetAllContactsQueryHandlerTests()
    {
        _repository = Substitute.For<IContactRepository>();
        _handler = new GetAllContactsQueryHandler(_repository);
    }

    [Fact]
    public async Task Handle_ShouldReturnPaginatedActiveContacts()
    {
        // Arrange
        var contacts = new List<Contact>
        {
            new("Ana", DateTime.Today.AddYears(-25), Gender.Feminino),
            new("Bruno", DateTime.Today.AddYears(-30), Gender.Masculino),
            new("Carlos", DateTime.Today.AddYears(-22), Gender.Masculino)
        };

        _repository.GetAllActiveQueryable()
            .Returns(contacts.AsQueryable());

        var query = new GetAllContactsQuery(PageIndex: 1, PageSize: 2);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Items.Should().HaveCount(2);
        result.Data.TotalCount.Should().Be(3);
        result.Data.TotalPages.Should().Be(2);
        result.Data.PageIndex.Should().Be(1);
        result.Data.PageSize.Should().Be(2);
        result.Data.HasNextPage.Should().BeTrue();
        result.Data.HasPreviousPage.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_SecondPage_ShouldReturnRemainingItems()
    {
        // Arrange
        var contacts = new List<Contact>
        {
            new("Ana", DateTime.Today.AddYears(-25), Gender.Feminino),
            new("Bruno", DateTime.Today.AddYears(-30), Gender.Masculino),
            new("Carlos", DateTime.Today.AddYears(-22), Gender.Masculino)
        };

        _repository.GetAllActiveQueryable()
            .Returns(contacts.AsQueryable());

        var query = new GetAllContactsQuery(PageIndex: 2, PageSize: 2);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeTrue();
        result.Data!.Items.Should().HaveCount(1);
        result.Data.TotalCount.Should().Be(3);
        result.Data.PageIndex.Should().Be(2);
        result.Data.HasNextPage.Should().BeFalse();
        result.Data.HasPreviousPage.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WhenNoContacts_ShouldReturnEmptyPaginatedList()
    {
        // Arrange
        _repository.GetAllActiveQueryable()
            .Returns(new List<Contact>().AsQueryable());

        var query = new GetAllContactsQuery(PageIndex: 1, PageSize: 10);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeTrue();
        result.Data!.Items.Should().BeEmpty();
        result.Data.TotalCount.Should().Be(0);
        result.Data.TotalPages.Should().Be(0);
        result.Data.HasNextPage.Should().BeFalse();
        result.Data.HasPreviousPage.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_DefaultPagination_ShouldUseDefaults()
    {
        // Arrange
        var contacts = new List<Contact>
        {
            new("João", DateTime.Today.AddYears(-25), Gender.Masculino)
        };

        _repository.GetAllActiveQueryable()
            .Returns(contacts.AsQueryable());

        var query = new GetAllContactsQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeTrue();
        result.Data!.PageIndex.Should().Be(1);
        result.Data.PageSize.Should().Be(10);
        result.Data.Items.Should().HaveCount(1);
    }
}
