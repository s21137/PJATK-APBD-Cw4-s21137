namespace LegacyRenewalApp;


public interface IPaymentFeeStrategy
{
    PaymentFeeResult Calculate(string method, decimal amount);
}