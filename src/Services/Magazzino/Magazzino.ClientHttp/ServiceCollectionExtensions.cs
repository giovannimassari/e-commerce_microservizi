using Microsoft.Extensions.DependencyInjection;

namespace Magazzino.ClientHttp;

public static class ServiceCollectionExtensions
{
    // Registra IMagazzinoClient. Restituisce l'IHttpClientBuilder così il WebApi chiamante può
    // aggiungere i propri handler (es. .AddHttpMessageHandler<InoltraAuthorizationHandler>()):
    // questa libreria dipende solo da Magazzino.Shared e non conosce Common.Auth.
    public static IHttpClientBuilder AddMagazzinoClient(this IServiceCollection services, string baseUrl)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
            throw new ArgumentException("L'indirizzo base di Magazzino non può essere vuoto.", nameof(baseUrl));

        return services.AddHttpClient<IMagazzinoClient, MagazzinoClient>(client =>
        {
            // La barra finale serve perché gli URL relativi ("api/stock/...") si risolvano bene.
            client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(5);
        });
    }
}
