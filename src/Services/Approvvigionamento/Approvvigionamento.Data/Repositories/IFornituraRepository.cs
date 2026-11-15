using Approvvigionamento.Data.Entities;

namespace Approvvigionamento.Data.Repositories;

public interface IFornituraRepository
{
    Task<List<Fornitura>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AggiungiAsync(Fornitura fornitura, CancellationToken cancellationToken = default);
    Task SalvaModificheAsync(CancellationToken cancellationToken = default);
}
