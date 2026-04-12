namespace LegacyRenewalApp;

public class SupportFeeStrategy:ISupportFeeStrategy
{
    public decimal CalculateRate(string planCode) => planCode.ToUpper() switch
    {
        "START" => 250m,
        "PRO" => 400m,
        "ENTERPRISE" => 700m,
        _ => 0m
    };
}