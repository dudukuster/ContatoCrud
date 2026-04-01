using ContactManager.Application.Common.Exceptions;
using ContactManager.Application.Common.Models;
using ContactManager.Application.Contacts.ViewModels;
using ContactManager.Domain.Interfaces;
using MediatR;

namespace ContactManager.Application.Contacts.Commands.UpdateContact;

public sealed class UpdateContactCommandHandler
    : IRequestHandler<UpdateContactCommand, Result<ContactViewModel>>
{
    private readonly IContactRepository _repository;

    public UpdateContactCommandHandler(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ContactViewModel>> Handle(
        UpdateContactCommand request,
        CancellationToken cancellationToken)
    {
        var contact = await _repository.GetActiveByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Contato", request.Id);

        contact.Update(request.Name, request.BirthDate, request.Gender);

        _repository.Update(contact);
        await _repository.SaveChangesAsync(cancellationToken);

        var viewModel = new ContactViewModel(
            contact.Id,
            contact.Name,
            contact.BirthDate,
            contact.Gender,
            contact.Age,
            contact.IsActive);

        return Result<ContactViewModel>.Success(viewModel, "Contato atualizado com sucesso.");
    }
}
