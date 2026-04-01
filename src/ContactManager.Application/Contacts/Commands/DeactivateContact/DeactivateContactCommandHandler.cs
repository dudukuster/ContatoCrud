using ContactManager.Application.Common.Exceptions;
using ContactManager.Application.Common.Models;
using ContactManager.Domain.Interfaces;
using MediatR;

namespace ContactManager.Application.Contacts.Commands.DeactivateContact;

public sealed class DeactivateContactCommandHandler
    : IRequestHandler<DeactivateContactCommand, Result<Unit>>
{
    private readonly IContactRepository _repository;

    public DeactivateContactCommandHandler(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<Unit>> Handle(
        DeactivateContactCommand request,
        CancellationToken cancellationToken)
    {
        var contact = await _repository.GetActiveByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Contato", request.Id);

        contact.Deactivate();

        _repository.Update(contact);
        await _repository.SaveChangesAsync(cancellationToken);

        return Result<Unit>.Success(Unit.Value, "Contato desativado com sucesso.");
    }
}
