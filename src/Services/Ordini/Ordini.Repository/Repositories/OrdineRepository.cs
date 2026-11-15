using Microsoft.EntityFrameworkCore;
using Ordini.Data.Context;
using Ordini.Data.Entities;
using Ordini.Data.Repositories;

namespace Ordini.Repository.Repositories;

public class OrdineRepository(OrdiniDbContext context) : IOrdineRepository
{
    public async Task AddAsync(Ordine ordine, CancellationToken cancellationToken = default)
    {
        await context.Ordini.AddAsync(ordine, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Ordine?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.Ordini
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    // L'ordine letto con GetByIdAsync è già tracciato dal contesto: basta salvare.
    public async Task UpdateAsync(Ordine ordine, CancellationToken cancellationToken = default)
        => await context.SaveChangesAsync(cancellationToken);
}
