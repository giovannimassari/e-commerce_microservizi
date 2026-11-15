using Pagamenti.Data.Entities;

namespace Pagamenti.Data.Repositories;

public interface IPagamentoRepository
{
    Task<bool> EsistePerOrdineAsync(Guid ordineId, CancellationToken cancellationToken = default);
    Task<Pagamento?> GetByOrdineAsync(Guid ordineId, CancellationToken cancellationToken = default);
    Task<List<Pagamento>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AggiungiAsync(Pagamento pagamento, CancellationToken cancellationToken = default);
    Task SalvaModificheAsync(CancellationToken cancellationToken = default);
}
