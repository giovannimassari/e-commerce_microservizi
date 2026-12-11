using Magazzino.Shared.DTOs;

namespace Magazzino.ClientHttp;

public interface IMagazzinoClient
{
    // Stock del prodotto, oppure null se Magazzino non ne ha uno (404).
    // Lancia HttpRequestException per qualunque altro errore (servizio spento, 401, 5xx) e
    // TaskCanceledException se la chiamata va in timeout.
    Task<StockDto?> GetStockAsync(Guid productId, CancellationToken cancellationToken = default);
}
