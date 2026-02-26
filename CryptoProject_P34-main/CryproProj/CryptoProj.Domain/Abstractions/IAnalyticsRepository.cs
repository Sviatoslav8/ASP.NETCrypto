using CryptoProj.Domain.Models;

namespace CryptoProj.Domain.Abstractions;

public interface IAnalyticsRepository
{
    Task<Analytics?> GetByCryptocurrencyId(int cryptocurrencyId);
    Task<Analytics> Add(Analytics analytics);
    Task<Analytics> Update(Analytics analytics);
}