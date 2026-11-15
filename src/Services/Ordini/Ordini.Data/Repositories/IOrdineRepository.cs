using Ordini.Data.Entities;

namespace Ordini.Data.Repositories;

public interface IOrdineRepository
{
    Task AddAsync(Ordine ordine, CancellationToken cancellationToken = default);
    Task<Ordine?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Ordine ordine, CancellationToken cancellationToken = default);
}
