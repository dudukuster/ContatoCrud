using ContactManager.Application.Common.Models;
using ContactManager.Application.Contacts.ViewModels;
using ContactManager.Domain.Enums;
using MediatR;

namespace ContactManager.Application.Contacts.Commands.CreateContact;

public sealed record CreateContactCommand(
    string Name,
    DateTime BirthDate,
    Gender Gender) : IRequest<Result<ContactViewModel>>;
