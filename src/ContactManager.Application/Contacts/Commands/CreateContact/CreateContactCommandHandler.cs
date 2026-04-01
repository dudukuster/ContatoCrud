using ContactManager.Application.Common.Models;
using ContactManager.Application.Contacts.ViewModels;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Interfaces;
using MediatR;

namespace ContactManager.Application.Contacts.Commands.CreateContact;

public sealed class CreateContactCommandHandler
    : IRequestHandler<CreateContactCommand, Result<ContactViewModel>>
{
    private readonly IContactRepository _repository;

    public CreateContactCommandHandler(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ContactViewModel>> Handle(
        CreateContactCommand request,
        CancellationToken cancellationToken)
    {
        var contact = new Contact(request.Name, request.BirthDate, request.Gender);

        await _repository.AddAsync(contact, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        var viewModel = new ContactViewModel(
            contact.Id,
            contact.Name,
            contact.BirthDate,
            contact.Gender,
            contact.Age,
            contact.IsActive);

        return Result<ContactViewModel>.Success(viewModel, "Contato criado com sucesso.");
    }
}
