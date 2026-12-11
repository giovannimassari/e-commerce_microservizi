using System.Text.Json;
using EventBus.Contracts.Events;
using Magazzino.ClientHttp;
using Magazzino.Shared.DTOs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Ordini.Data.Entities;
using Ordini.Data.Repositories;
using Ordini.Business.Exceptions;
using Ordini.Business.Interfaces;
using Ordini.Business.Kafka;
using Utility.Kafka.Abstractions.Clients;

namespace Ordini.Business.Services;

public class OrdineService(
    IOrdineRepository ordineRepository,
    IMagazzinoClient magazzinoClient,
    IProducerClient<string, string> producerClient,
    IOptions<OrdiniKafkaTopics> kafkaTopics,
    ILogger<OrdineService> logger) : IOrdineService
{
    public async Task<Guid> CreaOrdineAsync(CreaOrdineRequest request, CancellationToken cancellationToken = default)
    {
        await VerificaDisponibilitaAsync(request.Items, cancellationToken);

        var items = request.Items
            .Select(i => new OrdineItem(i.ProductId, i.Quantity, i.UnitPrice))
            .ToList();

        var ordine = new Ordine(request.CustomerId, items);

        await ordineRepository.AddAsync(ordine, cancellationToken);

        await PubblicaOrdineCreatoAsync(ordine, cancellationToken);

        return ordine.Id;
    }

    public async Task<OrdineDettaglioResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ordine = await ordineRepository.GetByIdAsync(id, cancellationToken);

        if (ordine is null)
            return null;

        return new OrdineDettaglioResponse(
            ordine.Id,
            ordine.CustomerId,
            ordine.TotalAmount,
            ordine.Stato.ToString(),
            ordine.MotivoAnnullamento,
            ordine.CreatedAt,
            ordine.Items.Select(i => new OrdineItemResponse(i.ProductId, i.Quantity, i.UnitPrice)).ToList());
    }

    public async Task GestisciPagamentoCompletatoAsync(Guid ordineId, CancellationToken cancellationToken = default)
    {
        var ordine = await ordineRepository.GetByIdAsync(ordineId, cancellationToken);

        if (ordine is null)
        {
            logger.LogWarning("Pagamento completato per un ordine inesistente: {ordineId}", ordineId);
            return;
        }

        if (!ordine.SegnaComePagato())
        {
            logger.LogInformation("Ordine {ordineId} già in stato {stato}, ignoro PagamentoCompletato.", ordineId, ordine.Stato);
            return;
        }

        await ordineRepository.UpdateAsync(ordine, cancellationToken);
        logger.LogInformation("Ordine {ordineId} segnato come pagato.", ordineId);
    }

    public async Task GestisciPagamentoFallitoAsync(Guid ordineId, string motivo, CancellationToken cancellationToken = default)
    {
        var ordine = await ordineRepository.GetByIdAsync(ordineId, cancellationToken);

        if (ordine is null)
        {
            logger.LogWarning("Pagamento fallito per un ordine inesistente: {ordineId}", ordineId);
            return;
        }

        if (!ordine.Annulla(motivo))
        {
            logger.LogInformation("Ordine {ordineId} già in stato {stato}, ignoro PagamentoFallito.", ordineId, ordine.Stato);
            return;
        }

        await ordineRepository.UpdateAsync(ordine, cancellationToken);
        logger.LogInformation("Ordine {ordineId} annullato: {motivo}", ordineId, motivo);

        // L'annullamento è salvato: un errore di pubblicazione non deve far rielaborare il messaggio.
        try
        {
            await PubblicaOrdineAnnullatoAsync(ordine, motivo, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ordine {ordineId} annullato ma OrdineAnnullatoEvent non pubblicato: lo stock non è stato rilasciato.", ordineId);
        }
    }

    // Rifiuto rapido: chiede a Magazzino se c'è disponibilità prima di accettare l'ordine.
    // Non è una prenotazione: la riserva vera avviene in Magazzino quando consuma OrdineCreato,
    // quindi un altro ordine può comunque consumare la scorta nel frattempo.
    private async Task VerificaDisponibilitaAsync(IEnumerable<CreaOrdineItemRequest> items, CancellationToken cancellationToken)
    {
        // Lo stesso prodotto può comparire in più righe: si confronta il totale richiesto.
        var richieste = items
            .GroupBy(i => i.ProductId)
            .Select(g => (ProductId: g.Key, Quantita: g.Sum(i => i.Quantity)));

        var nonDisponibili = new List<ProdottoNonDisponibile>();

        foreach (var (productId, quantita) in richieste)
        {
            StockDto? stock;

            try
            {
                stock = await magazzinoClient.GetStockAsync(productId, cancellationToken);
            }
            catch (Exception ex) when (ex is HttpRequestException
                                       || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
            {
                logger.LogError(ex, "Impossibile verificare la disponibilità del prodotto {productId} in Magazzino.", productId);
                throw new ServizioNonRaggiungibileException("Magazzino", ex);
            }

            int disponibile = stock?.QuantitaDisponibile ?? 0;

            if (disponibile < quantita)
                nonDisponibili.Add(new ProdottoNonDisponibile(productId, quantita, disponibile));
        }

        if (nonDisponibili.Count > 0)
            throw new DisponibilitaInsufficienteException(nonDisponibili);
    }

    private async Task PubblicaOrdineCreatoAsync(Ordine ordine, CancellationToken cancellationToken)
    {
        var evento = new OrderCreatedEvent
        {
            OrderId = ordine.Id,
            CustomerId = ordine.CustomerId,
            TotalAmount = ordine.TotalAmount,
            Items = ordine.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        await producerClient.ProduceAsync(
            topic: kafkaTopics.Value.OrdineCreato,
            key: ordine.Id.ToString(),
            message: JsonSerializer.Serialize(evento),
            cancellationToken: cancellationToken);
    }

    private async Task PubblicaOrdineAnnullatoAsync(Ordine ordine, string motivo, CancellationToken cancellationToken)
    {
        var evento = new OrdineAnnullatoEvent
        {
            OrderId = ordine.Id,
            CustomerId = ordine.CustomerId,
            Motivo = motivo,
            Items = ordine.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        await producerClient.ProduceAsync(
            topic: kafkaTopics.Value.OrdineAnnullato,
            key: ordine.Id.ToString(),
            message: JsonSerializer.Serialize(evento),
            cancellationToken: cancellationToken);
    }
}
