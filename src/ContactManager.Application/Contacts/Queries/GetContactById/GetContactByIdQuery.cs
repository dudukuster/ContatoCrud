using ContactManager.Application.Common.Models;
using ContactManager.Application.Contacts.ViewModels;
using MediatR;

namespace ContactManager.Application.Contacts.Queries.GetContactById;

public sealed record GetContactByIdQuery(Guid Id) : IRequest<Result<ContactViewModel>>;
