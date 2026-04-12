using System;

namespace LegacyRenewalApp;

public class PaymentFeeStrategy : IPaymentFeeStrategy
{
    public PaymentFeeResult Calculate(string method, decimal amount)
    {
        string normalizedMethod = method?.ToUpperInvariant() ?? string.Empty;
        return normalizedMethod switch
        {
            "CARD" =>
                new PaymentFeeResult(amount * 0.02m, "card fee; "),

            "BANK_TRANSFER" =>
                new PaymentFeeResult(amount * 0.01m, "bank transfer fee; "),

            "PAYPAL" =>
                new PaymentFeeResult(amount * 0.035m, "paypal fee; "),

            "INVOICE" =>
                new PaymentFeeResult(0m, "invoice payment; "),

            _ => throw new ArgumentException($"Unsupported payment method: {method}")
        };
    }
}
