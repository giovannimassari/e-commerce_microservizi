using Microsoft.AspNetCore.Http;

namespace Common.Auth;

// Inoltra l'header Authorization della richiesta corrente alle chiamate HTTP dirette verso altri servizi.
// Va aggiunto al client con .AddHttpMessageHandler<InoltraAuthorizationHandler>() nel WebApi che lo usa
// (serve anche AddHttpContextAccessor()). Fuori da una richiesta HTTP (es. consumer Kafka) non c'è nessun
// token da inoltrare: la chiamata parte senza header e il servizio di destinazione risponde 401.
public class InoltraAuthorizationHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var authorization = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();

        if (!string.IsNullOrEmpty(authorization) && request.Headers.Authorization is null)
            request.Headers.TryAddWithoutValidation("Authorization", authorization);

        return base.SendAsync(request, cancellationToken);
    }
}
