namespace Ordini.Business.Exceptions;

public record ProdottoNonDisponibile(Guid ProductId, int Richiesta, int Disponibile);

// Almeno un prodotto non ha abbastanza disponibilità (o non ha uno stock): l'ordine non viene creato.
public class DisponibilitaInsufficienteException(IReadOnlyList<ProdottoNonDisponibile> prodotti)
    : Exception("Disponibilità insufficiente per uno o più prodotti.")
{
    public IReadOnlyList<ProdottoNonDisponibile> Prodotti { get; } = prodotti;
}

// Un servizio da cui dipende la creazione dell'ordine non risponde: l'ordine non viene creato.
public class ServizioNonRaggiungibileException(string servizio, Exception inner)
    : Exception($"Il servizio {servizio} non è al momento raggiungibile. Riprova tra poco.", inner)
{
    public string Servizio { get; } = servizio;
}
