using ContactManager.Application.Common.Exceptions;
using ContactManager.Application.Common.Models;
using ContactManager.Domain.Interfaces;
using MediatR;

namespace ContactManager.Application.Contacts.Commands.DeleteContact;

public sealed class DeleteContactCommandHandler
    : IRequestHandler<DeleteContactCommand, Result<Unit>>
{
    private readonly IContactRepository _repository;

    public DeleteContactCommandHandler(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<Unit>> Handle(
        DeleteContactCommand request,
        CancellationToken cancellationToken)
    {
        var contact = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Contato", request.Id);

        _repository.Delete(contact);
        await _repository.SaveChangesAsync(cancellationToken);

        return Result<Unit>.Success(Unit.Value, "Contato excluído com sucesso.");
    }
}
