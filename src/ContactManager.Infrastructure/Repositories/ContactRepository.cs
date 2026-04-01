using ContactManager.Domain.Entities;
using ContactManager.Domain.Interfaces;
using ContactManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Infrastructure.Repositories;

public class ContactRepository : IContactRepository
{
    private readonly ContactManagerDbContext _context;

    public ContactRepository(ContactManagerDbContext context)
    {
        _context = context;
    }

    public async Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Contacts.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<Contact?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Contacts
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Contact>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Contacts
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public IQueryable<Contact> GetAllActiveQueryable()
    {
        return _context.Contacts
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .AsNoTracking();
    }

    public async Task AddAsync(Contact contact, CancellationToken cancellationToken = default)
    {
        await _context.Contacts.AddAsync(contact, cancellationToken);
    }

    public void Update(Contact contact)
    {
        _context.Contacts.Update(contact);
    }

    public void Delete(Contact contact)
    {
        _context.Contacts.Remove(contact);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
