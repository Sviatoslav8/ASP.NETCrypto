namespace CryptoProj.Domain.Models;

public class Analytics
{
    public Guid Id { get; set; }

    public int CryptocurrencyId { get; set; }
    public Cryptocurrency? Cryptocurrency { get; set; }

    public decimal PredictedPrice { get; set; }

    public decimal RiskLevel { get; set; }
    public decimal Alpha { get; set; }
    public decimal Beta { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}