using ContactManager.Domain.Entities;

namespace ContactManager.Domain.Interfaces;

public interface IContactRepository
{
    Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Contact?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Contact>> GetAllActiveAsync(CancellationToken cancellationToken = default);
    IQueryable<Contact> GetAllActiveQueryable();
    Task AddAsync(Contact contact, CancellationToken cancellationToken = default);
    void Update(Contact contact);
    void Delete(Contact contact);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
