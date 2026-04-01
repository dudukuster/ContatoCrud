using ContactManager.Domain.Enums;
using ContactManager.Domain.Exceptions;

namespace ContactManager.Domain.Entities;

public class Contact
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; }
    public Gender Gender { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public int Age => CalculateAge();

    private Contact() { }

    public Contact(string name, DateTime birthDate, Gender gender)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        IsActive = true;

        SetName(name);
        SetBirthDate(birthDate);
        Gender = gender;
    }

    public void Update(string name, DateTime birthDate, Gender gender)
    {
        SetName(name);
        SetBirthDate(birthDate);
        Gender = gender;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("O contato já está desativado.");

        IsActive = false;
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("O nome do contato é obrigatório.");

        Name = name.Trim();
    }

    private void SetBirthDate(DateTime birthDate)
    {
        if (birthDate.Date > DateTime.Today)
            throw new DomainException("A data de nascimento não pode ser maior que a data de hoje.");

        var age = CalculateAge(birthDate);

        if (age == 0)
            throw new DomainException("A idade não pode ser igual a 0.");

        if (age < 18)
            throw new DomainException("O contato deve ser maior de idade.");

        BirthDate = birthDate;
    }

    private int CalculateAge()
    {
        return CalculateAge(BirthDate);
    }

    private static int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;

        if (birthDate.Date > today.AddYears(-age))
            age--;

        return age;
    }
}
