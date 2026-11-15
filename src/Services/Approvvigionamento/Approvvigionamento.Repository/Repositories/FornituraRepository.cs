using Approvvigionamento.Data.Context;
using Approvvigionamento.Data.Entities;
using Approvvigionamento.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Approvvigionamento.Repository.Repositories;

public class FornituraRepository(ApprovvigionamentoDbContext context) : IFornituraRepository
{
    public Task<List<Fornitura>> GetAllAsync(CancellationToken cancellationToken = default)
        => context.Forniture.AsNoTracking()
            .OrderByDescending(f => f.DataFornitura)
            .ToListAsync(cancellationToken);

    public async Task AggiungiAsync(Fornitura fornitura, CancellationToken cancellationToken = default)
        => await context.Forniture.AddAsync(fornitura, cancellationToken);

    public Task SalvaModificheAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}
