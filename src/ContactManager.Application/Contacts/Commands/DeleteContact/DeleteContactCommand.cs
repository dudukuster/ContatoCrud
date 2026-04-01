using ContactManager.Application.Common.Models;
using MediatR;

namespace ContactManager.Application.Contacts.Commands.DeleteContact;

public sealed record DeleteContactCommand(Guid Id) : IRequest<Result<Unit>>;
