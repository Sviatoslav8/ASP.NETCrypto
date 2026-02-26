using CryptoProj.Domain.Abstractions;
using CryptoProj.Domain.Models.Requests;
using Microsoft.Extensions.Logging;




namespace CryptoProj.Domain.Services.Analytics;

public class AnalyticsService
{
    private readonly IAnalyticsRepository _analyticsRepository;
    private readonly ICryptocurrencyRepository _cryptocurrencyRepository;
    private readonly ILogger<AnalyticsService> _logger;

    public AnalyticsService(
        IAnalyticsRepository analyticsRepository,
        ICryptocurrencyRepository cryptocurrencyRepository,
        ILogger<AnalyticsService> logger)
    {
        _analyticsRepository = analyticsRepository;
        _cryptocurrencyRepository = cryptocurrencyRepository;
        _logger = logger;
    }

    public async Task<AnalyticsResponse?> GetByCryptocurrencyId(int cryptocurrencyId)
    {
        var analytics = await _analyticsRepository.GetByCryptocurrencyId(cryptocurrencyId);

        return analytics == null
            ? null
            : MapToResponse(analytics);
    }

    public async Task<AnalyticsResponse> Add(AnalyticsRequest request)
    {
        var crypto = await _cryptocurrencyRepository.Get(request.CryptocurrencyId);

        if (crypto == null)
            throw new ArgumentNullException("Cryptocurrency not found");

        var analytics = new Models.Analytics
        {
            Id = Guid.NewGuid(),
            CryptocurrencyId = request.CryptocurrencyId,
            PredictedPrice = request.PredictedPrice,
            RiskLevel = request.RiskLevel,
            Alpha = request.Alpha,
            Beta = request.Beta,
            CreatedAt = DateTime.UtcNow
        };

        analytics = await _analyticsRepository.Add(analytics);

        _logger.LogInformation($"Analytics for cryptocurrency {request.CryptocurrencyId} added");

        return MapToResponse(analytics);
    }

    public async Task<AnalyticsResponse> Update(Guid id, AnalyticsRequest request)
    {
        var analytics = await _analyticsRepository.GetByCryptocurrencyId(request.CryptocurrencyId);

        if (analytics == null)
            throw new ArgumentNullException("Analytics not found");

        analytics.PredictedPrice = request.PredictedPrice;
        analytics.RiskLevel = request.RiskLevel;
        analytics.Alpha = request.Alpha;
        analytics.Beta = request.Beta;
        analytics.UpdatedAt = DateTime.UtcNow;

        analytics = await _analyticsRepository.Update(analytics);

        _logger.LogInformation($"Analytics for cryptocurrency {request.CryptocurrencyId} updated");

        return MapToResponse(analytics);
    }

    private AnalyticsResponse MapToResponse(Models.Analytics analytics)
        => new()
        {
            Id = analytics.Id,
            CryptocurrencyId = analytics.CryptocurrencyId,
            PredictedPrice = analytics.PredictedPrice,
            RiskLevel = analytics.RiskLevel,
            Alpha = analytics.Alpha,
            Beta = analytics.Beta,
            CreatedAt = analytics.CreatedAt,
            UpdatedAt = analytics.UpdatedAt
        };
}