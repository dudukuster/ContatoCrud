using ContactManager.Domain.Enums;

namespace ContactManager.Application.Contacts.ViewModels;

public sealed record ContactViewModel(
    Guid Id,
    string Name,
    DateTime BirthDate,
    Gender Gender,
    int Age,
    bool IsActive);
