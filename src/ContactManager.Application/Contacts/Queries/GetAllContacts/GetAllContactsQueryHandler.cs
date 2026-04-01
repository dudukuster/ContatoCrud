using ContactManager.Application.Common.Models;
using ContactManager.Application.Contacts.ViewModels;
using ContactManager.Domain.Interfaces;
using MediatR;

namespace ContactManager.Application.Contacts.Queries.GetAllContacts;

public sealed class GetAllContactsQueryHandler
    : IRequestHandler<GetAllContactsQuery, Result<PaginatedList<ContactViewModel>>>
{
    private readonly IContactRepository _repository;

    public GetAllContactsQueryHandler(IContactRepository repository)
    {
        _repository = repository;
    }

    public Task<Result<PaginatedList<ContactViewModel>>> Handle(
        GetAllContactsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _repository.GetAllActiveQueryable();

        var totalCount = query.Count();

        var contacts = query
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var items = contacts.Select(c => new ContactViewModel(
            c.Id,
            c.Name,
            c.BirthDate,
            c.Gender,
            c.Age,
            c.IsActive)).ToList();

        var paginatedList = new PaginatedList<ContactViewModel>(
            items, totalCount, request.PageIndex, request.PageSize);

        return Task.FromResult(Result<PaginatedList<ContactViewModel>>.Success(paginatedList));
    }
}
