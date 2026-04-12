namespace LegacyRenewalApp;

public interface ISupportFeeStrategy
{
    decimal CalculateRate(string  planCode);
}