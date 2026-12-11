using System.Net;
using System.Net.Http.Json;
using Magazzino.Shared.DTOs;

namespace Magazzino.ClientHttp;

public class MagazzinoClient(HttpClient httpClient) : IMagazzinoClient
{
    public async Task<StockDto?> GetStockAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"api/stock/{productId}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<StockDto>(cancellationToken);
    }
}
