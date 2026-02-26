using CryptoProj.Domain.Abstractions;
using CryptoProj.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CryptoProj.Storage.Repositories;

public class AnalyticsRepository:BaseRepository<Analytics>, IAnalyticsRepository
{
    public AnalyticsRepository(CryptoContext context) : base(context)
    {
    }

    public Task<Analytics?> GetByCryptocurrencyId(int cryptocurrencyId)
    {
        return Context.Analytics
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.CryptocurrencyId == cryptocurrencyId);
    }

    public async Task<Analytics> Add(Analytics analytics)
    {
        analytics.CreatedAt = DateTime.UtcNow;
        await Context.Analytics.AddAsync(analytics);
        await Context.SaveChangesAsync();
        return analytics;
    }

    public async Task<Analytics> Update(Analytics analytics)
    {
        analytics.UpdatedAt = DateTime.UtcNow;
        Context.Analytics.Update(analytics);
        await Context.SaveChangesAsync();
        return analytics;
    }
}