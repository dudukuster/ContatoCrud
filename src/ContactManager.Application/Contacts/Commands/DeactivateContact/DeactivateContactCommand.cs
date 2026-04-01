using ContactManager.Application.Common.Models;
using MediatR;

namespace ContactManager.Application.Contacts.Commands.DeactivateContact;

public sealed record DeactivateContactCommand(Guid Id) : IRequest<Result<Unit>>;
