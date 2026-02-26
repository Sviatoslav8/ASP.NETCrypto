namespace CryptoProj.Domain.Models.Requests;

public class AnalyticsRequest
{
    public int CryptocurrencyId { get; set; }
    public decimal PredictedPrice { get; set; }
    public decimal RiskLevel { get; set; }
    public decimal Alpha { get; set; }
    public decimal Beta { get; set; }
}