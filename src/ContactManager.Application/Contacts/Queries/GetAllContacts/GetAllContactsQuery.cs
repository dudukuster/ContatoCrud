using ContactManager.Application.Common.Models;
using ContactManager.Application.Contacts.ViewModels;
using MediatR;

namespace ContactManager.Application.Contacts.Queries.GetAllContacts;

public sealed record GetAllContactsQuery(
    int PageIndex = 1,
    int PageSize = 10) : IRequest<Result<PaginatedList<ContactViewModel>>>;
