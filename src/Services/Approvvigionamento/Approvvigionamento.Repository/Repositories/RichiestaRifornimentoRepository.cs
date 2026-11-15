using Approvvigionamento.Data.Context;
using Approvvigionamento.Data.Entities;
using Approvvigionamento.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Approvvigionamento.Repository.Repositories;

public class RichiestaRifornimentoRepository(ApprovvigionamentoDbContext context) : IRichiestaRifornimentoRepository
{
    public Task<bool> EsisteAperteAsync(Guid productId, CancellationToken cancellationToken = default)
        => context.Richieste.AnyAsync(
            r => r.ProductId == productId && r.Stato == StatoRichiesta.Aperta, cancellationToken);

    // Restituisce l'entità tracciata: serve anche per modificarla e salvarla
    public Task<RichiestaRifornimento?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => context.Richieste.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<List<RichiestaRifornimento>> GetListAsync(StatoRichiesta? stato, CancellationToken cancellationToken = default)
    {
        var query = context.Richieste.AsNoTracking().AsQueryable();

        if (stato is not null)
            query = query.Where(r => r.Stato == stato);

        return await query.OrderByDescending(r => r.DataRichiesta).ToListAsync(cancellationToken);
    }

    public async Task AggiungiAsync(RichiestaRifornimento richiesta, CancellationToken cancellationToken = default)
        => await context.Richieste.AddAsync(richiesta, cancellationToken);

    public Task SalvaModificheAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}
