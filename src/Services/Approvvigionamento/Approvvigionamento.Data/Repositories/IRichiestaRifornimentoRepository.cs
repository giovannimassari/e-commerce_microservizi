using Approvvigionamento.Data.Entities;

namespace Approvvigionamento.Data.Repositories;

public interface IRichiestaRifornimentoRepository
{
    Task<bool> EsisteAperteAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<RichiestaRifornimento?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<RichiestaRifornimento>> GetListAsync(StatoRichiesta? stato, CancellationToken cancellationToken = default);
    Task AggiungiAsync(RichiestaRifornimento richiesta, CancellationToken cancellationToken = default);

    // Salva tutte le modifiche pendenti del contesto (anche quelle fatte tramite altri repository nella stessa richiesta)
    Task SalvaModificheAsync(CancellationToken cancellationToken = default);
}
