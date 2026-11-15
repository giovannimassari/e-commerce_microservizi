using Microsoft.EntityFrameworkCore;
using Pagamenti.Data.Context;
using Pagamenti.Data.Entities;
using Pagamenti.Data.Repositories;

namespace Pagamenti.Repository.Repositories;

public class PagamentoRepository(PagamentiDbContext context) : IPagamentoRepository
{
    public Task<bool> EsistePerOrdineAsync(Guid ordineId, CancellationToken cancellationToken = default)
        => context.Pagamenti.AnyAsync(p => p.OrdineId == ordineId, cancellationToken);

    public Task<Pagamento?> GetByOrdineAsync(Guid ordineId, CancellationToken cancellationToken = default)
        => context.Pagamenti.AsNoTracking().FirstOrDefaultAsync(p => p.OrdineId == ordineId, cancellationToken);

    public Task<List<Pagamento>> GetAllAsync(CancellationToken cancellationToken = default)
        => context.Pagamenti.AsNoTracking()
            .OrderByDescending(p => p.DataPagamento)
            .ToListAsync(cancellationToken);

    public async Task AggiungiAsync(Pagamento pagamento, CancellationToken cancellationToken = default)
        => await context.Pagamenti.AddAsync(pagamento, cancellationToken);

    public Task SalvaModificheAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}
