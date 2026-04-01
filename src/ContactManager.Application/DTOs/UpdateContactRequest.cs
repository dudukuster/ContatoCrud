using ContactManager.Domain.Enums;

namespace ContactManager.Application.DTOs;

public record UpdateContactRequest(
    string Name,
    DateTime BirthDate,
    Gender Gender);
