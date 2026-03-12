using Shared.Models;

namespace Shared.Repositories;

public interface ICotacaoRepository
{
    Task SaveAsync(Cotacao cotacao);
    Task<Cotacao?> GetLatestAsync();
    Task<Cotacao?> GetByDateAsync(DateTime date);
}
