using ContactManager.Domain.Entities;
using ContactManager.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Infrastructure.Data;

public static class ContactManagerDbSeeder
{
    public static async Task SeedAsync(ContactManagerDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Contacts.AnyAsync(cancellationToken))
            return;

        var contacts = new List<Contact>
        {
            new("Ana Paula", new DateTime(1992, 5, 14), Gender.Feminino),
            new("Carlos Eduardo", new DateTime(1988, 11, 2), Gender.Masculino),
            new("Marina Souza", new DateTime(1996, 8, 22), Gender.Feminino),
            new("Rafael Lima", new DateTime(1990, 1, 30), Gender.Masculino),
            new("Alex Nogueira", new DateTime(1994, 3, 10), Gender.Outro),
            new("Bruna Almeida", new DateTime(1991, 7, 19), Gender.Feminino),
            new("Diego Martins", new DateTime(1987, 2, 5), Gender.Masculino),
            new("Fernanda Rocha", new DateTime(1993, 10, 12), Gender.Feminino),
            new("Gustavo Pereira", new DateTime(1989, 6, 25), Gender.Masculino),
            new("Helena Costa", new DateTime(1995, 9, 3), Gender.Feminino),
            new("Igor Carvalho", new DateTime(1990, 12, 18), Gender.Masculino),
            new("Juliana Mendes", new DateTime(1992, 4, 27), Gender.Feminino),
            new("Kaique Santos", new DateTime(1997, 1, 15), Gender.Masculino),
            new("Larissa Barbosa", new DateTime(1993, 3, 8), Gender.Feminino),
            new("Mateus Ribeiro", new DateTime(1986, 8, 29), Gender.Masculino),
            new("Natália Oliveira", new DateTime(1994, 2, 11), Gender.Feminino),
            new("Otávio Teixeira", new DateTime(1985, 5, 6), Gender.Masculino),
            new("Patrícia Lima", new DateTime(1991, 11, 20), Gender.Feminino),
            new("Quésia Freitas", new DateTime(1990, 7, 1), Gender.Feminino),
            new("Renato Lopes", new DateTime(1988, 9, 14), Gender.Masculino),
            new("Simone Azevedo", new DateTime(1996, 6, 30), Gender.Feminino),
            new("Thiago Melo", new DateTime(1992, 10, 9), Gender.Masculino),
            new("Ursula Campos", new DateTime(1989, 4, 4), Gender.Feminino),
            new("Vinícius Prado", new DateTime(1995, 1, 23), Gender.Masculino),
            new("Wellington Farias", new DateTime(1987, 3, 17), Gender.Masculino),
            new("Ximena Duarte", new DateTime(1993, 12, 2), Gender.Feminino),
            new("Yasmin Cardoso", new DateTime(1998, 5, 28), Gender.Feminino),
            new("Zeca Monteiro", new DateTime(1986, 11, 7), Gender.Masculino),
            new("André Borges", new DateTime(1994, 8, 13), Gender.Masculino),
            new("Beatriz Pires", new DateTime(1991, 2, 24), Gender.Feminino)
        };

        await context.Contacts.AddRangeAsync(contacts, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}