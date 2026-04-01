using ContactManager.Application.Common.Exceptions;
using ContactManager.Application.Common.Models;
using ContactManager.Application.Contacts.ViewModels;
using ContactManager.Domain.Interfaces;
using MediatR;

namespace ContactManager.Application.Contacts.Queries.GetContactById;

public sealed class GetContactByIdQueryHandler
    : IRequestHandler<GetContactByIdQuery, Result<ContactViewModel>>
{
    private readonly IContactRepository _repository;

    public GetContactByIdQueryHandler(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ContactViewModel>> Handle(
        GetContactByIdQuery request,
        CancellationToken cancellationToken)
    {
        var contact = await _repository.GetActiveByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Contato", request.Id);

        var viewModel = new ContactViewModel(
            contact.Id,
            contact.Name,
            contact.BirthDate,
            contact.Gender,
            contact.Age,
            contact.IsActive);

        return Result<ContactViewModel>.Success(viewModel);
    }
}
