using ContactManager.Application.Common.Models;
using ContactManager.Application.Contacts.Commands.CreateContact;
using ContactManager.Application.Contacts.Commands.DeactivateContact;
using ContactManager.Application.Contacts.Commands.DeleteContact;
using ContactManager.Application.Contacts.Commands.UpdateContact;
using ContactManager.Application.Contacts.Queries.GetAllContacts;
using ContactManager.Application.Contacts.Queries.GetContactById;
using ContactManager.Application.Contacts.ViewModels;
using ContactManager.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ContactManager.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ContactsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(Result<ContactViewModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<ContactViewModel>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateContactCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(Result<PaginatedList<ContactViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetAllContactsQuery(pageIndex, pageSize), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<ContactViewModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<ContactViewModel>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetContactByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<ContactViewModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<ContactViewModel>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<ContactViewModel>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateContactRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateContactCommand(id, request.Name, request.BirthDate, request.Gender);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [ProducesResponseType(typeof(Result<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Unit>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeactivateContactCommand(id), cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Unit>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteContactCommand(id), cancellationToken);
        return Ok(result);
    }
}
